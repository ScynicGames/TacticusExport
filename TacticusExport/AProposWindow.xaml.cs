using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using TacticusExport.Services;

namespace TacticusExport;

public partial class AProposWindow : Window
{
    private const string AdresseCode = "https://github.com/ScynicGames/TacticusExport";

    private readonly Action<Window> _effacerCle;

    /// <param name="effacerCle">Efface la clé après confirmation. Reçoit la fenêtre qui pose la question.</param>
    public AProposWindow(Action<Window> effacerCle)
    {
        InitializeComponent();
        _effacerCle = effacerCle;
        // Le fichier contient plusieurs tailles : sans ce choix, WPF peut en agrandir une petite
        Icone.Source = BitmapDecoder.Create(new Uri("pack://application:,,,/TacticusExport;component/icone.ico"),
            BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames.MaxBy(i => i.PixelWidth);
        TexteVersion.Text = $"Version {typeof(AProposWindow).Assembly.GetName().Version?.ToString(3)}";
        LienCode.NavigateUri = new Uri(AdresseCode);
        BoutonEffacer.IsEnabled = CoffreCle.Existe;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        StyleFenetre.ColorerBarreDeTitre(this);
    }

    private void Effacer_Click(object sender, RoutedEventArgs e)
    {
        _effacerCle(this);
        BoutonEffacer.IsEnabled = CoffreCle.Existe;
    }

    private void Lien_RequestNavigate(object sender, RequestNavigateEventArgs e) => MainWindow.OuvrirLien(e);
}
