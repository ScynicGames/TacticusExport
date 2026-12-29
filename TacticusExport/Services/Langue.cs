using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace TacticusExport.Services;

/// <summary>Langue des textes. Dans le code : T("français", "anglais").</summary>
public sealed class Langue : INotifyPropertyChanged
{
    private const string Fichier = "langue.txt";

    /// <summary>Dans l'ordre de la liste déroulante. Le drapeau est choisi d'après ce nom.</summary>
    public static readonly string[] Noms = { "Français", "English" };

    public static Langue Actuelle { get; } = new() { _anglais = Lire() };

    private bool _anglais;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool Anglais
    {
        get => _anglais;
        set
        {
            _anglais = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Anglais)));
        }
    }

    public static string T(string francais, string anglais) => Actuelle.Anglais ? anglais : francais;

    public static void Enregistrer() => Preferences.Enregistrer(Fichier, Actuelle.Anglais ? "en" : "fr");

    /// <summary>Sans choix mémorisé : français si Windows est en français, sinon anglais.</summary>
    public static bool Lire() => Preferences.Lire(Fichier) switch
    {
        "fr" => false,
        "en" => true,
        _ => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "fr"
    };
}

/// <summary>Dans le XAML : {s:Texte 'français', 'anglais'}. Le texte suit la langue choisie.</summary>
public sealed class TexteExtension : MarkupExtension, IValueConverter
{
    private readonly string _francais;
    private readonly string _anglais;

    public TexteExtension(string francais, string anglais)
    {
        _francais = francais;
        _anglais = anglais;
    }

    public override object ProvideValue(IServiceProvider services) =>
        new Binding(nameof(Langue.Anglais)) { Source = Langue.Actuelle, Converter = this, Mode = BindingMode.OneWay }
            .ProvideValue(services);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? _anglais : _francais;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
