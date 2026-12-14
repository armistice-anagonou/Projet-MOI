using Microsoft.AspNetCore.Mvc;
using Moi.Models;

namespace Moi.Controllers;

public class ErreurController : Controller
{
    [Route("erreur/{code:int}")]
    public IActionResult Index(int code)
    {
        var codeHttp = code is >= 400 and <= 599? code : 500;
        var modele = codeHttp == 404
            ? new ErreurViewModel(
                404,
                "Oups, cette page s'est perdue",
                "La page que vous cherchez n'existe pas ou a été déplacée. Reprenons depuis le début.",
                "erreur-404.jpg",
                "Un petit personnage vert tenant une loupe, avec une étiquette 404")
            : new ErreurViewModel(
                codeHttp, 
                "Oups, un petit souci technique", 
                "Ce n'est pas de votre faute. Réessayez dans un instant, ou revenez à l'acceuil.",
                "erreur-500.jpg",
                "un petit personnage vert étourdi tenant une clé, avec une étiquette 500");

        Response.StatusCode = codeHttp;
        return View(modele);
    }
}