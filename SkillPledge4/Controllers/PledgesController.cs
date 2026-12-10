using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Data;
using SkillPledge4.Models;
using SkillPledge4.ViewModels;

namespace SkillPledge4.Controllers;

[Authorize]
public class PledgesController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Create(int? projectId)
    {
        if (projectId is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.SkillsNeeded)
            .FirstOrDefaultAsync(item => item.Id == projectId);

        if (project is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var viewModel = new PledgeFormViewModel
        {
            ProjectId = project.Id,
            ProjectTitle = project.Title
        };

        var error = ValidatePledge(project, userId, viewModel.SkillId, viewModel.Hours);
        if (error is not null)
        {
            ModelState.AddModelError(string.Empty, error);
        }

        PopulateSkillOptions(viewModel, project);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PledgeFormViewModel viewModel)
    {
        var project = await dbContext.Projects
            .Include(item => item.SkillsNeeded)
            .Include(item => item.Pledges)
            .FirstOrDefaultAsync(item => item.Id == viewModel.ProjectId);

        if (project is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        viewModel.ProjectId = project.Id;
        viewModel.ProjectTitle = project.Title;

        var error = ValidatePledge(project, userId, viewModel.SkillId, viewModel.Hours);
        if (error is not null)
        {
            var errorKey = error switch
            {
                "Offer between 1 and 200 hours" => nameof(viewModel.Hours),
                "This project does not need that skill" => nameof(viewModel.SkillId),
                "You already offer this skill to this project" => nameof(viewModel.SkillId),
                _ => string.Empty
            };

            var alreadyAdded = ModelState.Values
                .SelectMany(state => state.Errors)
                .Any(modelError => modelError.ErrorMessage == error);

            if (!alreadyAdded)
            {
                ModelState.AddModelError(errorKey, error);
            }
        }

        if (!ModelState.IsValid)
        {
            PopulateSkillOptions(viewModel, project);
            return View(viewModel);
        }

        var pledge = new Pledge
        {
            ProjectId = project.Id,
            UserId = userId,
            SkillId = viewModel.SkillId!.Value,
            Status = PledgeStatus.Pending,
            Hours = viewModel.Hours,
            Message = viewModel.Message
        };

        dbContext.Pledges.Add(pledge);
        await dbContext.SaveChangesAsync();

        return RedirectToAction("Details", "Projects", new { id = project.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int id)
    {
        var pledge = await dbContext.Pledges
            .Include(item => item.Project)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (pledge is null)
        {
            return NotFound();
        }

        if (pledge.Project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (pledge.Status != PledgeStatus.Pending)
        {
            return BadRequest();
        }

        pledge.Status = PledgeStatus.Accepted;
        await dbContext.SaveChangesAsync();

        TempData["Message"] = "Pledge accepted.";
        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decline(int id)
    {
        var pledge = await dbContext.Pledges
            .Include(item => item.Project)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (pledge is null)
        {
            return NotFound();
        }

        if (pledge.Project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (pledge.Status != PledgeStatus.Pending)
        {
            return BadRequest();
        }

        pledge.Status = PledgeStatus.Declined;
        await dbContext.SaveChangesAsync();

        TempData["Message"] = "Pledge declined.";
        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id)
    {
        var pledge = await dbContext.Pledges
            .FirstOrDefaultAsync(item => item.Id == id);

        if (pledge is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        if (pledge.UserId != userId)
        {
            return Forbid();
        }

        dbContext.Pledges.Remove(pledge);
        await dbContext.SaveChangesAsync();

        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    private static string? ValidatePledge(Project project, string userId, int? skillId, int hours)
    {
        if (project.OwnerId == userId)
        {
            return "You cannot pledge to your own project";
        }

        if (!project.AcceptsPledges())
        {
            return project.IsDeadlinePassed()
                ? "The deadline has passed"
                : "This project is not open for pledges";
        }

        if (hours is < 1 or > 200)
        {
            return "Offer between 1 and 200 hours";
        }

        if (skillId.HasValue && project.SkillsNeeded.All(skill => skill.Id != skillId.Value))
        {
            return "This project does not need that skill";
        }

        if (skillId.HasValue && project.Pledges.Any(pledge =>
            pledge.UserId == userId
            && pledge.SkillId == skillId.Value
            && pledge.Status != PledgeStatus.Declined))
        {
            return "You already offer this skill to this project";
        }

        return null;
    }

    private static void PopulateSkillOptions(PledgeFormViewModel viewModel, Project project)
    {
        viewModel.SkillOptions = project.SkillsNeeded
            .OrderBy(skill => skill.Name)
            .Select(skill => new SelectListItem(skill.Name, skill.Id.ToString()))
            .ToList();
    }
}
