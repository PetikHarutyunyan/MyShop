using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/Login";
});

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// App services
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<PdfService>();

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect("127.0.0.1:6379,abortConnect=false"));
builder.Services.AddScoped<RecommenderService>();

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();  // ← обязательно перед Authorization
app.UseAuthorization();
app.UseSession();
app.MapStaticAssets();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(builder.Environment.WebRootPath, "media")),
    RequestPath = "/media"
});

// Routes
app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{categorySlug?}",
    defaults: new { controller = "Shop", action = "Index" });

app.MapControllerRoute(
    name: "product_detail",
    pattern: "shop/{id}/{slug}",
    defaults: new { controller = "Shop", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shop}/{action=Index}/{id?}");

// Seed database and create admin user
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var existing = await userManager.FindByNameAsync("admin");
    if (existing == null)
    {
        var user = new IdentityUser { UserName = "admin", Email = "admin@myshop.com" };
        await userManager.CreateAsync(user, "admin123");
    }
}

app.Run();