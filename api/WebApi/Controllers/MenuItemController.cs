using Business.Abstract;
using DataAccess.DTO.MenuItem;
using DataAccess.DTO.MenuItem.Admin;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class MenuItemController : Controller
    {

        private readonly IMenuItemService _menuItemService;
        public MenuItemController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        [HttpGet("menu-admin-get")]
        public IActionResult GetAdmin2(string domain, string lang)
        {
            var result = _menuItemService.AdminGet(domain,lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("menu-admin-create")]
        ////[Authorize]
        public IActionResult MenuItemAdminCreate([FromBody]DTOAdminMenuItemCreate model)
        {
            var result = _menuItemService.MenuItemAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("menu-admin-update")]
        ////[Authorize]
        public IActionResult MenuItemAdminUpdate([FromBody] DTOAdminMenuItemUpdate model)
        {
            var result = _menuItemService.MenuItemAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpDelete("menu-admin-remove")]
        ////[Authorize]
        public IActionResult MenuItemAdminRemove([FromBody] DTOAdminMenuItemRemove model)
        {
            var result = _menuItemService.MenuItemAdminRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("get-menu-items")]
        public IActionResult GetMenuItems(string domain, string lang)
        {
            var result = _menuItemService.GetMenuItems(domain,lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("admin-get")]
        public IActionResult AdminGetMenuItems(string domain, string lang)
        {
            var result = _menuItemService.AdminGet(domain, lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }


        [HttpPut("menu-admin-update-order")]
        ////[Authorize]
        public IActionResult AdminMenuItemUpdateOrder([FromBody] List<DTOAdminMenuItemUpdateOrder> model)
        {
            var result = _menuItemService.AdminMenuItemUpdateOrder(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
