using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;
        private readonly IAuthService _authServices;
        public UserController(UserManager<User> userManager, IConfiguration config, IAuthService authServices)
        {
            _userManager = userManager;
            _config = config;
            _authServices = authServices;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _userManager.FindByNameAsync(registerDto.Username) != null)
                return BadRequest("Username is already taken");

            if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
                return BadRequest("Email is already taken");

            var user = new User
            {
                UserName = registerDto.Username,
                Email = registerDto.Email
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded) return BadRequest(result.Errors.Select(e => e.Description));

            await _userManager.AddToRoleAsync(user, "User");
            return Ok("User created successfully!");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) return Unauthorized("Email not correct");

            var passwordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!passwordValid) return Unauthorized("Invalid email or password");

            var token = _authServices.GenerateJwtToken(user);

            return Ok(new { token });
        }

    }
}