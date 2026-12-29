using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace TacticusExport.Services;

/// <summary>Change les couleurs de l'application et mémorise le style choisi.</summary>
public static class StyleFenetre
{
    /// <summary>Chaque nom correspond à un fichier Styles\(nom).xaml. Le premier est le style par défaut.</summary>
    public static readonly string[] Noms = { "Imperium", "Chaos", "Xenos" };

    private static readonly string Fichier = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TacticusExport", "style.txt");

    public static string Lire()
    {
        try
        {
            string nom = File.Exists(Fichier) ? File.ReadAllText(Fichier).Trim() : "";
            return Noms.Contains(nom) ? nom : Noms[0];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Noms[0];
        }
    }

    public static void Enregistrer(string nom)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Fichier)!);
            File.WriteAllText(Fichier, nom);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Pas grave : le style reste appliqué jusqu'à la fermeture
        }
    }

    public static void Appliquer(string nom, Window fenetre)
    {
        // Le premier dictionnaire d'App.xaml contient les couleurs, le second l'apparence des éléments
        Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary
        {
            Source = new Uri($"/TacticusExport;component/Styles/{nom}.xaml", UriKind.Relative)
        };
        ColorerBarreDeTitre(fenetre);
    }

    /// <summary>Possible à partir de Windows 11 ; avant, l'appel est refusé et la barre garde sa couleur.</summary>
    public static void ColorerBarreDeTitre(Window fenetre)
    {
        IntPtr poignee = new WindowInteropHelper(fenetre).Handle;
        if (poignee == IntPtr.Zero) return; // fenêtre pas encore créée

        Colorer(poignee, 34, "Accent");      // DWMWA_BORDER_COLOR
        Colorer(poignee, 35, "Entete");      // DWMWA_CAPTION_COLOR
        Colorer(poignee, 36, "EnteteTexte"); // DWMWA_TEXT_COLOR
    }

    private static void Colorer(IntPtr poignee, int attribut, string cle)
    {
        Color c = ((SolidColorBrush)Application.Current.FindResource(cle)).Color;
        int valeur = c.R | c.G << 8 | c.B << 16;
        _ = DwmSetWindowAttribute(poignee, attribut, ref valeur, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr fenetre, int attribut, ref int valeur, int taille);
}
