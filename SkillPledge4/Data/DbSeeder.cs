using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge4.Models;

namespace SkillPledge4.Data;

public static class DbSeeder
{
    private static readonly string[] SkillNames =
    [
        "Marketing",
        "Business plan",
        "Graphic design",
        "UX design",
        "Web development",
        "Mobile development",
        "Data analysis",
        "Financial planning",
        "Legal advice",
        "Social media",
        "Photography & video",
        "Copywriting"
    ];

    public static async Task SeedAsync(IServiceProvider services, string? demoPassword)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        await dbContext.Database.MigrateAsync();

        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            throw new InvalidOperationException(
                "Set the DemoUsers:Password user secret before starting the app in Development.");
        }

        var users = new[]
        {
            await GetOrCreateDemoUserAsync(userManager, "alex.student@example.com", demoPassword),
            await GetOrCreateDemoUserAsync(userManager, "sam.student@example.com", demoPassword)
        };

        if (await dbContext.Projects.AnyAsync())
        {
            return;
        }

        var skills = await dbContext.Skills.ToDictionaryAsync(skill => skill.Name);
        foreach (var name in SkillNames)
        {
            if (!skills.ContainsKey(name))
            {
                var skill = new Skill { Name = name };
                dbContext.Skills.Add(skill);
                skills.Add(name, skill);
            }
        }

        await dbContext.SaveChangesAsync();

        var projects = new[]
        {
            new Project
            {
                Title = "Community Garden Exchange",
                Description = "Create a shared garden where students can grow seasonal produce, exchange seeds, and learn practical urban agriculture.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(60)),
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                Owner = users[0],
                SkillsNeeded = [skills["Marketing"], skills["Photography & video"]]
            },
            new Project
            {
                Title = "Accessible Campus Route Map",
                Description = "Build a student-maintained map of step-free routes, accessible entrances, and quiet study spaces across campus.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(45)),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Owner = users[1],
                SkillsNeeded = [skills["UX design"], skills["Data analysis"]]
            },
            new Project
            {
                Title = "Student Food Lab",
                Description = "Develop affordable, nutritious recipes with local ingredients and share them through workshops with the campus community.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(75)),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Owner = users[0],
                SkillsNeeded = [skills["Financial planning"], skills["Social media"]]
            },
            new Project
            {
                Title = "Open-Source Study Buddy",
                Description = "Create a lightweight study-planning tool that helps students form peer groups and keep track of shared learning goals.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
                Owner = users[1],
                SkillsNeeded = [skills["Web development"], skills["Graphic design"]]
            }
        };

        dbContext.Projects.AddRange(projects);
        dbContext.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                User = users[1],
                Skill = skills["Photography & video"],
                Hours = 8,
                Status = PledgeStatus.Accepted,
                Message = "I can photograph the garden and document the first harvest."
            },
            new Pledge
            {
                Project = projects[1],
                User = users[0],
                Skill = skills["UX design"],
                Hours = 12,
                Status = PledgeStatus.Accepted,
                Message = "I can help test the route map with students and improve the layout."
            },
            new Pledge
            {
                Project = projects[0],
                User = users[1],
                Skill = skills["Marketing"],
                Hours = 4,
                Status = PledgeStatus.Pending,
                Message = "I can help promote the garden exchange."
            },
            new Pledge
            {
                Project = projects[2],
                User = users[1],
                Skill = skills["Social media"],
                Hours = 6,
                Status = PledgeStatus.Pending,
                Message = "I can share updates from the food lab."
            },
            new Pledge
            {
                Project = projects[3],
                User = users[0],
                Skill = skills["Web development"],
                Hours = 10,
                Status = PledgeStatus.Pending,
                Message = "I can help build the study-planning tool."
            });

        await dbContext.SaveChangesAsync();
    }

    private static async Task<IdentityUser> GetOrCreateDemoUserAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            EnsureSucceeded(createResult);
            return user;
        }

        if (!await userManager.HasPasswordAsync(user))
        {
            var passwordResult = await userManager.AddPasswordAsync(user, password);
            EnsureSucceeded(passwordResult);
        }

        return user;
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not create or update a demo user: {errors}");
        }
    }
}
