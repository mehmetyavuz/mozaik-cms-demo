using Business.Abstract;
using DataAccess.DTO.Number;
using DataAccess.DTO.Number.Admin;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class NumberController : Controller
    {
        private readonly INumberService _numberService;

        public NumberController(INumberService numberService)
        {

            _numberService = numberService;
        }

        [HttpGet("numbergetall")]

        public IActionResult GetAll(string domain)
        {
            var result = _numberService.GetAll(domain);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("numbercreate")]

        public IActionResult NumberCreate([FromForm] DTONumberCreate model)
        {
            var result = _numberService.NumberCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("numberupdate")]
        ////[Authorize]
        public IActionResult NumberUpdate([FromForm] DTONumberUpdate model)
        {
            var result = _numberService.NumberUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("numberremove")]
        ////[Authorize]
        public IActionResult NumberRemove([FromBody] DTONumberRemove model)
        {
            var result = _numberService.NumberRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        // ---- Yönetim paneli

        [HttpGet("number-admin-getall")]
        public IActionResult AdminGetAll(string domain, string lang)
        {
            var result = _numberService.AdminGetAll(domain, lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("number-admin-create")]
        public IActionResult NumberAdminCreate([FromForm] DTOAdminNumberCreate model)
        {
            var result = _numberService.NumberAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("number-admin-update")]
        public IActionResult NumberAdminUpdate([FromForm] DTOAdminNumberUpdate model)
        {
            var result = _numberService.NumberAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("number-admin-update-order")]
        public IActionResult NumberAdminUpdateOrder([FromBody] List<DTOAdminNumberUpdateOrder> model)
        {
            var result = _numberService.NumberAdminUpdateOrder(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpDelete("number-admin-remove")]
        public IActionResult NumberAdminRemove([FromBody] DTONumberRemove model)
        {
            var result = _numberService.NumberAdminRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
