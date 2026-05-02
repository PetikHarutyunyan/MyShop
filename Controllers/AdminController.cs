using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
[Authorize]
public class AdminController : BaseController
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AdminController(AppDbContext db, IWebHostEnvironment env, CartService cart) : base(cart)
    {
        _db = db;
        _env = env;
    }

    // Dashboard
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalOrders = await _db.Orders.CountAsync();
        ViewBag.PaidOrders = await _db.Orders.CountAsync(o => o.Paid);
        ViewBag.TotalProducts = await _db.Products.CountAsync();
        ViewBag.TotalRevenue = await _db.Orders
            .Where(o => o.Paid)
            .Include(o => o.Items)
            .SumAsync(o => o.Items.Sum(i => i.Price * i.Quantity));
        return View();
    }

    // -------- PRODUCTS --------

    public async Task<IActionResult> Products()
    {
        var products = await _db.Products.Include(p => p.Category).ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> CreateProduct()
    {
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(Product product, IFormFile? imageFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "media", "products");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);
            product.Image = $"products/{fileName}";
        }

        product.Created = DateTime.Now;
        product.Updated = DateTime.Now;
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return RedirectToAction("Products");
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> EditProduct(Product product, IFormFile? imageFile)
    {
        var existing = await _db.Products.FindAsync(product.Id);
        if (existing == null) return NotFound();

        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "media", "products");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);
            existing.Image = $"products/{fileName}";
        }

        existing.Name = product.Name;
        existing.Slug = product.Slug;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.Available = product.Available;
        existing.CategoryId = product.CategoryId;
        existing.Updated = DateTime.Now;

        await _db.SaveChangesAsync();
        return RedirectToAction("Products");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Products");
    }

    // -------- CATEGORIES --------

    public async Task<IActionResult> Categories()
    {
        var categories = await _db.Categories.Include(c => c.Products).ToListAsync();
        return View(categories);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(string name, string slug)
    {
        _db.Categories.Add(new Category { Name = name, Slug = slug });
        await _db.SaveChangesAsync();
        return RedirectToAction("Categories");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category != null)
        {
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Categories");
    }

    // -------- ORDERS --------

    public async Task<IActionResult> Orders()
    {
        var orders = await _db.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.Created)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> OrderDetail(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Include(o => o.Coupon)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }

    // -------- COUPONS --------
// Download order PDF
public async Task<IActionResult> OrderPdf(int id)
{
    var order = await _db.Orders
        .Include(o => o.Items)
        .ThenInclude(i => i.Product)
        .FirstOrDefaultAsync(o => o.Id == id);

    if (order == null) return NotFound();

    var pdfService = new PdfService();
    var pdf = pdfService.GenerateOrderPdf(order);

    return File(pdf, "application/pdf", $"order_{order.Id}.pdf");
}
    public async Task<IActionResult> Coupons()
    {
        var coupons = await _db.Coupons.ToListAsync();
        return View(coupons);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCoupon(Coupon coupon)
    {
        _db.Coupons.Add(coupon);
        await _db.SaveChangesAsync();
        return RedirectToAction("Coupons");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCoupon(int id)
    {
        var coupon = await _db.Coupons.FindAsync(id);
        if (coupon != null)
        {
            _db.Coupons.Remove(coupon);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Coupons");
    }
}