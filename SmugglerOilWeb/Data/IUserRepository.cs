using SmugglerOilWeb.Models;

namespace SmugglerOilWeb.Data
{
    public interface IUserRepository
    {
        Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        Task<UserAccount> CreateAsync(UserAccount user, CancellationToken cancellationToken = default);
    }
}