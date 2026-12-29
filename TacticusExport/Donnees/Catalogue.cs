using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TacticusExport.Donnees;

public sealed class FichePersonnage
{
    public string Id { get; set; } = "";
    public string Nom { get; set; } = "";
    public string Faction { get; set; } = "";
    public bool MachineDeGuerre { get; set; }

    /// <summary>Identifiant de la compétence active (ou principale pour une machine de guerre).</summary>
    public string? Active { get; set; }
    public string? Passive { get; set; }
}

public sealed class FicheCampagne
{
    public string Id { get; set; } = "";
    public string Type { get; set; } = "";
    public string Nom { get; set; } = "";
    public int Combats { get; set; }
}

/// <summary>Ce qu'il faut dépenser pour atteindre un index de progression.</summary>
public sealed class CoutPromotion
{
    /// <summary>Index à atteindre (et non l'index actuel).</summary>
    public int Index { get; set; }
    public int Shards { get; set; }

    /// <summary>Si supérieur à 0, remplace les shards ordinaires.</summary>
    public int MythicShards { get; set; }
    public int Orbes { get; set; }

    /// <summary>Rareté telle que nommée par l'API (Uncommon, Rare...), null si aucun orbe.</summary>
    public string? RareteOrbes { get; set; }
}

/// <summary>
/// Ce qui existe dans le jeu. Indispensable car l'API ne renvoie que ce que le joueur possède :
/// sans cette liste, on ne pourrait pas afficher les personnages non débloqués.
/// </summary>
public sealed class Catalogue
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public List<FichePersonnage> Personnages { get; init; } = new();
    public List<FicheCampagne> Campagnes { get; init; } = new();
    public List<CoutPromotion> CoutsPromotion { get; init; } = new();

    public static Catalogue Charger()
    {
        string dossier = Path.Combine(AppContext.BaseDirectory, "Donnees");
        return new Catalogue
        {
            Personnages = Lire<FichePersonnage>(Path.Combine(dossier, "personnages.json")),
            Campagnes = Lire<FicheCampagne>(Path.Combine(dossier, "campagnes.json")),
            CoutsPromotion = Lire<CoutPromotion>(Path.Combine(dossier, "couts-promotion.json"))
        };
    }

    private static List<T> Lire<T>(string chemin) =>
        JsonSerializer.Deserialize<List<T>>(File.ReadAllText(chemin), Options) ?? new List<T>();
}
