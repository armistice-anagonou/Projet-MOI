using Microsoft.AspNetCore.Mvc;
using Moi.Models;

namespace Moi.Controllers;

public abstract class ControleurAvecMaintenance : Controller
{
    private readonly IConfiguration _config;

    protected ControleurAvecMaintenance(IConfiguration config)
    {
        _config = config;
    }

    //Lit "Maintenance:Blog" ou Mainteance:Projets". si Absent, par défaut c'est false.
    protected bool EstEnMaintenance(string section)
    {
        return _config.GetValue<bool>($"Maintenance:{section}");
    }

    protected IActionResult PageMaintenance()
    {
        Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        var modele = new ErreurViewModel(
            503,
            "Oups, cette page est en maintenance",
            "Je m'en occupe. Revenez très bientôt, ou reprenons depuis le début.",
            "maintenance.jpg",
            "Un petit personnage vert en casque jaune, tenant une clé à molette"
        );

        return View("~/Views/Erreur/Index.cshtml", modele);
    }
}