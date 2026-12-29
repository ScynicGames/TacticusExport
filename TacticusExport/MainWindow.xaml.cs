using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Win32;
using TacticusExport.Api;
using TacticusExport.Donnees;
using TacticusExport.Services;

namespace TacticusExport;

public partial class MainWindow : Window
{
    private readonly ClientTacticus _client = new();
    private DonneesAffichees? _donnees;

    public MainWindow()
    {
        InitializeComponent();
        ChoixStyle.ItemsSource = StyleFenetre.Noms;
        ChoixStyle.SelectedItem = StyleFenetre.Lire();

        if (CoffreCle.Lire() is string cle)
        {
            ChampCle.Password = cle;
            CaseMemoriser.IsChecked = true;
        }
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        StyleFenetre.ColorerBarreDeTitre(this);
    }

    private void ChoixStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ChoixStyle.SelectedItem is not string nom) return;
        StyleFenetre.Appliquer(nom, this);
        if (IsLoaded) StyleFenetre.Enregistrer(nom); // pas au démarrage : rien n'a changé
    }

    private async void Charger_Click(object sender, RoutedEventArgs e)
    {
        BoutonCharger.IsEnabled = false;
        TexteEtat.Text = "Récupération en cours...";
        try
        {
            string cle = ChampCle.Password.Trim();
            ReponseJoueur reponse = await _client.LireJoueurAsync(cle);
            Afficher(Convertisseur.Convertir(reponse, Catalogue.Charger()));

            if (CaseMemoriser.IsChecked == true) CoffreCle.Enregistrer(cle);
            else CoffreCle.Effacer();
        }
        catch (ErreurTacticus ex)
        {
            TexteEtat.Text = ex.Message;
        }
        catch (Exception ex)
        {
            TexteEtat.Text = "Erreur inattendue : " + ex.Message;
        }
        finally
        {
            BoutonCharger.IsEnabled = true;
        }
    }

    private void Afficher(DonneesAffichees donnees)
    {
        _donnees = donnees;
        GrillePersonnages.ItemsSource = donnees.Personnages;
        GrilleMachines.ItemsSource = donnees.Machines;
        GrillePromotions.ItemsSource = donnees.Promotions;
        GrilleCampagnes.ItemsSource = donnees.Campagnes;
        Filtrer();
        OngletPersonnages.Header = $"Personnages ({Compter(donnees.Personnages)})";
        OngletMachines.Header = $"Machines de guerre ({Compter(donnees.Machines)})";
        OngletPromotions.Header = $"Promotions ({donnees.Promotions.Count(l => l.Pret)} / {donnees.Promotions.Count})";
        ExportPersonnages.IsEnabled = ExportMachines.IsEnabled = true;
        ExportPromotions.IsEnabled = ExportCampagnes.IsEnabled = true;
        TexteEtat.Text = donnees.Resume;
    }

    private void Filtre_Change(object sender, RoutedEventArgs e)
    {
        // Se déclenche aussi pendant la création de la fenêtre, avant que les grilles existent
        if (IsInitialized) Filtrer();
    }

    /// <summary>Masque des lignes sans toucher aux données ni au tri choisi dans la grille.</summary>
    private void Filtrer()
    {
        GrillePersonnages.Items.Filter =
            CaseObtenus.IsChecked == true ? l => l is LignePersonnage { Debloque: true } : null;
        GrilleCampagnes.Items.Filter =
            CaseEntamees.IsChecked == true ? l => l is LigneCampagne { Entamee: true } : null;
    }

    private static string Compter(List<LignePersonnage> lignes) => $"{lignes.Count(l => l.Debloque)} / {lignes.Count}";

    private void ExporterPersonnages_Click(object sender, RoutedEventArgs e) => Exporter(Onglet.Personnages);
    private void ExporterMachines_Click(object sender, RoutedEventArgs e) => Exporter(Onglet.Machines);
    private void ExporterPromotions_Click(object sender, RoutedEventArgs e) => Exporter(Onglet.Promotions);
    private void ExporterCampagnes_Click(object sender, RoutedEventArgs e) => Exporter(Onglet.Campagnes);

    private void Exporter(Onglet onglet)
    {
        if (_donnees is null) return;

        var dialogue = new SaveFileDialog
        {
            FileName = $"Tacticus - {Exporteur.Titre(onglet)} - {DateTime.Now:yyyy-MM-dd}",
            Filter = "Fichier texte (*.txt)|*.txt|Tableau pour Excel (*.csv)|*.csv",
            DefaultExt = ".txt",
            AddExtension = true
        };
        if (dialogue.ShowDialog(this) != true) return;

        try
        {
            bool filtrer = (onglet == Onglet.Campagnes ? CaseEntamees : CaseObtenus).IsChecked == true;
            Exporteur.Ecrire(dialogue.FileName, onglet, _donnees, filtrer);
            TexteEtat.Text = $"Export enregistré : {dialogue.FileName}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Impossible d'écrire le fichier (est-il ouvert dans Excel ?)\n\n" + ex.Message,
                "Export", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Lien_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }
}
