namespace Moi.Models;

public class MessageContact
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contenu { get; set; } = string.Empty;
    public DateTime DateEnvoi { get; set; }
}