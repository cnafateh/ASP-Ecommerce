using Ecommerce.Domain.Entities;

namespace Application.Common.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetUserCartAsync(int userId);
    Task<Cart> CreateUserCartAsync(int userId);
    Task<bool> SaveChangesAsync();
}
