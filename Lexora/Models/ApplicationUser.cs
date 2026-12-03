
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Lexora.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(80)]
    public string? DisplayName { get; set; }
}
