using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp.Metadata.Profiles.Icc;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Models.Entities;

public class Cart : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Customer Customer { get; set; }
    public Guid CustomerId { get; set; }
    
    public User? UserWhoSetInovoiced { get; set; }
    public Guid? UserWhoSetInovoicedId { get; set; }
    
    public ICollection<User>? UsersWhoModifiedItems { get; set; }= new List<User>();
 
    
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Discount? Discount { get; set; }
    public Guid? DiscountId { get; set; }
    #endregion
    
    #region Functional
    public long Serial { get; set; }
    
    public CartState State { get; set; } = CartState.PROCESSING;

    public decimal? PricePaid { get; set; }
    public decimal? PriceTotal { get; set; }
    public bool? HideInGetAllIfEmpty { get; set; } = false;
    #endregion
    
    #region Non-Functional
    #endregion

    #region Flat Logs
    public DateTime? DateOfInvoice { get; set; }
    public DateTime? DateOfCompleted { get; set; }
    public DateTime? DateOfCanceled { get; set; }
    #endregion
    
    #region Many-To-N
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public ICollection<CartPaymentLog> PaymentLogs { get; set; }
    public ICollection<AllTransactionsLogs> AllTransactionsLogs { get; set; } = new List<AllTransactionsLogs>();
    #endregion

    #region Helper Methods
    public decimal GetOriginalPrice() =>
        Items.Sum(e => e.GetOriginalPrice());
    
    public decimal GetFinalPrice() =>
        Discount.Calculate(Items.Sum(e => e.GetFinalPrice()));

    public void EnsurePaidPriceIsValid()        
    {
        if (PricePaid > PriceTotal+249)      //250 being the smallest currency unit
            ErrResponseThrower.BadRequest("Paid price is greater than total price");

        var roundedPaid = Math.Round(PricePaid ?? 0m, MidpointRounding.AwayFromZero);
        var roundedTotal = Math.Round(PriceTotal ?? 0m, MidpointRounding.AwayFromZero);

        if (roundedPaid >= roundedTotal)
        {
            State = PaymentLogs.Count == 0 ? CartState.COMPLETED : CartState.COMPLETED_BY_PARTIAL_PAYMENTS;
            DateOfCompleted = DateTime.UtcNow;
        }
        else
        {
            State = CartState.INVOICE;
        }
    }
 
    public static async Task<Cart> GetCustomerCart(MasterDbContext _context, Guid customerId)
    {
        var cart = await _context.Carts
            .Where(e => e.CustomerId == customerId)
            .Where(e => e.State == CartState.PROCESSING)
            .Where(e=>e.IsDeleted == false)
            .FirstOrDefaultAsync();
        if (cart == null)
        {
            cart = new Cart()
            {
                CustomerId = customerId,
                Discount = new Discount(),
                Serial = await _context.GetNextCartSerial(),
                State = CartState.PROCESSING
            };
            await _context.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        var ret = await _context.Carts
            .Include(e => e.Discount)
            .Include(e => e.Items)
            .ThenInclude(e => e.Item)
            .ThenInclude(e => e.Discount)
            .Include(e => e.Customer)
            
            .Where(e => e.Id == cart.Id)
            
            .FirstOrDefaultAsync();

        return ret;
    }

    public static async Task<CartDTO> GetCustomerCartDTO(MasterDbContext _context, IMapper _mapper, Guid customerId)
    {
        var cart = await _context.Carts
            .Where(e => e.CustomerId == customerId)
            .Where(e => e.State == CartState.PROCESSING)
            .Where(e=>e.IsDeleted == false)
            .FirstOrDefaultAsync();
        if (cart == null)
        {
            cart = new Cart()
            {
                CustomerId = customerId,
                Discount = new Discount(),
                Serial = await _context.GetNextCartSerial()
            };
            await _context.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        var ret = await _context.Carts
                
            .Where(e => e.Id == cart.Id)
            
            .Include(e => e.Discount)
            .Include(e => e.Items)
            .ThenInclude(e => e.Item)
            .ThenInclude(e => e.Discount)
            .Include(e => e.Customer)
	        .Include(e => e.Items)
	        .ThenInclude(e => e.Discount)
            .ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return ret;
    }

    #endregion
}


public enum CartState
{
    PENDING = 0,
    PROCESSING = 2,
    UNPAID= 3,
    
    
    INVOICE = 4,
    COMPLETED_BY_PARTIAL_PAYMENTS = 8,
    COMPLETED = 10,
    CANCELED = 12
}