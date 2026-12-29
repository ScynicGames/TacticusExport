using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TacticusExport.Api;
using TacticusExport.Donnees;
using static TacticusExport.Services.Langue;

namespace TacticusExport.Services;

/// <summary>Transforme la réponse de l'API en lignes prêtes à afficher et à exporter.</summary>
public static class Convertisseur
{
    private static readonly string[] Paliers = { "Pierre", "Fer", "Bronze", "Argent", "Or", "Diamant", "Adamantine" };
    private static readonly string[] PaliersAnglais = { "Stone", "Iron", "Bronze", "Silver", "Gold", "Diamond", "Adamantine" };
    private static readonly string[] Chiffres = { "I", "II", "III" };

    public static DonneesAffichees Convertir(ReponseJoueur reponse, Catalogue catalogue)
    {
        Joueur joueur = reponse.Player ?? new Joueur();
        List<Unite> unites = joueur.Units ?? new List<Unite>();

        var fiches = catalogue.Personnages.ToDictionary(f => f.Id);
        var possedes = new HashSet<string>(unites.Select(u => u.Id));

        var personnages = new List<LignePersonnage>();
        var machines = new List<LignePersonnage>();

        // 1. Ce que le joueur possède
        foreach (Unite unite in unites)
        {
            fiches.TryGetValue(unite.Id, out FichePersonnage? fiche);
            (fiche?.MachineDeGuerre == true ? machines : personnages).Add(LigneDebloquee(unite, fiche));
        }

        // 2. Ce qui existe dans le jeu mais que le joueur n'a pas
        foreach (FichePersonnage fiche in catalogue.Personnages.Where(f => !possedes.Contains(f.Id)))
        {
            (fiche.MachineDeGuerre ? machines : personnages)
                .Add(new LignePersonnage { Nom = fiche.Nom, Faction = Faction(fiche.Faction)! });
        }

        // 3. Personnages sortis après la création du catalogue : visibles si le joueur en a des fragments
        foreach (Fragment fragment in joueur.Inventory?.Shards ?? new List<Fragment>())
        {
            if (possedes.Contains(fragment.Id) || fiches.ContainsKey(fragment.Id)) continue;
            string nom = string.IsNullOrWhiteSpace(fragment.Name) ? fragment.Id : fragment.Name;
            if (nom.EndsWith(" Shards", StringComparison.OrdinalIgnoreCase)) nom = nom[..^" Shards".Length];
            personnages.Add(new LignePersonnage { Nom = nom, Faction = T("(inconnue)", "(unknown)") });
        }

        return new DonneesAffichees
        {
            Resume = Resume(reponse),
            Personnages = Trier(personnages),
            Machines = Trier(machines),
            Promotions = LignesPromotions(unites, fiches, joueur.Inventory?.Orbs, catalogue.CoutsPromotion),
            Campagnes = LignesCampagnes(joueur.Progress?.Campaigns ?? new List<Campagne>(), catalogue.Campagnes)
        };
    }

    public static string Rarete(int progression) => progression switch
    {
        < 3 => RareteApi("Common"),
        < 6 => RareteApi("Uncommon"),
        < 9 => RareteApi("Rare"),
        < 12 => RareteApi("Epic"),
        < 16 => RareteApi("Legendary"),
        _ => RareteApi("Mythic")
    };

    public static string Rang(int rang)
    {
        int palier = rang / 3;
        return rang >= 0 && palier < Paliers.Length
            ? $"{T(Paliers[palier], PaliersAnglais[palier])} {Chiffres[rang % 3]}"
            : T("Rang", "Rank") + $" {rang}";
    }

    /// <summary>Les autres factions ont le même nom dans les deux langues.</summary>
    private static string? Faction(string? faction) => faction switch
    {
        "Nécrons" => T("Nécrons", "Necrons"),
        "Tyranides" => T("Tyranides", "Tyranids"),
        _ => faction
    };

    private static List<LignePersonnage> Trier(IEnumerable<LignePersonnage> lignes) => lignes
        .OrderByDescending(l => l.Debloque)
        .ThenBy(l => l.Faction, StringComparer.CurrentCulture)
        .ThenBy(l => l.Nom, StringComparer.CurrentCulture)
        .ToList();

    private static LignePersonnage LigneDebloquee(Unite unite, FichePersonnage? fiche)
    {
        Equipement?[] slots = { Slot(unite, "Slot1"), Slot(unite, "Slot2"), Slot(unite, "Slot3") };
        var noms = slots.Where(e => e is not null).Select(e => $"{e!.Name ?? "?"}{T(" :", ":")} {TexteEquipement(e)}").ToList();

        return new LignePersonnage
        {
            Nom = fiche?.Nom ?? unite.Name ?? unite.Id,
            Faction = Faction(fiche?.Faction) ?? unite.Faction ?? T("(inconnue)", "(unknown)"),
            Debloque = true,
            Niveau = unite.XpLevel,
            RareteOrdre = unite.ProgressionIndex,
            Rarete = Rarete(unite.ProgressionIndex),
            RangOrdre = unite.Rank,
            Rang = Rang(unite.Rank),
            CompetenceActive = NiveauCompetence(unite, fiche?.Active, 0),
            CompetencePassive = NiveauCompetence(unite, fiche?.Passive, 1),
            Equip1 = TexteEquipement(slots[0]),
            Equip1Niveau = slots[0]?.Level ?? 0,
            Equip2 = TexteEquipement(slots[1]),
            Equip2Niveau = slots[1]?.Level ?? 0,
            Equip3 = TexteEquipement(slots[2]),
            Equip3Niveau = slots[2]?.Level ?? 0,
            DetailEquipement = noms.Count == 0 ? null : string.Join(Environment.NewLine, noms)
        };
    }

    /// <summary>Cherche la compétence par son identifiant, sinon par sa position (active puis passive).</summary>
    private static int? NiveauCompetence(Unite unite, string? id, int position)
    {
        List<Competence> liste = unite.Abilities ?? new List<Competence>();
        Competence? trouvee = id is null ? null : liste.FirstOrDefault(c => c.Id == id);
        return (trouvee ?? liste.ElementAtOrDefault(position))?.Level;
    }

    private static Equipement? Slot(Unite unite, string slot) => unite.Items?.FirstOrDefault(e => e.SlotId == slot);

    private static string TexteEquipement(Equipement? e) => e is null ? T("vide", "empty") : $"{e.Level} ({RareteApi(e.Rarity)})";

    private static string RareteApi(string? rarete) => rarete switch
    {
        "Common" => T("Commun", "Common"),
        "Uncommon" => T("Peu commun", "Uncommon"),
        "Epic" => T("Épique", "Epic"),
        "Legendary" => T("Légendaire", "Legendary"),
        "Mythic" => T("Mythique", "Mythic"),
        null => "?",
        _ => rarete
    };

    private static List<LignePromotion> LignesPromotions(List<Unite> unites, Dictionary<string, FichePersonnage> fiches,
        Dictionary<string, List<Orbe>?>? orbes, List<CoutPromotion> couts)
    {
        var lignes = new List<LignePromotion>();
        foreach (Unite unite in unites)
        {
            // Pas de coût pour l'étape suivante : l'unité est au maximum
            CoutPromotion? cout = couts.FirstOrDefault(c => c.Index == unite.ProgressionIndex + 1);
            if (cout is null) continue;

            bool mythique = cout.MythicShards > 0;
            int possedes = mythique ? unite.MythicShards : unite.Shards;
            int requis = mythique ? cout.MythicShards : cout.Shards;
            if (possedes < requis) continue;

            fiches.TryGetValue(unite.Id, out FichePersonnage? fiche);
            lignes.Add(new LignePromotion
            {
                Nom = fiche?.Nom ?? unite.Name ?? unite.Id,
                Faction = Faction(fiche?.Faction) ?? unite.Faction ?? T("(inconnue)", "(unknown)"),
                RareteOrdre = unite.ProgressionIndex,
                Rarete = Rarete(unite.ProgressionIndex),
                ProchaineEtape = ProchaineEtape(unite.ProgressionIndex),
                ShardsPossedes = possedes,
                ShardsRequis = requis,
                ShardsMythiques = mythique,
                Alliance = Alliance(unite.GrandAlliance),
                RareteOrbes = cout.Orbes == 0 ? null : RareteApi(cout.RareteOrbes),
                OrbesPossedes = cout.Orbes == 0 ? 0 : NombreOrbes(orbes, unite.GrandAlliance, cout.RareteOrbes),
                OrbesRequis = cout.Orbes
            });
        }

        return lignes
            .OrderByDescending(l => l.Pret)
            .ThenBy(l => l.Faction, StringComparer.CurrentCulture)
            .ThenBy(l => l.Nom, StringComparer.CurrentCulture)
            .ToList();
    }

    /// <summary>Un changement de rareté est une transcendance, sinon c'est une promotion d'une étoile.</summary>
    private static string ProchaineEtape(int progression)
    {
        string suivante = Rarete(progression + 1);
        return suivante == Rarete(progression)
            ? T("Promotion : +1 étoile", "Promotion: +1 star")
            : T("Transcendance :", "Ascension:") + $" {suivante}";
    }

    /// <summary>Alliance ou rareté absente de la réponse = 0 orbe.</summary>
    private static int NombreOrbes(Dictionary<string, List<Orbe>?>? orbes, string? alliance, string? rarete)
    {
        if (orbes is null || alliance is null || !orbes.TryGetValue(alliance, out List<Orbe>? liste)) return 0;
        return liste?.Where(o => o.Rarity == rarete).Sum(o => o.Amount) ?? 0;
    }

    private static string Alliance(string? alliance) => alliance switch
    {
        "Imperial" => T("Impérial", "Imperial"),
        null => T("alliance inconnue", "unknown alliance"),
        _ => alliance
    };

    private static List<LigneCampagne> LignesCampagnes(List<Campagne> recues, List<FicheCampagne> fiches)
    {
        var lignes = new List<LigneCampagne>();

        // Dans l'ordre du catalogue, y compris celles que l'API ne renvoie pas (pas commencées)
        foreach (FicheCampagne fiche in fiches)
        {
            Campagne? recue = recues.FirstOrDefault(c => c.Id == fiche.Id && c.Type == fiche.Type);
            lignes.Add(LigneCampagne(recue, fiche.Id, NomCampagne(fiche.Nom), fiche.Type, fiche.Combats));
        }

        // Puis les campagnes ajoutées au jeu depuis la création du catalogue
        foreach (Campagne c in recues.Where(c => !fiches.Any(f => f.Id == c.Id && f.Type == c.Type)))
            lignes.Add(LigneCampagne(c, c.Id, string.IsNullOrWhiteSpace(c.Name) ? c.Id : c.Name, c.Type, null));

        return lignes;
    }

    /// <summary>« Événement T'au » devient « T'au Event ». Les autres noms du catalogue sont déjà en anglais.</summary>
    private static string NomCampagne(string nom)
    {
        const string prefixe = "Événement ";
        return Actuelle.Anglais && nom.StartsWith(prefixe, StringComparison.Ordinal)
            ? $"{Faction(nom[prefixe.Length..])} Event"
            : nom;
    }

    private static LigneCampagne LigneCampagne(Campagne? recue, string id, string nom, string type, int? total)
    {
        bool evenement = id.StartsWith("eventCampaign", StringComparison.Ordinal);
        List<Combat> combats = recue?.Battles ?? new List<Combat>();
        int atteint;
        string etat;

        if (combats.Count == 0)
        {
            atteint = 0;
            // Un événement absent de la réponse n'est pas forcément « pas commencé »
            etat = evenement ? T("Aucune donnée reçue", "No data received") : T("Pas commencée", "Not started");
        }
        else if (evenement)
        {
            // Les combats « défi » s'intercalent dans les événements : on compte les combats accessibles.
            atteint = combats.Count;
            etat = T("Combats accessibles", "Battles available");
        }
        else
        {
            // L'API liste les combats accessibles, le dernier étant le prochain à gagner. Comme l'index
            // commence à 0, le plus grand index est aussi le nombre de combats déjà gagnés.
            atteint = combats.Max(c => c.BattleIndex);
            if (total is not null) atteint = Math.Min(atteint, total.Value);
            etat = atteint == total
                ? T("Terminée", "Completed")
                : T("En cours, prochain combat :", "In progress, next battle:") + $" {atteint + 1}";
        }

        return new LigneCampagne { Nom = nom, Type = TypeCampagne(type), Atteint = atteint, Total = total, Etat = etat };
    }

    private static string TypeCampagne(string type) => type switch
    {
        "Mirror" => T("Miroir", "Mirror"),
        "Elite" => T("Élite", "Elite"),
        "EliteMirror" => T("Élite miroir", "Elite Mirror"),
        _ => type
    };

    private static string Resume(ReponseJoueur reponse)
    {
        DetailsJoueur? details = reponse.Player?.Details;
        string texte = $"{details?.Name ?? T("Joueur", "Player")}, " +
                       T("niveau de puissance", "power level") + $" {details?.PowerLevel ?? 0}";
        if (reponse.MetaData?.LastUpdatedOn is > 0 and long maj)
            texte += T(". Données du jeu au", ". Game data as of") + $" {DateLocale(maj)}";
        if (reponse.MetaData?.ApiKeyExpiresOn is > 0 and long fin)
            texte += T(". Clé valable jusqu'au", ". Key valid until") + $" {DateLocale(fin)}";
        return texte + ".";
    }

    private static string DateLocale(long secondes)
    {
        DateTimeOffset date = DateTimeOffset.FromUnixTimeSeconds(secondes).ToLocalTime();
        // Mois en lettres en anglais : 03/04 n'a pas le même sens au Royaume-Uni et aux États-Unis
        return Actuelle.Anglais
            ? date.ToString("d MMM yyyy HH:mm", CultureInfo.InvariantCulture)
            : date.ToString("dd/MM/yyyy HH:mm");
    }
}
