using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Moi.Data;
using Moi.Models;

namespace Moi.Controllers;

[Route("contact")]
public class ContactController : Controller
{
    private readonly AppDbContext _db;

    public ContactController (AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new ContactFormulaire());
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactFormulaire formulaire)
    {
        // Un humain ne voit jamais ce champ. S'il est rempli, c'est un robot : 
        // On fait semblant que tout va bien, sans rien enregistrer.
        if (!string.IsNullOrWhiteSpace(formulaire.Piege))
        {
            TempData["Succes"] = true;
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(formulaire);
        }

        _db.Messages.Add(new MessageContact
        {
            Nom = formulaire.Nom.Trim(),
            Email = formulaire.Email.Trim(),
            Contenu = formulaire.Message.Trim(),
            DateEnvoi = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        
        TempData["Succes"] = true;
        return RedirectToAction(nameof(Index));
    }
}