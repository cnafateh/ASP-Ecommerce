// Cart.cs
// ---------------------------------------
// Represents a user's shopping cart
// ---------------------------------------

namespace Ecommerce.Domain.Entities;

public class Cart
{
    public int Id { get; private set; }

    public int UserId { get; private set; }

    // Navigation property
    public List<CartItem> Items { get; private set; } = new();

    // Required by EF Core
    private Cart() { }

    public Cart(int userId)
    {
        UserId = userId;
    }

    // ---------------------------------------
    // Add new item OR increase quantity
    // ---------------------------------------
    public void AddOrUpdateItem(Guid productId, int quantity)
    {
        var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem == null)
        {
            Items.Add(new CartItem
            {
                ProductId = productId,
                Quantity = quantity
            });
        }
        else
        {
            existingItem.Quantity += quantity;
        }
    }

    // ---------------------------------------
    // Update quantity of an existing item
    // ---------------------------------------
    public void UpdateItemQuantity(Guid productId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);

        if (item == null)
            throw new InvalidOperationException("Cart item not found.");

        item.Quantity = quantity;
    }

    // ---------------------------------------
    // Remove item from cart
    // ---------------------------------------
    public void RemoveItem(Guid productId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);

        if (item != null)
            Items.Remove(item);
    }
}
