namespace E_Hakk_Backend.Models;

public class Consent
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public bool IsGranted { get; set; }
    public string Purpose { get; set; } = "";
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
}