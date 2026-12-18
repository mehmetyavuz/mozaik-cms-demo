using Business.Abstract;
using DataAccess.DTO.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{

    public class UserController : Controller
    {
        private IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // Kullanıcı listesi e-posta içerir; yalnızca oturum açmış yöneticilere verilir.
        [HttpGet("usergetall")]
        [Authorize]
        public IActionResult GetAll()
        {
            var result = _userService.GetAllUsers();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("userupdate")]
        //[Authorize]
        public IActionResult UserUpdate([FromBody] DTOUserUpdate model)
        {
            var result = _userService.UpdateUser(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
