using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace WebApi.Controllers
{
    /// <summary>Ön yüzlerin, hangi adreste çalıştıklarını ve kiracı adreslerini nasıl kuracaklarını öğrendiği uç nokta.</summary>
    public class PlatformController : Controller
    {
        private readonly PlatformOptions _options;

        public PlatformController(IOptions<PlatformOptions> options)
        {
            _options = options.Value;
        }

        [HttpGet("platform")]
        public IActionResult Get()
        {
            return Ok(new
            {
                // Boşsa kiracılar alt alan adı yerine ?site= parametresiyle seçilir.
                baseHost = _options.UsesSubdomains ? _options.CookieDomain : null,
                // Yalnızca bu kiracıların alt alan adı vardır; null ise hepsinin.
                subdomains = _options.UsesSubdomains ? _options.SubdomainList : null,
                // İstek bir kiracının alt alan adına geldiyse o kiracı.
                tenant = _options.TenantOf(Request.Host.Host)
            });
        }
    }
}
