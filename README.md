# Tacticus Export

[Français](README.fr.md) | **English**

A small, free Windows app that fetches your **Warhammer 40,000: Tacticus** player data and exports it to a file anyone can read.

> **Unofficial** tool made by a player. It is not affiliated with, or endorsed by, Snowprint Studios or Games Workshop.

The app is available in **English** and **French**, exported files included. Use the **Language** list at the top right to switch.

![Screenshot of the app](docs/capture.png)

## What it does

| Tab | Content |
| --- | --- |
| **Characters** | Unlocked or not, level, rarity, rank, active and passive ability levels, equipment levels |
| **Machines of War** | Unlocked or not, rarity, primary and secondary ability levels |
| **Campaigns** | Progress in each campaign |
| **Promotions** | Characters and Machines of War with enough shards for their next step, with orbs owned and required |

By default, locked characters and campaigns you have not started are hidden. Untick the box at the bottom of the tab to show everything. Exports follow this choice.

Each tab can be exported as `.txt` (readable as is) or `.csv` (opens in Excel).

You can choose between twelve color styles: **Imperium**, **Chaos**, **Xenos**, **Adepta Sororitas**, **Astra Militarum**, **Black Legion**, **Black Templars**, **Dark Angels**, **Death Guard**, **Orks**, **Thousand Sons** and **Ultramarines**. Your language and style are remembered.

The app only **reads** your data: it cannot change your account or the game.

## Installation

1. Download the `.zip` file of the latest version from the **Releases** section of this page.
2. Extract **all of it**: the `Donnees` folder must stay next to `TacticusExport.exe`.
3. Run `TacticusExport.exe`.

**Windows says "Unknown publisher"?** This is expected: the app is not signed, because signing certificates usually cost money. Click "More info", then "Run anyway". If you prefer, you can read the code and build it yourself (see below).

**Windows asks you to install .NET?** Accept: the ".NET 10 Desktop Runtime" is a free Microsoft component that the app needs.

## How to use it

1. Create an API key on the official website: <https://api.tacticusgame.com/settings>. Only the **Player** scope is needed.
2. Paste the key into the **API key** field.
3. Click **Load my data**.
4. To save a tab, click its **Export...** button.

## What happens to my API key?

- It is sent **only** to `api.tacticusgame.com`, the game's official server, over an encrypted connection (HTTPS).
- It is **never sent** to the app's author or to any other service. There are no ads and no usage tracking.
- It is **saved only if you tick "Remember key"**. Windows then encrypts it for your session, in `%AppData%\TacticusExport\cle.dat`. That file is useless on another PC or under another Windows account.
- It does **not** appear in exported files.

**To erase it:** click **Erase key**, next to "Load my data". This deletes it from your PC, but it stays valid on the Tacticus website until you delete it there.

**A few precautions:** never share your key, even when asking for help, and hide it in your screenshots. If in doubt, delete it on the Tacticus website and create a new one. The encryption does not protect against malware already running in your Windows session.

**To check for yourself:**

- `TacticusExport/Api/ClientTacticus.cs`: sends the key to Tacticus
- `TacticusExport/Services/CoffreCle.cs`: saves it encrypted

## Known limitations

- The API caches data: the date at the bottom of the window shows how recent it is.
- A newly released character may be missing from the locked characters. You can add it in `Donnees/personnages.json`.
- For campaign events, the number shows the battles you can access, not necessarily the ones you have won.
- The API does not provide promotion costs. If the game changes them, they can be corrected in `Donnees/couts-promotion.json`.
- Orbs are shared by all characters of the same alliance: several can be marked "Ready" even if you do not have enough orbs for all of them.

## Reporting a problem

Open an issue on this page, in English or French, describing what you see and what you expected. **Never include your API key.**

## Building from source

You need Windows and Visual Studio 2026 (.NET 10) with the ".NET desktop development" workload. Open `TacticusExport.sln` and press F5. The project uses no external packages.

## Credits

- [TacticusTools](https://github.com/igormicadei/TacticusTools) (MIT), for the list of characters and campaigns
- [Tacticus Planner](https://github.com/TacticusPlanner) (AGPL v3), for promotion costs and how campaign progress is read

## License and notices

The code is released under the **GPL v3** license: see the [LICENSE](LICENSE) file. This license does not cover the game's names, trademarks and data, which remain the property of their owners.

Warhammer 40,000: Tacticus © Games Workshop Limited. Warhammer 40,000, Tacticus and associated names are trademarks of Games Workshop Limited. Snowprint Studios is a trademark of Snowprint Studios AB. All rights reserved to their respective owners.
