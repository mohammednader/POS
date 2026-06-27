using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities.Identity;
using POS.Domain.Interfaces.Repositories;

namespace POS.Persistence.Repositories;

public class UserRepository(ApplicationDbContext context)
    : GenericRepository<User>(context), IUserRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default)
    {
        var key = usernameOrEmail.Trim().ToLowerInvariant();
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == key || u.Email == key, ct);
    }

    public async Task<User?> GetWithRolesAsync(Guid userId, CancellationToken ct = default)
        => await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

    public async Task<(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions)>
        GetRolesAndPermissionsAsync(Guid userId, CancellationToken ct = default)
    {
        var roleIds = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync(ct);

        if (roleIds.Count == 0)
            return (Array.Empty<string>(), Array.Empty<string>());

        var roleNames = await _context.Roles
            .Where(r => roleIds.Contains(r.Id))
            .Select(r => r.Name)
            .ToListAsync(ct);

        var perms = await _context.RolePermissions
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Select(rp => rp.PermissionCode)
            .Distinct()
            .ToListAsync(ct);

        return (roleNames, perms);
    }

    public async Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default)
    {
        var key = username.Trim().ToLowerInvariant();
        return await _context.Users.AnyAsync(u => u.Username == key, ct);
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
    {
        var key = email.Trim().ToLowerInvariant();
        return await _context.Users.AnyAsync(u => u.Email == key, ct);
    }

    public async Task<Role?> GetRoleByNameAsync(string name, CancellationToken ct = default)
        => await _context.Roles.FirstOrDefaultAsync(r => r.Name == name, ct);

    public async Task<RefreshToken?> GetRefreshTokenAsync(string token, CancellationToken ct = default)
        => await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token, ct);

    public async Task AddRefreshTokenAsync(RefreshToken token, CancellationToken ct = default)
        => await _context.RefreshTokens.AddAsync(token, ct);

    public Task UpdateRefreshTokenAsync(RefreshToken token, CancellationToken ct = default)
    {
        _context.RefreshTokens.Update(token);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<(User User, IReadOnlyList<string> Roles)>> ListWithRolesAsync(string? search, CancellationToken ct = default)
    {
        var query = _context.Users.AsNoTracking().Include(u => u.UserRoles).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(u => u.Username.Contains(s) || u.Email.Contains(s) || u.FullName.ToLower().Contains(s));
        }
        var users = await query.OrderBy(u => u.Username).ToListAsync(ct);

        var roleIds = users.SelectMany(u => u.UserRoles.Select(r => r.RoleId)).Distinct().ToList();
        var roles = await _context.Roles.Where(r => roleIds.Contains(r.Id)).ToDictionaryAsync(r => r.Id, r => r.Name, ct);

        return users
            .Select(u => (u, (IReadOnlyList<string>)u.UserRoles
                .Select(ur => roles.TryGetValue(ur.RoleId, out var n) ? n : null)
                .Where(n => n is not null)!
                .Cast<string>()
                .ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<string>> GetRoleNamesAsync(Guid userId, CancellationToken ct = default)
    {
        var roleIds = await _context.UserRoles.Where(ur => ur.UserId == userId).Select(ur => ur.RoleId).ToListAsync(ct);
        if (roleIds.Count == 0) return Array.Empty<string>();
        return await _context.Roles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).ToListAsync(ct);
    }
}
