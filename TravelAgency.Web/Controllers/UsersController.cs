using Microsoft.AspNetCore.Mvc;
using TravelAgency.Web.Managers;
using TravelAgency.Web.Models;

namespace TravelAgency.Web.Controllers;

/// <summary>Только принимает запросы и вызывает менеджера. Никаких проверок и обращений к БД.</summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserManager _userManager;

    public UsersController(UserManager userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
        => Ok(await _userManager.RegisterAsync(request));

    [HttpPost("login")]
    public async Task<ActionResult<UserResponse>> Login(LoginRequest request)
        => Ok(await _userManager.LoginAsync(request));

    [HttpGet]
    public async Task<ActionResult<List<UserResponse>>> GetAll()
        => Ok(await _userManager.GetAllAsync());
}
