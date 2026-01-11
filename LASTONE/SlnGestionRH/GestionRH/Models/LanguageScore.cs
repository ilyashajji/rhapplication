namespace SlnGestionRH.Models;

/// <summary>
/// Score détaillé pour un langage donné.
/// </summary>
public class LanguageScore
{
    public string Language { get; set; } = string.Empty;

    public int Correct { get; set; }

    public int Total { get; set; }

    public double Percentage => Total == 0 ? 0 : (double)Correct / Total * 100.0;
}


