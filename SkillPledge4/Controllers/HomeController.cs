using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Data;
using SkillPledge4.Models;
using SkillPledge4.ViewModels;
using System.Diagnostics;

namespace SkillPledge4.Controllers
{
    public class HomeController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var topHelpers = await context.Pledges
                .AsNoTracking()
                .Where(pledge => pledge.Status == PledgeStatus.Accepted)
                .GroupBy(pledge => pledge.UserId)
                .Select(group => new
                {
                    UserId = group.Key,
                    Hours = group.Sum(pledge => pledge.Hours),
                    Projects = group.Select(pledge => pledge.ProjectId).Distinct().Count()
                })
                .Join(
                    context.Users.AsNoTracking(),
                    totals => totals.UserId,
                    user => user.Id,
                    (totals, user) => new { User = user, totals.Hours, totals.Projects })
                .OrderByDescending(helper => helper.Hours)
                .ThenBy(helper => helper.User.Email == null
                    ? "A student"
                    : helper.User.Email.IndexOf("@") > 0
                        ? helper.User.Email.Substring(0, helper.User.Email.IndexOf("@"))
                        : "A student")
                .Take(5)
                .ToListAsync();

            var acceptedPledges = context.Pledges
                .AsNoTracking()
                .Where(pledge => pledge.Status == PledgeStatus.Accepted);

            var viewModel = new HomeViewModel
            {
                OpenProjects = await context.Projects
                    .AsNoTracking()
                    .CountAsync(project => project.Status == ProjectStatus.Open),
                PledgeCount = await acceptedPledges.CountAsync(),
                HoursPledged = await acceptedPledges
                    .SumAsync(pledge => (int?)pledge.Hours) ?? 0,
                SkillsCovered = await acceptedPledges
                    .Select(pledge => new { pledge.ProjectId, pledge.SkillId })
                    .Distinct()
                    .CountAsync(),
                NewestProjects = await context.Projects
                    .AsNoTracking()
                    .Where(project => project.Status == ProjectStatus.Open)
                    .OrderByDescending(project => project.CreatedAt)
                    .Take(3)
                    .Include(project => project.SkillsNeeded)
                    .Include(project => project.Pledges)
                    .ToListAsync(),
                TopHelpers = topHelpers
                    .Select(helper => new TopHelper(helper.User.PublicName(), helper.Hours, helper.Projects))
                    .ToList()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Route("Home/StatusCode/{code:int}")]
        public IActionResult StatusCodePage(int code)
        {
            var originalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
            var isProjectEditDenied = code == StatusCodes.Status403Forbidden
                && originalPath is not null
                && new PathString(originalPath).StartsWithSegments(
                    "/Projects/Edit",
                    StringComparison.OrdinalIgnoreCase);

            Response.StatusCode = code;
            ViewData["StatusCode"] = code;
            ViewData["IsProjectEditDenied"] = isProjectEditDenied;
            ViewData["Title"] = isProjectEditDenied
                ? "Access denied"
                : code == StatusCodes.Status404NotFound
                    ? "Page not found"
                    : "Something went wrong";

            return View("StatusCode");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
