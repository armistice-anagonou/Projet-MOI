using Moi.Models;

namespace Moi.Data;

public static class ListeCompetences
{
    // Pour ajouter une compétence :
    // 1. déposer son icône (nom en minuscules) dans wwwroot/img/competences/
    // 2. ajouter une ligne ci-dessous.
    public static readonly IReadOnlyList<Competence> Toutes =
    [
        new("C#", "csharp", Niveau.Avance),
        new(".NET", "dotnet", Niveau.Avance),
        new("ASP.NET Core", "aspnet", Niveau.Avance),
        new("Entity Framework Core", "efcore", Niveau.Intermediaire),
        new("LINQ", "linq", Niveau.Avance),
        new("APIs REST", "rest", Niveau.Avance),
        new("SQL", "sql", Niveau.Intermediaire),
        new("Git", "git", Niveau.Intermediaire),
        new("Docker", "docker", Niveau.Debutant),
        new("HTML", "html", Niveau.Intermediaire),
        new("CSS", "css", Niveau.Intermediaire),
        new("JavaScript", "javascript", Niveau.Intermediaire)
    ];
}