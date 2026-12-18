using Business.Abstract;
using DataAccess.DTO.NumberItem;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class NumberItemController : Controller
    {
        private readonly INumberItemService _numberItemService;

        public NumberItemController(INumberItemService numberItemService)
        {

            _numberItemService = numberItemService;
        }

        [HttpGet("numberitemgetall")]

        public IActionResult NumberItemGetAll()
        {
            var result = _numberItemService.GetAll();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("numberitemcreate")]

        public IActionResult NumberItemCreate([FromForm] DTONumberItemCreate model)
        {
            var result = _numberItemService.NumberItemCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("numberitemupdate")]
        ////[Authorize]
        public IActionResult NumberItemUpdate([FromForm] DTONumberItemUpdate model)
        {
            var result = _numberItemService.NumberItemUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("numberitemremove")]
        ////[Authorize]
        public IActionResult NumberItemRemove([FromBody] DTONumberItemRemove model)
        {
            var result = _numberItemService.NumberItemRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
