using E_Hakk_Backend.Data;
using E_Hakk_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Hakk_Backend.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationController : ControllerBase
{
    private readonly AppDbContext _db;

    public ApplicationController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetApplications()
    {
        var applications = await _db.Applications
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(applications);
    }

    // Accepts either numeric Id (example: 3) OR application number (example: EHAKK-20260827141853).
    [HttpGet("{idOrNumber}")]
    public async Task<IActionResult> GetApplication(string idOrNumber)
    {
        Application? application;

        if (int.TryParse(idOrNumber, out var id))
            application = await _db.Applications.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        else
            application = await _db.Applications.AsNoTracking().FirstOrDefaultAsync(x => x.ApplicationNumber == idOrNumber);

        if (application == null)
            return NotFound(new { message = "Application not found" });

        return Ok(application);
    }

    [HttpPost]
    public async Task<IActionResult> CreateApplication([FromBody] Application application)
    {
        if (string.IsNullOrWhiteSpace(application.ApplicantName) ||
            string.IsNullOrWhiteSpace(application.ApplicantEmail) ||
            string.IsNullOrWhiteSpace(application.ServiceName) ||
            string.IsNullOrWhiteSpace(application.Department))
        {
            return BadRequest(new { message = "ApplicantName, ApplicantEmail, ServiceName and Department are required." });
        }

        var now = DateTime.UtcNow;
        application.ApplicationNumber = "EHAKK-" + now.ToString("yyyyMMddHHmmssfff");
        application.Status = "Request Created";
        application.CreatedAt = now;
        application.UpdatedAt = now;

        _db.Applications.Add(application);
        await _db.SaveChangesAsync();

        _db.ApplicationStatusHistories.Add(new ApplicationStatusHistory
        {
            ApplicationId = application.Id,
            Status = "Request Created",
            Remarks = "Application submitted successfully",
            CreatedAt = now
        });
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetApplication), new { idOrNumber = application.Id }, application);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Status))
            return BadRequest(new { message = "Status is required." });

        var application = await _db.Applications.FindAsync(id);
        if (application == null)
            return NotFound(new { message = "Application not found" });

        var now = DateTime.UtcNow;
        application.Status = request.Status.Trim();
        application.UpdatedAt = now;

        _db.ApplicationStatusHistories.Add(new ApplicationStatusHistory
        {
            ApplicationId = id,
            Status = application.Status,
            Remarks = request.Remarks ?? "",
            CreatedAt = now
        });

        await _db.SaveChangesAsync();
        return Ok(application);
    }

    [HttpGet("{id}/tracking")]
    public async Task<IActionResult> Tracking(int id)
    {
        var application = await _db.Applications.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (application == null)
            return NotFound(new { message = "Application not found" });

        var history = await _db.ApplicationStatusHistories
            .AsNoTracking()
            .Where(x => x.ApplicationId == id)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();

        return Ok(new
        {
            application.Id,
            application.ApplicationNumber,
            application.ApplicantName,
            application.ApplicantEmail,
            application.ServiceName,
            application.Department,
            application.Status,
            application.CreatedAt,
            application.UpdatedAt,
            history
        });
    }
}

public class StatusRequest
{
    public string Status { get; set; } = "";
    public string? Remarks { get; set; }
}
