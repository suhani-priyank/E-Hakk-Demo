namespace E_Hakk_Backend.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
}