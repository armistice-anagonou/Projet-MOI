namespace Moi.Models;

public record ErreurViewModel(
    int Code, 
    string Titre, 
    string Message,
    string Image,
    string TexteAlternatif);