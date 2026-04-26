using SkyTouchApi.Models;

namespace SkyTouchApi.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
