using System.Collections.Generic;
using static TacticusExport.Services.Langue;

namespace TacticusExport.Donnees;

/// <summary>Une ligne de l'onglet Personnages ou Machines de guerre. null = non débloqué.</summary>
public sealed class LignePersonnage
{
    public required string Nom { get; init; }
    public required string Faction { get; init; }
    public bool Debloque { get; init; }
    public string DebloqueTexte => Debloque ? T("Oui", "Yes") : T("Non", "No");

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
    public bool Entamee => Atteint > 0;
    public int? Total { get; init; }
    public string NiveauAtteint => Total is null ? $"{Atteint}" : $"{Atteint} / {Total}";
    public required string Etat { get; init; }
}

/// <summary>Une ligne de l'onglet Promotions : une unité qui a assez de shards pour sa prochaine étape.</summary>
public sealed class LignePromotion
{
    public required string Nom { get; init; }
    public required string Faction { get; init; }

    /// <summary>Valeur brute, sert à trier les colonnes Rareté et Prochaine étape dans le bon ordre.</summary>
    public int RareteOrdre { get; init; }
    public required string Rarete { get; init; }
    public required string ProchaineEtape { get; init; }

    public int ShardsPossedes { get; init; }
    public int ShardsRequis { get; init; }
    public bool ShardsMythiques { get; init; }
    public string Shards => $"{ShardsPossedes}/{ShardsRequis}{(ShardsMythiques ? T(" (mythiques)", " (mythic)") : "")}";

    /// <summary>Alliance dont les orbes sont utilisés.</summary>
    public required string Alliance { get; init; }

    /// <summary>null si l'étape ne demande aucun orbe.</summary>
    public string? RareteOrbes { get; init; }
    public int OrbesPossedes { get; init; }
    public int OrbesRequis { get; init; }
    public string Orbes => OrbesRequis == 0 ? T("aucun", "none") : $"{OrbesPossedes}/{OrbesRequis} {RareteOrbes} ({Alliance})";

    public int OrbesManquants => OrbesRequis > OrbesPossedes ? OrbesRequis - OrbesPossedes : 0;
    public bool Pret => OrbesManquants == 0;
    public string Etat => Pret
        ? T("Prêt", "Ready")
        : T("Il manque", "Missing") + $" {OrbesManquants} " + T("orbe", "orb") + (OrbesManquants > 1 ? "s" : "");
}

public sealed class DonneesAffichees
{
    public static string NotePromotions => T(
        "Les orbes sont partagés entre les personnages d'une même alliance : chaque ligne est calculée seule, " +
        "promouvoir une unité peut donc priver les autres de leurs orbes.",
        "Orbs are shared between characters of the same alliance: each row is calculated on its own, " +
        "so promoting one unit may leave the others without orbs.");

    public required string Resume { get; init; }
    public required List<LignePersonnage> Personnages { get; init; }
    public required List<LignePersonnage> Machines { get; init; }
    public required List<LignePromotion> Promotions { get; init; }
    public required List<LigneCampagne> Campagnes { get; init; }
}
