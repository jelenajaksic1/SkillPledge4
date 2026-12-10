using SkillPledge4.Models;

namespace SkillPledge4.ViewModels;

public class HomeViewModel
{
    public int OpenProjectCount { get; init; }

    public int PledgeCount { get; init; }

    public int TotalHoursPledged { get; init; }

    public int SkillsCoveredCount { get; init; }

    public IReadOnlyList<Project> NewestOpenProjects { get; init; } = [];
}
