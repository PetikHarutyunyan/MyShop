using Microsoft.AspNetCore.Mvc;

public class CartController : BaseController
{
    private readonly AppDbContext _db;
    private readonly CartService _cart;

    public CartController(CartService cart, AppDbContext db) : base(cart)
    {
        _cart = cart;
        _db = db;
    }

 
    public IActionResult Index()
    {
        var items = _cart.GetItems();
        ViewBag.TotalPrice = _cart.GetTotalPrice();
        ViewBag.Discount = _cart.GetDiscount();
        ViewBag.TotalAfterDiscount = _cart.GetTotalPriceAfterDiscount();
        ViewBag.Coupon = _cart.GetCoupon();
        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1, bool overrideQuantity = false)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product == null) return NotFound();
        _cart.Add(product, quantity, overrideQuantity);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        _cart.Remove(productId);
        return RedirectToAction("Index");
    }

    // Очистить корзину
    [HttpPost]
    public IActionResult Clear()
    {
        _cart.Clear();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult ApplyCoupon(string code)
    {
        var coupon = _db.Coupons.FirstOrDefault(c =>
            c.Code == code &&
            c.Active &&
            c.ValidFrom <= DateTime.Now &&
            c.ValidTo >= DateTime.Now);

        if (coupon != null)
            _cart.CouponId = coupon.Id;
        else
            ViewBag.Error = "Купон недействителен";

        return RedirectToAction("Index");
    }
}