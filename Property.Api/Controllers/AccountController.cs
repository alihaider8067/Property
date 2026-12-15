
using Property.Application.Contract.Identity;
using Property.Application.Models;
using Microsoft.AspNetCore.Mvc;


namespace Property.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IAuthService _authenticationService;
    public AccountController(IAuthService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        return Ok(await _authenticationService.Login(request));
    }

    //[HttpPost("register")]
    //public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
    //{
    //    return Ok(await _authenticationService.Register(request));
    //}
}
