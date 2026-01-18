using FacturasAPI.Models;

namespace FacturasAPI.Services
{
    public interface IJwtService
    {
        string GenerateToken(Usuario usuario);
    }
}
