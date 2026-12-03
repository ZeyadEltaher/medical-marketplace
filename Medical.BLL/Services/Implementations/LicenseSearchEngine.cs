using System.Text.RegularExpressions;
using Medical.BLL.DTOs.Search;
using Medical.BLL.Mappers;
using Medical.BLL.Results;
using Medical.DAL.Constants;
using Medical.DAL.Entities;
using Medical.DAL.Repository;
using Microsoft.EntityFrameworkCore;

namespace Medical.BLL.Services;

public sealed class LicenseSearchEngine
{
    private const int MaximumPageSize = 50;
    private readonly ILicenseSearchRepository _repository;

    public LicenseSearchEngine(ILicenseSearchRepository repository) => _repository = repository;

    public async Task<Result<LicenseSearchResponseDto>> SearchAsync(
        LicenseSearchRequestDto request,
        bool marketplaceOnly,
        CancellationToken cancellationToken)
    {
        Normalize(request);

        IQueryable<License> source = _repository.SearchableLicenses();
        if (marketplaceOnly)
            source = source.Where(x => x.LicenseStatus == LicenseStatus.Approved);

        string? fullTextCondition = BuildFullTextCondition(request.Query);
        if (fullTextCondition is not null)
        {
            source = source.Where(x =>
                EF.Functions.Contains(x.TradeName, fullTextCondition) ||
                EF.Functions.Contains(x.ActiveIngredients, fullTextCondition) ||
                EF.Functions.Contains(x.DosageForm, fullTextCondition) ||
                EF.Functions.Contains(x.RegistrationNumber, fullTextCondition) ||
                EF.Functions.Contains(x.CurrentOwnerCompany, fullTextCondition) ||
                EF.Functions.Contains(x.Product.Name, fullTextCondition) ||
                (x.Product.Describtion != null && EF.Functions.Contains(x.Product.Describtion, fullTextCondition)) ||
                (x.Owner.UserName != null && EF.Functions.Contains(x.Owner.UserName, fullTextCondition)) ||
                (x.Owner.Email != null && EF.Functions.Contains(x.Owner.Email, fullTextCondition)) ||
                (x.Owner.PhoneNumber != null && EF.Functions.Contains(x.Owner.PhoneNumber, fullTextCondition)) ||
                (x.Owner.Profile.FirstName != null && EF.Functions.Contains(x.Owner.Profile.FirstName, fullTextCondition)) ||
                (x.Owner.Profile.LastName != null && EF.Functions.Contains(x.Owner.Profile.LastName, fullTextCondition)));
        }

        IQueryable<License> filtered = ApplyFilters(source, request, true, true, true, true, true);
        int totalCount = await filtered.CountAsync(cancellationToken);
        LicenseSearchFacetsDto facets = await BuildFacetsAsync(source, request, marketplaceOnly, cancellationToken);

        List<License> page = await ApplySorting(filtered, request)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return Result<LicenseSearchResponseDto>.Success(new LicenseSearchResponseDto
        {
            Items = page.Select(x => x.ToLicenseListDto()).ToList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            Facets = facets
        });
    }

    private static IQueryable<License> ApplyFilters(
        IQueryable<License> query,
        LicenseSearchRequestDto request,
        bool includeCategory,
        bool includeDosage,
        bool includeIngredients,
        bool includePrice,
        bool includeStatus)
    {
        if (includeCategory && request.Categories.Count > 0)
            query = query.Where(x => request.Categories.Contains(x.LicenseCategory));
        if (includeDosage && request.DosageForms.Count > 0)
            query = query.Where(x => request.DosageForms.Contains(x.DosageForm));
        if (includeIngredients && request.ActiveIngredients.Count > 0)
            query = query.Where(x => request.ActiveIngredients.Contains(x.ActiveIngredients));
        if (includePrice && request.MinPrice.HasValue)
            query = query.Where(x => x.AskingPrice >= request.MinPrice.Value);
        if (includePrice && request.MaxPrice.HasValue)
            query = query.Where(x => x.AskingPrice <= request.MaxPrice.Value);
        if (includeStatus && request.Statuses.Count > 0)
            query = query.Where(x => x.LicenseStatus.HasValue && request.Statuses.Contains((int)x.LicenseStatus.Value));
        return query;
    }

    private static async Task<LicenseSearchFacetsDto> BuildFacetsAsync(
        IQueryable<License> source,
        LicenseSearchRequestDto request,
        bool marketplaceOnly,
        CancellationToken cancellationToken)
    {
        IQueryable<License> categorySource = ApplyFilters(source, request, false, true, true, true, true);
        IQueryable<License> dosageSource = ApplyFilters(source, request, true, false, true, true, true);
        IQueryable<License> ingredientSource = ApplyFilters(source, request, true, true, false, true, true);
        IQueryable<License> priceSource = ApplyFilters(source, request, true, true, true, false, true);
        IQueryable<License> statusSource = ApplyFilters(source, request, true, true, true, true, false);

        var categories = await categorySource.GroupBy(x => x.LicenseCategory)
            .Select(g => new { Value = g.Key.ToString(), Count = g.Count() })
            .OrderBy(x => x.Value).ToListAsync(cancellationToken);
        var dosageForms = await dosageSource.Where(x => x.DosageForm != "")
            .GroupBy(x => x.DosageForm).Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderBy(x => x.Value).ToListAsync(cancellationToken);
        var ingredients = await ingredientSource.Where(x => x.ActiveIngredients != "")
            .GroupBy(x => x.ActiveIngredients).Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderBy(x => x.Value).Take(30).ToListAsync(cancellationToken);

        List<SearchFacetValueDto> statuses = [];
        if (!marketplaceOnly)
        {
            var statusValues = await statusSource.Where(x => x.LicenseStatus.HasValue)
                .GroupBy(x => x.LicenseStatus!.Value)
                .Select(g => new { Value = g.Key.ToString(), Count = g.Count() })
                .OrderBy(x => x.Value).ToListAsync(cancellationToken);
            statuses = statusValues.Select(x => new SearchFacetValueDto { Value = x.Value, Count = x.Count }).ToList();
        }

        return new LicenseSearchFacetsDto
        {
            Categories = categories.Select(x => new SearchFacetValueDto { Value = x.Value, Count = x.Count }).ToList(),
            DosageForms = dosageForms.Select(x => new SearchFacetValueDto { Value = x.Value, Count = x.Count }).ToList(),
            ActiveIngredients = ingredients.Select(x => new SearchFacetValueDto { Value = x.Value, Count = x.Count }).ToList(),
            Statuses = statuses,
            MinPrice = await priceSource.Select(x => (decimal?)x.AskingPrice).MinAsync(cancellationToken),
            MaxPrice = await priceSource.Select(x => (decimal?)x.AskingPrice).MaxAsync(cancellationToken)
        };
    }

    private static IQueryable<License> ApplySorting(IQueryable<License> query, LicenseSearchRequestDto request) =>
        request.SortBy switch
        {
            "price-low" => query.OrderBy(x => x.AskingPrice).ThenByDescending(x => x.CreatedAt),
            "price-high" => query.OrderByDescending(x => x.AskingPrice).ThenByDescending(x => x.CreatedAt),
            "oldest" => query.OrderBy(x => x.CreatedAt),
            "newest" => query.OrderByDescending(x => x.CreatedAt),
            "name" => query.OrderBy(x => x.Product.Name).ThenBy(x => x.TradeName),
            _ => query.OrderByDescending(x => EF.Functions.Like(x.Product.Name, (request.Query ?? "") + "%"))
                .ThenByDescending(x => EF.Functions.Like(x.TradeName, (request.Query ?? "") + "%"))
                .ThenByDescending(x => EF.Functions.Like(x.RegistrationNumber, (request.Query ?? "") + "%"))
                .ThenByDescending(x => EF.Functions.Like(x.CurrentOwnerCompany, (request.Query ?? "") + "%"))
                .ThenByDescending(x => EF.Functions.Like(x.ActiveIngredients, (request.Query ?? "") + "%"))
                .ThenByDescending(x => EF.Functions.Like(x.Owner.UserName!, (request.Query ?? "") + "%"))
                .ThenByDescending(x => x.CreatedAt)
        };

    private static string? BuildFullTextCondition(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;
        string[] terms = Regex.Matches(query, @"[\p{L}\p{N}]+")
            .Select(x => x.Value).Where(x => x.Length > 1).Take(8).ToArray();
        return terms.Length == 0 ? null : string.Join(" OR ", terms.Select(x => $"\"{x.Replace("\"", "\"\"")}*\""));
    }

    private static void Normalize(LicenseSearchRequestDto request)
    {
        request.Query = string.IsNullOrWhiteSpace(request.Query) ? null : request.Query.Trim();
        request.Page = Math.Max(1, request.Page);
        request.PageSize = Math.Clamp(request.PageSize, 1, MaximumPageSize);
        request.SortBy = request.SortBy is "price-low" or "price-high" or "oldest" or "newest" or "name" ? request.SortBy : "relevance";
        request.Categories = request.Categories.Distinct().Where(x => Enum.IsDefined(x)).ToList();
        request.DosageForms = request.DosageForms.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        request.ActiveIngredients = request.ActiveIngredients.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        request.Statuses = request.Statuses.Where(x => Enum.IsDefined(typeof(LicenseStatus), x)).Distinct().ToList();
        if (request.MinPrice < 0) request.MinPrice = 0;
        if (request.MaxPrice < 0) request.MaxPrice = 0;
        if (request.MinPrice.HasValue && request.MaxPrice.HasValue && request.MinPrice > request.MaxPrice)
            (request.MinPrice, request.MaxPrice) = (request.MaxPrice, request.MinPrice);
    }
}

public sealed class MarketplaceSearchServices : IMarketplaceSearchServices
{
    private readonly LicenseSearchEngine _engine;
    public MarketplaceSearchServices(LicenseSearchEngine engine) => _engine = engine;
    public Task<Result<LicenseSearchResponseDto>> SearchAsync(LicenseSearchRequestDto request, CancellationToken cancellationToken = default) =>
        _engine.SearchAsync(request, true, cancellationToken);
}

public sealed class AdminLicenseSearchServices : IAdminLicenseSearchServices
{
    private readonly LicenseSearchEngine _engine;
    public AdminLicenseSearchServices(LicenseSearchEngine engine) => _engine = engine;
    public Task<Result<LicenseSearchResponseDto>> SearchAsync(LicenseSearchRequestDto request, CancellationToken cancellationToken = default) =>
        _engine.SearchAsync(request, false, cancellationToken);
}
