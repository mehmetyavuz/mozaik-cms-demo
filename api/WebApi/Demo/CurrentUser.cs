using Core.Utilities.Security;
using Core.Utilities.Security.JWT;
using Microsoft.AspNetCore.Http;

namespace WebApi.Demo
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public CurrentUser(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public string UserName => _accessor.HttpContext?.User?.Identity?.Name;

        public string Domain => _accessor.HttpContext?.User?.FindFirst(JwtHelper.DomainClaim)?.Value;
    }
}
