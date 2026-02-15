using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUsersService _usersService;

    public AuthController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
    {
        AuthenticationResponse? authenticationResponse = await _usersService.Register(registerRequest);

        if (authenticationResponse == null || !authenticationResponse.Sucess == true)
        {
            return BadRequest(authenticationResponse);
        }

        return Ok(authenticationResponse);

        // var result = await _usersService.Register(registerRequest);
        // if (result == null)
        // {
        //     return BadRequest("Registration failed.");
        // }
        // return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        // Check for invalid LoginRequest

        if (string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password))
        {
            return BadRequest("Email and password are required.");
        }

        AuthenticationResponse? authenticationResponse = await _usersService.Login(loginRequest);
        if (authenticationResponse == null || !authenticationResponse.Sucess == true)
        {
            return Unauthorized(authenticationResponse);
        }
       
        return Ok(authenticationResponse);
    }
}