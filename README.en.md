# Tacticus Export

[Français](README.fr.md) | **English**

A small, free Windows app that fetches your **Warhammer 40,000: Tacticus** player data and exports it to a file anyone can read.

> **Unofficial** tool made by a player. It is not affiliated with, or endorsed by, Snowprint Studios or Games Workshop.

**The app's interface and exported files are in French.** The main labels are translated below.

![Screenshot of the app](docs/capture.png)

## What it does

| Tab | Content |
| --- | --- |
| **Personnages** (Characters) | Unlocked or not, level, rarity, rank, active and passive ability levels, equipment levels |
| **Machines de guerre** (Machines of War) | Unlocked or not, rarity, primary and secondary ability levels |
| **Campagnes** (Campaigns) | Progress in each campaign |
| **Promotions** | Characters with enough shards for their next step, with orbs owned and required |

Each tab can be exported as `.txt` (readable as is) or `.csv` (opens in Excel).

The app only **reads** your data: it cannot change your account or the game.

## Installation

1. Download the `.zip` file of the latest version from the **Releases** section of this page.
2. Extract **all of it**: the `Donnees` folder must stay next to `TacticusExport.exe`.
3. Run `TacticusExport.exe`.

**Windows says "Unknown publisher"?** This is expected: the app is not signed, because signing certificates usually cost money. Click "More info", then "Run anyway". If you prefer, you can read the code and build it yourself (see below).

**Windows asks you to install .NET?** Accept: it is a free Microsoft component that the app needs.

## How to use it

1. Create an API key on the official website: <https://api.tacticusgame.com/settings>. Only the **Player** scope is needed.
2. Paste the key into the **Clé API** (API key) field.
3. Click **Récupérer mes données** (Fetch my data).
4. To save a tab, click its **Exporter...** (Export) button.

## What happens to my API key?

- It is sent **only** to `api.tacticusgame.com`, the game's official server, over an encrypted connection (HTTPS).
- It is **never sent** to the app's author or to any other service. There are no ads and no usage tracking.
- It is **saved only if you tick "Mémoriser la clé"** (Remember the key). Windows then encrypts it for your session, in `%AppData%\TacticusExport\cle.dat`. That file is useless on another PC or under another Windows account.
- It does **not** appear in exported files.

**To erase it:** delete the `cle.dat` file, or untick the box and fetch your data again.

**A few precautions:** never share your key, even when asking for help, and hide it in your screenshots. If in doubt, delete it on the Tacticus website and create a new one. The encryption does not protect against malware already running in your Windows session.

**To check for yourself:**

- `TacticusExport/Api/ClientTacticus.cs`: sends the key to Tacticus
- `TacticusExport/Services/CoffreCle.cs`: saves it encrypted

## Known limitations

- The API caches data: the date at the bottom of the window shows how recent it is.
- A newly released character may be missing from the locked characters. You can add it in `Donnees/personnages.json`.
- For campaign events, the number shows the battles you can access, not necessarily the ones you have won.
- The API does not provide promotion costs. If the game changes them, they can be corrected in `Donnees/couts-promotion.json`.
- Orbs are shared by all characters of the same alliance: several can be marked "Prêt" (Ready) even if you do not have enough orbs for all of them.

## Reporting a problem

Open an issue on this page, in English or French, describing what you see and what you expected. **Never include your API key.**

## Building from source

You need Windows and Visual Studio with the ".NET desktop development" workload. Open `TacticusExport.sln` and press F5. The project uses no external packages.

## Credits

- [TacticusTools](https://github.com/igormicadei/TacticusTools), for the list of characters and campaigns
- [Tacticus Planner](https://github.com/TacticusPlanner), for promotion costs and how campaign progress is read

## License and notices

The code is released under the **GPL v3** license: see the [LICENSE](LICENSE) file. This license does not cover the game's names, trademarks and data, which remain the property of their owners.

Warhammer 40,000: Tacticus © Games Workshop Limited. Warhammer 40,000, Tacticus and associated names are trademarks of Games Workshop Limited. Snowprint Studios is a trademark of Snowprint Studios AB. All rights reserved to their respective owners.
