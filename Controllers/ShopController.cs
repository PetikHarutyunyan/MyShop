using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ShopController : BaseController
{
    private readonly AppDbContext _db;
    private readonly RecommenderService _recommender;

    public ShopController(AppDbContext db, CartService cart, RecommenderService recommender) : base(cart)
    {
        _db = db;
        _recommender = recommender;
    }

    // Product list with optional category filter
    public async Task<IActionResult> Index(string? categorySlug)
    {
        var categories = await _db.Categories.ToListAsync();
        var products = _db.Products.Where(p => p.Available);

        Category? currentCategory = null;
        if (!string.IsNullOrEmpty(categorySlug))
        {
            currentCategory = await _db.Categories
                .FirstOrDefaultAsync(c => c.Slug == categorySlug);
            if (currentCategory != null)
                products = products.Where(p => p.CategoryId == currentCategory.Id);
        }

        ViewBag.Categories = categories;
        ViewBag.CurrentCategory = currentCategory;

        return View(await products.ToListAsync());
    }

    // Product detail page with recommendations
    public async Task<IActionResult> Detail(int id, string slug)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id && p.Slug == slug);

        if (product == null) return NotFound();

        // Get recommended products from Redis
        var recommendedIds = await _recommender.GetRecommendationsAsync(product.Id);
        var recommendations = await _db.Products
            .Where(p => recommendedIds.Contains(p.Id) && p.Available)
            .ToListAsync();

        ViewBag.Recommendations = recommendations;
        return View(product);
    }
}