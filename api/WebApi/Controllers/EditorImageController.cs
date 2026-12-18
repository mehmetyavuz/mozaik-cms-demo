using Business.Abstract;
using Core.Utilities.Result;
using DataAccess.DTO.EditorImage;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class EditorImageController : Controller
    {
        private readonly IEditorImageService _editorImageService;
        public EditorImageController(IEditorImageService editorImageService)
        {
            _editorImageService = editorImageService;
        }


        [HttpPost("editor-image-create")]
        ////[Authorize]
        public IActionResult EditorImageCreate([FromForm] DTOGetImageUrl model)
        {

            Request.Headers.TryGetValue("x-content-id", out var contentId);
            if (contentId.Count > 0)
            {
                model.ContentId = int.TryParse(contentId, out var id) && id > 0 ? id : null;
            }
            

            var result = _editorImageService.EditorImageCreate(model);
            if (result.Success)
            {
                return new JsonResult(new ResponseDTO { url = result.Data });
            }
            return BadRequest(new { error = new { message = result.Message } });
        }
    }

    public class ResponseDTO
    {
        public string url { get; set; }
    }
}
