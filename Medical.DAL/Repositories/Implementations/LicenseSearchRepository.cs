using Medical.DAL.Context;
using Medical.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Medical.DAL.Repository;

public sealed class LicenseSearchRepository : ILicenseSearchRepository
{
    private readonly ApplicationDbContext _context;

    public LicenseSearchRepository(ApplicationDbContext context) => _context = context;

    public IQueryable<License> SearchableLicenses() =>
        _context.Licenses
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Include(x => x.Product)
            .Include(x => x.Owner)
                .ThenInclude(x => x.Profile);
}
