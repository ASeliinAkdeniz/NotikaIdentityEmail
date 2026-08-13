using Microsoft.AspNetCore.Authorization;

namespace NotikaIdentityEmail.Authorization
{
    // ── POLICY'NİN "KURAL" TARAFI ──────────────────────────────────────────
    // Bir Requirement, "bu politikanın karşılaması gereken şart nedir?" sorusunun
    // veri (data) kısmıdır. İçi bomboş da olabilir; burada şartı biraz esnek
    // yapmak için hangi şehir gerektiğini de tutuyoruz.
    //
    // Tek başına hiçbir iş yapmaz. Onu "değerlendiren" şey Handler'dır (bkz. IstanbulHandler).
    public class IstanbulRequirement : IAuthorizationRequirement
    {
        public string City { get; }

        public IstanbulRequirement(string city = "İstanbul")
        {
            City = city;
        }
    }
}
