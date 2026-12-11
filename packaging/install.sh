#!/bin/sh
# Installe Widget Bitcoin à partir de l'archive .tar.gz.
#   ./install.sh          installation pour l'utilisateur courant (sans mot de passe)
#   sudo ./install.sh     installation pour tous les utilisateurs
set -eu

here=$(cd "$(dirname "$0")" && pwd)

if [ "$(id -u)" -eq 0 ]; then
    dest=/opt/bitcoin-widget
    bin=/usr/local/bin
    apps=/usr/share/applications
    icons=/usr/share/icons/hicolor
else
    data=${XDG_DATA_HOME:-$HOME/.local/share}
    dest=$data/bitcoin-widget
    bin=$HOME/.local/bin
    apps=$data/applications
    icons=$data/icons/hicolor
fi

echo "Installation dans $dest"
rm -rf "$dest"
mkdir -p "$dest" "$bin" "$apps" "$icons/256x256/apps" "$icons/scalable/apps"
cp -R "$here/app/." "$dest/"
chmod 755 "$dest/bitcoin-widget"
ln -sf "$dest/bitcoin-widget" "$bin/bitcoin-widget"

cp "$here/bitcoin-widget.png" "$icons/256x256/apps/bitcoin-widget.png"
cp "$here/bitcoin-widget.svg" "$icons/scalable/apps/bitcoin-widget.svg"
# Chemin complet : ~/.local/bin n'est pas toujours dans le PATH du menu des applications.
sed "s|^Exec=.*|Exec=$dest/bitcoin-widget|" "$here/bitcoin-widget.desktop" > "$apps/bitcoin-widget.desktop"

command -v update-desktop-database >/dev/null 2>&1 && update-desktop-database -q "$apps" || true
command -v gtk-update-icon-cache >/dev/null 2>&1 && gtk-update-icon-cache -q -t "$icons" || true

echo "Terminé. « Widget Bitcoin » est dans le menu des applications."
case ":$PATH:" in
    *":$bin:"*) echo "Commande : bitcoin-widget" ;;
    *) echo "Commande : $bin/bitcoin-widget (ou simplement « bitcoin-widget » après la prochaine ouverture de session)" ;;
esac
