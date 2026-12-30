# Robocopia

Interfaccia grafica in italiano per Robocopy, per Windows 11. Un solo file, `Robocopia.exe`: niente da installare e nessun diritto di amministratore.

![Robocopia con tema chiaro e scuro](docs/robocopia.png)

## Uso

1. Scegli o trascina origine e destinazione. Con **Copia anche la cartella** attivo, `C:\Foto` copiata in `D:\Backup` finisce in `D:\Backup\Foto`; se lo disattivi, il contenuto finisce direttamente in `D:\Backup`. La finestra mostra sempre dove andranno i file.
2. Premi **Anteprima** per vedere che cosa succederebbe senza toccare alcun file.
3. Premi **Avvia copia**. Puoi annullare in ogni momento; ripetendo la copia si riparte dai file mancanti.
4. Alla fine il riepilogo elenca i file non riusciti, con il motivo.

Il programma non è firmato: al primo avvio Windows può mostrare "PC protetto da Windows". Scegli *Ulteriori informazioni*, poi *Esegui comunque*.

## Impostazioni predefinite

| Opzione | Significato |
|---|---|
| `/E` | include le sottocartelle, anche vuote |
| `/XJ` | salta i collegamenti ad altre cartelle (junction) |
| `/R:2 /W:2` | dopo un errore riprova 2 volte, aspettando 2 secondi |
| `/XF Thumbs.db desktop.ini` | esclude i file di servizio di Windows (si può disattivare) |

La finestra mostra sempre il comando con le opzioni scelte. In più Robocopia aggiunge opzioni che riguardano solo il registro (`/XX /BYTES /FP /NDL /NC /NJH /UNILOG`).

Tema chiaro o scuro, colore principale e contrasto elevato seguono le impostazioni di Windows.

## Protezioni

- `/MIR`, `/PURGE` e `/MOVE` non sono disponibili e vengono rifiutati anche se scritti nei campi di testo.
- Lo spostamento (`/MOV`) chiede conferma ogni volta e non viene mai ricordato. Le cartelle vuote restano nell'origine.
- Se in destinazione ci sono file più recenti degli originali, lo segnala prima di sovrascriverli.
- Rifiuta una destinazione che coincide con l'origine o ne fa parte.
- Il PC si spegne solo se tutto è stato copiato, dopo 60 secondi in cui si può annullare.

## Menu del tasto destro

Si aggiunge e si toglie dalla finestra, oppure con `Robocopia.exe --installa-menu` e `Robocopia.exe --rimuovi-menu`. Vale solo per l'utente corrente. In Windows 11 la voce è sotto **Mostra altre opzioni** (Maiusc+F10). Metti prima il programma nella sua posizione definitiva: se lo sposti, riaprilo e premi **Aggiorna**.

## Disinstallazione

Togli la voce dal menu ed elimina `Robocopia.exe`. Impostazioni e ultimi 30 registri sono in `%LOCALAPPDATA%\Robocopia`.

## Per chi sviluppa

Serve .NET SDK 8 o successivo.

```
dotnet build src/Robocopia -c Release
dotnet run --project prove/Robocopia.Prove -c Release
```

Le prove lavorano solo in una cartella nuova dentro `%TEMP%`, che eliminano alla fine. `prove/RobocopyFinto` imita Robocopy per lavorare su Linux con Wine: non va distribuito e non sostituisce le prove su Windows.

## Origine e licenza

Ispirato a [CopyFolderTool](https://github.com/biteworks/CopyFolderTool) di biteworks (licenza MIT), da cui riprende l'idea e le opzioni; il codice è stato riscritto. Licenza MIT, vedi [LICENSE](LICENSE).

Il carattere incluso è [Kode Mono](https://github.com/isaozler/kode-mono), con licenza [SIL Open Font License 1.1](src/Robocopia/Caratteri/LICENZA-KodeMono.txt).
