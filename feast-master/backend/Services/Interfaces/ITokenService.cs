using backend.Models;

namespace backend.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}