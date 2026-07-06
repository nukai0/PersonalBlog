namespace backend.DTOs;

public class SyncResultDto
{
    public int Total { get; set; }
    public int Indexed { get; set; }
    public int Errors { get; set; }
    public List<string> ErrorMessages { get; set; } = [];
}