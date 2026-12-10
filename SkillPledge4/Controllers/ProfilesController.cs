using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Data;
using SkillPledge4.Models;
using SkillPledge4.ViewModels;

namespace SkillPledge4.Controllers;

[AllowAnonymous]
public class ProfilesController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (user is null)
        {
            return NotFound();
        }

        var pledges = await dbContext.Pledges
            .AsNoTracking()
            .Where(pledge => pledge.UserId == id && pledge.Status == PledgeStatus.Accepted)
            .Include(pledge => pledge.Skill)
            .Include(pledge => pledge.Project)
            .ToListAsync();

        var ownedProjects = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.OwnerId == id)
            .OrderBy(project => project.Title)
            .ToListAsync();

        var backedProjects = pledges
            .GroupBy(pledge => pledge.ProjectId)
            .OrderBy(group => group.First().Project.Title)
            .Select(group => new ProfileBackedProjectViewModel(
                group.Key,
                group.First().Project.Title,
                group.OrderBy(pledge => pledge.Skill.Name)
                    .Select(pledge => new ProfileOfferViewModel(pledge.Skill.Name, pledge.Hours))
                    .ToList()))
            .ToList();

        var viewModel = new ProfileViewModel
        {
            Name = user.PublicName(),
            Skills = pledges
                .GroupBy(pledge => pledge.SkillId)
                .Select(group => group.First().Skill.Name)
                .OrderBy(name => name)
                .ToList(),
            TotalHours = pledges.Sum(pledge => pledge.Hours),
            BackedProjects = backedProjects,
            OwnedProjects = ownedProjects
                .Select(project => new ProfileOwnedProjectViewModel(project.Id, project.Title, project.Status))
                .ToList(),
            IsOwnProfile = userManager.GetUserId(User) == user.Id
        };

        return View(viewModel);
    }
}
