using Business.Abstract;
using DataAccess.DTO.Template;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class TemplateController : Controller
    {

        private readonly ITemplateService _templateService;

        public TemplateController(ITemplateService templateService)
        {
            _templateService = templateService;
        }

        [HttpPost("templatecreate")]
        //[Authorize]
        public IActionResult TemplateCreate([FromBody] DTOTemplateCreate model)
        {
            var result = _templateService.TemplateCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("templateupdate")]
        //[Authorize]
        public IActionResult TemplateUpdate(DTOTemplateUpdate model)
        {
            var result = _templateService.TemplateUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        
        [HttpGet("templategetall")]
        public IActionResult GetAll()
        {
            var result = _templateService.GetAll();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
    }
}
