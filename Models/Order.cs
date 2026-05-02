public class Order
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
    public bool Paid { get; set; } = false;
    public string StripeId { get; set; } = string.Empty;
    public int? CouponId { get; set; }
    public Coupon? Coupon { get; set; }
    public int Discount { get; set; } = 0; // 0-100

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public decimal GetTotalCostBeforeDiscount() =>
        Items.Sum(item => item.GetCost());

    public decimal GetDiscount() =>
        Discount > 0
            ? GetTotalCostBeforeDiscount() * (Discount / 100m)
            : 0m;

    public decimal GetTotalCost() =>
        GetTotalCostBeforeDiscount() - GetDiscount();

    public string GetStripeUrl(string stripeSecretKey)
    {
        if (string.IsNullOrEmpty(StripeId)) return string.Empty;
        var path = stripeSecretKey.Contains("_test_") ? "/test/" : "/";
        return $"https://dashboard.stripe.com{path}payments/{StripeId}";
    }
}