using Core.Utilities.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;

namespace WebApi.Demo
{
    /// <summary>
    /// İsteği ziyaretçinin çalışma alanına bağlar.
    ///  - Çerezde geçerli bir çalışma alanı varsa istek onun veritabanıyla çalışır.
    ///  - Yoksa okuma istekleri şablon veritabanını görür; yazma istekleri reddedilir.
    ///  - Giriş isteği (POST /api/login) çalışma alanı yoksa yenisini açar. Çalışma alanı
    ///    yalnızca POST ile açıldığı için arama motoru botları alan tüketmez.
    /// </summary>
    public class WorkspaceMiddleware
    {
        public const string CookieName = "cms_demo";

        private readonly RequestDelegate _next;
        private readonly WorkspaceStore _store;
        private readonly DemoOptions _options;
        private readonly PlatformOptions _platform;

        public WorkspaceMiddleware(RequestDelegate next, WorkspaceStore store, IOptions<DemoOptions> options, IOptions<PlatformOptions> platform)
        {
            _next = next;
            _store = store;
            _options = options.Value;
            _platform = platform.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            string id = request.Cookies[CookieName];
            if (!_store.Exists(id))
            {
                id = null;
            }

            bool isApi = request.Path.StartsWithSegments("/api");
            bool isWrite = !(HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method));

            if (isApi && isWrite)
            {
                if (id == null && request.Path.Equals("/api/login", StringComparison.OrdinalIgnoreCase))
                {
                    id = _store.Create();
                    string created = id;
                    bool secure = request.IsHttps;
                    // Çerez yalnızca giriş başarılıysa verilir; başarısız girişte çalışma alanı geri alınır.
                    context.Response.OnStarting(() =>
                    {
                        if (context.Response.StatusCode < 400)
                        {
                            context.Response.Cookies.Append(CookieName, created, new CookieOptions
                            {
                                HttpOnly = true,
                                // Alt alan adlı kurulumda çalışma alanı panelde de kiracı sitelerinde de geçerlidir.
                                Domain = _platform.CookieDomain,
                                SameSite = SameSiteMode.Lax,
                                Secure = secure,
                                Path = "/",
                                MaxAge = TimeSpan.FromHours(12)
                            });
                        }
                        else
                        {
                            _store.Delete(created);
                        }
                        return Task.CompletedTask;
                    });
                }
                else if (id == null)
                {
                    await Reject(context, StatusCodes.Status401Unauthorized,
                        Messages.DemoSessionExpired);
                    return;
                }
                else if (_store.SizeInBytes(id) > _options.MaxWorkspaceMb * 1024L * 1024L)
                {
                    await Reject(context, StatusCodes.Status413PayloadTooLarge,
                        Messages.DemoStorageFull);
                    return;
                }
            }

            if (id != null)
            {
                _store.Touch(id);
                context.Items[RequestWorkspaceContext.ItemKey] = id;
            }

            await _next(context);
        }

        private static Task Reject(HttpContext context, int status, string message)
        {
            context.Response.StatusCode = status;
            return context.Response.WriteAsJsonAsync(MessageCatalog.Translate(message, LocalizeMessagesFilter.LanguageOf(context.Request)));
        }
    }
}
