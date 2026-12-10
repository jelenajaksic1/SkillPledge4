using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Data;
using SkillPledge4.Models;

namespace SkillPledge4.Controllers;

public class ProjectsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.Status == ProjectStatus.Open)
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.Owner)
            .Include(item => item.SkillsNeeded)
            .Include(item => item.Pledges)
                .ThenInclude(pledge => pledge.User)
            .Include(item => item.Pledges)
                .ThenInclude(pledge => pledge.Skill)
            .FirstOrDefaultAsync(item => item.Id == id);

        return project is null ? NotFound() : View(project);
    }
}
