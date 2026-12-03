using KochetovStreaming.Data;
using KochetovStreaming.Models;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Services;

public interface IUserService
{
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> UsernameExistsAsync(string username);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> SubscriptionExistsAsync(int subscriptionId);
    Task<User> CreateAsync(User user);
}

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    public UserService(AppDbContext db) => _db = db;

    public Task<User?> GetByUsernameAsync(string username) =>
        _db.Users.Include(u => u.Subscription).FirstOrDefaultAsync(u => u.Username == username);

    public Task<bool> UsernameExistsAsync(string username) =>
        _db.Users.AnyAsync(u => u.Username == username);

    public Task<bool> EmailExistsAsync(string email) =>
        _db.Users.AnyAsync(u => u.Email == email);

    public Task<bool> SubscriptionExistsAsync(int subscriptionId) =>
        _db.Subscriptions.AnyAsync(s => s.Id == subscriptionId);

    public async Task<User> CreateAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}
