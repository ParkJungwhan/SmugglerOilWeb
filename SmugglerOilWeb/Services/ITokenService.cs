using SmugglerOilWeb.Models;

namespace SmugglerOilWeb.Services
{
    public interface ITokenService
    {
        string CreateToken(UserAccount user);
    }
}
