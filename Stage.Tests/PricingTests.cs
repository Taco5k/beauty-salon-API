using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Tests;

public class PricingTests
{
    private static Item Service(decimal price, decimal percentage = 0) =>
        new() { Price = price, Discount = new Discount { Percentage = percentage } };

    [Fact]
    public void Discount_percentage_is_applied_to_the_price()
    {
        var discount = new Discount { Percentage = 0.15m };
        Assert.Equal(42_500m, discount.Calculate(50_000m));
    }

    [Fact]
    public void Discount_fixed_amount_replaces_the_price()
    {
        // Amount means "sell it for this price", then the percentage applies on top
        var discount = new Discount { Amount = 40_000m, Percentage = 0.10m };
        Assert.Equal(36_000m, discount.Calculate(50_000m));
    }

    [Fact]
    public void Cart_final_price_applies_item_line_and_cart_discounts()
    {
        var cart = new Cart
        {
            Discount = new Discount { Percentage = 0.10m },
            Items =
            {
                new CartItem { Item = Service(60_000m), Quantity = 1, Discount = new Discount() },
                new CartItem { Item = Service(10_000m, 0.5m), Quantity = 2, Discount = new Discount() }
            }
        };

        Assert.Equal(80_000m, cart.GetOriginalPrice());           // 60k + 2 x 10k
        Assert.Equal(63_000m, cart.GetFinalPrice());              // (60k + 2 x 5k) - 10%
    }

    [Fact]
    public void Paying_the_full_total_completes_the_cart()
    {
        var cart = new Cart { PriceTotal = 50_000m, PricePaid = 50_000m, PaymentLogs = new List<CartPaymentLog>() };
        cart.EnsurePaidPriceIsValid();
        Assert.Equal(CartState.COMPLETED, cart.State);
        Assert.NotNull(cart.DateOfCompleted);
    }

    [Fact]
    public void Paying_part_of_the_total_keeps_it_an_invoice()
    {
        var cart = new Cart { PriceTotal = 50_000m, PricePaid = 20_000m, PaymentLogs = new List<CartPaymentLog>() };
        cart.EnsurePaidPriceIsValid();
        Assert.Equal(CartState.INVOICE, cart.State);
    }

    [Fact]
    public void Finishing_after_earlier_payments_is_marked_as_partial_payments()
    {
        var cart = new Cart
        {
            PriceTotal = 50_000m, PricePaid = 50_000m,
            PaymentLogs = new List<CartPaymentLog> { new() { PricePaid = 20_000m } }
        };
        cart.EnsurePaidPriceIsValid();
        Assert.Equal(CartState.COMPLETED_BY_PARTIAL_PAYMENTS, cart.State);
    }

    [Fact]
    public void Paying_more_than_the_total_is_rejected()
    {
        var cart = new Cart { PriceTotal = 50_000m, PricePaid = 60_000m, PaymentLogs = new List<CartPaymentLog>() };
        var ex = Assert.Throws<ErrResponseException>(() => cart.EnsurePaidPriceIsValid());
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Item_with_a_zero_final_price_is_invalid()
    {
        var item = Service(10_000m, 1m);
        await Assert.ThrowsAsync<ErrResponseException>(() => item.EnsureFinalPriceIsValid());
    }
}
