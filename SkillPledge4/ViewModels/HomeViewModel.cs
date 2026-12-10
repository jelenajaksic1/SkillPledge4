using SkillPledge4.Models;

namespace SkillPledge4.ViewModels;

public record TopHelper(string Name, int Hours, int Projects);

public class HomeViewModel
{
    public int OpenProjects { get; init; }

    public int PledgeCount { get; init; }

    public int HoursPledged { get; init; }

    public int SkillsCovered { get; init; }

    public IReadOnlyList<Project> NewestProjects { get; init; } = [];

    public List<TopHelper> TopHelpers { get; init; } = [];
}
