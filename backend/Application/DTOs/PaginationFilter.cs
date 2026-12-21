using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class PaginationFilter
{
    [Range(1, 20000000)]
    public int PageNumber { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
