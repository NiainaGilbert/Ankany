using Microsoft.AspNetCore.Identity;
namespace Ankany.Shared.Models
{
    public enum EntantQue
    {
        Admin,
        User
    }
    public class Utilisateur : IdentityUser<int>
    {
        public EntantQue Role {get; set;}

        public bool CompteActif {get; set;}

        public DateTime DateCreation {get; set;}

    }
}