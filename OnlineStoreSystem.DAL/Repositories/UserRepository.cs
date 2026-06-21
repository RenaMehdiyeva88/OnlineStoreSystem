using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreSystem.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public async Task<User?> GetByIdAsync(int id) =>
            await _db.Users.FindAsync(id);

        public async Task<User?> GetByEmailAsync(string email) =>
            await _db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());

        public async Task<bool> EmailExistsAsync(string email) =>
            await _db.Users.AnyAsync(u => u.Email == email.ToLower());

        public async Task AddAsync(User user) =>
            await _db.Users.AddAsync(user);

        public async Task SaveChangesAsync() =>
            await _db.SaveChangesAsync();
    }
}
