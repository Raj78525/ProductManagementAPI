namespace API.Models;

public class ErrorResponse
{
    public int Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public ICollection<string> Errors { get; set; } = new List<string>();
}
