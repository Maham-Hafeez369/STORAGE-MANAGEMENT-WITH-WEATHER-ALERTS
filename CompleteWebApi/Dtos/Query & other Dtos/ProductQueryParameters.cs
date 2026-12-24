using System.ComponentModel.DataAnnotations;

/// <summary>Filters for the product list.</summary>
public class ProductQueryParameters : PagedQuery
{
    /// <summary>Part of the product name.</summary>
    [StringLength(100)]
    public string? Search { get; set; }

    /// <summary>Active or inactive.</summary>
    public bool? IsActive { get; set; }
}
