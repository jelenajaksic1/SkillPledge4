namespace SkillPledge4.Models;

public static class ProjectRules
{
    // Checks whether the project deadline is before today.
    public static bool IsDeadlinePassed(this Project project) =>
        project.Deadline < DateOnly.FromDateTime(DateTime.Today);

    // Returns the number of calendar days until the deadline.
    public static int DaysLeft(this Project project) =>
        project.Deadline.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;

    // Checks whether the project is open and its deadline has not passed.
    public static bool AcceptsPledges(this Project project) =>
        project.Status == ProjectStatus.Open && !project.IsDeadlinePassed();

    // Checks whether an accepted pledge covers the specified skill.
    public static bool IsSkillCovered(this Project project, int skillId) =>
        project.Pledges.Any(pledge =>
            pledge.SkillId == skillId && pledge.Status == PledgeStatus.Accepted);

    // Counts needed skills covered by accepted pledges.
    public static int SkillsCoveredCount(this Project project) =>
        project.SkillsNeeded.Count(skill => project.IsSkillCovered(skill.Id));

    // Returns the rounded percentage of needed skills that are covered.
    public static int SkillsCoveredPercent(this Project project) =>
        project.SkillsNeeded.Count == 0
            ? 0
            : (int)Math.Round(project.SkillsCoveredCount() * 100.0 / project.SkillsNeeded.Count);

    // Sums the hours offered by accepted pledges.
    public static int TotalHours(this Project project) =>
        project.Pledges
            .Where(pledge => pledge.Status == PledgeStatus.Accepted)
            .Sum(pledge => pledge.Hours);
}
