using E_Hakk_Backend.Data;
using E_Hakk_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Hakk_Backend.Controllers;

[ApiController]
[Route("api/services")]
public class ServiceController : ControllerBase
{
    private readonly AppDbContext _db;

    public ServiceController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetServices()
    {
        return Ok(await _db.Services
            .Where(x => x.IsActive)
            .ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> AddService(Service service)
    {
        _db.Services.Add(service);
        await _db.SaveChangesAsync();

        return Ok(service);
    }
}