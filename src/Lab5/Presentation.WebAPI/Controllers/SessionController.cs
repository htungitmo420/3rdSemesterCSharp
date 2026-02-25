using Application.DTO;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/session")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessions;

    public SessionController(ISessionService session)
    {
        _sessions = session;
    }

    [HttpPost("user")]
    public IActionResult CreateUserSession(string accountNumber, string pinCode)
    {
        try
        {
            SessionDto session = _sessions.CreateUserSession(accountNumber, pinCode);
            return Ok(session);
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("admin")]
    public IActionResult CreateAdminSession(string systemPassword)
    {
        try
        {
            SessionDto session = _sessions.CreateAdminSession(systemPassword);
            return Ok(session);
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}