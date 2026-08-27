namespace E_Hakk_Backend.Models;

public class ServiceModel
{
    public int Id { get; set; }

    public string ServiceName { get; set; } = "";

    public string Department { get; set; } = "";

    public string Description { get; set; } = "";

    public bool IsActive { get; set; } = true;
}