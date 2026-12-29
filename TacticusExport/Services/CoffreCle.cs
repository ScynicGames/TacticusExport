using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TacticusExport.Services;

/// <summary>
/// Mémorise la clé API, chiffrée par Windows (DPAPI) pour la session de l'utilisateur :
/// le fichier est illisible depuis un autre compte ou un autre PC.
/// </summary>
public static class CoffreCle
{
    private static readonly string Fichier = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TacticusExport", "cle.dat");

    /// <summary>Vrai même si le fichier est illisible : il doit pouvoir être effacé.</summary>
    public static bool Existe => File.Exists(Fichier);

    public static string? Lire()
    {
        try
        {
            if (!File.Exists(Fichier)) return null;
            byte[] clair = ProtectedData.Unprotect(File.ReadAllBytes(Fichier), null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(clair);
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException)
        {
            return null; // clé illisible : l'utilisateur la saisira de nouveau
        }
    }

    public static void Enregistrer(string cle)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Fichier)!);
        File.WriteAllBytes(Fichier,
            ProtectedData.Protect(Encoding.UTF8.GetBytes(cle), null, DataProtectionScope.CurrentUser));
    }

    public static void Effacer()
    {
        if (File.Exists(Fichier)) File.Delete(Fichier);
    }
}
