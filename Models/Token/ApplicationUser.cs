using Microsoft.AspNetCore.Identity;

namespace ChatWebApi.Models.Token
{
    public class ApplicationUser : IdentityUser
    {
       public int usr_id {get;}
    }
}