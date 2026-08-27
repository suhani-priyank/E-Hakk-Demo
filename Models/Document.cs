namespace E_Hakk_Backend.Models;

public class Document
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string DocumentType { get; set; } = "";
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}