using Demo_DAL.Models;

namespace Demo_BLL.Interfaces
{
    public interface IUserRepository
    {
        /// <summary>Looks a user up by an already-normalized (trimmed, lower-case) email.</summary>
        Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default);

        Task AddAsync(User user, CancellationToken cancellationToken = default);

        Task UpdateAsync(User user, CancellationToken cancellationToken = default);
    }
}
