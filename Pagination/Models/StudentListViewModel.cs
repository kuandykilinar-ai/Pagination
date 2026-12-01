namespace Pagination.Models;

public class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = [];
    public string SearchString { get; init; } = string.Empty;
    public int PageNumber { get; init; }
    public int TotalPages { get; init; }
    public int TotalCount { get; init; }
}
