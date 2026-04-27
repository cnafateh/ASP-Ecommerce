using MediatR;

public class UpdateProductCommand : IRequest<bool>
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    // NEW
    public Guid CategoryId { get; set; }
}
