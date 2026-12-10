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

        var isOwnProfile = userManager.GetUserId(User) == user.Id;
        var pledgesQuery = dbContext.Pledges
            .AsNoTracking()
            .Where(pledge => pledge.UserId == id);

        if (!isOwnProfile)
        {
            pledgesQuery = pledgesQuery.Where(pledge => pledge.Status == PledgeStatus.Accepted);
        }

        var pledges = await pledgesQuery
            .Include(pledge => pledge.Skill)
            .Include(pledge => pledge.Project)
            .OrderByDescending(pledge => pledge.CreatedAt)
            .ToListAsync();

        var acceptedPledges = pledges
            .Where(pledge => pledge.Status == PledgeStatus.Accepted)
            .ToList();

        var ownedProjects = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.OwnerId == id)
            .OrderBy(project => project.Title)
            .ToListAsync();

        var backedProjects = acceptedPledges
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
            Skills = acceptedPledges
                .GroupBy(pledge => pledge.SkillId)
                .Select(group => group.First().Skill.Name)
                .OrderBy(name => name)
                .ToList(),
            TotalHours = acceptedPledges.Sum(pledge => pledge.Hours),
            BackedProjects = backedProjects,
            OwnedProjects = ownedProjects
                .Select(project => new ProfileOwnedProjectViewModel(project.Id, project.Title, project.Status))
                .ToList(),
            MyPledges = isOwnProfile
                ? pledges.Select(pledge => new ProfilePledgeViewModel(
                    pledge.ProjectId,
                    pledge.Project.Title,
                    pledge.Skill.Name,
                    pledge.Hours,
                    pledge.Status)).ToList()
                : [],
            IsOwnProfile = isOwnProfile
        };

        return View(viewModel);
    }
}
