using Microsoft.AspNetCore.Mvc;

namespace Moi.Controllers;

[Route("blog")]
public class BlogController : ControleurAvecMaintenance
{
    public BlogController(IConfiguration config) : base(config)
    {
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        if (EstEnMaintenance("Blog"))
            return PageMaintenance();

        return View();
    }
}