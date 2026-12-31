# Robocopia

[English](README.md)

Interfaccia grafica per Robocopy, per Windows 11, in italiano, inglese, spagnolo, francese e tedesco. Si può installare oppure usare senza installazione: è un solo file, `Robocopia.exe`.

![Robocopia con tema chiaro e scuro](docs/robocopia.png)

## Scarica

Dalla [pagina delle versioni](https://github.com/mcbadluke/Robocopia/releases/latest) scegli uno dei due file. Il programma è lo stesso.

- **`Robocopia-…-Setup.exe`** lo installa in `C:\Program Files\Robocopia`, lo aggiunge al menu Start e crea il disinstallatore. Chiede i diritti di amministratore.
- **`Robocopia-….zip`** non installa nulla e non chiede diritti di amministratore: estrai tutto e apri `Robocopia.exe`.

## Uso

1. Scegli o trascina origine e destinazione. Con **Copia anche la cartella** attivo, `C:\Foto` copiata in `D:\Backup` finisce in `D:\Backup\Foto`; se lo disattivi, il contenuto finisce direttamente in `D:\Backup`. Sotto l'interruttore leggi dove finiranno i file.
2. Premi **Anteprima** per vedere che cosa succederebbe senza toccare alcun file.
3. Premi **Avvia copia**. Puoi annullare in ogni momento: ripetendo la copia si riparte dai file mancanti, e quello rimasto a metà viene rifatto da capo.
4. Alla fine il riepilogo elenca i file non riusciti, con il motivo.

Il programma non è firmato: al primo avvio Windows può mostrare "PC protetto da Windows". Scegli *Ulteriori informazioni*, poi *Esegui comunque*.

## Lingua

Al primo avvio Robocopia usa la lingua di Windows, o l'inglese se non è tra le cinque disponibili. Si cambia dal pulsante con il mappamondo, in basso; cambia anche la voce del tasto destro. Il registro delle copie lo scrive Robocopy, nella lingua di Windows; lo stesso vale per il testo degli errori di Windows meno comuni.

## Impostazioni predefinite

| Opzione | Significato |
|---|---|
| `/E` | include le sottocartelle, anche vuote |
| `/XJ` | salta junction e collegamenti simbolici |
| `/R:2 /W:2` | dopo un errore riprova 2 volte, aspettando 2 secondi |
| `/XF Thumbs.db desktop.ini` | esclude i file di servizio di Windows (si può disattivare) |

Queste opzioni si cambiano dalla finestra. Se attivi le altre voci si aggiungono:

| Voce | Opzioni |
|---|---|
| Solo più recenti | `/XO /FFT` |
| Sposta invece di copiare | `/MOV` |
| Copia 8 file alla volta | `/MT:8 /NP` |
| Altre cartelle o altri file da escludere | `/XD`, `/XF` |

Se l'origine è un disco intero vengono escluse anche `System Volume Information` e `$RECYCLE.BIN`.

In **Altre opzioni** vedi il comando corrispondente alle tue scelte. All'avvio Robocopia aggiunge le opzioni che servono a leggere il registro (`/XX /BYTES /FP /NDL /NC /NJH /UNILOG`) e, se il registro si trova dentro l'origine, ne esclude la cartella. L'anteprima usa `/L`, che elenca senza copiare.

Come fa Robocopy se non si chiede altro, vengono copiati contenuto, attributi e date dei file, **non i permessi** di accesso.

Tema chiaro o scuro, colore principale e contrasto elevato seguono le impostazioni di Windows.

## Protezioni

- **Niente viene mai cancellato dalla destinazione.** Le opzioni di Robocopy che lo fanno (`/MIR` e `/PURGE`) non ci sono, e vengono rifiutate anche se scritte nei campi di testo.
- **Dall'origine si elimina solo se scegli "Sposta invece di copiare"**, e solo i file già copiati. Va attivato e confermato ogni volta. La struttura delle cartelle resta nell'origine, anche se vuota: Robocopia usa `/MOV`, che sposta i file, e non `/MOVE`, che elimina anche le cartelle.
- Se in destinazione ci sono file più recenti degli originali, lo segnala prima di sovrascriverli e propone di conservarli.
- Se un file è in uso riprova, anche con le versioni di Robocopy che per un difetto lo darebbero per "non trovato" e lo abbandonerebbero.
- Rifiuta una destinazione che coincide con l'origine o ne fa parte.
- Il PC si spegne solo se la copia finisce senza errori, dopo 60 secondi in cui si può annullare.

## Menu del tasto destro

Si aggiunge e si toglie da **Altre opzioni**, oppure con `Robocopia.exe --installa-menu` e `Robocopia.exe --rimuovi-menu`. Compare su cartelle, dischi e sfondo di una cartella, solo per l'utente corrente. In Windows 11 la voce è sotto **Mostra altre opzioni** (Maiusc+F10). Se usi lo zip, metti prima il programma nella sua posizione definitiva: se lo sposti, riaprilo e premi **Aggiorna**.

## Disinstallazione

- **Installato:** *Impostazioni → App → App installate → Robocopia → Disinstalla*. Toglie anche la voce del tasto destro.
- **Dallo zip:** togli la voce del tasto destro da **Altre opzioni** ed elimina `Robocopia.exe`.

In entrambi i casi impostazioni e ultimi 30 registri restano in `%LOCALAPPDATA%\Robocopia`: puoi eliminare la cartella a mano.

## Per chi sviluppa

Serve .NET SDK (provato con la versione 10).

```
dotnet build src/Robocopia -c Release
dotnet run --project prove/Robocopia.Prove -c Release
```

Per creare l'installatore, dopo aver compilato, serve [NSIS](https://nsis.sourceforge.io) 3: `makensis installatore/robocopia.nsi`. Il risultato è nella cartella `pacchetto`.

Tutti i testi sono in `src/Robocopia/Motore/Testi.cs`, con le cinque lingue affiancate: correzioni alle traduzioni sono benvenute.

Le prove usano solo una cartella nuova dentro `%TEMP%`, una chiave di registro propria e una lettera di disco virtuale libera; alla fine eliminano tutto. Richiedono circa 1 GB libero. La versione 1.2.1 supera tutte e 28 le prove su Windows 11 25H2; su Windows Server 2022 e 2025 ne supera 26 e ne salta 2, perché lì la copia finisce prima di poterla annullare. `prove/RobocopyFinto` imita Robocopy per lavorare su Linux con Wine: non va distribuito e non sostituisce le prove su Windows.

## Origine e licenza

Ispirato a [CopyFolderTool](https://github.com/biteworks/CopyFolderTool) di biteworks (licenza MIT), da cui riprende l'idea e le opzioni; il codice è stato riscritto. Licenza MIT, vedi [LICENSE](LICENSE).

Il carattere incluso è [Kode Mono](https://github.com/isaozler/kode-mono), con licenza [SIL Open Font License 1.1](src/Robocopia/Caratteri/LICENZA-KodeMono.txt).
