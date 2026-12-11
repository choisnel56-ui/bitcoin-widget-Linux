#!/bin/sh
# Désinstalle Widget Bitcoin installé avec install.sh (même utilisateur, ou sudo pour l'installation système).
set -eu

if [ "$(id -u)" -eq 0 ]; then
    dest=/opt/bitcoin-widget; bin=/usr/local/bin; apps=/usr/share/applications; icons=/usr/share/icons/hicolor
else
    data=${XDG_DATA_HOME:-$HOME/.local/share}
    dest=$data/bitcoin-widget; bin=$HOME/.local/bin; apps=$data/applications; icons=$data/icons/hicolor
fi

rm -rf "$dest"
rm -f "$bin/bitcoin-widget" "$apps/bitcoin-widget.desktop" \
      "$icons/256x256/apps/bitcoin-widget.png" "$icons/scalable/apps/bitcoin-widget.svg"
rm -f "${XDG_CONFIG_HOME:-$HOME/.config}/autostart/bitcoin-widget.desktop"
echo "Widget Bitcoin est désinstallé. Les réglages restent dans ~/.config/BitcoinWidget (à supprimer si vous le souhaitez)."
