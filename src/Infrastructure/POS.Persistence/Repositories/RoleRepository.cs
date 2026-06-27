using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities.Identity;
using POS.Domain.Interfaces.Repositories;

namespace POS.Persistence.Repositories;

public class RoleRepository(ApplicationDbContext context)
    : GenericRepository<Role>(context), IRoleRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Role?> GetWithPermissionsAsync(Guid id, CancellationToken ct = default)
        => await _context.Roles.Include(r => r.Permissions).FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<Role>> ListWithPermissionsAsync(CancellationToken ct = default)
        => await _context.Roles.Include(r => r.Permissions).OrderBy(r => r.Name).ToListAsync(ct);

    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default)
    {
        var key = name.Trim();
        return await _context.Roles.AnyAsync(r => r.Name == key && (excludeId == null || r.Id != excludeId), ct);
    }

    public async Task<int> CountUsersInRoleAsync(Guid roleId, CancellationToken ct = default)
        => await _context.UserRoles.CountAsync(ur => ur.RoleId == roleId, ct);
}
