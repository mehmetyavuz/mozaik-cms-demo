using Business.Abstract;
using Core.Utilities.Result;
using DataAccess.DTO.Content;
using DataAccess.DTO.Content.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    
   
    public class ContentController : Controller
    {
        private readonly IContentService _contentService;
        public ContentController(IContentService contentService)
        {
            _contentService = contentService;
        }
        
        [HttpGet("content-admin-get-list")]
        public IActionResult AdminGet(string domain, string lang, int take, int pageIndex)
        {
            var result = _contentService.AdminGet(domain, lang, take, pageIndex);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("content-admin-get")]
        public IActionResult AdminGetContent(int contentId)
        {
            var result = _contentService.AdminGetContent(contentId);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return NotFound(result.Message);
        }

        [HttpGet("content-get")]
        public IActionResult ContentGet(string domain, string slug)
        {
            var result = _contentService.ContentGet(domain, slug);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("content-admin-create")]
        ////[Authorize]
        public IActionResult ContentAdminCreate([FromForm]DTOAdminContentCreate model)
        {
            var result = _contentService.ContentAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("content-admin-update")]
        //[Authorize]
        public IActionResult ContentAdminUpdate([FromForm]DTOAdminContentUpdate model)
        {
            var result = _contentService.ContentAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpDelete("content-admin-remove")]
        //[Authorize]
        public IActionResult ContentAdminRemove([FromBody] DTOAdminContentRemove model)
        {
            var result = _contentService.ContentAdminRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("get-content")]
        public IActionResult GetContent(int id)
        {
            var result = _contentService.GetContent(id);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("content-admin-create-block-page")]
        ////[Authorize]
        public IActionResult ContentAdminCreateBlockPage([FromForm] DTOBLockContentCreate model)
        {
            var result = _contentService.BlockContentCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("content-admin-update-block-page")]
        //[Authorize]
        public IActionResult ContentAdminUpdateBLockPage([FromForm] DTOBLockContentUpdate model)
        {
            var result = _contentService.BlockContentUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("content-admin-get-block-page")]
        public IActionResult ContentAdminGetBlockPage(int id)
        {
            var result = _contentService.BlockContentGetAll(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("content-admin-get-content-list")]
        public IActionResult AdminGetContentList(string domain, string lang)
        {
            var result = _contentService.AdminGetContentList(domain, lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
    }
}
