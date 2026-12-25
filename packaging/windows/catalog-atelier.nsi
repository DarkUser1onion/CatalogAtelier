Unicode true

!include "MUI2.nsh"

!ifndef APP_VERSION
!define APP_VERSION "0.9.0"
!endif

!define ROOT "${__FILEDIR__}\..\.."
!define APP_NAME "Catalog Atelier"
!define APP_EXE "QrCatalogGenerator.exe"

Name "${APP_NAME} ${APP_VERSION}"

OutFile "${ROOT}\artifacts\installers\windows\CatalogAtelier-${APP_VERSION}-win-x64-Setup.exe"

InstallDir "$LOCALAPPDATA\Programs\Catalog Atelier"
InstallDirRegKey HKCU "Software\CatalogAtelier" "InstallDir"

RequestExecutionLevel user

SetCompressor /SOLID lzma

Icon "${ROOT}\Assets\catalog-atelier.ico"
UninstallIcon "${ROOT}\Assets\catalog-atelier.ico"

VIProductVersion "${APP_VERSION}.0"
VIAddVersionKey "ProductName" "Catalog Atelier"
VIAddVersionKey "ProductVersion" "${APP_VERSION}"
VIAddVersionKey "CompanyName" "DarkUser1onion"
VIAddVersionKey "FileDescription" "Catalog Atelier Installer"

!define MUI_ABORTWARNING
!define MUI_ICON "${ROOT}\Assets\catalog-atelier.ico"
!define MUI_UNICON "${ROOT}\Assets\catalog-atelier.ico"

!define MUI_FINISHPAGE_RUN "$INSTDIR\${APP_EXE}"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "Russian"
!insertmacro MUI_LANGUAGE "English"

Section "Install"

    SetOutPath "$INSTDIR"

    File /r "${ROOT}\artifacts\windows\publish\*.*"

    File "${ROOT}\Assets\catalog-atelier.ico"

    ; Include project and third-party license information.
    SetOutPath "$INSTDIR"

    File "${ROOT}\LICENSE"
    File "${ROOT}\COPYRIGHT"
    File "${ROOT}\THIRD-PARTY-NOTICES.md"

    SetOutPath "$INSTDIR\licenses\third-party"
    File /r "${ROOT}\licenses\third-party\*.*"

    WriteRegStr HKCU "Software\CatalogAtelier" "InstallDir" "$INSTDIR"

    CreateDirectory "$SMPROGRAMS\Catalog Atelier"

    CreateShortCut \
        "$SMPROGRAMS\Catalog Atelier\Catalog Atelier.lnk" \
        "$INSTDIR\${APP_EXE}" \
        "" \
        "$INSTDIR\catalog-atelier.ico"

    CreateShortCut \
        "$DESKTOP\Catalog Atelier.lnk" \
        "$INSTDIR\${APP_EXE}" \
        "" \
        "$INSTDIR\catalog-atelier.ico"

    WriteUninstaller "$INSTDIR\Uninstall.exe"

SectionEnd

Section "Uninstall"

    Delete "$SMPROGRAMS\Catalog Atelier\Catalog Atelier.lnk"

    RMDir "$SMPROGRAMS\Catalog Atelier"

    Delete "$DESKTOP\Catalog Atelier.lnk"

    DeleteRegKey HKCU "Software\CatalogAtelier"

    RMDir /r "$INSTDIR"

SectionEnd
