using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Data;
using SkillPledge4.Models;
using SkillPledge4.ViewModels;

namespace SkillPledge4.Controllers;

public class ProjectsController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index(string? search, int? skillId, string? sort)
    {
        search = search?.Trim();
        sort = sort?.Trim().ToLowerInvariant();
        if (sort is not ("newest" or "deadline" or "popular"))
        {
            sort = "newest";
        }

        IQueryable<Project> query = dbContext.Projects
            .AsNoTracking()
            .Where(project => project.Status == ProjectStatus.Open);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(project =>
                project.Title.Contains(search) || project.Description.Contains(search));
        }

        if (skillId.HasValue)
        {
            query = query.Where(project =>
                project.SkillsNeeded.Any(skill => skill.Id == skillId.Value));
        }

        query = sort switch
        {
            "deadline" => query.OrderBy(project => project.Deadline)
                .ThenByDescending(project => project.CreatedAt),
            "popular" => query.OrderByDescending(project => project.Pledges.Count)
                .ThenByDescending(project => project.CreatedAt),
            _ => query.OrderByDescending(project => project.CreatedAt)
        };

        var projects = await query
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .Include(project => project.Pledges)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Sort = sort;
        ViewBag.Skills = new SelectList(
            await dbContext.Skills
                .AsNoTracking()
                .OrderBy(skill => skill.Name)
                .ToListAsync(),
            nameof(Skill.Id),
            nameof(Skill.Name),
            skillId);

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

        if (project is null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        var isOwner = currentUserId is not null && project.OwnerId == currentUserId;
        var hasPledged = currentUserId is not null
            && project.Pledges.Any(pledge => pledge.UserId == currentUserId);

        ViewData["CurrentUserId"] = currentUserId;
        ViewData["IsOwner"] = isOwner;
        ViewData["HasPledged"] = hasPledged;

        return View(project);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.Pledges)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!await IsOwner(project))
        {
            return Forbid();
        }

        return View(project);
    }

    [Authorize]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await dbContext.Projects
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!await IsOwner(project))
        {
            return Forbid();
        }

        dbContext.Projects.Remove(project);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new ProjectFormViewModel();
        await PopulateAvailableSkillsAsync(viewModel);

        return View(viewModel);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel viewModel)
    {
        if (viewModel.Deadline is { } deadline && deadline.Date <= DateTime.Today)
        {
            ModelState.AddModelError(nameof(viewModel.Deadline), "The deadline must be in the future");
        }

        if (viewModel.SelectedSkillIds.Count == 0)
        {
            ModelState.AddModelError(nameof(viewModel.SelectedSkillIds), "Choose at least one skill");
        }

        if (!ModelState.IsValid)
        {
            await PopulateAvailableSkillsAsync(viewModel);
            return View(viewModel);
        }

        var skills = await dbContext.Skills
            .Where(skill => viewModel.SelectedSkillIds.Contains(skill.Id))
            .ToListAsync();

        if (skills.Count == 0)
        {
            ModelState.AddModelError(nameof(viewModel.SelectedSkillIds), "Choose at least one skill");
            await PopulateAvailableSkillsAsync(viewModel);
            return View(viewModel);
        }

        var owner = await userManager.GetUserAsync(User);
        if (owner is null)
        {
            return Challenge();
        }

        var project = new Project
        {
            Title = viewModel.Title,
            Description = viewModel.Description,
            Deadline = DateOnly.FromDateTime(viewModel.Deadline!.Value),
            Status = ProjectStatus.Open,
            OwnerId = owner.Id,
            SkillsNeeded = skills
        };

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.SkillsNeeded)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!await IsOwner(project))
        {
            return Forbid();
        }

        var viewModel = new ProjectFormViewModel
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            Deadline = project.Deadline.ToDateTime(TimeOnly.MinValue),
            Status = project.Status,
            SelectedSkillIds = project.SkillsNeeded.Select(skill => skill.Id).ToList()
        };
        await PopulateAvailableSkillsAsync(viewModel);
        ViewData["ShowStatus"] = true;

        return View(viewModel);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel viewModel)
    {
        var project = await dbContext.Projects
            .Include(item => item.SkillsNeeded)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!await IsOwner(project))
        {
            return Forbid();
        }

        if (viewModel.Deadline is { } deadline
            && DateOnly.FromDateTime(deadline) != project.Deadline
            && deadline.Date <= DateTime.Today)
        {
            ModelState.AddModelError(nameof(viewModel.Deadline), "A changed deadline must be in the future");
        }

        if (viewModel.SelectedSkillIds.Count == 0)
        {
            ModelState.AddModelError(nameof(viewModel.SelectedSkillIds), "Choose at least one skill");
        }

        if (!Enum.IsDefined(viewModel.Status))
        {
            ModelState.AddModelError(nameof(viewModel.Status), "Choose a valid project status");
        }

        if (!ModelState.IsValid)
        {
            await PopulateAvailableSkillsAsync(viewModel);
            ViewData["ShowStatus"] = true;
            return View(viewModel);
        }

        var selectedSkillIds = viewModel.SelectedSkillIds.Distinct().ToList();
        var skills = await dbContext.Skills
            .Where(skill => selectedSkillIds.Contains(skill.Id))
            .ToListAsync();

        if (skills.Count != selectedSkillIds.Count)
        {
            ModelState.AddModelError(nameof(viewModel.SelectedSkillIds), "Choose valid skills");
            await PopulateAvailableSkillsAsync(viewModel);
            ViewData["ShowStatus"] = true;
            return View(viewModel);
        }

        project.Title = viewModel.Title;
        project.Description = viewModel.Description;
        project.Deadline = DateOnly.FromDateTime(viewModel.Deadline!.Value);
        project.Status = viewModel.Status;
        project.SkillsNeeded.Clear();
        project.SkillsNeeded.AddRange(skills);

        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    private async Task<bool> IsOwner(Project project)
    {
        var user = await userManager.GetUserAsync(User);
        return user is not null && user.Id == project.OwnerId;
    }

    private async Task PopulateAvailableSkillsAsync(ProjectFormViewModel viewModel)
    {
        viewModel.AvailableSkills = await dbContext.Skills
            .AsNoTracking()
            .OrderBy(skill => skill.Name)
            .Select(skill => new SelectListItem(skill.Name, skill.Id.ToString()))
            .ToListAsync();
    }
}
