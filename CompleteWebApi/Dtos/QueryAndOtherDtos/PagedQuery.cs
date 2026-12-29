using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;
/// <summary>Paging shared by every list endpoint.</summary>
public class PagedQuery
{
    /// <summary>Page number, starting at 1.</summary>
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    /// <summary>Rows per page, 1 to 100.</summary>
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
