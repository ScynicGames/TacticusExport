using System.Collections.Generic;

namespace TacticusExport.Donnees;

/// <summary>Une ligne de l'onglet Personnages ou Machines de guerre. null = non débloqué.</summary>
public sealed class LignePersonnage
{
    public required string Nom { get; init; }
    public required string Faction { get; init; }
    public bool Debloque { get; init; }
    public string DebloqueTexte => Debloque ? "Oui" : "Non";

    public int? Niveau { get; init; }

    /// <summary>Valeur brute, sert à trier la colonne Rareté dans le bon ordre.</summary>
    public int? RareteOrdre { get; init; }
    public string? Rarete { get; init; }

    public int? RangOrdre { get; init; }
    public string? Rang { get; init; }

    public int? CompetenceActive { get; init; }
    public int? CompetencePassive { get; init; }

    public int? Equip1Niveau { get; init; }
    public string? Equip1 { get; init; }
    public int? Equip2Niveau { get; init; }
    public string? Equip2 { get; init; }
    public int? Equip3Niveau { get; init; }
    public string? Equip3 { get; init; }

    /// <summary>Noms des équipements, affichés au survol de la ligne.</summary>
    public string? DetailEquipement { get; init; }
}

/// <summary>Une ligne de l'onglet Campagnes.</summary>
public sealed class LigneCampagne
{
    public required string Nom { get; init; }
    public required string Type { get; init; }
    public int Atteint { get; init; }
    public int? Total { get; init; }
    public string NiveauAtteint => Total is null ? $"{Atteint}" : $"{Atteint} / {Total}";
    public required string Etat { get; init; }
}

public sealed class DonneesAffichees
{
    public required string Resume { get; init; }
    public required List<LignePersonnage> Personnages { get; init; }
    public required List<LignePersonnage> Machines { get; init; }
    public required List<LigneCampagne> Campagnes { get; init; }
}
