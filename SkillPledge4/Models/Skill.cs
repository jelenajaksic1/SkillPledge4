using System.ComponentModel.DataAnnotations;

namespace SkillPledge4.Models;

public class Skill
{
    public int Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    public List<Project> Projects { get; set; } = [];
}
