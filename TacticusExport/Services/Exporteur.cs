using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TacticusExport.Donnees;
using static TacticusExport.Services.Langue;

namespace TacticusExport.Services;

public enum Onglet { Personnages, Machines, Promotions, Campagnes }

/// <summary>Écrit un onglet en .txt (tableau aligné) ou en .csv (s'ouvre dans Excel).</summary>
public static class Exporteur
{
    /// <param name="filtrer">Seulement les personnages obtenus ou les campagnes entamées (sans effet ailleurs).</param>
    public static void Ecrire(string chemin, Onglet onglet, DonneesAffichees donnees, bool filtrer)
    {
        bool csv = Path.GetExtension(chemin).Equals(".csv", StringComparison.OrdinalIgnoreCase);
        // UTF-8 avec BOM : accents corrects dans Excel comme dans le Bloc-notes
        string contenu = csv ? Csv(onglet, donnees, filtrer) : Texte(onglet, donnees, filtrer);
        File.WriteAllText(chemin, contenu, new UTF8Encoding(true));
    }

    public static string Texte(Onglet onglet, DonneesAffichees donnees, bool filtrer)
    {
        var sb = new StringBuilder();
        string titre = "TACTICUS - " + Titre(onglet).ToUpper();
        sb.AppendLine(titre).AppendLine(new string('=', titre.Length));
        sb.AppendLine(donnees.Resume).AppendLine();

        if (onglet == Onglet.Campagnes)
        {
            AjouterTableau(sb, Colonnes(onglet), Campagnes(donnees, filtrer).Select(Valeurs).ToList());
            return sb.ToString();
        }
        if (onglet == Onglet.Promotions)
        {
            AjouterTableau(sb, Colonnes(onglet), donnees.Promotions.Select(Valeurs).ToList());
            sb.AppendLine().AppendLine(DonneesAffichees.NotePromotions);
            return sb.ToString();
        }

        List<LignePersonnage> lignes = onglet == Onglet.Machines ? donnees.Machines : donnees.Personnages;
        List<LignePersonnage> debloques = lignes.Where(l => l.Debloque).ToList();
        List<LignePersonnage> manquants = lignes.Where(l => !l.Debloque).ToList();

        sb.AppendLine(T("DÉBLOQUÉS :", "UNLOCKED:") + $" {debloques.Count} " + T("sur", "of") + $" {lignes.Count}").AppendLine();
        // La colonne « Débloqué » est inutile ici : les deux groupes sont séparés
        AjouterTableau(sb, Colonnes(onglet).Where((_, i) => i != 1).ToArray(),
            debloques.Select(l => Valeurs(l, onglet).Where((_, i) => i != 1).ToArray()).ToList());
        sb.AppendLine().AppendLine(T("Une compétence au niveau 0 n'est pas encore débloquée.",
            "An ability at level 0 is not unlocked yet."));
        if (onglet == Onglet.Personnages)
            sb.AppendLine(T("Équipement : niveau de l'objet, puis sa rareté.", "Equipment: item level, then its rarity."));
        if (onglet == Onglet.Personnages && filtrer) return sb.ToString();

        sb.AppendLine().AppendLine(T("NON DÉBLOQUÉS :", "LOCKED:") + $" {manquants.Count}").AppendLine();
        foreach (IGrouping<string, LignePersonnage> groupe in manquants.GroupBy(l => l.Faction))
            sb.AppendLine($"{groupe.Key}{T(" :", ":")} {string.Join(", ", groupe.Select(l => l.Nom))}");
        return sb.ToString();
    }

    public static string Csv(Onglet onglet, DonneesAffichees donnees, bool filtrer)
    {
        IEnumerable<string[]> lignes = onglet switch
        {
            Onglet.Campagnes => Campagnes(donnees, filtrer).Select(c =>
                new[] { c.Nom, c.Type, c.Atteint.ToString(), c.Total?.ToString() ?? "", c.Etat }),
            Onglet.Promotions => donnees.Promotions.Select(l => new[]
            {
                l.Nom, l.Faction, l.Rarete, l.ProchaineEtape, l.ShardsPossedes.ToString(), l.ShardsRequis.ToString(),
                l.ShardsMythiques ? T("Mythiques", "Mythic") : T("Ordinaires", "Regular"), l.OrbesRequis == 0 ? "" : l.OrbesPossedes.ToString(),
                l.OrbesRequis.ToString(), l.RareteOrbes ?? T("aucun", "none"), l.Alliance, l.Etat
            }),
            Onglet.Machines => donnees.Machines.Select(l => Valeurs(l, onglet)),
            _ => donnees.Personnages.Where(l => l.Debloque || !filtrer).Select(l => Valeurs(l, onglet))
        };
        // « 12 / 75 » serait lu comme une date par Excel, d'où deux colonnes séparées
        string[] entetes = onglet switch
        {
            Onglet.Campagnes => Actuelle.Anglais
                ? new[] { "Campaign", "Type", "Level reached", "Number of battles", "Status" }
                : new[] { "Campagne", "Type", "Niveau atteint", "Nombre de combats", "État" },
            Onglet.Promotions => Actuelle.Anglais
                ? new[] { "Name", "Faction", "Current rarity", "Next step", "Shards owned",
                          "Shards required", "Shard type", "Orbs owned", "Orbs required",
                          "Orb rarity", "Alliance", "Status" }
                : new[] { "Nom", "Faction", "Rareté actuelle", "Prochaine étape", "Shards possédés",
                          "Shards requis", "Type de shards", "Orbes possédés", "Orbes requis",
                          "Rareté des orbes", "Alliance", "État" },
            _ => Colonnes(onglet)
        };

        var sb = new StringBuilder();
        foreach (string[] ligne in lignes.Prepend(entetes))
            sb.AppendLine(string.Join(";", ligne.Select(v => "\"" + v.Replace("\"", "\"\"") + "\"")));
        return sb.ToString();
    }

    public static string Titre(Onglet onglet) => onglet switch
    {
        Onglet.Machines => T("Machines de guerre", "Machines of War"),
        Onglet.Promotions => "Promotions",
        Onglet.Campagnes => T("Campagnes", "Campaigns"),
        _ => T("Personnages", "Characters")
    };

    private static IEnumerable<LigneCampagne> Campagnes(DonneesAffichees donnees, bool filtrer) =>
        donnees.Campagnes.Where(c => c.Entamee || !filtrer);

    private static string[] Colonnes(Onglet onglet) => Actuelle.Anglais ? ColonnesAnglaises(onglet) : onglet switch
    {
        Onglet.Campagnes => new[] { "Campagne", "Type", "Niveau atteint", "État" },
        Onglet.Promotions => new[] { "Nom", "Faction", "Rareté actuelle", "Prochaine étape", "Shards", "Orbes", "État" },
        Onglet.Machines => new[] { "Nom", "Débloqué", "Faction", "Rareté", "Comp. principale", "Comp. secondaire" },
        _ => new[] { "Nom", "Débloqué", "Faction", "Niveau", "Rareté", "Rang", "Comp. active", "Comp. passive",
                     "Équipement 1", "Équipement 2", "Équipement 3" }
    };

    private static string[] ColonnesAnglaises(Onglet onglet) => onglet switch
    {
        Onglet.Campagnes => new[] { "Campaign", "Type", "Level reached", "Status" },
        Onglet.Promotions => new[] { "Name", "Faction", "Current rarity", "Next step", "Shards", "Orbs", "Status" },
        Onglet.Machines => new[] { "Name", "Unlocked", "Faction", "Rarity", "Primary ability", "Secondary ability" },
        _ => new[] { "Name", "Unlocked", "Faction", "Level", "Rarity", "Rank", "Active ability", "Passive ability",
                     "Equipment 1", "Equipment 2", "Equipment 3" }
    };

    private static string[] Valeurs(LignePersonnage l, Onglet onglet) => onglet == Onglet.Machines
        ? new[] { l.Nom, l.DebloqueTexte, l.Faction, l.Rarete ?? "-", N(l.CompetenceActive), N(l.CompetencePassive) }
        : new[] { l.Nom, l.DebloqueTexte, l.Faction, N(l.Niveau), l.Rarete ?? "-", l.Rang ?? "-",
                  N(l.CompetenceActive), N(l.CompetencePassive), l.Equip1 ?? "-", l.Equip2 ?? "-", l.Equip3 ?? "-" };

    private static string[] Valeurs(LigneCampagne c) => new[] { c.Nom, c.Type, c.NiveauAtteint, c.Etat };

    private static string[] Valeurs(LignePromotion l) =>
        new[] { l.Nom, l.Faction, l.Rarete, l.ProchaineEtape, l.Shards, l.Orbes, l.Etat };

    private static string N(int? valeur) => valeur?.ToString() ?? "-";

    private static void AjouterTableau(StringBuilder sb, string[] entetes, List<string[]> lignes)
    {
        int[] largeurs = entetes.Select((e, i) => lignes.Select(l => l[i].Length).Append(e.Length).Max()).ToArray();
        string Ligne(string[] v) => string.Join("  ", v.Select((t, i) => t.PadRight(largeurs[i]))).TrimEnd();

        sb.AppendLine(Ligne(entetes));
        sb.AppendLine(string.Join("  ", largeurs.Select(l => new string('-', l))));
        foreach (string[] ligne in lignes) sb.AppendLine(Ligne(ligne));
    }
}
