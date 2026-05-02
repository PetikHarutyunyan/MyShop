using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class OrdersController : BaseController
{
    private readonly AppDbContext _db;
    private readonly CartService _cart;
    private readonly RecommenderService _recommender;

    public OrdersController(AppDbContext db, CartService cart, RecommenderService recommender) : base(cart)
    {
        _db = db;
        _cart = cart;
        _recommender = recommender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Order order)
    {
        if (!ModelState.IsValid)
            return View(order);

        var coupon = _cart.GetCoupon();
        if (coupon != null)
        {
            order.CouponId = coupon.Id;
            order.Discount = coupon.Discount;
        }

        order.Created = DateTime.Now;
        order.Updated = DateTime.Now;

        var items = _cart.GetItems();
        foreach (var item in items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = item.Product.Id,
                Price = item.Price,
                Quantity = item.Quantity
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Record purchased products for recommendations
        var productIds = items.Select(i => i.Product.Id).ToList();
        await _recommender.RecordPurchaseAsync(productIds);

        _cart.Clear();
        return RedirectToAction("Created", new { id = order.Id });
    }

    // Keep Create GET and Created methods unchanged
    public IActionResult Create() => View();

    public async Task<IActionResult> Created(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        return View(order);
    }
}