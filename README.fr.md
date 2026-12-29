# Tacticus Export

**Français** | [English](README.md)

Petite application Windows gratuite qui récupère tes données du jeu **Warhammer 40,000: Tacticus** et les exporte dans un fichier lisible par tous.

> Outil **non officiel**, créé par un joueur. Il n'est ni affilié à Snowprint Studios ou à Games Workshop, ni approuvé par eux.

![Capture de l'application](docs/capture.png)

## Ce que fait l'application

| Onglet | Contenu |
| --- | --- |
| **Personnages** | Débloqué ou non, niveau, rareté, rang, compétences active et passive, niveau des équipements |
| **Machines de guerre** | Débloquée ou non, rareté, compétences principale et secondaire |
| **Campagnes** | Niveau atteint dans chaque campagne |
| **Promotions** | Personnages et machines de guerre qui ont assez de shards pour leur prochaine étape, orbes possédés et requis |

Par défaut, les personnages non débloqués et les campagnes non entamées sont masqués. Décoche la case en bas de l'onglet pour tout afficher. Les exports tiennent compte de ce choix.

Chaque onglet s'exporte en `.txt` (à lire tel quel) ou en `.csv` (à ouvrir dans Excel).

L'application existe en **français** et en **anglais**, exports compris, avec douze styles de couleurs : **Imperium**, **Chaos**, **Xenos**, **Adepta Sororitas**, **Astra Militarum**, **Black Legion**, **Black Templars**, **Dark Angels**, **Death Guard**, **Orks**, **Thousand Sons** et **Ultramarines**. Tes choix sont mémorisés.

L'application **lit** seulement tes données : elle ne peut modifier ni ton compte ni le jeu.

## Installation

1. Télécharge le fichier `.zip` de la dernière version dans la rubrique **Releases** de cette page.
2. Décompresse-le **en entier** : le dossier `Donnees` doit rester à côté de `TacticusExport.exe`.
3. Lance `TacticusExport.exe`.

**Windows affiche « éditeur inconnu » ?** C'est normal : l'application n'est pas signée, car un certificat de signature est généralement payant. Clique sur « Informations complémentaires », puis « Exécuter quand même ». Si tu préfères, tu peux lire le code et le compiler toi-même (voir plus bas).

**Windows demande d'installer .NET ?** Accepte : « .NET 10 Desktop Runtime » est un composant gratuit de Microsoft, nécessaire à l'application.

## Utilisation

1. Crée une clé API sur le site officiel : <https://api.tacticusgame.com/settings>. Seul le droit **Player** est nécessaire.
2. Colle la clé dans l'application.
3. Clique sur **Récupérer mes données**.
4. Pour enregistrer un onglet, clique sur son bouton **Exporter...**.

## Que devient ma clé API ?

- Elle est envoyée **uniquement** à `api.tacticusgame.com`, le serveur officiel du jeu, par une connexion chiffrée (HTTPS).
- Elle n'est **jamais transmise** à l'auteur de l'application ni à un autre service. Il n'y a ni publicité ni statistiques d'utilisation.
- Elle n'est **enregistrée que si tu coches « Mémoriser la clé »**. Windows la chiffre alors pour ta session, dans `%AppData%\TacticusExport\cle.dat`. Ce fichier est inutilisable depuis un autre PC ou un autre compte Windows.
- Elle n'apparaît **pas** dans les fichiers exportés.

**Pour l'effacer :** clique sur **Effacer la clé**, à côté de « Récupérer mes données ». Elle est supprimée de ton PC, mais reste valable sur le site de Tacticus tant que tu ne l'y supprimes pas.

**Quelques précautions :** ne partage jamais ta clé, même pour demander de l'aide, et cache-la sur tes captures d'écran. En cas de doute, supprime-la sur le site de Tacticus et crées-en une autre. Le chiffrement ne protège pas contre un logiciel malveillant déjà actif dans ta session Windows.

**Pour vérifier par toi-même :**

- `TacticusExport/Api/ClientTacticus.cs` : l'envoi de la clé à Tacticus
- `TacticusExport/Services/CoffreCle.cs` : son enregistrement chiffré

## Limites connues

- L'API garde les données en cache : la date affichée en bas de la fenêtre indique de quand elles datent.
- Un personnage sorti récemment peut manquer dans la liste des non débloqués. Elle se complète dans `Donnees/personnages.json`.
- Pour les campagnes d'événement, le chiffre indique les combats accessibles, pas forcément gagnés.
- Les coûts de promotion ne sont pas fournis par l'API. Si le jeu les change, ils se corrigent dans `Donnees/couts-promotion.json`.
- Les orbes sont partagés entre les personnages d'une même alliance : plusieurs peuvent être « Prêt » sans que tu aies assez d'orbes pour tous.

## Signaler un problème

Ouvre une *issue* sur cette page en décrivant ce que tu vois et ce que tu attendais. **N'y mets jamais ta clé API.**

## Compiler le code

Il faut Windows et Visual Studio 2026 (.NET 10) avec la charge de travail « Développement .NET Desktop ». Ouvre `TacticusExport.sln` et lance avec F5. Le projet n'utilise aucun paquet externe.

## Remerciements

- [TacticusTools](https://github.com/igormicadei/TacticusTools) (MIT), pour la liste des personnages et des campagnes
- [Tacticus Planner](https://github.com/TacticusPlanner) (AGPL v3), pour les coûts de promotion et la lecture de la progression des campagnes

## Licence et mentions

Le code est distribué sous licence **GPL v3** : voir le fichier [LICENSE](LICENSE). Cette licence ne couvre pas les noms, marques et données du jeu, qui restent à leurs propriétaires.

Warhammer 40,000: Tacticus © Games Workshop Limited. Warhammer 40,000, Tacticus et les noms associés sont des marques de Games Workshop Limited. Snowprint Studios est une marque de Snowprint Studios AB. Tous droits réservés à leurs propriétaires respectifs.
