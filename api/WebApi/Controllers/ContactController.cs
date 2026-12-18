using Business.Abstract;
using DataAccess.DTO.Contact;
using DataAccess.DTO.Contact.Admin;
using Microsoft.AspNetCore.Mvc;


namespace WebApi.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }
      
        [HttpGet("contact-get")]
        public IActionResult Get(string domain,string lang)
        {
            var result = _contactService.Get(domain,lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("contact-admin-get")]
        public IActionResult GetAdmin(string domain, string lang)
        {
            var result = _contactService.GetAdmin(domain, lang);
            if (result.Success)
            {
                return result.Data == null ? Ok(-1) : Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

      
        [HttpPost("contact-admin-create")]
        public IActionResult AdminContactCreate([FromBody] DTOAdminContactCreate model)
        {
            var result = _contactService.AdminContactCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("contact-admin-update")]
        public IActionResult Update([FromBody]DTOAdminContactUpdate model)
        {
            var result = _contactService.ContactUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

       
    }
}
