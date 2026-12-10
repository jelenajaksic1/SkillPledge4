using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SkillPledge4.ViewModels;

public class PledgeFormViewModel
{
    public int ProjectId { get; set; }

    public string ProjectTitle { get; set; } = string.Empty;

    [Required]
    public int? SkillId { get; set; }

    [Range(1, 200, ErrorMessage = "Offer between 1 and 200 hours")]
    public int Hours { get; set; } = 5;

    [StringLength(500)]
    public string? Message { get; set; }

    [ValidateNever]
    public List<SelectListItem> SkillOptions { get; set; } = [];
}
