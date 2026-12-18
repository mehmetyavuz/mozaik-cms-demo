using Core.Extension;
using Core.Utilities.Security.Encrption;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Core.Utilities.Security.JWT
{
    public class JwtHelper : ITokenHelper
    {
        /// <summary>Token içinde sitenin alan adını taşıyan claim.</summary>
        public const string DomainClaim = "domain";

        private readonly TokenOptions _tokenOptions;

        public JwtHelper(IConfiguration configuration)
        {
            _tokenOptions = configuration.GetSection("TokenOptions").Get<TokenOptions>();
        }

        public AccessToken CreateToken(string username, string domain, string role)
        {
            // Süre her token için üretildiği anda hesaplanır.
            var expiration = DateTime.Now.AddMinutes(_tokenOptions.Expiration > 0 ? _tokenOptions.Expiration : 10);

            var securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
            var signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey);

            var claims = new List<Claim>();
            claims.AddName(username);
            claims.AddRoles(role);
            claims.Add(new Claim(DomainClaim, domain));

            var jwt = new JwtSecurityToken(
                issuer: _tokenOptions.Issuer,
                audience: _tokenOptions.Audience,
                expires: expiration,
                notBefore: DateTime.Now,
                claims: claims,
                signingCredentials: signingCredentials);

            return new AccessToken
            {
                Token = new JwtSecurityTokenHandler().WriteToken(jwt),
                UserName = username,
                Expiration = expiration
            };
        }
    }
}
