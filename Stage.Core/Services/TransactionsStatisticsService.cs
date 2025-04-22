using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;
using Stage.Core.Models.Statistics;

namespace Stage.Core.Services;

public interface ITransactionsStatisticsService
{
    Task<Response<TransactionsStatisticsDto>> GetStatstics(TransactionsStatisticsFilter filter);
}
public class TransactionsStatisticsService :BaseService, ITransactionsStatisticsService
{
    public TransactionsStatisticsService(MasterDbContext context, IMapper mapper) : base(context, mapper)
    {
    }
    public async Task<Response<TransactionsStatisticsDto>> GetStatstics(TransactionsStatisticsFilter filter)
    {
        var logs= await _context.AllTransactionsLogs
            .Where(x =>
                (filter.FromDate == null || x.CreatedAt >= filter.FromDate)&&
                (filter.ToDate == null || x.CreatedAt <= filter.ToDate) &&
                (!x.IsDeleted))
               
            .ToListAsync();
        
        var carts = await _context.Carts
            .Where(x =>
                (filter.FromDate == null || x.CreatedAt >= filter.FromDate)&&
                (filter.ToDate == null || x.CreatedAt <= filter.ToDate) &&
                (x.State == CartState.UNPAID || x.State == CartState.INVOICE||
                 x.State == CartState.COMPLETED || x.State==CartState.COMPLETED_BY_PARTIAL_PAYMENTS) &&
                !x.IsDeleted)
            .ToListAsync();

        var transactionsStatistics = new TransactionsStatisticsDto();
        transactionsStatistics.TotalDeposits = logs
            .Where(x => x.Type == AllTransactionsLogType.Deposit)
            .Sum(x => x.Amount);
        transactionsStatistics.TotalAmountPaidWithWallet = logs
            .Where(x => x.Type == AllTransactionsLogType.PayWithWallet)
            .Sum(x => x.Amount);
        
        transactionsStatistics.TotalCashIncome = logs
            .Where(x => x.Type == AllTransactionsLogType.PayWithCash || x.Type == AllTransactionsLogType.Deposit)
            .Sum(x => x.Amount);

        decimal totalInvoiceAmount = 0;

        foreach (var cart in carts)
        {
            // Sum of all wallet payment logs for this cart
            var totalLogAmount = logs
                .Where(log => log.CartId == cart.Id && log.Type ==AllTransactionsLogType.PayWithWallet)
                .Sum(log => log.Amount);

            // Subtract total log amount from the cart total price
            decimal finalAmount = cart.PriceTotal.Value - totalLogAmount;

            // Optional: Prevent negative values
            finalAmount = Math.Max(0, finalAmount);

            // Add to total
            totalInvoiceAmount += finalAmount;
        }

        transactionsStatistics.TotalInvoiceAmount = totalInvoiceAmount;
        transactionsStatistics.OverAllTotal = transactionsStatistics.TotalDeposits +
                                              carts.Sum(x => x.PriceTotal);

        return new Response<TransactionsStatisticsDto>(transactionsStatistics, null, 200);




    }
   
}
