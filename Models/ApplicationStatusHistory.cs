namespace E_Hakk_Backend.Models;

public class ApplicationStatusHistory
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public string Status { get; set; } = "";
    public string Remarks { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}