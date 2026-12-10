using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Data;
using SkillPledge4.Models;
using SkillPledge4.ViewModels;
using System.Diagnostics;

namespace SkillPledge4.Controllers
{
    public class HomeController(ApplicationDbContext dbContext) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                OpenProjectCount = await dbContext.Projects
                    .AsNoTracking()
                    .CountAsync(project => project.Status == ProjectStatus.Open),
                PledgeCount = await dbContext.Pledges
                    .AsNoTracking()
                    .CountAsync(),
                TotalHoursPledged = await dbContext.Pledges
                    .AsNoTracking()
                    .SumAsync(pledge => (int?)pledge.Hours) ?? 0,
                SkillsCoveredCount = await dbContext.Pledges
                    .AsNoTracking()
                    .Select(pledge => pledge.SkillId)
                    .Distinct()
                    .CountAsync(),
                NewestOpenProjects = await dbContext.Projects
                    .AsNoTracking()
                    .Where(project => project.Status == ProjectStatus.Open)
                    .OrderByDescending(project => project.CreatedAt)
                    .Take(3)
                    .Include(project => project.SkillsNeeded)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
