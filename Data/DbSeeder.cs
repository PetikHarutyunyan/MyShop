public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Skip if data already exists
        if (db.Categories.Any()) return;

        var category = new Category
        {
            Name = "Electronics",
            Slug = "electronics"
        };
        db.Categories.Add(category);

        db.Products.AddRange(
            new Product
            {
                Name = "Laptop",
                Slug = "laptop",
                Description = "Powerful laptop",
                Price = 999.99m,
                Available = true,
                Created = DateTime.Now,
                Updated = DateTime.Now,
                Category = category
            },
            new Product
            {
                Name = "Phone",
                Slug = "phone",
                Description = "Smartphone",
                Price = 499.99m,
                Available = true,
                Created = DateTime.Now,
                Updated = DateTime.Now,
                Category = category
            }
        );

        db.SaveChanges();
    }
}