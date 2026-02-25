using Application.DTO;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/transaction")]
public class TransactionHistoryController : ControllerBase
{
    private readonly ITransactionHistoryService _transactions;

    public TransactionHistoryController(ITransactionHistoryService transaction)
    {
        _transactions = transaction;
    }

    [HttpGet("history")]
    public IActionResult GetHistory(Guid sessionId)
    {
        try
        {
            IEnumerable<TransactionHistoryDto> history = _transactions.GetHistory(sessionId);
            return Ok(history);
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}