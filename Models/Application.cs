namespace E_Hakk_Backend.Models;

public class Application
{
    public int Id { get; set; }
    public string ApplicationNumber { get; set; } = "";
    public string ApplicantName { get; set; } = "";
    public string ApplicantEmail { get; set; } = "";
    public string ServiceName { get; set; } = "e-Hakk";
    public string Department { get; set; } = "";
    public string Status { get; set; } = "Request Created";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}