namespace Ecommerce.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Guid CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;

    private Product() { } // EF Core

    public Product(
        string name,
        string description,
        decimal price,
        int stock,
        Guid categoryId)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;

        CreatedAt = DateTime.UtcNow; 
    }

    public void Update(
        string name,
        string description,
        decimal price,
        int stock,
        Guid categoryId)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
    }
}
