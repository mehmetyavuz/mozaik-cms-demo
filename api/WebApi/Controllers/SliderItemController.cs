using Business.Abstract;
using DataAccess.DTO.SliderItem;
using DataAccess.DTO.SliderItem.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class SliderItemController : Controller
    {
        private readonly ISliderItemService _sliderItemService;

        public SliderItemController(ISliderItemService serviceService)
        {
            _sliderItemService = serviceService;
        }

        [HttpGet("slider-get")]
        public IActionResult Get(string domain, string lang)
        {
            var result = _sliderItemService.Get(domain, lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }


        [HttpGet("slider-admin-get")]
        public IActionResult AdminGet(string domain)
        {
            var result = _sliderItemService.AdminGet(domain);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("slider-admin-create")]
        ////[Authorize]
        public IActionResult SliderItemAdminCreate([FromForm] DTOAdminSliderItemCreate model)
        {
            var result = _sliderItemService.SliderItemAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("slider-admin-update")]
        ////[Authorize]
        public IActionResult SliderItemAdminUpdate([FromForm] DTOAdminSliderItemUpdate model)
        {
            var result = _sliderItemService.SliderItemAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("slider-admin-update-order")]
        ////[Authorize]
        public IActionResult SliderItemAdminUpdateOrder([FromBody] List<DTOAdminSliderItemUpdateOrder> model)
        {
            var result = _sliderItemService.SliderItemAdminUpdateOrder(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("slider-admin-remove")]
        ////[Authorize]
        public IActionResult SliderItemAdminRemove([FromBody] DTOAdminSliderItemRemove model)
        {
            var result = _sliderItemService.SliderItemAdminRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("getslidersbydomain")]
        public IActionResult GetSliderItemsByDomain(string domain,string langcode,int limit)
        {
            var result = _sliderItemService.GetSliderItems(domain,langcode,limit);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }


    }
}
