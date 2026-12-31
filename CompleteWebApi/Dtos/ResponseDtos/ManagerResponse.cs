namespace CompleteWebApi.Dtos.ResponseDtos;

public class ManagerResponse
{
    public int ManagerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? LocationId { get; set; }
}