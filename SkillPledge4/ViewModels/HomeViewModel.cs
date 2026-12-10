namespace SkillPledge4.ViewModels;

public record TopHelper(string Name, int Hours, int Projects);

public class HomeViewModel
{
    public List<TopHelper> TopHelpers { get; init; } = [];
}
