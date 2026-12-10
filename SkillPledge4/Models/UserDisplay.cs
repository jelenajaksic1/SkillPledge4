using Microsoft.AspNetCore.Identity;

namespace SkillPledge4.Models;

public static class UserDisplay
{
    // Expose only the part of an email address before the at sign.
    public static string PublicName(this IdentityUser? user)
    {
        var email = user?.Email;
        if (string.IsNullOrWhiteSpace(email))
        {
            return "A student";
        }

        var atIndex = email.IndexOf('@');
        return atIndex > 0 ? email[..atIndex] : "A student";
    }
}
