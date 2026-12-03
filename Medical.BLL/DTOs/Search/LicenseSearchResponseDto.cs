using Medical.BLL.DTOs.License;
using Medical.DAL.Constants;

namespace Medical.BLL.DTOs.Search;

public sealed class LicenseSearchResponseDto
{
    public IReadOnlyList<LicenseListDto> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public LicenseSearchFacetsDto Facets { get; init; } = new();
}

public sealed class LicenseSearchFacetsDto
{
    public IReadOnlyList<SearchFacetValueDto> Categories { get; init; } = [];
    public IReadOnlyList<SearchFacetValueDto> DosageForms { get; init; } = [];
    public IReadOnlyList<SearchFacetValueDto> ActiveIngredients { get; init; } = [];
    public IReadOnlyList<SearchFacetValueDto> Statuses { get; init; } = [];
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
}

public sealed class SearchFacetValueDto
{
    public string Value { get; init; } = string.Empty;
    public int Count { get; init; }
}
