using Microsoft.AspNetCore.Mvc;

namespace Moi.Controllers;

[Route("projets")]
public class ProjetsController : ControleurAvecMaintenance
{
    public ProjetsController(IConfiguration config) : base(config)
    {
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        if (EstEnMaintenance("Projets"))
            return PageMaintenance();

        return View();
    }
}