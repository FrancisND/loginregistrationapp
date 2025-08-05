using Microsoft.AspNetCore.Identity;

namespace Login_RegistrationWebApp.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
