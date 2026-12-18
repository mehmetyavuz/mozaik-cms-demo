using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApi.Demo;

namespace WebApi.Controllers
{
    /// <summary>Demo kurulumuna özel uç noktalar. Demo kapalıyken 404 döner.</summary>
    public class DemoController : Controller
    {
        private readonly DemoOptions _options;
        private readonly WorkspaceStore _store;
        private readonly PlatformOptions _platform;

        public DemoController(IOptions<DemoOptions> options, WorkspaceStore store, IOptions<PlatformOptions> platform)
        {
            _options = options.Value;
            _store = store;
            _platform = platform.Value;
        }

        /// <summary>Ön yüzlerin demo şeridini ve giriş formunu hazırlaması için.</summary>
        [HttpGet("demo/status")]
        public IActionResult Status()
        {
            if (!_options.Enabled)
            {
                return NotFound();
            }
            return Ok(new
            {
                enabled = true,
                hasWorkspace = HttpContext.Items.ContainsKey(RequestWorkspaceContext.ItemKey),
                userName = _options.UserName,
                password = _options.Password,
                idleMinutes = _options.IdleMinutes
            });
        }

        /// <summary>Ziyaretçinin çalışma alanını siler; site örnek veriye döner.</summary>
        [HttpPost("demo/end")]
        public IActionResult End()
        {
            if (!_options.Enabled)
            {
                return NotFound();
            }
            if (HttpContext.Items[RequestWorkspaceContext.ItemKey] is string id)
            {
                _store.Delete(id);
            }
            Response.Cookies.Delete(WorkspaceMiddleware.CookieName, new CookieOptions { Path = "/", Domain = _platform.CookieDomain });
            return Ok();
        }
    }
}
