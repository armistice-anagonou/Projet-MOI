using Microsoft.AspNetCore.Mvc;

namespace Moi.Controllers;

public class HomeController : Controller
{
    public IActionResult index()
    {
        return View();
    }

    public IActionResult Test() => throw new Exception("Test");


    
}