using Business.Abstract;
using DataAccess.DTO.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class MediaController : Controller
    {
        private readonly IMediaService _mediaService;
        public MediaController(IMediaService mediaService)
        {
            _mediaService = mediaService;
        }

        [HttpGet("mediagetall")]
        public IActionResult MediaGetAll()
        {
            var result = _mediaService.GetAll();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("mediacreate")]
        ////[Authorize]
        public IActionResult MediaCreate([FromBody] DTOMediaCreate model)
        {
            var result = _mediaService.MediaCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("mediaupdate")]
        ////[Authorize]
        public IActionResult ServiceUpdate([FromBody] DTOMediaUpdate model)
        {
            var result = _mediaService.MediaUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("mediaremove")]
        ////[Authorize]
        public IActionResult ServiceRemove([FromBody] DTOMediaRemove model)
        {
            var result = _mediaService.MediaRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

    }
}
