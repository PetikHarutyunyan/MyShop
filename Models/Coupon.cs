public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int Discount { get; set; } // 0-100
    public bool Active { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}