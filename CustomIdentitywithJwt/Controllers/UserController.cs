using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CustomIdentitywithJwt.Dtos;
using CustomIdentitywithJwt.Models;
using CustomIdentitywithJwt.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CustomIdentitywithJwt.Controllers
{
    public class UserController : ControllerBase
    {
        private readonly IUserServiceV2 _userService;

        public UserController(IUserServiceV2 userService)
        { 
            _userService = userService;
        }

        // GET: /<controller>/
        public IActionResult Create(AddUserRequest request)
        {
            var user = new UserAddDto
            {
                Email = request.Email,
                Password = request.Password
            };

            _userService.AddUser(user);
            return Ok("kullanıcı eklendi");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _userService.DeleteUser(id);
            return Ok("Silindi");
        }
    }
}

