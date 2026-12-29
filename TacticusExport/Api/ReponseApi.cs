using System.Collections.Generic;

namespace TacticusExport.Api;

// Reflet (partiel) du JSON renvoyé par GET /api/v1/player.
// Seuls les champs utiles à l'application sont déclarés, les autres sont ignorés.

public sealed class ReponseJoueur
{
    public Joueur? Player { get; set; }
    public MetaDonnees? MetaData { get; set; }
}

public sealed class MetaDonnees
{
    /// <summary>Date Unix (secondes) des données : l'API garde un cache.</summary>
    public long? LastUpdatedOn { get; set; }

    /// <summary>Date Unix (secondes), ou null si la clé n'expire jamais.</summary>
    public long? ApiKeyExpiresOn { get; set; }
}

public sealed class Joueur
{
    public DetailsJoueur? Details { get; set; }
    public List<Unite>? Units { get; set; }
    public Inventaire? Inventory { get; set; }
    public Progression? Progress { get; set; }
}

public sealed class DetailsJoueur
{
    public string? Name { get; set; }
    public int PowerLevel { get; set; }
}

/// <summary>Un personnage ou une machine de guerre possédé par le joueur.</summary>
public sealed class Unite
{
    public string Id { get; set; } = "";
    public string? Name { get; set; }
    public string? Faction { get; set; }

    /// <summary>Imperial, Xenos ou Chaos.</summary>
    public string? GrandAlliance { get; set; }

    /// <summary>0 = Commun, 3 = Peu commun, 6 = Rare, 9 = Épique, 12 = Légendaire, 16 = Mythique.</summary>
    public int ProgressionIndex { get; set; }

    public int XpLevel { get; set; }

    /// <summary>0 = Pierre I ... 17 = Diamant III, puis Adamantine.</summary>
    public int Rank { get; set; }

    public int Shards { get; set; }

    /// <summary>Remplacent les shards ordinaires à partir de la transcendance mythique.</summary>
    public int MythicShards { get; set; }

    public List<Competence>? Abilities { get; set; }
    public List<Equipement>? Items { get; set; }
}

public sealed class Competence
{
    public string Id { get; set; } = "";

    /// <summary>0 = compétence verrouillée.</summary>
    public int Level { get; set; }
}

public sealed class Equipement
{
    /// <summary>Slot1, Slot2 ou Slot3.</summary>
    public string SlotId { get; set; } = "";
    public int Level { get; set; }
    public string? Name { get; set; }
    public string? Rarity { get; set; }
}

public sealed class Inventaire
{
    public List<Fragment>? Shards { get; set; }

    /// <summary>Orbes par alliance (Imperial, Xenos, Chaos). Une alliance absente = aucun orbe.</summary>
    public Dictionary<string, List<Orbe>?>? Orbs { get; set; }
}

public sealed class Orbe
{
    public string? Rarity { get; set; }
    public int Amount { get; set; }
}

/// <summary>Fragments de personnage. L'Id est celui du personnage.</summary>
public sealed class Fragment
{
    public string Id { get; set; } = "";
    public string? Name { get; set; }
}

public sealed class Progression
{
    public List<Campagne>? Campaigns { get; set; }
}

public sealed class Campagne
{
    /// <summary>Attention : pas unique à lui seul, il faut le combiner avec Type.</summary>
    public string Id { get; set; } = "";
    public string? Name { get; set; }
    public string Type { get; set; } = "";
    public List<Combat>? Battles { get; set; }
}

public sealed class Combat
{
    /// <summary>Commence à 0.</summary>
    public int BattleIndex { get; set; }
}
