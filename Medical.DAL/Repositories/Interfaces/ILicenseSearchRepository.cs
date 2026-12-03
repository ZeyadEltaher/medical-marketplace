using Medical.DAL.Entities;

namespace Medical.DAL.Repository;

public interface ILicenseSearchRepository
{
    IQueryable<License> SearchableLicenses();
}
