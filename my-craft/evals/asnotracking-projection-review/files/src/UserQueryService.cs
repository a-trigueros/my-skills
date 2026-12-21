using Microsoft.EntityFrameworkCore;

namespace Orders;

// Requêtes de lecture du back-office ; OrdersDbContext est injecté.
public sealed class UserQueryService
{
    private readonly OrdersDbContext _db;

    public UserQueryService(OrdersDbContext db) => _db = db;

    // Emails des clients actifs, pour la campagne newsletter.
    public Task<List<string>> ActiveEmailsAsync(CancellationToken ct) =>
        _db.Customers
            .Where(c => c.Active)
            .AsNoTracking()
            .Select(c => c.Email)
            .ToListAsync(ct);

    // Fiche client pour l'écran d'édition : l'utilisateur modifie, puis enregistre.
    public Task<Customer?> GetForEditAsync(Guid id, CancellationToken ct) =>
        _db.Customers
            .Include(c => c.Address)
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == id, ct);
}
