using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace eCampus.web.Models.EAcademie
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string? Nom { get; set; }

        [PersonalData]
        public string? Prenom { get; set; }

        // true tant que l'utilisateur n'a pas remplacé le mot de passe temporaire
        // reçu à la création de son compte par l'administrateur.
        public bool DoitChangerMotDePasse { get; set; }
    }
}