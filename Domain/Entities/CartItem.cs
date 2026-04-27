using System;

namespace Ecommerce.Domain.Entities
{
    public class CartItem
    {
        public int Id { get; set; }

        // Product relation (FK → Product.Id which is Guid)
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        // Cart relation
        public int CartId { get; set; }

        public int Quantity { get; set; }
    }
}
