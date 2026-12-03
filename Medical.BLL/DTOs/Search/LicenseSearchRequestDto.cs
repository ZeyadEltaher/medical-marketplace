using Medical.DAL.Constants;

namespace Medical.BLL.DTOs.Search;

public sealed class LicenseSearchRequestDto
{
    public string? Query { get; set; }
    public List<LicenseCategory> Categories { get; set; } = [];
    public List<string> DosageForms { get; set; } = [];
    public List<string> ActiveIngredients { get; set; } = [];
    public List<int> Statuses { get; set; } = [];
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "relevance";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
