using SkillPledge4.Models;

namespace SkillPledge4.ViewModels;

public class ProfileViewModel
{
    public string Name { get; init; } = string.Empty;

    public List<string> Skills { get; init; } = [];

    public int TotalHours { get; init; }

    public List<ProfileBackedProjectViewModel> BackedProjects { get; init; } = [];

    public List<ProfileOwnedProjectViewModel> OwnedProjects { get; init; } = [];

    public List<ProfilePledgeViewModel> MyPledges { get; init; } = [];

    public bool IsOwnProfile { get; init; }
}

public record ProfileBackedProjectViewModel(
    int ProjectId,
    string Title,
    List<ProfileOfferViewModel> Offers);

public record ProfileOfferViewModel(string SkillName, int Hours);

public record ProfileOwnedProjectViewModel(int ProjectId, string Title, ProjectStatus Status);

public record ProfilePledgeViewModel(
    int ProjectId,
    string ProjectTitle,
    string SkillName,
    int Hours,
    PledgeStatus Status);
