using AssetManagemetMT6.Models;
using AssetManagemetMT6.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AssetManagemetMT6.Controllers
{[Route("api/[controller]")]
[ApiController]
public class LoginsController : ControllerBase
{
    private readonly ILoginService _loginService;
    private readonly IConfiguration _config;

    public LoginsController(ILoginService loginService, IConfiguration config)
    {
        _loginService = loginService;
        _config = config;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = _loginService.AuthenticateUser(request.Username, request.Password);

        if (user == null)
            return Unauthorized();

        var tokenString = GenerateJWTToken(user);

        return Ok(new
        {
            uName = user.Username,
            role = user.UserType,
            token = tokenString
        });
    }

    private string GenerateJWTToken(Login user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.UserType) // role claim
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Issuer"],
            claims: claims, //  attaching claims 
            expires: DateTime.Now.AddMinutes(20),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}

    //it is used to define the shape of the json

public class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}

}
