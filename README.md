# Widget Bitcoin pour Linux

> Version Linux du [Widget Bitcoin](https://github.com/choisnel56-ui/bitcoin-widget) pour Windows, avec le même aspect. La page du widget Windows présente les deux versions.

Petit widget de bureau qui affiche le cours du Bitcoin en direct, en euros ou en dollars, avec sa variation sur 24 heures et la courbe des dernières 24 heures.

![Widget Bitcoin pour Linux](docs/bitcoin-linux.png)

## Fonctions

- **Cours du Bitcoin** en euros ou en dollars, actualisé toutes les minutes.
- **Variation sur 24 heures** : ▲ en ambre quand le cours monte, ▼ en rose quand il baisse.
- **Courbe des dernières 24 heures**, rechargée toutes les 5 minutes.
- Plus haut et plus bas des 24 heures dans l'info-bulle, au survol du widget.
- Sans connexion, le widget affiche « Hors ligne » et réessaie une minute plus tard.
- Clic droit : euro ou dollar, premier plan, actualiser, opacité, démarrage automatique à l'ouverture de session, réduire, quitter.
- Largeur réglable : tirez le bord droit du widget avec la souris (le texte garde sa taille). La largeur est retenue.

Les données viennent de l'API publique gratuite de [CoinGecko](https://www.coingecko.com/). Aucun compte ni clé n'est nécessaire.

## Prérequis

- Linux 64 bits (x86-64) avec un bureau graphique (GNOME, KDE Plasma, Xfce…).
- Une connexion Internet.
- Rien d'autre à installer : le paquet contient sa propre version de .NET.

## Installation

### Paquet Debian / Ubuntu (recommandé)

1. Téléchargez `bitcoin-widget_x.y.z_amd64.deb` dans la page **Releases** du dépôt.
2. Si vous le souhaitez, vérifiez son empreinte SHA-256, indiquée dans la release :
   ```bash
   sha256sum bitcoin-widget_1.1.0_amd64.deb
   ```
3. Installez-le :
   ```bash
   sudo apt install ./bitcoin-widget_1.1.0_amd64.deb
   ```

« Widget Bitcoin » apparaît dans le menu des applications. Pour le désinstaller : `sudo apt remove bitcoin-widget`.

### Archive .tar.gz (toutes distributions)

```bash
sha256sum bitcoin-widget-1.1.0-linux-x64.tar.gz      # à comparer avec la release
tar xzf bitcoin-widget-1.1.0-linux-x64.tar.gz
cd bitcoin-widget-1.1.0-linux-x64
./install.sh            # pour vous seul, sans mot de passe
# ou : sudo ./install.sh  pour tous les utilisateurs
```

Pour le désinstaller : `./uninstall.sh` (ou `sudo ./uninstall.sh`).

## Utilisation

- Faites glisser le widget pour le déplacer. L'épingle le garde au premier plan, le tiret le réduit et la croix le ferme.
- Les réglages (position, devise, opacité…) sont enregistrés dans `~/.config/BitcoinWidget/settings.json`. Les erreurs de connexion sont notées dans `~/.config/BitcoinWidget/error.log`.

| Commande | Effet |
|---|---|
| `bitcoin-widget --capture <fichier.png>` | Enregistre une image du widget après quelques secondes, puis quitte. |
| `bitcoin-widget --version` | Affiche la version. |

Sur un bureau **Wayland** (GNOME par défaut), le widget passe par XWayland : tout fonctionne, mais certains bureaux ignorent « toujours au premier plan » ou la position enregistrée.

## Compiler depuis les sources

Prérequis : le [SDK .NET 10](https://dotnet.microsoft.com/download) (sous Linux ou Windows) et Python 3 pour les paquets.

```bash
dotnet publish BitcoinWidget.csproj -c Release -r linux-x64 --self-contained -o publish/linux-x64 -p:DebugType=none -p:DebugSymbols=false
python3 packaging/build_packages.py publish/linux-x64 1.1.0 dist
```

Le script produit dans `dist/` le paquet `.deb`, l'archive `.tar.gz` et leurs empreintes SHA-256. Il n'a pas besoin de `dpkg-deb` et fonctionne aussi sous Windows.

## Technologies

- C# / .NET 10
- [Avalonia UI](https://avaloniaui.net/) pour l'interface (équivalent multiplateforme de WPF)
- API publique [CoinGecko](https://www.coingecko.com/en/api)

## Licence

MIT : voir [LICENSE](LICENSE). Les composants tiers inclus dans les paquets sont listés dans [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
