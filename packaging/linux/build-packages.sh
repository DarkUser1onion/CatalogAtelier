#!/usr/bin/env bash
set -euo pipefail

VERSION="${1:?Version required}"

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"

PUBLISH="$ROOT/artifacts/linux-x64"
OUTPUT="$ROOT/artifacts/installers/linux"

APPDIR="$ROOT/artifacts/appimage/CatalogAtelier.AppDir"
DEB="$ROOT/artifacts/deb/catalog-atelier"

mkdir -p "$OUTPUT"

rm -rf "$APPDIR" "$DEB"

# Copy project and third-party license information into a package.
copy_project_licenses() {
    local destination="$1"

    mkdir -p "$destination/licenses/third-party"

    install -m 644 \
        "$ROOT/LICENSE" \
        "$ROOT/COPYRIGHT" \
        "$ROOT/THIRD-PARTY-NOTICES.md" \
        "$destination/"

    cp -a "$ROOT/licenses/third-party/." \
        "$destination/licenses/third-party/"
}

# Build AppImage AppDir.

mkdir -p \
    "$APPDIR/usr/bin" \
    "$APPDIR/usr/share/applications" \
    "$APPDIR/usr/share/icons/hicolor/512x512/apps"

cp -a "$PUBLISH/." "$APPDIR/usr/bin/"

copy_project_licenses "$APPDIR/usr/share/doc/catalog-atelier"

cp "$ROOT/Assets/catalog-atelier.png" \
   "$APPDIR/catalog-atelier.png"

cp "$ROOT/Assets/catalog-atelier.png" \
   "$APPDIR/usr/share/icons/hicolor/512x512/apps/catalog-atelier.png"

ln -sf catalog-atelier.png "$APPDIR/.DirIcon"

cat > "$APPDIR/catalog-atelier.desktop" <<DESKTOP
[Desktop Entry]
Type=Application
Name=Catalog Atelier
GenericName=QR Catalog Manager
Comment=Управление товарными каталогами и генерация QR-кодов
Exec=AppRun
Icon=catalog-atelier
Terminal=false
Categories=Office;Utility;
StartupNotify=true
DESKTOP

cp "$APPDIR/catalog-atelier.desktop" \
   "$APPDIR/usr/share/applications/"

cat > "$APPDIR/AppRun" <<'APPRUN'
#!/bin/sh

HERE="$(dirname "$(readlink -f "$0")")"

exec "$HERE/usr/bin/QrCatalogGenerator" "$@"
APPRUN

chmod +x "$APPDIR/AppRun"

desktop-file-validate "$APPDIR/catalog-atelier.desktop"

# Download pinned AppImage tool.

TOOL="$ROOT/artifacts/appimagetool-x86_64.AppImage"

curl -fL --retry 3 \
    "https://github.com/AppImage/appimagetool/releases/download/1.9.1/appimagetool-x86_64.AppImage" \
    -o "$TOOL"

chmod +x "$TOOL"

APPIMAGE="$OUTPUT/CatalogAtelier-${VERSION}-linux-x86_64.AppImage"

ARCH=x86_64 APPIMAGE_EXTRACT_AND_RUN=1 \
    "$TOOL" "$APPDIR" "$APPIMAGE"

chmod +x "$APPIMAGE"

# Build Debian package.

mkdir -p \
    "$DEB/DEBIAN" \
    "$DEB/opt/catalog-atelier" \
    "$DEB/usr/bin" \
    "$DEB/usr/share/applications" \
    "$DEB/usr/share/icons/hicolor/512x512/apps"

cp -a "$PUBLISH/." "$DEB/opt/catalog-atelier/"

copy_project_licenses "$DEB/usr/share/doc/catalog-atelier"

cat > "$DEB/usr/bin/catalog-atelier" <<'LAUNCHER'
#!/bin/sh
exec /opt/catalog-atelier/QrCatalogGenerator "$@"
LAUNCHER

chmod +x "$DEB/usr/bin/catalog-atelier"

cat > "$DEB/usr/share/applications/catalog-atelier.desktop" <<'DESKTOP'
[Desktop Entry]
Type=Application
Name=Catalog Atelier
GenericName=QR Catalog Manager
Comment=Управление товарными каталогами и генерация QR-кодов
Exec=catalog-atelier
Icon=catalog-atelier
Terminal=false
Categories=Office;Utility;
StartupNotify=true
DESKTOP

cp "$ROOT/Assets/catalog-atelier.png" \
   "$DEB/usr/share/icons/hicolor/512x512/apps/catalog-atelier.png"

desktop-file-validate \
    "$DEB/usr/share/applications/catalog-atelier.desktop"

cat > "$DEB/DEBIAN/control" <<CONTROL
Package: catalog-atelier
Version: $VERSION
Section: utils
Priority: optional
Architecture: amd64
Maintainer: DarkUser1onion
Homepage: https://github.com/DarkUser1onion/CatalogAtelier
Depends: libc6, libgcc-s1, libgssapi-krb5-2, libstdc++6, zlib1g, libssl3 | libssl3t64, libicu74 | libicu76 | libicu78, libx11-6, libice6, libsm6, libfontconfig1, libwayland-client0, libxkbcommon0, libegl1, libgl1
Description: Desktop application for product catalogs and QR generation.
 Catalog Atelier imports Excel catalogs, generates QR codes
 and exports workbooks with QR images.
CONTROL

dpkg-deb --build --root-owner-group \
    "$DEB" \
    "$OUTPUT/CatalogAtelier-${VERSION}-amd64.deb"

echo "Created Linux packages successfully."
