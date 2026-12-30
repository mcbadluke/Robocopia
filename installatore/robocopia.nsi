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
VIAddVersionKey /LANG=1040 "ProductName" "Robocopia"
VIAddVersionKey /LANG=1040 "FileDescription" "Installazione di Robocopia"
VIAddVersionKey /LANG=1040 "FileVersion" "${VERSIONE}"
VIAddVersionKey /LANG=1040 "ProductVersion" "${VERSIONE}"
VIAddVersionKey /LANG=1040 "LegalCopyright" "Licenza MIT"

!define MUI_ICON "..\src\Robocopia\robocopia.ico"
!define MUI_UNICON "..\src\Robocopia\robocopia.ico"
!define MUI_WELCOMEFINISHPAGE_BITMAP "lato.bmp"
!define MUI_WELCOMEPAGE_TITLE "Installa Robocopia ${VERSIONE}"
!define MUI_WELCOMEPAGE_TEXT "Il programma verrà installato in:$\r$\n$INSTDIR$\r$\n$\r$\nVerrà aggiunto un collegamento al menu Start. Per toglierlo: Impostazioni, App, App installate.$\r$\n$\r$\nScegli Installa per continuare."
!define MUI_FINISHPAGE_TITLE "Robocopia è installato"
!define MUI_FINISHPAGE_TEXT "Lo trovi nel menu Start.$\r$\n$\r$\nPer averlo anche nel menu del tasto destro, apri Robocopia e vai in Altre opzioni."
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Italian"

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
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Robocopia è aperto. Chiudilo, poi scegli Riprova." /SD IDCANCEL IDRETRY +3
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
