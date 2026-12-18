using Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    /// <summary>Ziyaretçi sitesinin kullandığı, herkese açık okuma uç noktaları.</summary>
    public class PublicContentController : Controller
    {
        private readonly IPublicContentService _service;

        public PublicContentController(IPublicContentService service)
        {
            _service = service;
        }

        [HttpGet("get-template")]
        public IActionResult GetTemplate(string domain)
        {
            var result = _service.GetTemplate(domain);
            return result.Success ? Ok(result.Data) : NotFound(result.Message);
        }

        [HttpGet("content-get-all-items-by-category")]
        public IActionResult GetByCategory(string domain, string lang, int category, int take, int pageIndex)
        {
            var result = _service.GetByCategory(domain, lang, category, take, pageIndex);
            return result.Success ? Ok(result.Data) : NotFound(result.Message);
        }

        [HttpGet("content-search")]
        public IActionResult Search(string domain, string lang, string query, int take, int pageIndex)
        {
            return Ok(_service.Search(domain, lang, query, take, pageIndex).Data);
        }

        [HttpGet("content-get-news-list")]
        public IActionResult GetNewsList(string domain, string lang, int count)
        {
            return Ok(_service.GetNewsList(domain, lang, count).Data);
        }

        [HttpGet("content-get-news-main-page")]
        public IActionResult GetNewsMainPage(string domain, string lang, int count)
        {
            return Ok(_service.GetNewsMainPage(domain, lang, count).Data);
        }
    }
}
