using Microsoft.AspNetCore.Identity;
namespace Domain.Entities
{
    public class AppRole : IdentityRole
    {
        public string Description { get; set; } = string.Empty;
    }
}