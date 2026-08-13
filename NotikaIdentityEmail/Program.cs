using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using NotikaIdentityEmail.Authorization;   // + eklendi
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.IdentityModels;
using NotikaIdentityEmail.Models.JwtModels;
using NotikaIdentityEmail.Seed;             // + eklendi

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<EmailContext>();

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<EmailContext>()
    .AddErrorDescriber<CustomIdentityValidator>()
    .AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider);

// DÜZELTME: Eskiden "jwtSettingsKey" (küçük j) yazıyordu. .NET config anahtarları
// büyük/küçük harfe duyarsız olduğu için çalışıyordu ama aşağıdaki JwtBearer ile
// tutarlı olsun diye "JwtSettingsKey" yaptık.
builder.Services.Configure<JwtSettingsModel>(builder.Configuration.GetSection("JwtSettingsKey"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Login/UserLogin";
        options.AccessDeniedPath = "/Error/403";
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opt =>
    {
        var jwtSettings = builder.Configuration.GetSection("JwtSettingsKey").Get<JwtSettingsModel>();
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
        };
    })
    .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
    {
        // GÜVENLİK: ClientId/ClientSecret'ı KODA GÖMME. appsettings ya da
        // user-secrets'tan oku. (Rehberdeki "Güvenlik" bölümüne bak.)
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
        options.CallbackPath = "/signin-google";
    });

// ── + YENİ: YETKİLENDİRME (AUTHORIZATION) POLİTİKALARI ─────────────────────
// Kursun "Policy" kısmı tam olarak burasıydı ve projede HİÇ yoktu.
builder.Services.AddHttpContextAccessor(); // IstanbulHandler cookie'yi okuyabilsin diye

builder.Services.AddAuthorization(options =>
{
    // 1) Rol tabanlı politika: sadece Admin rolündekiler geçer.
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));

    // 2) Claim tabanlı basit politika (framework'ün hazır yolu).
    options.AddPolicy("IstanbulClaim", policy => policy.RequireClaim("City", "İstanbul"));

    // 3) Özel (custom) requirement + handler ile politika.
    //    Senin CategoryController'daki elle yazılmış kontrolün doğru hali.
    options.AddPolicy("IstanbulOnly", policy =>
        policy.Requirements.Add(new IstanbulRequirement("İstanbul")));
});

// Custom handler'ı DI'a kaydet (yoksa IstanbulOnly politikası çalışmaz).
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, IstanbulHandler>();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

var app = builder.Build();

// /api/* istekleri için özel hata sayfalarına yönlendirme yapma —
// Postman/JSON istemciler ham HTTP durum kodunu (401, 403, 404...) görsün.
// Diğer (tarayıcı/MVC) yollarda eskisi gibi güzel hata sayfalarına yönlendirilir.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch => branch.UseStatusCodePagesWithReExecute("/Error/{0}"));

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// ── + YENİ: Roller ve admin kullanıcısını tohumla (seed) ───────────────────
await IdentityDataSeeder.SeedAsync(app.Services);

// NOT: Endpoint listesi burada (app.Run()'dan önce) her zaman BOŞ gelir,
// çünkü routing tablosu host tam başlayana kadar oluşturulmuyor.
// Bu yüzden route'ları ApplicationStarted event'inde yazdırıyoruz.
app.Lifetime.ApplicationStarted.Register(() =>
{
    var endpointDataSource = app.Services.GetRequiredService<Microsoft.AspNetCore.Routing.EndpointDataSource>();
    // wwwroot altındaki binlerce statik dosya endpoint'ini ele, sadece gerçek
    // controller action'larını (Controller.Action metadata'sı olanları) göster.
    var controllerRoutes = endpointDataSource.Endpoints
        .OfType<Microsoft.AspNetCore.Routing.RouteEndpoint>()
        .Where(e => e.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>() != null)
        .Select(e =>
        {
            var action = e.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>()!;
            var methods = e.Metadata.GetMetadata<Microsoft.AspNetCore.Routing.HttpMethodMetadata>()?.HttpMethods;
            var verb = methods != null ? string.Join("/", methods) : "ANY";
            return $"{verb,-6} /{e.RoutePattern.RawText?.TrimStart('/')}  →  {action.ControllerName}.{action.ActionName}";
        })
        .Distinct()
        .OrderBy(x => x);

    Console.WriteLine($"===== Controller route sayısı: {controllerRoutes.Count()} (toplam endpoint: {endpointDataSource.Endpoints.Count}, geri kalanı statik dosyalar) =====");
    foreach (var line in controllerRoutes)
    {
        Console.WriteLine("ROUTE → " + line);
    }
});

app.Run();
