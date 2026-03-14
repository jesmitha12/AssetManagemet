using AssetManagemetMT6.Models;
using AssetManagemetMT6.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class RegistrationController : ControllerBase
{
    private readonly IUserRegistrationService _service;

    public RegistrationController(IUserRegistrationService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register( UserRegistration request)
    {
        var login = new Login
        {
            Username = request.FirstName,
            PasswordHash ="default@123", 
            UserType = "PurchaseManager"
        };

        var userReg = new UserRegistration
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Age = request.Age,
            Gender = request.Gender,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber
        };

        var result = await _service.RegisterUserAsync(userReg, login);

        return Ok(new { message = "User registered successfully", userId = result.Uid });
    }
}
