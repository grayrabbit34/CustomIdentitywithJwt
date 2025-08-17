using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CustomIdentitywithJwt.Dtos;
using CustomIdentitywithJwt.Models;
using CustomIdentitywithJwt.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CustomIdentitywithJwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }
        
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var userDto = new UserAddDto
            {
                Email = request.Email.Trim(),
                Password = request.Password 
            };
            var result = await _userService.AddUser(userDto);

            if (result.IsSucceed)
                return Ok(result.Message);

            return BadRequest();
        }
    }
}

