using Microsoft.AspNetCore.Mvc;
using Moi.Data;

namespace Moi.Controllers;

[Route("a-propos")]
public class AProposController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return View(ListeCompetences.Toutes);
    }
}