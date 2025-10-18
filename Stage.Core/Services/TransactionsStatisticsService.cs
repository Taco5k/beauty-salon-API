using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Nest;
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
    private readonly ICartsService _cartsService;
    public TransactionsStatisticsService(MasterDbContext context, IMapper mapper,ICartsService cartsService) : base(context, mapper)
    {
        _cartsService = cartsService;
    }
    public async Task<Response<TransactionsStatisticsDto>> GetStatstics(TransactionsStatisticsFilter filter)
    {
        var cartFilter = filter;
        bool UseCartFilter = filter.HasAnyParentPropertySet();
        List<CartWithPriceTotalDto> cartsWithPrice = new List<CartWithPriceTotalDto>();
        if (UseCartFilter)
        {
            if (filter.States == null)
            {
                filter.States = new List<CartState>
                {
                    CartState.UNPAID, CartState.INVOICE, CartState.COMPLETED, CartState.COMPLETED_BY_PARTIAL_PAYMENTS
                };
                
            }
            filter.MinDateOfInvoice = filter.FromDate;
            filter.MaxDateOfInvoice = filter.ToDate;
            filter.PageSize = 0;
            var cartsResponse =await _cartsService
                .GetAll(cartFilter);

            var cartsDtos = cartsResponse.Data.Items;
            cartsWithPrice = cartsDtos.Select(x => new CartWithPriceTotalDto
            {
                Id = x.Id,
                PriceTotal = x.PriceTotal,
                RemainingPrice = x.PriceTotal - (x.PricePaid?? 0)
            }).ToList();
            
        }
        else
        {
            var carts = await _context.Carts
                .Where(x =>
                    (filter.FromDate == null || x.DateOfInvoice >= filter.FromDate) &&
                    (filter.ToDate == null || x.DateOfInvoice <= filter.ToDate) &&
                    (x.State == CartState.UNPAID || x.State == CartState.INVOICE ||
                     x.State == CartState.COMPLETED || x.State == CartState.COMPLETED_BY_PARTIAL_PAYMENTS) &&
                    !x.IsDeleted)
                .ToListAsync();
            cartsWithPrice = carts.Select(x => new CartWithPriceTotalDto
            {
                Id = x.Id,
                PriceTotal = x.PriceTotal,
                RemainingPrice = x.PriceTotal - (x.PricePaid?? 0)
            }).ToList();
            
        }
        // Extract the IDs from cartsWithPrice into a list
        var cartIds = cartsWithPrice.Select(c => c.Id).ToList();

        var logs = await _context.AllTransactionsLogs
            .Where(x =>
                (filter.FromDate == null || x.CreatedAt >= filter.FromDate) &&
                (filter.ToDate == null || x.CreatedAt <= filter.ToDate) &&
                (!UseCartFilter || (cartIds.Contains(x.CartId)|| x.CartId==null)) &&
                (x.Type!= AllTransactionsLogType.Deposit ||
                 (filter.BelongsTo==null ||x.BelongsTo==null || filter.BelongsTo.Contains(x.BelongsTo.Value)))  // if the type is deposit filter on belongs to and dont apply filters on null
                &&
                // Use Contains for cart ID filtering
                !x.IsDeleted)
            .ToListAsync();

      
       
       
        

        var transactionsStatistics = new TransactionsStatisticsDto();
        transactionsStatistics.TotalDeposits = logs
            .Where(x => x.Type == AllTransactionsLogType.Deposit)
            .Sum(x => x.Amount);
        transactionsStatistics.TotalAdvancedPayments = logs
            .Where(x => x.Type == AllTransactionsLogType.AdvancedPayment)
            .Sum(x => x.Amount);
        transactionsStatistics.TotalAmountPaidWithWallet = logs
            .Where(x => x.Type == AllTransactionsLogType.PayWithWallet)
            .Sum(x => x.Amount);
        
        transactionsStatistics.TotalCashIncome = logs
            .Where(x => x.Type == AllTransactionsLogType.PayWithCash || x.Type == AllTransactionsLogType.Deposit || x.Type==AllTransactionsLogType.AdvancedPayment )
            .Sum(x => x.Amount);
        transactionsStatistics.TotalDelayedPayments = logs
            .Where(x => x.IsDelayedPayment)
            .Sum(x => x.Amount);
        
        var matchingUserDatePairs = logs
            .GroupBy(x => new { x.CustomerId, Date = x.CreatedAt.Value.Date })
            .Where(g => g.Any(l => l.Type == AllTransactionsLogType.AdvancedPayment) &&
                        g.Any(l => l.Type == AllTransactionsLogType.PayWithWallet))
            .Select(g => new { g.Key.CustomerId, g.Key.Date });

        var totalAdvancedPaymentInMatchingPairs = logs
            .Where(x => x.Type == AllTransactionsLogType.AdvancedPayment)
            .Where(x => matchingUserDatePairs
                .Any(p => p.CustomerId == x.CustomerId && p.Date == x.CreatedAt.Value.Date))
            .Sum(x => x.Amount);
        
        

        

        decimal totalInvoiceAmount = 0;
        decimal totalRemainingPrice = 0;

        foreach (var cart in cartsWithPrice)
        {
            // Sum of all wallet payment logs for this cart
            var totalLogAmount = logs
                .Where(log => log.CartId == cart.Id && log.Type ==AllTransactionsLogType.PayWithWallet)
                .Sum(log => log.Amount);

            // Subtract total log amount from the cart total price
            decimal finalAmount = cart.PriceTotal.Value - totalLogAmount;
            totalRemainingPrice += cart.RemainingPrice.Value;
            

            // Optional: Prevent negative values
            finalAmount = Math.Max(0, finalAmount);

            // Add to total
            totalInvoiceAmount += finalAmount;
        }
        transactionsStatistics.TotalRemainingPrice = totalRemainingPrice;

        transactionsStatistics.TotalInvoiceAmount = totalInvoiceAmount;
        // transactionsStatistics.OverAllTotal = transactionsStatistics.TotalCashIncome +
        //                                       totalRemainingPrice;
        
        transactionsStatistics.TotalAmountPaidWithWallet = transactionsStatistics.TotalAmountPaidWithWallet -
                                              totalAdvancedPaymentInMatchingPairs;
        
       
        

        return new Response<TransactionsStatisticsDto>(transactionsStatistics, null, 200);




    }
   
}
