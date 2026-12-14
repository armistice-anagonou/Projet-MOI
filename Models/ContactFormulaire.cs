using System.ComponentModel.DataAnnotations;

namespace Moi.Models;

public class ContactFormulaire
{
    [Required(ErrorMessage = "Merci d'indiquer votre nom.")]
    [StringLength(100, ErrorMessage = "Votre nom est trop long (100 caractères maximum)")]
    public string Nom { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Merci d'indiquer votre adresse email .")]
    [EmailAddress(ErrorMessage = "Cette adresse email n'est pas valide")]
    [StringLength(200, ErrorMessage = "Cette adresse email est trop longue")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Merci d'écrire votre message")]
    [StringLength(2000, MinimumLength =10, ErrorMessage = "Votre message doit contenir entre 10 et 2000 caractères.")]
    public string Message { get; set; } = string.Empty;

    //Champ piège : invisible pour un humain, rempli par les robots.
    public string? Piege { get; set; }
}