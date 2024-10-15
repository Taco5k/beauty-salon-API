using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;

namespace Stage.Core.Models.Entities;

public class CartPaymentLog : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Cart? Cart { get; set; }

    public Guid? CartId { get; set; }
    #endregion

    #region Log
    public decimal? PricePaid { get; set; }
    public CartState? CartState { get; set; }
    #endregion

    #region Helper Methods

    public static async Task Capture(MasterDbContext _context, Guid cartId)
    {
        var cart = await _context.Carts
            .Where(e => e.Id == cartId)
            .FirstOrDefaultAsync();
        await _context.CartPaymentLogs.AddAsync(new CartPaymentLog()
        {
            CartId = cartId,
            PricePaid = cart.PricePaid,
            CartState = cart.State
        });
        await _context.SaveChangesAsync();
    }
    #endregion
}
