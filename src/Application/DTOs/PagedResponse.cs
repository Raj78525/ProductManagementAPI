namespace Application.DTOs;

public class PagedResponse<T>
{
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public ICollection<T> Data { get; set; } = new List<T>();
}
