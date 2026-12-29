using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;
using Microsoft.Win32;
using TacticusExport.Api;
using TacticusExport.Donnees;
using TacticusExport.Services;
using static TacticusExport.Services.Langue;

namespace TacticusExport;

public partial class MainWindow : Window
{
    private readonly ClientTacticus _client = new();
    private DonneesAffichees? _donnees;
    private readonly HashSet<DataGrid> _verifications = new();

    // Gardés pour refaire les lignes dans l'autre langue sans rappeler l'API
    private ReponseJoueur? _reponse;
    private Catalogue? _catalogue;

    /// <summary>Message du bas de la fenêtre, recalculé quand la langue change.</summary>
    private Func<string> _etat = () => T("Saisis ta clé API puis clique sur « Récupérer mes données ».",
        "Enter your API key, then click “Load my data”.");

    public MainWindow()
    {
        InitializeComponent();
        foreach (DataGrid grille in Grilles)
        {
            grille.Loaded += (_, _) => AjusterColonnes(grille);
            grille.AddHandler(ScrollViewer.ScrollChangedEvent,
                new ScrollChangedEventHandler((_, _) => VerifierLargeur(grille)));
            grille.SizeChanged += (_, _) => VerifierLargeur(grille);
        }
        ChoixLangue.ItemsSource = Langue.Noms;
        ChoixLangue.SelectedIndex = Actuelle.Anglais ? 1 : 0;
        ChoixStyle.ItemsSource = StyleFenetre.Noms;
        ChoixStyle.SelectedItem = StyleFenetre.Lire();

        if (CoffreCle.Lire() is string cle)
        {
            ChampCle.Password = cle;
            CaseMemoriser.IsChecked = true;
        }
        BoutonEffacer.IsEnabled = CoffreCle.Existe;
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

    private void ChoixLangue_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Actuelle.Anglais = ChoixLangue.SelectedIndex == 1; // met à jour les textes du XAML
        if (IsLoaded) Langue.Enregistrer();

        TexteNote.Text = DonneesAffichees.NotePromotions;
        if (_reponse is not null && _catalogue is not null) Afficher(Convertisseur.Convertir(_reponse, _catalogue));
        TexteEtat.Text = _etat();
        foreach (DataGrid grille in Grilles) AjusterColonnes(grille);
    }

    private DataGrid[] Grilles => new[] { GrillePersonnages, GrilleMachines, GrillePromotions, GrilleCampagnes };

    private void Etat(Func<string> message)
    {
        _etat = message;
        TexteEtat.Text = message();
    }

    /// <summary>
    /// Une colonne automatique s'élargit toute seule mais ne rétrécit pas quand les textes raccourcissent.
    /// Les colonnes « * » passent en dernier, pour occuper seulement la place qui reste.
    /// </summary>
    private static void AjusterColonnes(DataGrid grille)
    {
        // Dans un onglet masqué, rien n'est mesurable : l'événement Loaded s'en charge à son ouverture
        if (!grille.IsLoaded) return;

        grille.Columns[0].MinWidth = LargeurDesNoms(grille);
        Remesurer(grille.Columns.Where(c => c.Width.IsAuto), DataGridLength.Auto);
        grille.UpdateLayout();
        Remesurer(grille.Columns.Where(c => c.Width.IsStar), new DataGridLength(1, DataGridLengthUnitType.Star));
    }

    /// <summary>
    /// Attend que WPF ait fini de répartir les colonnes. Corriger pendant son calcul le relancerait sans fin et
    /// bloquerait la fenêtre : une seule vérification à la fois, et celles qu'elle provoque sont ignorées.
    /// </summary>
    private void VerifierLargeur(DataGrid grille)
    {
        if (!_verifications.Add(grille)) return;

        Dispatcher.InvokeAsync(() =>
        {
            OccuperLargeur(grille, LargeurVisible(grille));
            grille.UpdateLayout();
            _verifications.Remove(grille);
        }, DispatcherPriority.Background);
    }

    /// <summary>
    /// WPF répartit mal la largeur quand la fenêtre rétrécit, quand la barre de défilement apparaît ou quand
    /// un texte plus long arrive en défilant : il reste une bande vide, ou une colonne est coupée.
    /// </summary>
    private static void OccuperLargeur(DataGrid grille, double visible)
    {
        if (!grille.IsLoaded || visible <= 0) return;

        bool vide = Math.Abs(grille.Columns.Sum(c => c.ActualWidth) - visible) > 1;
        List<DataGridColumn> coupees = grille.Columns
            .Where(c => c.Width.IsAuto && c.Width.DesiredValue > c.ActualWidth + 0.5).ToList();
        // Dans une fenêtre trop étroite, des colonnes restent coupées : inutile de recommencer sans fin
        bool resteDeLaPlace = grille.Columns.Any(c => c.Width.IsStar && c.ActualWidth > c.MinWidth + 1);
        if (!vide && !(coupees.Count > 0 && resteDeLaPlace)) return;

        Remesurer(coupees, DataGridLength.Auto);
        grille.UpdateLayout();
        Remesurer(grille.Columns.Where(c => c.Width.IsStar), new DataGridLength(1, DataGridLengthUnitType.Star));
    }

    /// <summary>
    /// WPF ne mesure que les lignes visibles : sans ce calcul, la première colonne s'élargirait en défilant.
    /// </summary>
    private static double LargeurDesNoms(DataGrid grille)
    {
        DataGridColumn colonne = grille.Columns[0];
        var texte = new TextBlock { FontFamily = grille.FontFamily, FontSize = grille.FontSize };
        double largeur = 0;
        foreach (object ligne in grille.Items)
        {
            texte.Text = colonne.OnCopyingCellClipboardContent(ligne)?.ToString();
            texte.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            largeur = Math.Max(largeur, texte.DesiredSize.Width);
        }
        return Math.Ceiling(largeur) + 6; // marges de la cellule
    }

    /// <summary>Largeur sans la barre de défilement.</summary>
    private static double LargeurVisible(DataGrid grille) =>
        grille.Template.FindName("DG_ScrollViewer", grille) is ScrollViewer zone ? zone.ViewportWidth : 0;

    private static void Remesurer(IEnumerable<DataGridColumn> colonnes, DataGridLength largeur)
    {
        // Toutes à zéro d'abord : deux colonnes « * » doivent se partager la place en même temps
        List<DataGridColumn> liste = colonnes.ToList();
        foreach (DataGridColumn colonne in liste) colonne.Width = 0;
        foreach (DataGridColumn colonne in liste) colonne.Width = largeur;
    }

    private async void Charger_Click(object sender, RoutedEventArgs e)
    {
        BoutonCharger.IsEnabled = false;
        Etat(() => T("Récupération en cours...", "Loading..."));
        try
        {
            string cle = ChampCle.Password.Trim();
            ReponseJoueur reponse = await _client.LireJoueurAsync(cle);
            Catalogue catalogue = Catalogue.Charger();
            Afficher(Convertisseur.Convertir(reponse, catalogue));
            (_reponse, _catalogue) = (reponse, catalogue);
            Etat(() => _donnees?.Resume ?? "");

            if (CaseMemoriser.IsChecked == true) CoffreCle.Enregistrer(cle);
            else CoffreCle.Effacer();
        }
        catch (ErreurTacticus ex)
        {
            Etat(() => ex.Message);
        }
        catch (Exception ex)
        {
            Etat(() => T("Erreur inattendue : ", "Unexpected error: ") + ex.Message);
        }
        finally
        {
            BoutonCharger.IsEnabled = true;
            BoutonEffacer.IsEnabled = CoffreCle.Existe;
        }
    }

    private void Effacer_Click(object sender, RoutedEventArgs e) => EffacerCle(this);

    private void APropos_Click(object sender, RoutedEventArgs e) =>
        new AProposWindow(EffacerCle) { Owner = this }.ShowDialog();

    /// <param name="parent">Fenêtre depuis laquelle on efface : celle-ci ou « À propos ».</param>
    private void EffacerCle(Window parent)
    {
        string titre = T("Effacer la clé", "Erase key");
        if (MessageBox.Show(parent, T("Effacer la clé API enregistrée sur ce PC ?\n\nElle restera valable sur le site de Tacticus.",
                    "Erase the API key saved on this PC?\n\nIt will remain valid on the Tacticus website."),
                titre, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;

        try
        {
            CoffreCle.Effacer();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(parent, T("Impossible d'effacer la clé.", "Cannot erase the key.") + "\n\n" + ex.Message,
                titre, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ChampCle.Clear();
        CaseMemoriser.IsChecked = false;
        BoutonEffacer.IsEnabled = false;
        Etat(() => T("Clé effacée de ce PC.", "Key erased from this PC."));
    }

    private void Afficher(DonneesAffichees donnees)
    {
        _donnees = donnees;
        Remplir(GrillePersonnages, donnees.Personnages);
        Remplir(GrilleMachines, donnees.Machines);
        Remplir(GrillePromotions, donnees.Promotions);
        Remplir(GrilleCampagnes, donnees.Campagnes);
        Filtrer();
        OngletPersonnages.Header = T("Personnages", "Characters") + $" ({Compter(donnees.Personnages)})";
        OngletMachines.Header = T("Machines de guerre", "Machines of War") + $" ({Compter(donnees.Machines)})";
        OngletPromotions.Header = $"Promotions ({donnees.Promotions.Count(l => l.Pret)} / {donnees.Promotions.Count})";
        ExportPersonnages.IsEnabled = ExportMachines.IsEnabled = true;
        ExportPromotions.IsEnabled = ExportCampagnes.IsEnabled = true;
    }

    /// <summary>Remplace les lignes en gardant le tri choisi, que WPF oublierait.</summary>
    private static void Remplir(DataGrid grille, IEnumerable lignes)
    {
        SortDescription[] tris = grille.Items.SortDescriptions.ToArray();
        ListSortDirection?[] sens = grille.Columns.Select(c => c.SortDirection).ToArray();

        grille.ItemsSource = lignes;

        grille.Items.SortDescriptions.Clear();
        foreach (SortDescription tri in tris) grille.Items.SortDescriptions.Add(tri);
        for (int i = 0; i < sens.Length; i++) grille.Columns[i].SortDirection = sens[i];
    }

    private void Filtre_Change(object sender, RoutedEventArgs e)
    {
        // Se déclenche aussi pendant la création de la fenêtre, avant que les grilles existent
        if (IsInitialized) Filtrer();
    }

    /// <summary>Masque des lignes sans toucher aux données ni au tri choisi, puis ajuste les colonnes à ce qui reste.</summary>
    private void Filtrer()
    {
        GrillePersonnages.Items.Filter =
            CaseObtenus.IsChecked == true ? l => l is LignePersonnage { Debloque: true } : null;
        GrilleCampagnes.Items.Filter =
            CaseEntamees.IsChecked == true ? l => l is LigneCampagne { Entamee: true } : null;
        foreach (DataGrid grille in Grilles) AjusterColonnes(grille);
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
            Filter = T("Fichier texte (*.txt)|*.txt|Tableau pour Excel (*.csv)|*.csv",
                "Text file (*.txt)|*.txt|Excel table (*.csv)|*.csv"),
            DefaultExt = ".txt",
            AddExtension = true
        };
        if (dialogue.ShowDialog(this) != true) return;

        try
        {
            bool filtrer = (onglet == Onglet.Campagnes ? CaseEntamees : CaseObtenus).IsChecked == true;
            Exporteur.Ecrire(dialogue.FileName, onglet, _donnees, filtrer);
            Etat(() => T("Export enregistré :", "Export saved:") + $" {dialogue.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, T("Impossible d'écrire le fichier (est-il ouvert dans Excel ?)",
                    "Cannot write the file (is it open in Excel?)") + "\n\n" + ex.Message,
                "Export", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Lien_RequestNavigate(object sender, RequestNavigateEventArgs e) => OuvrirLien(e);

    /// <summary>Ouvre l'adresse dans le navigateur.</summary>
    internal static void OuvrirLien(RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }
}
