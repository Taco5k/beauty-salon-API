using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Data;

public static class MasterDbContextValidationExtensions
{
    #region Common

    public static async Task EnsureEntityExists<T>(this MasterDbContext context,
        Guid? id,
        string errMsgKey = null)
        where T : BaseEntity
    {
        if (!id.HasValue)
            return;
        var entityExists = await context.Set<T>().AnyAsync(e => e.Id == id && !e.IsDeleted);
        if (!entityExists)
            ErrResponseThrower.NotFound(errMsgKey);
    }

    public static async Task EnsureEntitiesIdsExists<T>(this MasterDbContext context,
        List<Guid>? ids = null,
        string errMsgKey = null)
        where T : BaseEntity
    {
        foreach (var id in ids ?? Enumerable.Empty<Guid>())
        {
            var isValid = await context.Set<T>().AnyAsync(e => e.Id == id && !e.IsDeleted);
            if (!isValid)
                ErrResponseThrower.NotFound(errMsgKey);
        }
    }

    #endregion

    #region User

    public static async Task EnsureUserEmailIsUnique(this MasterDbContext context,
        string email,
        string errMsgKey = null)
    {
        var emailIsTaken = await context.Set<User>().AnyAsync(e => e.Email == email && !e.IsDeleted);
        if (emailIsTaken)
            ErrResponseThrower.BadRequest();
    }

    #endregion

    #region Customer

    public static async Task EnsureCustomerPhoneIsUnique(this MasterDbContext dbContext, string phone)
    {
        if (phone == null)
            return;
        
        var invalid = await dbContext.Customers
            .AnyAsync(e => e.Phone == phone && !e.IsDeleted);
        if (invalid)
            ErrResponseThrower.BadRequest("Phone number is taken");
    }
    #endregion

    #region Customer Wallet

    public static async Task EnsureAmountToPayByWalletIsValid(this MasterDbContext context,
        Guid customerId, decimal? amount)
    {
        if (amount == null || amount == 0)
            return;

        var customerWallet = await context.GetOrException<CustomerWallet>(
            e => e.CustomerId == customerId,
            "Customer not found");
        
        if (customerWallet.Balance < amount)
            ErrResponseThrower.BadRequest("Wallet balance is not enough");
    }
    #endregion

    #region Carts

    public static async Task EnsureCartItemBelongsToThisCart(this MasterDbContext context, Guid? cartItemId, Guid cartId)
    {
        if (cartItemId == null)
            return;
        if (!await context.CartItems
                .Where(e => e.Id == cartItemId)
                .Where(e => e.CartId == cartId)
                .AnyAsync())
            ErrResponseThrower.NotFound("One of the cart items is not found");
    }
    #endregion
}