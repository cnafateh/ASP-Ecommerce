// CartRepository.cs
// ---------------------------------------
// Repository for Cart entity
// ---------------------------------------

using Application.Common.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;

    public CartRepository(AppDbContext db)
    {
        _db = db;
    }

    // ---------------------------------------
    // Get user's cart with items
    // ---------------------------------------
    public async Task<Cart?> GetUserCartAsync(int userId)
    {
        return await _db.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    // ---------------------------------------
    // Create new cart for user
    // ---------------------------------------
    public async Task<Cart> CreateUserCartAsync(int userId)
    {
        // ✅ Use domain constructor
        var cart = new Cart(userId);

        await _db.Carts.AddAsync(cart);

        await _db.SaveChangesAsync();

        return cart;
    }

    // ---------------------------------------
    // Save changes
    // ---------------------------------------
    public async Task<bool> SaveChangesAsync()
    {
        return await _db.SaveChangesAsync() > 0;
    }
}
