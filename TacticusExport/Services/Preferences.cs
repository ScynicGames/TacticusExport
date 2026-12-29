using System;
using System.IO;

namespace TacticusExport.Services;

/// <summary>Petits choix mémorisés entre les ouvertures, un fichier texte par choix.</summary>
public static class Preferences
{
    private static readonly string Dossier = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TacticusExport");

    /// <summary>Chaîne vide si rien n'est mémorisé ou si le fichier est illisible.</summary>
    public static string Lire(string fichier)
    {
        try
        {
            string chemin = Path.Combine(Dossier, fichier);
            return File.Exists(chemin) ? File.ReadAllText(chemin).Trim() : "";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "";
        }
    }

    public static void Enregistrer(string fichier, string valeur)
    {
        try
        {
            Directory.CreateDirectory(Dossier);
            File.WriteAllText(Path.Combine(Dossier, fichier), valeur);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Pas grave : le choix reste appliqué jusqu'à la fermeture
        }
    }
}
