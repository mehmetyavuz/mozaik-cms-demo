
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;


namespace Core.Extension
{
    public static class ClaimExtensions
    {
        public static void AddName(this ICollection<Claim> claims, string username)
        {
            claims.Add(new Claim(ClaimTypes.Name,username));
        }

        public static void AddEmail(this ICollection<Claim> claims, string email)
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, email));
        }
        public static void AddIdentifier(this ICollection<Claim> claims, string nameIdentifier)
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, nameIdentifier));
        }
        public static void AddRoles(this ICollection<Claim> claims, string role)
        {
            //roles.ToList().ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role)));
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
    }
}
