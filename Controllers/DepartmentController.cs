using E_Hakk_Backend.Data;
using E_Hakk_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Hakk_Backend.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetDepartments()
    {
        return Ok(await _db.Departments
            .Where(x => x.IsActive)
            .ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> AddDepartment(Department department)
    {
        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        return Ok(department);
    }
}