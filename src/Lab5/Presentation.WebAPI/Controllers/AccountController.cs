using Application.DTO;
using Application.Interfaces;
using Domain.Domains;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accounts;
    private readonly ISessionService _sessions;
    private readonly ISessionRepository _sessionRepository;

    public AccountController(
        IAccountService account,
        ISessionService session,
        ISessionRepository sessionRepository)
    {
        _accounts = account;
        _sessions = session;
        _sessionRepository = sessionRepository;
    }

    [HttpPost("create")]
    public IActionResult CreateAccount(Guid sessionId, string accountNumber, string pinCode)
    {
        try
        {
            _sessions.ValidateSession(sessionId);
            Session? session = _sessionRepository.GetBySessionId(sessionId);

            if (session?.Type != SessionType.Admin)
                return Unauthorized("Only admin can create accounts.");

            AccountDto account = _accounts.CreateAccount(accountNumber, pinCode);

            return Ok(new { message = $"Account {accountNumber} created!", account });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("balance")]
    public IActionResult GetBalance(Guid sessionId)
    {
        try
        {
            decimal balance = _accounts.GetBalance(sessionId);
            return Ok(new { balance });
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("deposit")]
    public IActionResult Deposit(Guid sessionId, decimal amount)
    {
        try
        {
            _accounts.Deposit(sessionId, amount);
            return Ok(new { message = $"Deposit {amount} successful!" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("withdraw")]
    public IActionResult Withdraw(Guid sessionId, decimal amount)
    {
        try
        {
            _accounts.Withdraw(sessionId, amount);
            return Ok(new { message = $"Withdraw {amount} successful!" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}