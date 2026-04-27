namespace Ecommerce.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public ICollection<Product> Products { get; private set; }

    private Category()
    {
        Products = new List<Product>();
    }

    public Category(string name, string? description)
    {
        Id = Guid.NewGuid();
        SetName(name);
        Description = description;
        Products = new List<Product>();
    }

    public void Update(string name, string? description)
    {
        SetName(name);
        Description = description;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name cannot be empty.");

        Name = name;
    }
}
