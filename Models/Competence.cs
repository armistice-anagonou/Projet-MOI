namespace Moi.Models;

public enum Niveau
{
    Debutant = 1,
    Intermediaire = 2,
    Avance = 3,
    Expert = 4
}

public record Competence(string Nom, string Icone, Niveau Niveau)
{
    public string NomNiveau => Niveau switch
    {
        Niveau.Debutant => "Debutant",
        Niveau.Intermediaire => "Intermédiaire",
        Niveau.Avance => "Avancé",
        Niveau.Expert => "Expert",
        _=> ""
    };
}