# MyShop 🛒

A full-featured e-commerce web application built with **ASP.NET Core MVC**, migrated from a Django project. Includes product catalog, shopping cart, Stripe payments, admin panel, PDF invoices, and Redis-based product recommendations.

---

## Features

- Product catalog with categories
- Shopping cart with coupon support
- Order management
- Stripe payment integration
- Admin panel (products, categories, orders, coupons)
- Image upload for products
- PDF invoice generation (QuestPDF)
- Product recommendations (Redis)
- Admin authentication

---

## Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 10)
- **Database:** SQLite + Entity Framework Core
- **Payments:** Stripe.net
- **Cache / Recommendations:** Redis (StackExchange.Redis)
- **PDF:** QuestPDF
- **Auth:** ASP.NET Core Identity

---

## Requirements

Before running the project, make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Redis for Windows](https://github.com/microsoftarchive/redis/releases/tag/win-3.0.504)
- [Git](https://git-scm.com)
- A [Stripe](https://stripe.com) account (for payment keys)

---

## Local Setup

### 1. Clone the repository

```bash
git clone https://github.com/PetikHarutyunyan/MyShop.git
cd MyShop
```

### 2. Create appsettings.json

Copy the example file and fill in your values:

```bash
cp appsettings.example.json appsettings.json
```

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=myshop.db"
  },
  "Stripe": {
    "PublishableKey": "your_stripe_publishable_key",
    "SecretKey": "your_stripe_secret_key"
  }
}
```

### 3. Install dependencies

```bash
dotnet restore
```

### 4. Start Redis

Make sure Redis is running:

```bash
net start Redis
```

### 5. Apply database migrations

```bash
dotnet ef database update
```

### 6. Run the project

```bash
dotnet run
```

Open your browser at `http://localhost:5000`

---

## Admin Panel

Go to `http://localhost:5000/Admin`

Default credentials:

```
Username: admin
Password: admin123
```

> ⚠️ Change the password after first login in production.

---

## Stripe Test Card

Use this card for testing payments:

| Field       | Value                |
|-------------|----------------------|
| Card number | 4242 4242 4242 4242  |
| Expiry      | 12/34                |
| CVC         | 123                  |

---

## Project Structure

```
MyShop/
├── Controllers/        # App controllers
├── Data/               # DbContext and seeder
├── Migrations/         # EF Core migrations
├── Models/             # Entity models
├── Services/           # Cart, PDF, Recommender services
├── Views/              # Razor views
├── wwwroot/            # Static files and uploaded images
├── Program.cs          # App entry point
└── appsettings.json    # Configuration (not in repo)
```

---

## License

MIT
