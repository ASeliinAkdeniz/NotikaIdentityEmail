using Microsoft.AspNetCore.Authorization;

namespace NotikaIdentityEmail.Authorization
{
    public class IstanbulHandler : AuthorizationHandler<IstanbulRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            IstanbulRequirement requirement)
        {
            // Artık çerez parse etmiyoruz. City, giriş yapan kişinin
            // oturumunda (Identity cookie'sinde) bir claim olarak duruyor.
            var city = context.User.FindFirst("City")?.Value;

            if (city == requirement.City)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}