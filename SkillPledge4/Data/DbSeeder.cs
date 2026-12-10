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
            await GetOrCreateDemoUserAsync(userManager, "avery.vale@skillpledge.test", demoPassword),
            await GetOrCreateDemoUserAsync(userManager, "milo.fern@skillpledge.test", demoPassword),
            await GetOrCreateDemoUserAsync(userManager, "nia.sol@skillpledge.test", demoPassword),
            await GetOrCreateDemoUserAsync(userManager, "orin.wren@skillpledge.test", demoPassword)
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
                Title = "Echoes of the Marsh: A 2D Game",
                Description = "Design a gentle 2D adventure inspired by wetlands, where players restore habitats and learn about local wildlife.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                Status = ProjectStatus.InProgress,
                Owner = users[0],
                SkillsNeeded = [skills["Web development"], skills["Graphic design"], skills["Mobile development"]]
            },
            new Project
            {
                Title = "Zero-Waste Campus Café",
                Description = "Help a student café cut food waste with seasonal menus, reusable packaging, and a simple plan for surplus ingredients.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(50)),
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                Status = ProjectStatus.Completed,
                Owner = users[1],
                SkillsNeeded = [skills["Marketing"], skills["Financial planning"], skills["Social media"]]
            },
            new Project
            {
                Title = "Student Sound: Campus Music Festival",
                Description = "Bring student bands together for a welcoming, low-impact festival with clear event information and a memorable photo story.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(21)),
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                Owner = users[2],
                SkillsNeeded = [skills["Marketing"], skills["Photography & video"], skills["Social media"], skills["Copywriting"]]
            },
            new Project
            {
                Title = "Slavonia Slow Travel",
                Description = "Create a small tourism startup that connects visitors with local routes, family-run businesses, and cultural experiences in Slavonia.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(60)),
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                Owner = users[3],
                SkillsNeeded = [skills["Business plan"], skills["Marketing"], skills["Photography & video"]]
            },
            new Project
            {
                Title = "Erasmus Language Exchange",
                Description = "Build a friendly app that helps Erasmus students find conversation partners and practice each other's languages.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(14)),
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                Owner = users[0],
                SkillsNeeded = [skills["Mobile development"], skills["UX design"], skills["Copywriting"]]
            },
            new Project
            {
                Title = "FarmGate Local Market",
                Description = "Create an online market where local farmers can share seasonal produce and students can discover nearby food.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                Owner = users[1],
                SkillsNeeded = [skills["Web development"], skills["Financial planning"], skills["Data analysis"], skills["Legal advice"]]
            },
            new Project
            {
                Title = "Between Lectures: Student Life Podcast",
                Description = "Plan a short podcast series about student life, with practical tips, campus stories, and conversations with fellow students.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(42)),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Owner = users[2],
                SkillsNeeded = [skills["Copywriting"], skills["Photography & video"], skills["Social media"]]
            },
            new Project
            {
                Title = "ReThread Sustainable Fashion",
                Description = "Start a student-led clothing swap and repair project that makes second-hand fashion easy, creative, and accessible.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(35)),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Owner = users[3],
                SkillsNeeded = [skills["Business plan"], skills["Graphic design"], skills["Marketing"]]
            }
        };

        dbContext.Projects.AddRange(projects);
        dbContext.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                User = users[1],
                Skill = skills["Web development"],
                Hours = 12,
                Message = "Happy to help build the game page!"
            },
            new Pledge
            {
                Project = projects[0],
                User = users[2],
                Skill = skills["Graphic design"],
                Hours = 8,
                Status = PledgeStatus.Accepted,
                Message = "I can sketch a few character ideas."
            },
            new Pledge
            {
                Project = projects[0],
                User = users[3],
                Skill = skills["Mobile development"],
                Hours = 10,
                Status = PledgeStatus.Accepted,
                Message = "I'd love to help make it work on phones."
            },
            new Pledge
            {
                Project = projects[1],
                User = users[0],
                Skill = skills["Marketing"],
                Hours = 6,
                Message = "I can help spread the word around campus."
            },
            new Pledge
            {
                Project = projects[1],
                User = users[2],
                Skill = skills["Financial planning"],
                Hours = 4,
                Message = "Happy to help work out a simple budget."
            },
            new Pledge
            {
                Project = projects[2],
                User = users[0],
                Skill = skills["Photography & video"],
                Hours = 10,
                Message = "I can capture the bands and best moments."
            },
            new Pledge
            {
                Project = projects[2],
                User = users[3],
                Skill = skills["Social media"],
                Hours = 5,
                Message = "I can help keep festival updates lively."
            },
            new Pledge
            {
                Project = projects[3],
                User = users[1],
                Skill = skills["Business plan"],
                Hours = 8,
                Message = "I can help shape the first business plan."
            },
            new Pledge
            {
                Project = projects[4],
                User = users[2],
                Skill = skills["UX design"],
                Hours = 3,
                Status = PledgeStatus.Accepted,
                Message = "I'd be glad to review the student flow."
            },
            new Pledge
            {
                Project = projects[5],
                User = users[3],
                Skill = skills["Data analysis"],
                Hours = 7,
                Status = PledgeStatus.Pending,
                Message = "I can help organize the produce listings."
            },
            new Pledge
            {
                Project = projects[6],
                User = users[1],
                Skill = skills["Copywriting"],
                Hours = 5,
                Status = PledgeStatus.Pending,
                Message = "I can draft a few opening scripts."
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
