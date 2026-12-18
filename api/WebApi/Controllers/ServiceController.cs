using Business.Abstract;
using DataAccess.DTO.Service;
using DataAccess.DTO.Service.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IServiceService _serviceService;

        public ServiceController(IServiceService serviceService)
        {

            _serviceService = serviceService;
        }

        [HttpGet("service-get")]
        
        public IActionResult Get(string domain, string lang)
        {
            var result = _serviceService.Get(domain, lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("service-admin-get")]

        public IActionResult AdminGet(string domain)
        {
            var result = _serviceService.AdminGet(domain);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpPost("service-admin-create")]
        
        public IActionResult ServiceAdminCreate([FromForm] DTOAdminServiceCreate model)
        {
            var result = _serviceService.ServiceAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("service-admin-update")]
        ////[Authorize]
        public IActionResult ServiceAdminUpdate([FromForm] DTOAdminServiceUpdate model)
        {
            var result = _serviceService.ServiceAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("service-admin-remove")]
        ////[Authorize]
        public IActionResult ServiceAdminRemove([FromBody] DTOAdminServiceRemove model)
        {
            var result = _serviceService.ServiceAdminRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("service-admin-update-order")]
        ////[Authorize]
        public IActionResult ServiceAdminUpdateOrder([FromBody] List<DTOAdminServiceUpdateOrder> model)
        {
            var result = _serviceService.ServiceAdminUpdateOrder(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
