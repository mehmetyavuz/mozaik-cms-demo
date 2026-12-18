using Core.Utilities.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Demo
{
    /// <summary>
    /// Uç noktalar sonuç iletisini düz metin olarak döner. İstemci Accept-Language ile İngilizce isterse
    /// ileti yanıt yazılmadan önce çevrilir.
    /// </summary>
    public class LocalizeMessagesFilter : IResultFilter
    {
        public static string LanguageOf(HttpRequest request)
        {
            return MessageCatalog.PickLanguage(request.Headers["Accept-Language"].ToString());
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ObjectResult result && result.Value is string message)
            {
                result.Value = MessageCatalog.Translate(message, LanguageOf(context.HttpContext.Request));
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
        }
    }
}
