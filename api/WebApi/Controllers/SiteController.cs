using Business.Abstract;
using DataAccess.DTO.Site;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace WebApi.Controllers
{
    public class SiteController : Controller
    {
        private readonly ISiteService _siteService;

        public SiteController(ISiteService siteService)
        {
            _siteService = siteService;
        }

        [HttpPost("sitecreate")]
        ////[Authorize]
        public IActionResult SiteCreate([FromBody] DTOSiteCreate model)
        {
            var result = _siteService.SiteCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("siteupdate")]
        //[Authorize]
        public IActionResult SiteUpdate([FromBody] DTOSiteUpdate model)
        {
            var result = _siteService.SiteUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }


        [HttpGet("sitegetall")]
        //[Authorize]
        public IActionResult SiteGetAll()
        {
            var result = _siteService.GetAll();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("gettemplatesofsite")]
        public IActionResult GetTemplatesOfSite(string domain)
        {
            var result = _siteService.GetTemplate(domain);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }


        [HttpGet("get-main-page")]
        public IActionResult GetMainPage(string domain, string lang, int sliderLimit, int contentLimit)
        {
            var result = _siteService.GetMainPage(domain,lang,sliderLimit,contentLimit);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
    }
}
