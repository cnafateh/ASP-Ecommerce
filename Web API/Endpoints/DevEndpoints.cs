using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public static class DevEndpoints
{
    public static void MapDevEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/dev").WithTags("Dev");

        group.MapPost("/seed", async (AppDbContext db) =>
        {
            // prevent double seeding
            if (await db.Categories.AnyAsync())
                return Results.BadRequest("Database is already seeded.");

            // create categories
            var categories = new List<Category>
            {
                new("Electronics", "Electronic devices"),
                new("Clothing", "Men and women apparel"),
                new("Books", "Printed and digital books"),
                new("Home", "Home appliances and furniture"),
                new("Sports", "Sports and outdoor accessories"),
                new("Beauty", "Cosmetics and skincare"),
                new("Automotive", "Car accessories and tools"),
                new("Toys", "Children toys and games")
            };

            await db.Categories.AddRangeAsync(categories);
            await db.SaveChangesAsync();

            // create lookup dictionary for CategoryId
            var catIds = categories.ToDictionary(c => c.Name, c => c.Id);

            // products dataset
            var products = new List<Product>
{
    new("Samsung Galaxy S24", "Latest Samsung flagship", 799.99m, 20, catIds["Electronics"]),
    new("Sony WH-1000XM5", "Noise cancelling headphones", 349.99m, 40, catIds["Electronics"]),
    new("Gaming Mouse RGB", "Ergonomic gaming mouse", 19.99m, 70, catIds["Electronics"]),

    new("Men T-Shirt Cotton", "100% cotton shirt", 15.99m, 100, catIds["Clothing"]),
    new("Women Jeans", "Blue slim fit jeans", 39.99m, 80, catIds["Clothing"]),
    new("Hoodie Black XL", "Warm fleece hoodie", 45.99m, 50, catIds["Clothing"]),

    new("C# in Depth", "C# programming book", 34.99m, 40, catIds["Books"]),
    new("Clean Architecture", "Robert C. Martin book", 29.99m, 30, catIds["Books"]),
    new("The Pragmatic Programmer", "Programming book classic", 25.99m, 35, catIds["Books"]),

    new("Air Fryer XL", "5.5L digital air fryer", 99.99m, 20, catIds["Home"]),
    new("LED Desk Lamp", "Adjustable desk lamp", 19.99m, 70, catIds["Home"]),
    new("Wooden Coffee Table", "Solid oak coffee table", 149.99m, 10, catIds["Home"]),

    new("Basketball Size 7", "Outdoor basketball", 24.99m, 40, catIds["Sports"]),
    new("Running Shoes", "Lightweight running shoes", 59.99m, 50, catIds["Sports"]),
    new("Yoga Mat Non-Slip", "6mm thick yoga mat", 19.99m, 60, catIds["Sports"]),

    new("Face Moisturizer", "Hydrating face cream", 12.99m, 120, catIds["Beauty"]),
    new("Shampoo Herbal", "Anti-hair fall shampoo", 8.99m, 100, catIds["Beauty"]),
    new("Makeup Brush Set", "12-piece makeup brushes", 22.99m, 80, catIds["Beauty"]),

    new("Car Vacuum Cleaner", "Portable 12V vacuum", 34.99m, 40, catIds["Automotive"]),
    new("Dash Camera 1080p", "Wide-angle dash cam", 49.99m, 35, catIds["Automotive"]),
    new("Tire Pressure Gauge", "Digital pressure gauge", 11.99m, 100, catIds["Automotive"]),

    new("Lego Star Wars Set", "Lego building set", 89.99m, 15, catIds["Toys"]),
    new("RC Car", "Rechargeable RC car", 29.99m, 50, catIds["Toys"]),
    new("Puzzle 1000 Pieces", "Beautiful scenery puzzle", 14.99m, 60, catIds["Toys"])
};


            await db.Products.AddRangeAsync(products);
            await db.SaveChangesAsync();

            return Results.Ok("Database successfully seeded!");
        });
    }
}
