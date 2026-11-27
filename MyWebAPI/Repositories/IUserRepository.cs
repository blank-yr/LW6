using MyWebAPI.Models;

namespace MyWebAPI.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
}
