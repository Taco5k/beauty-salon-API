using Microsoft.AspNetCore.Mvc;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Statistics;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

public class TransactionStatisticsController : BaseController
{
    private readonly ITransactionsStatisticsService _transactionStatisticsService;
    public TransactionStatisticsController(ITransactionsStatisticsService transactionStatisticsService)
    {
        _transactionStatisticsService = transactionStatisticsService;
    }
    [HttpGet]
    public async Task<ActionResult<Response<TransactionsStatisticsDto>>> Get([FromQuery] TransactionsStatisticsFilter filter)
    {
        var result = await _transactionStatisticsService.GetStatstics(filter);
        return Ok(result);
    }
}