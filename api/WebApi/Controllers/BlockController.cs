using Business.Abstract;
using DataAccess.DTO.Block;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class BlockController : Controller
    {
        private readonly IBlockService _blockService;
        public BlockController(IBlockService blockService)
        {

            _blockService = blockService;
        }

        [HttpGet("blockgetall")]
        public IActionResult BlockGetAll()
        {
            var result = _blockService.GetAll();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("blockcreate")]
        //[Authorize]
        public IActionResult BlockCreate([FromForm] DTOBlockCreate model, string domain)
        {
            var result = _blockService.BlockCreate(model,domain);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("blockupdate")]
        //[Authorize]
        public IActionResult BlockUpdate([FromForm] DTOBlockUpdate model, string domain)
        {
            var result = _blockService.BlockUpdate(model, domain);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("blockremove")]
        //[Authorize]
        public IActionResult BlockRemove([FromBody] DTOBlockRemove model)
        {
            var result = _blockService.BlockRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
