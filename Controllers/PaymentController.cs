using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

public class PaymentController : BaseController
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public PaymentController(AppDbContext db, IConfiguration config, CartService cart) : base(cart)
    {
        _db = db;
        _config = config;
        StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
    }

    // Create Stripe checkout session
    public async Task<IActionResult> Process(int orderId)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return NotFound();

        var lineItems = order.Items.Select(item => new SessionLineItemOptions
        {
            PriceData = new SessionLineItemPriceDataOptions
            {
                Currency = "usd",
                UnitAmount = (long)(item.Price * 100),
                ProductData = new SessionLineItemPriceDataProductDataOptions
                {
                    Name = item.Product.Name
                }
            },
            Quantity = item.Quantity
        }).ToList();

        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = lineItems,
            Mode = "payment",
            SuccessUrl = Url.Action("Completed", "Payment", new { orderId }, Request.Scheme),
            CancelUrl = Url.Action("Canceled", "Payment", new { orderId }, Request.Scheme),
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);

        // Save Stripe session id to order
        order.StripeId = session.Id;
        await _db.SaveChangesAsync();

        return Redirect(session.Url);
    }

    // Payment successful
    public async Task<IActionResult> Completed(int orderId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order == null) return NotFound();

        order.Paid = true;
        order.Updated = DateTime.Now;
        await _db.SaveChangesAsync();

        return View(order);
    }

    // Payment canceled
    public async Task<IActionResult> Canceled(int orderId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        return View(order);
    }
}