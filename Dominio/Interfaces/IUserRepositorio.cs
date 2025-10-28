using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IUserRepositorio : IGenericRepositorio<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdWithRolesAsync(Guid id);         // incluir roles, perfil socio
        Task<User?> GetByIdWithProfileAsync(Guid id);       // incluir Socio, Membresias, Pagos
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByTelefonoAsync(string telefono);
        Task<IEnumerable<User>> GetRecentUsersAsync(int days);
        Task<IEnumerable<User>> GetPaginatedAsync(int page, int pageSize, string? filter = null);
    }
}
