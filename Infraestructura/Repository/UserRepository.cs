using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepositorio
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
            => await _context.Usuarios.Include(u => u.Roles).ThenInclude(ur => ur.Role)
                                      .FirstOrDefaultAsync(u => u.Email == email);

        public async Task<bool> ExistsByEmailAsync(string email)
            => await _context.Usuarios.AnyAsync(u => u.Email == email);

        public async Task<bool> ExistsByTelefonoAsync(string telefono)
            => await _context.Usuarios.AnyAsync(u => u.Telefono == telefono);

        public async Task<User?> GetByIdWithRolesAsync(Guid id)
            => await _context.Usuarios.Include(u => u.Roles).ThenInclude(ur => ur.Role)
                                      .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<User?> GetByIdWithProfileAsync(Guid id)
            => await _context.Usuarios
                .Include(u => u.Socio)
                .Include(u => u.Membresias)
                .ThenInclude(m => m.Plan)
                .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<IEnumerable<User>> GetRecentUsersAsync(int days)
        {
            var since = DateTime.Now.AddDays(-days);
            return await _context.Usuarios
                .Where(u => u.FechaRegistro >= since)
                .OrderByDescending(u => u.FechaRegistro)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetPaginatedAsync(int page, int pageSize, string? filter = null)
        {
            var query = _context.Usuarios.AsQueryable();
            if (!string.IsNullOrEmpty(filter))
                query = query.Where(u => u.Nombres.Contains(filter) || u.Email.Contains(filter));

            return await query
                .OrderByDescending(u => u.FechaRegistro)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
