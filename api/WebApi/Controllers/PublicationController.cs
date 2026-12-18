using Business.Abstract;
using DataAccess.DTO.Publication;
using DataAccess.DTO.Publication.Admin;
using Microsoft.AspNetCore.Mvc;


namespace WebApi.Controllers
{
    public class PublicationController : Controller
    {
        private readonly IPublicationService _publicationService;

        public PublicationController(IPublicationService publicationService)
        {

            _publicationService = publicationService;
        }
        [HttpGet("publication-get")]
        public IActionResult Get(string domain,string lang)
        {
            var result = _publicationService.Get(domain,lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("publication-admin-get")]
        public IActionResult AdminGet(string domain)
        {
            var result = _publicationService.AdminGet(domain);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("publication-admin-create")]

        public IActionResult PublicationAdminCreate([FromForm] DTOAdminPublicationCreate model)
        {
            var result = _publicationService.PublicationAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("publication-admin-update")]
        ////[Authorize]
        public IActionResult PublicationAdminUpdate([FromForm] DTOAdminPublicationUpdate model)
        {
            var result = _publicationService.PublicationAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("publication-admin-remove")]
        ////[Authorize]
        public IActionResult PublicationAdminRemove([FromBody] DTOAdminPublicationRemove model)
        {
            var result = _publicationService.PublicationAdminRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
