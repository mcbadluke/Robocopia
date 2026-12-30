using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Robocopia.Motore
{
    public enum StatoFile { Nuovo, Sostituisce, RimastoAMeta, SostituiscePiuRecente }

    public class VoceAnteprima
    {
        public string Percorso { get; set; }
        public long Dimensione { get; set; }
        public StatoFile Stato { get; set; }
    }

    public class Anteprima
    {
        public const int MassimoVoci = 5000;
        public int File;
        public long Byte;
        public int Sostituiti;
        public int PiuRecentiInDestinazione;
        public long BytePiuRecenti;
        public bool Annullata;
        /// <summary>File in destinazione rimasti a metà in una copia precedente: vanno ricopiati anche se sembrano più recenti.</summary>
        public List<string> RimastiAMeta = new List<string>();
        /// <summary>Le prime voci, da mostrare a schermo; i conteggi invece sono completi.</summary>
        public List<VoceAnteprima> Voci = new List<VoceAnteprima>();
        public List<Fallito> NonLeggibili = new List<Fallito>();
    }

    public class Avanzamento
    {
        public int File;
        public long Byte;
        public string FileCorrente;
    }

    public class Fallito
    {
        public string Percorso { get; set; }
        public string Motivo { get; set; }
    }

    public enum Esito { Riuscita, ConErrori, NonRiuscita, Annullata }

    public class Riepilogo
    {
        public Esito Esito;
        public int CodiceUscita;
        public long FileCopiati;
        public long ByteCopiati;
        public long FileSaltati;
        public int Recuperati;
        public TimeSpan Durata;
        public string Registro;
        public string Nota;
        public List<Fallito> Falliti = new List<Fallito>();
    }

    /// <summary>
    /// Avvia Robocopy e ne segue il registro. I metodi sono bloccanti: l'interfaccia li chiama da un altro thread,
    /// così la finestra resta utilizzabile.
    /// </summary>
    public static class Operazione
    {
        class Risultato
        {
            public int Codice;
            public bool Annullato;
            public string Uscita;
            public LettoreRegistro Registro;
        }

        public static Anteprima Analizza(OpzioniCopia o, string cartellaRegistri, Action<Avanzamento> progresso, CancellationToken annulla)
        {
            Directory.CreateDirectory(cartellaRegistri);
            // Due file distinti: rileggere quello della prima ricerca falserebbe i conteggi della seconda.
            string registro = Path.Combine(cartellaRegistri, "anteprima-" + Guid.NewGuid().ToString("N") + ".tmp");
            string registroRicerca = registro + "2";
            var a = new Anteprima();
            bool destinazioneEsiste = Directory.Exists(Percorsi.Esteso(o.Destinazione));
            var interruzioni = Interruzione.Leggi(cartellaRegistri);
            Func<string, bool> aMeta = p => interruzioni.Count > 0 && interruzioni.Any(i => i.RimastoAMeta(p, InDestinazione(o, p)));
            try
            {
                if (o.SoloPiuRecenti && destinazioneEsiste
                    && interruzioni.Any(i => Percorsi.Contiene(i.Destinazione, o.Destinazione) || Percorsi.Contiene(o.Destinazione, i.Destinazione)))
                {
                    // Con /XO Robocopy non elencherebbe i file a metà, che sembrano più recenti: li si cerca prima senza.
                    o.SoloPiuRecenti = false;
                    try
                    {
                        Risultato c = Esegui(o, true, registroRicerca, l => l.NuovoFile += (p, dim) =>
                        {
                            if (!aMeta(p)) return;
                            a.File++;
                            a.Byte += dim;
                            a.RimastiAMeta.Add(InDestinazione(o, p));
                            a.Voci.Add(new VoceAnteprima { Percorso = Percorsi.Relativo(o.Origine, p), Dimensione = dim, Stato = StatoFile.RimastoAMeta });
                        }, progresso, annulla);
                        if (c.Annullato) { a.Annullata = true; return a; }
                    }
                    finally { o.SoloPiuRecenti = true; }
                }
                Risultato r = Esegui(o, true, registro, l => l.NuovoFile += (p, dim) =>
                {
                    var stato = StatoFile.Nuovo;
                    if (destinazioneEsiste) stato = Confronta(p, InDestinazione(o, p));
                    if (stato != StatoFile.Nuovo && aMeta(p))
                    {
                        if (o.SoloPiuRecenti) return; // Già contato sopra.
                        stato = StatoFile.RimastoAMeta;
                        a.RimastiAMeta.Add(InDestinazione(o, p));
                    }
                    a.File++;
                    a.Byte += dim;
                    if (stato == StatoFile.Sostituisce || stato == StatoFile.SostituiscePiuRecente) a.Sostituiti++;
                    if (stato == StatoFile.SostituiscePiuRecente) { a.PiuRecentiInDestinazione++; a.BytePiuRecenti += dim; }
                    // I file più recenti in destinazione sono quelli che si rischia di perdere: vanno mostrati per primi.
                    if (stato == StatoFile.SostituiscePiuRecente || a.Voci.Count < Anteprima.MassimoVoci)
                        a.Voci.Add(new VoceAnteprima { Percorso = Percorsi.Relativo(o.Origine, p), Dimensione = dim, Stato = stato });
                }, progresso, annulla);
                a.Annullata = r.Annullato;
                a.Voci = a.Voci.OrderByDescending(v => v.Stato).Take(Anteprima.MassimoVoci).ToList();
                a.NonLeggibili = r.Registro.Errori.Where(e => e.Percorso != null)
                    .GroupBy(e => e.Percorso, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new Fallito { Percorso = g.Key, Motivo = Motivi.Testo(g.Last().Codice) }).ToList();
                if (!r.Annullato && (r.Codice < 0 || r.Codice >= 16))
                    throw new ErroreUtente("Robocopy non è riuscito ad analizzare le cartelle.\n" + Dettaglio(r));
                return a;
            }
            finally
            {
                foreach (string f in new[] { registro, registroRicerca })
                    try { File.Delete(f); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        public static Riepilogo Copia(OpzioniCopia o, string cartellaRegistri, Action<Avanzamento> progresso, CancellationToken annulla,
            IEnumerable<string> rimastiAMeta = null)
        {
            Directory.CreateDirectory(cartellaRegistri);
            string registro = Path.Combine(cartellaRegistri,
                "Robocopia_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff", CultureInfo.InvariantCulture) + ".log");
            FileAttributes? prima = Attributi(o.Destinazione);
            var orologio = Stopwatch.StartNew();
            foreach (string f in rimastiAMeta ?? new string[0]) Interruzione.SegnaDaRicopiare(f);
            Interruzione appunto = Interruzione.Inizia(cartellaRegistri, o.Destinazione, registro);
            Risultato r = Esegui(o, false, registro, null, progresso, annulla);
            orologio.Stop();
            if (r.Annullato || r.Codice < 0 || r.Codice > 16)
            {
                appunto.Interrotta();
                // Il file in corso è tra gli ultimi del registro: si segna subito, senza aspettare la prossima copia.
                foreach (string p in r.Registro.Ultimi)
                    if (appunto.RimastoAMeta(p, InDestinazione(o, p))) Interruzione.SegnaDaRicopiare(InDestinazione(o, p));
            }
            else if (r.Codice < 16) appunto.Conclusa(cartellaRegistri);
            else appunto.Interrotta();
            if (Percorsi.RadiceDisco(o.Origine) && !Percorsi.RadiceDisco(o.Destinazione))
                RendiVisibile(o.Destinazione, prima);
            Riepilogo s = Riassumi(o, r);
            s.Durata = orologio.Elapsed;
            s.Registro = registro;
            return s;
        }

        static Risultato Esegui(OpzioniCopia o, bool soloElenco, string registro, Action<LettoreRegistro> prepara,
            Action<Avanzamento> progresso, CancellationToken annulla)
        {
            var lettore = new LettoreRegistro(o.Parallelo && !soloElenco);
            if (prepara != null) prepara(lettore);
            var uscita = new StringBuilder();
            DataReceivedEventHandler raccogli = (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(e.Data)) return;
                lock (uscita) if (uscita.Length < 4000) uscita.AppendLine(e.Data.Trim());
            };
            var info = new ProcessStartInfo(ComandoRobocopy.Eseguibile)
            {
                Arguments = ComandoRobocopy.RigaDiComando(ComandoRobocopy.ArgomentiConRegistro(o, soloElenco, registro)),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Environment.SystemDirectory,
            };
            using (var processo = new Process { StartInfo = info })
            using (var coda = new CodaRegistro(registro))
            {
                processo.OutputDataReceived += raccogli;
                processo.ErrorDataReceived += raccogli;
                processo.Start();
                processo.BeginOutputReadLine();
                processo.BeginErrorReadLine();
                bool annullato = false;
                while (!processo.WaitForExit(150))
                {
                    if (coda.Leggi(lettore) && progresso != null)
                        progresso(new Avanzamento { File = lettore.FileIniziati, Byte = lettore.ByteElaborati, FileCorrente = lettore.FileCorrente });
                    if (annulla.IsCancellationRequested && !annullato)
                    {
                        try { processo.Kill(); annullato = true; }
                        catch (InvalidOperationException) { }
                        catch (System.ComponentModel.Win32Exception) { }
                    }
                }
                processo.WaitForExit();
                coda.Leggi(lettore);
                lettore.Chiudi();
                lock (uscita)
                    return new Risultato { Codice = processo.ExitCode, Annullato = annullato, Uscita = uscita.ToString(), Registro = lettore };
            }
        }

        /// <summary>
        /// Codici di Robocopy: sotto 8 è andata bene (4 = nomi in conflitto), 8 = qualcosa non copiato, 16 = errore grave.
        /// Il registro contiene un errore per ogni tentativo, anche se il successivo riesce: perciò
        /// ogni file segnalato viene ricontrollato sul disco prima di dirlo fallito.
        /// </summary>
        static Riepilogo Riassumi(OpzioniCopia o, Risultato r)
        {
            var s = new Riepilogo { CodiceUscita = r.Codice };
            LettoreRegistro l = r.Registro;
            bool tabella = l.Totali.Count == 3;
            bool erroriDichiarati = r.Annullato || r.Codice < 0 || r.Codice >= 8;

            foreach (var g in l.Errori.Where(e => e.Percorso != null).GroupBy(e => e.Percorso, StringComparer.OrdinalIgnoreCase))
            {
                if ((erroriDichiarati || o.Sposta) && !Completato(o, g.Key))
                    s.Falliti.Add(new Fallito { Percorso = g.Key, Motivo = Motivi.Testo(g.Last().Codice) });
                else
                    s.Recuperati++;
            }
            if (r.Annullato && l.FileCorrente != null && !o.Parallelo && !Completato(o, l.FileCorrente)
                && !s.Falliti.Any(f => string.Equals(f.Percorso, l.FileCorrente, StringComparison.OrdinalIgnoreCase)))
                s.Falliti.Add(new Fallito { Percorso = l.FileCorrente, Motivo = "Interrotto, forse incompleto in destinazione" });

            if (tabella)
            {
                s.FileCopiati = l.Totali[1][1];
                s.FileSaltati = l.Totali[1][2];
                s.ByteCopiati = l.Totali[2][1];
            }
            else
            {
                s.FileCopiati = Math.Max(0, l.FileIniziati - s.Falliti.Count);
                s.ByteCopiati = -1; // Senza la tabella finale il totale esatto non si conosce.
            }

            long conflitti = tabella ? l.Totali[0][3] + l.Totali[1][3] : 0;
            long nonCopiati = tabella ? l.Totali[0][4] + l.Totali[1][4] : 0;
            if (r.Annullato)
            {
                s.Esito = Esito.Annullata;
                if (o.Parallelo) s.Nota = "Gli ultimi file in corso possono essere incompleti in destinazione: ripeti la copia per completarli.";
            }
            else if (r.Codice < 0 || r.Codice >= 16)
            {
                s.Esito = Esito.NonRiuscita;
                s.Nota = Dettaglio(r);
            }
            else if (r.Codice >= 8 || s.Falliti.Count > 0)
            {
                s.Esito = Esito.ConErrori;
                if (s.Falliti.Count == 0 || nonCopiati > s.Falliti.Count)
                    s.Nota = "Robocopy segnala " + Math.Max(1, nonCopiati) + " elementi non copiati: controlla anche il registro.";
            }
            else if ((r.Codice & 4) != 0 || conflitti > 0)
            {
                s.Esito = Esito.ConErrori;
                s.Nota = "Alcuni elementi non sono stati copiati perché in destinazione c'è un file dove servirebbe una cartella, o viceversa. Controlla il registro.";
            }
            else s.Esito = Esito.Riuscita;
            return s;
        }

        /// <summary>Vero se l'elemento risulta davvero arrivato (e, in uno spostamento, tolto dall'origine).</summary>
        static bool Completato(OpzioniCopia o, string percorso)
        {
            string origine, destinazione;
            // La cartella più interna vince, se una contiene l'altra.
            bool inDestinazione = Percorsi.Contiene(o.Destinazione, percorso)
                && !(Percorsi.Contiene(o.Origine, percorso) && o.Origine.Length > o.Destinazione.Length);
            if (inDestinazione)
            {
                destinazione = percorso;
                origine = Percorsi.ConBarra(o.Origine) + Percorsi.Relativo(o.Destinazione, percorso);
            }
            else if (Percorsi.Contiene(o.Origine, percorso))
            {
                origine = percorso;
                destinazione = InDestinazione(o, percorso);
            }
            else return false;

            try
            {
                if (Directory.Exists(Percorsi.Esteso(origine)))
                    return inDestinazione && Directory.Exists(Percorsi.Esteso(destinazione));
                var da = new FileInfo(Percorsi.Esteso(origine));
                var a = new FileInfo(Percorsi.Esteso(destinazione));
                if (o.Sposta) return !da.Exists && a.Exists;
                return da.Exists && a.Exists && da.Length == a.Length
                    && Math.Abs((da.LastWriteTimeUtc - a.LastWriteTimeUtc).TotalSeconds) <= 2;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        static string InDestinazione(OpzioniCopia o, string percorso)
        {
            return Percorsi.ConBarra(o.Destinazione) + Percorsi.Relativo(o.Origine, percorso);
        }

        static StatoFile Confronta(string origine, string destinazione)
        {
            try
            {
                var a = new FileInfo(Percorsi.Esteso(destinazione));
                if (!a.Exists) return StatoFile.Nuovo;
                var da = new FileInfo(Percorsi.Esteso(origine));
                return (a.LastWriteTimeUtc - da.LastWriteTimeUtc).TotalSeconds > 2 ? StatoFile.SostituiscePiuRecente : StatoFile.Sostituisce;
            }
            catch (IOException) { return StatoFile.Sostituisce; }
            catch (UnauthorizedAccessException) { return StatoFile.Sostituisce; }
        }

        static string Dettaglio(Risultato r)
        {
            var e = r.Registro.Errori.LastOrDefault();
            if (e != null) return Motivi.Testo(e.Codice) + (e.Percorso != null ? "\n" + e.Percorso : "");
            return "Codice di uscita " + r.Codice + (r.Uscita.Length > 0 ? "\n" + r.Uscita.Trim() : "");
        }

        static FileAttributes? Attributi(string cartella)
        {
            try { return Directory.Exists(cartella) ? File.GetAttributes(cartella) : (FileAttributes?)null; }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        /// <summary>
        /// La radice di un disco è "nascosta e di sistema" e Robocopy copia anche questo sulla cartella di destinazione,
        /// che così sparirebbe da Esplora file.
        /// </summary>
        static void RendiVisibile(string cartella, FileAttributes? prima)
        {
            const FileAttributes nascosta = FileAttributes.Hidden | FileAttributes.System;
            try
            {
                FileAttributes ora = File.GetAttributes(cartella);
                FileAttributes daTogliere = nascosta & ~(prima ?? 0);
                if ((ora & daTogliere) != 0) File.SetAttributes(cartella, ora & ~daTogliere);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>Legge le parti nuove del registro mentre Robocopy lo scrive.</summary>
    sealed class CodaRegistro : IDisposable
    {
        readonly string _file;
        FileStream _flusso;
        Decoder _decoder;
        readonly byte[] _byte = new byte[65536];
        readonly char[] _caratteri = new char[65537];

        public CodaRegistro(string file) { _file = file; }

        public bool Leggi(LettoreRegistro lettore)
        {
            if (_flusso == null)
            {
                if (!File.Exists(_file)) return false;
                try { _flusso = new FileStream(_file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete); }
                catch (IOException) { return false; }
            }
            bool letto = false;
            int n;
            while ((n = _flusso.Read(_byte, 0, _byte.Length)) > 0)
            {
                if (_decoder == null)
                {
                    bool unicode = n < 2 || (_byte[0] == 0xFF && _byte[1] == 0xFE) || _byte[1] == 0;
                    _decoder = (unicode ? Encoding.Unicode
                        : Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage)).GetDecoder();
                }
                int c = _decoder.GetChars(_byte, 0, n, _caratteri, 0);
                lettore.Aggiungi(new string(_caratteri, 0, c));
                letto = true;
            }
            return letto;
        }

        public void Dispose() { if (_flusso != null) _flusso.Dispose(); }
    }
}
