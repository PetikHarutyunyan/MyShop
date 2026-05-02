public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string? Image { get; set; }
    public decimal Price { get; set; }
    public bool Available { get; set; } = true;
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}