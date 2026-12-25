#!/usr/bin/env bash
set -euo pipefail

RID="${1:?Runtime identifier required}"
VERSION="${2:?Version required}"

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"

PUBLISH="$ROOT/artifacts/macos/$RID/publish"
OUTPUT="$ROOT/artifacts/installers/macos"
APP="$ROOT/artifacts/macos/Catalog Atelier.app"
ICONSET="$ROOT/artifacts/macos/CatalogAtelier.iconset"

rm -rf "$APP" "$ICONSET"

mkdir -p \
    "$APP/Contents/MacOS" \
    "$APP/Contents/Resources" \
    "$ICONSET" \
    "$OUTPUT"

# Create macOS iconset.

cp "$ROOT/Assets/Branding/catalog-atelier-16.png" \
   "$ICONSET/icon_16x16.png"

cp "$ROOT/Assets/Branding/catalog-atelier-32.png" \
   "$ICONSET/icon_16x16@2x.png"

cp "$ROOT/Assets/Branding/catalog-atelier-32.png" \
   "$ICONSET/icon_32x32.png"

cp "$ROOT/Assets/Branding/catalog-atelier-64.png" \
   "$ICONSET/icon_32x32@2x.png"

cp "$ROOT/Assets/Branding/catalog-atelier-128.png" \
   "$ICONSET/icon_128x128.png"

cp "$ROOT/Assets/Branding/catalog-atelier-256.png" \
   "$ICONSET/icon_128x128@2x.png"

cp "$ROOT/Assets/Branding/catalog-atelier-256.png" \
   "$ICONSET/icon_256x256.png"

cp "$ROOT/Assets/Branding/catalog-atelier-512.png" \
   "$ICONSET/icon_256x256@2x.png"

cp "$ROOT/Assets/Branding/catalog-atelier-512.png" \
   "$ICONSET/icon_512x512.png"

cp "$ROOT/Assets/Branding/catalog-atelier-1024.png" \
   "$ICONSET/icon_512x512@2x.png"

iconutil -c icns "$ICONSET" \
    -o "$APP/Contents/Resources/CatalogAtelier.icns"

# Copy published application.

cp -R "$PUBLISH/." "$APP/Contents/MacOS/"

# Include project and third-party license information in the app bundle.
LICENSES="$APP/Contents/Resources"

mkdir -p "$LICENSES/licenses/third-party"

install -m 644 \
    "$ROOT/LICENSE" \
    "$ROOT/COPYRIGHT" \
    "$ROOT/THIRD-PARTY-NOTICES.md" \
    "$LICENSES/"

cp -a "$ROOT/licenses/third-party/." \
    "$LICENSES/licenses/third-party/"

chmod +x "$APP/Contents/MacOS/QrCatalogGenerator"

# Create Info.plist.

cat > "$APP/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC
 "-//Apple//DTD PLIST 1.0//EN"
 "http://www.apple.com/DTDs/PropertyList-1.0.dtd">

<plist version="1.0">
<dict>

    <key>CFBundleName</key>
    <string>Catalog Atelier</string>

    <key>CFBundleDisplayName</key>
    <string>Catalog Atelier</string>

    <key>CFBundleIdentifier</key>
    <string>com.darkuser1onion.catalogatelier</string>

    <key>CFBundleExecutable</key>
    <string>QrCatalogGenerator</string>

    <key>CFBundleIconFile</key>
    <string>CatalogAtelier.icns</string>

    <key>CFBundlePackageType</key>
    <string>APPL</string>

    <key>CFBundleVersion</key>
    <string>$VERSION</string>

    <key>CFBundleShortVersionString</key>
    <string>$VERSION</string>

    <key>CFBundleInfoDictionaryVersion</key>
    <string>6.0</string>

    <key>NSHighResolutionCapable</key>
    <true/>

</dict>
</plist>
PLIST

plutil -lint "$APP/Contents/Info.plist"

# Create DMG.

hdiutil create \
    -volname "Catalog Atelier" \
    -srcfolder "$APP" \
    -ov \
    -format UDZO \
    "$OUTPUT/CatalogAtelier-${VERSION}-${RID}.dmg"

rm -rf "$ICONSET"

echo "Created macOS package successfully."
