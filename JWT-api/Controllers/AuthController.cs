using JWT_api.DTO;
using JWT_api.Services;
using Microsoft.AspNetCore.Mvc;
using JWT_api.Models;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace JWT_api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IAuthenticatorService authenticatorService, IConfiguration configuration) : ControllerBase
    {
        private readonly IAuthenticatorService _authService = authenticatorService;
        private readonly IConfiguration _conf = configuration;

        [HttpPost("login")]
        public IActionResult Login(LoginRequest loginRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            else
            {
                User? user = _authService.IsValidUser(loginRequest.Email, loginRequest.Password);

                if (user == null)
                    return NotFound(user);

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, user.Name!),
                    new Claim(ClaimTypes.Role, user.Role!)
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_conf["Jwt:SecretKey"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var tokenDescriptor = new JwtSecurityToken(
                    issuer: "localhost",
                    audience: "localhost",
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(30),
                    signingCredentials: creds);

                string token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

                return Ok(new { Message = "Login Successful", Token = token });
            }
        }

        [HttpPost("signup")]
        public IActionResult SignUp(SignupRequest signupRequest)
        {
            return Ok(new { Message = "View AuthenticatorService.cs file." });
        }
    }
}
