using System.Text.Json;
using MyShop.Models;

public class CartService
{
    private readonly ISession _session;
    private readonly AppDbContext _db;
    private const string CartKey = "cart";
    private const string CouponKey = "coupon_id";

    public CartService(IHttpContextAccessor httpContextAccessor, AppDbContext db)
    {
        _session = httpContextAccessor.HttpContext!.Session;
        _db = db;
    }

    private Dictionary<string, CartItem> GetCart()
    {
        var data = _session.GetString(CartKey);
        return data == null
            ? new Dictionary<string, CartItem>()
            : JsonSerializer.Deserialize<Dictionary<string, CartItem>>(data)!;
    }

    private void SaveCart(Dictionary<string, CartItem> cart)
    {
        _session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }

    public void Add(Product product, int quantity = 1, bool overrideQuantity = false)
    {
        var cart = GetCart();
        var key = product.Id.ToString();
        if (!cart.ContainsKey(key))
            cart[key] = new CartItem { Price = product.Price, Quantity = 0 };
        if (overrideQuantity)
            cart[key].Quantity = quantity;
        else
            cart[key].Quantity += quantity;
        SaveCart(cart);
    }

    public void Remove(int productId)
    {
        var cart = GetCart();
        cart.Remove(productId.ToString());
        SaveCart(cart);
    }

    public void Clear()
    {
        _session.Remove(CartKey);
    }

    public int? CouponId
    {
        get => _session.GetInt32(CouponKey);
        set { if (value.HasValue) _session.SetInt32(CouponKey, value.Value); }
    }

    public Coupon? GetCoupon()
    {
        if (CouponId == null) return null;
        return _db.Coupons.FirstOrDefault(c => c.Id == CouponId);
    }

    public decimal GetTotalPrice()
    {
        return GetCart().Values.Sum(i => i.Price * i.Quantity);
    }

    public decimal GetDiscount()
    {
        var coupon = GetCoupon();
        if (coupon == null) return 0;
        return (coupon.Discount / 100m) * GetTotalPrice();
    }

    public decimal GetTotalPriceAfterDiscount() => GetTotalPrice() - GetDiscount();

    public int Count() => GetCart().Values.Sum(i => i.Quantity);

    public List<CartLineItem> GetItems()
    {
        var cart = GetCart();
        var ids = cart.Keys.Select(int.Parse).ToList();
        var products = _db.Products.Where(p => ids.Contains(p.Id)).ToList();
        return products.Select(p => new CartLineItem
        {
            Product = p,
            Price = cart[p.Id.ToString()].Price,
            Quantity = cart[p.Id.ToString()].Quantity
        }).ToList();
    }
}

public class CartItem
{
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public class CartLineItem
{
    public Product Product { get; set; } = null!;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => Price * Quantity;
}