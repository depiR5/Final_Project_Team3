using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Repositories
{
    internal class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
            => _dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default)
            => _dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await _dbContext.Users.AddAsync(user, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
