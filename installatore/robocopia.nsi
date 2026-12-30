; Installatore di Robocopia. Dalla cartella principale, dopo aver compilato il programma:
;   makensis installatore/robocopia.nsi
; Copia il programma in Programmi, crea il collegamento nel menu Start e il disinstallatore. Nient'altro.
Unicode true
ManifestDPIAware true
SetCompressor /SOLID lzma
RequestExecutionLevel admin

!include MUI2.nsh
!include FileFunc.nsh
!include LogicLib.nsh

!define EXE "..\src\Robocopia\bin\Release\net48\Robocopia.exe"
!getdllversion "${EXE}" V
!define VERSIONE "${V1}.${V2}.${V3}"
!define CHIAVE "Software\Microsoft\Windows\CurrentVersion\Uninstall\Robocopia"

Name "Robocopia"
OutFile "..\pacchetto\Robocopia-${VERSIONE}-Setup.exe"
InstallDir "$PROGRAMFILES64\Robocopia"
BrandingText "Robocopia ${VERSIONE}"
ShowInstDetails nevershow
ShowUninstDetails nevershow

VIProductVersion "${VERSIONE}.0"
VIAddVersionKey /LANG=0 "ProductName" "Robocopia"
VIAddVersionKey /LANG=0 "FileDescription" "Robocopia Setup"
VIAddVersionKey /LANG=0 "FileVersion" "${VERSIONE}"
VIAddVersionKey /LANG=0 "ProductVersion" "${VERSIONE}"
VIAddVersionKey /LANG=0 "LegalCopyright" "MIT License"

!define MUI_ICON "..\src\Robocopia\robocopia.ico"
!define MUI_UNICON "..\src\Robocopia\robocopia.ico"
!define MUI_WELCOMEFINISHPAGE_BITMAP "lato.bmp"
!define MUI_WELCOMEPAGE_TITLE "$(BenvenutoTitolo)"
!define MUI_WELCOMEPAGE_TEXT "$(BenvenutoTesto)"
!define MUI_FINISHPAGE_TITLE "$(FineTitolo)"
!define MUI_FINISHPAGE_TEXT "$(FineTesto)"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
; La lingua è quella di Windows; se non c'è si usa la prima, l'inglese.
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "Italian"
!insertmacro MUI_LANGUAGE "Spanish"
!insertmacro MUI_LANGUAGE "French"
!insertmacro MUI_LANGUAGE "German"
LangString BenvenutoTitolo ${LANG_ENGLISH} "Install Robocopia ${VERSIONE}"
LangString BenvenutoTesto ${LANG_ENGLISH} "The program will be installed in:$\r$\n$INSTDIR$\r$\n$\r$\nA shortcut will be added to the Start menu. To remove it: Settings, Apps, Installed apps.$\r$\n$\r$\nClick Install to continue."
LangString FineTitolo ${LANG_ENGLISH} "Robocopia is installed"
LangString FineTesto ${LANG_ENGLISH} "You will find it in the Start menu.$\r$\n$\r$\nTo add it to the right-click menu as well, open Robocopia and go to More options."
LangString Aperto ${LANG_ENGLISH} "Robocopia is open. Close it, then click Retry."
LangString BenvenutoTitolo ${LANG_ITALIAN} "Installa Robocopia ${VERSIONE}"
LangString BenvenutoTesto ${LANG_ITALIAN} "Il programma verrà installato in:$\r$\n$INSTDIR$\r$\n$\r$\nVerrà aggiunto un collegamento al menu Start. Per toglierlo: Impostazioni, App, App installate.$\r$\n$\r$\nScegli Installa per continuare."
LangString FineTitolo ${LANG_ITALIAN} "Robocopia è installato"
LangString FineTesto ${LANG_ITALIAN} "Lo trovi nel menu Start.$\r$\n$\r$\nPer averlo anche nel menu del tasto destro, apri Robocopia e vai in Altre opzioni."
LangString Aperto ${LANG_ITALIAN} "Robocopia è aperto. Chiudilo, poi scegli Riprova."
LangString BenvenutoTitolo ${LANG_SPANISH} "Instalar Robocopia ${VERSIONE}"
LangString BenvenutoTesto ${LANG_SPANISH} "El programa se instalará en:$\r$\n$INSTDIR$\r$\n$\r$\nSe añadirá un acceso directo al menú Inicio. Para quitarlo: Configuración, Aplicaciones, Aplicaciones instaladas.$\r$\n$\r$\nPulsa Instalar para continuar."
LangString FineTitolo ${LANG_SPANISH} "Robocopia está instalado"
LangString FineTesto ${LANG_SPANISH} "Lo encontrarás en el menú Inicio.$\r$\n$\r$\nPara tenerlo también en el menú contextual, abre Robocopia y ve a Más opciones."
LangString Aperto ${LANG_SPANISH} "Robocopia está abierto. Ciérralo y pulsa Reintentar."
LangString BenvenutoTitolo ${LANG_FRENCH} "Installer Robocopia ${VERSIONE}"
LangString BenvenutoTesto ${LANG_FRENCH} "Le programme sera installé dans :$\r$\n$INSTDIR$\r$\n$\r$\nUn raccourci sera ajouté au menu Démarrer. Pour le supprimer : Paramètres, Applications, Applications installées.$\r$\n$\r$\nCliquez sur Installer pour continuer."
LangString FineTitolo ${LANG_FRENCH} "Robocopia est installé"
LangString FineTesto ${LANG_FRENCH} "Vous le trouverez dans le menu Démarrer.$\r$\n$\r$\nPour l'avoir aussi dans le menu contextuel, ouvrez Robocopia puis Autres options."
LangString Aperto ${LANG_FRENCH} "Robocopia est ouvert. Fermez-le, puis cliquez sur Réessayer."
LangString BenvenutoTitolo ${LANG_GERMAN} "Robocopia ${VERSIONE} installieren"
LangString BenvenutoTesto ${LANG_GERMAN} "Das Programm wird installiert in:$\r$\n$INSTDIR$\r$\n$\r$\nIm Startmenü wird eine Verknüpfung hinzugefügt. Zum Entfernen: Einstellungen, Apps, Installierte Apps.$\r$\n$\r$\nKlicken Sie auf Installieren, um fortzufahren."
LangString FineTitolo ${LANG_GERMAN} "Robocopia ist installiert"
LangString FineTesto ${LANG_GERMAN} "Sie finden es im Startmenü.$\r$\n$\r$\nUm es auch im Kontextmenü zu haben, öffnen Sie Robocopia und gehen Sie zu Weitere Optionen."
LangString Aperto ${LANG_GERMAN} "Robocopia ist geöffnet. Schließen Sie es und klicken Sie auf Wiederholen."

; Se il programma è aperto si ferma e lo dice: chiuderlo a forza potrebbe interrompere una copia.
!macro AttendiChiusura
  ${Do}
    ${IfNot} ${FileExists} "$INSTDIR\Robocopia.exe"
      ${ExitDo}
    ${EndIf}
    ClearErrors
    FileOpen $0 "$INSTDIR\Robocopia.exe" a
    ${IfNot} ${Errors}
      FileClose $0
      ${ExitDo}
    ${EndIf}
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "$(Aperto)" /SD IDCANCEL IDRETRY +3
    SetErrorLevel 2
    Quit
  ${Loop}
!macroend

Function .onInit
  SetRegView 64
  SetShellVarContext all
FunctionEnd

Function un.onInit
  SetRegView 64
  SetShellVarContext all
FunctionEnd

Section "Robocopia"
  !insertmacro AttendiChiusura
  SetOutPath "$INSTDIR"
  File "${EXE}"
  File "/oname=LICENZA.txt" "..\LICENSE"
  File "..\src\Robocopia\Caratteri\LICENZA-KodeMono.txt"
  WriteUninstaller "$INSTDIR\Disinstalla.exe"
  CreateShortcut "$SMPROGRAMS\Robocopia.lnk" "$INSTDIR\Robocopia.exe"

  WriteRegStr HKLM "${CHIAVE}" "DisplayName" "Robocopia"
  WriteRegStr HKLM "${CHIAVE}" "DisplayVersion" "${VERSIONE}"
  WriteRegStr HKLM "${CHIAVE}" "DisplayIcon" "$INSTDIR\Robocopia.exe"
  WriteRegStr HKLM "${CHIAVE}" "Publisher" "mcbadluke"
  WriteRegStr HKLM "${CHIAVE}" "URLInfoAbout" "https://github.com/mcbadluke/Robocopia"
  WriteRegStr HKLM "${CHIAVE}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${CHIAVE}" "UninstallString" '"$INSTDIR\Disinstalla.exe"'
  WriteRegStr HKLM "${CHIAVE}" "QuietUninstallString" '"$INSTDIR\Disinstalla.exe" /S'
  WriteRegDWORD HKLM "${CHIAVE}" "NoModify" 1
  WriteRegDWORD HKLM "${CHIAVE}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  WriteRegDWORD HKLM "${CHIAVE}" "EstimatedSize" $0
SectionEnd

; Toglie la voce del tasto destro solo se apre questa installazione, non un'altra copia del programma.
!macro TogliVoce GRUPPO SEGNAPOSTO
  ReadRegStr $3 HKU "$2\Software\Classes\${GRUPPO}\shell\Robocopia\command" ""
  ${If} $3 == '"$INSTDIR\Robocopia.exe" "${SEGNAPOSTO}\."'
    DeleteRegKey HKU "$2\Software\Classes\${GRUPPO}\shell\Robocopia"
  ${EndIf}
!macroend

Section "Uninstall"
  !insertmacro AttendiChiusura
  ; La voce è per utente: chi disinstalla come amministratore può non essere chi l'ha aggiunta.
  StrCpy $1 0
  ${Do}
    EnumRegKey $2 HKU "" $1
    ${If} $2 == ""
      ${ExitDo}
    ${EndIf}
    !insertmacro TogliVoce "Directory" "%1"
    !insertmacro TogliVoce "Directory\Background" "%V"
    !insertmacro TogliVoce "Drive" "%1"
    IntOp $1 $1 + 1
  ${Loop}
  Delete "$SMPROGRAMS\Robocopia.lnk"
  Delete "$INSTDIR\Robocopia.exe"
  Delete "$INSTDIR\LICENZA.txt"
  Delete "$INSTDIR\LICENZA-KodeMono.txt"
  Delete "$INSTDIR\Disinstalla.exe"
  ; Senza /r: se nella cartella c'è altro, resta dov'è.
  RMDir "$INSTDIR"
  DeleteRegKey HKLM "${CHIAVE}"
SectionEnd
