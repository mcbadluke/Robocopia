// Prove automatiche. Lavorano solo in una cartella nuova dentro %TEMP%, che eliminano alla fine,
// e in una chiave di registro propria. Non leggono né scrivono altrove.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;
using Robocopia;
using Robocopia.Motore;

static class Prove
{
    class Saltata : Exception { public Saltata(string m) : base(m) { } }

    static string _base;
    static int _ok, _errori, _saltate;

    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var tutte = typeof(Prove).GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
            .Where(m => m.Name.StartsWith("P_") && (args.Length == 0 || args.Any(a => m.Name.StartsWith("P_" + a)))).ToList();
        _base = Path.Combine(Path.GetTempPath(), "Robocopia-prove-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_base);
        Console.WriteLine("Cartella di prova: " + _base);
        try
        {
            foreach (var m in tutte)
            {
                var t = Stopwatch.StartNew();
                string esito;
                try { m.Invoke(null, null); esito = "OK      "; _ok++; }
                catch (System.Reflection.TargetInvocationException e) when (e.InnerException is Saltata) { esito = "SALTATA "; _saltate++; Console.WriteLine("         " + e.InnerException.Message); }
                catch (System.Reflection.TargetInvocationException e) { esito = "ERRORE  "; _errori++; Console.WriteLine("         " + e.InnerException); }
                Console.WriteLine(esito + m.Name.Substring(2).Replace('_', ' ') + "  (" + t.ElapsedMilliseconds + " ms)");
            }
        }
        finally { Directory.Delete(_base, true); }
        Console.WriteLine("Riuscite " + _ok + ", errori " + _errori + ", saltate " + _saltate);
        return _errori == 0 && _ok > 0 ? 0 : 1;
    }

    // ---------- Aiuti ----------

    static void Vero(bool c, string cosa) { if (!c) throw new Exception("Atteso: " + cosa); }
    static void Uguale<T>(T atteso, T avuto, string cosa = "") { if (!EqualityComparer<T>.Default.Equals(atteso, avuto)) throw new Exception(cosa + " atteso <" + atteso + "> avuto <" + avuto + ">"); }
    static void Rifiuta(Action a, string cosa) { try { a(); } catch (ErroreUtente) { return; } throw new Exception("Doveva essere rifiutato: " + cosa); }

    static OpzioniCopia Nuova(string nome)
    {
        string d = Path.Combine(_base, nome);
        Directory.CreateDirectory(d + @"\da");
        return new OpzioniCopia { Origine = d + @"\da", Destinazione = d + @"\a", Attesa = 1 };
    }
    static string Registri(OpzioniCopia o) { return Path.Combine(Path.GetDirectoryName(o.Origine), "registri"); }
    static void Scrivi(string p, string testo, int oreFa = 0)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(p));
        File.WriteAllText(p, testo);
        File.SetLastWriteTimeUtc(p, DateTime.UtcNow.AddHours(-oreFa - 1));
    }
    static Riepilogo Copia(OpzioniCopia o, CancellationToken c = default(CancellationToken), Action<Avanzamento> p = null)
    {
        Percorsi.Verifica(o.Origine, o.Destinazione);
        return Operazione.Copia(o, Registri(o), p, c);
    }
    static string Riga(OpzioniCopia o, bool elenco = false) { return ComandoRobocopy.RigaDiComando(ComandoRobocopy.Argomenti(o, elenco)); }

    // ---------- Senza Robocopy ----------

    static void P_U_percorsi()
    {
        Uguale(@"E:\", Percorsi.Normalizza("E:", "x"));
        Uguale(@"E:\", Percorsi.Normalizza(@"e:\", "x"));
        Uguale(@"E:\", Percorsi.Normalizza(@"E:\\.", "x"));
        Uguale(@"C:\Le mie foto", Percorsi.Normalizza("  \"C:/Le mie foto/\" ", "x"));
        Uguale(@"C:\b", Percorsi.Normalizza(@"C:\a\..\b\.", "x"));
        Uguale(@"\\nas\foto", Percorsi.Normalizza(@"\\nas\foto\", "x"));
        Uguale(@"\\nas\foto\2024", Percorsi.Normalizza(@"\\nas\foto\2024\.", "x"));
        foreach (string p in new[] { "", "foto", "C:foto", @"\foto", @"\\nas", @"C:\a*", @"C:\..", @"C:\a:b", @"\\?\C:\a" })
            Rifiuta(() => Percorsi.Normalizza(p, "x"), p);
        Vero(!Percorsi.Contiene(@"C:\foto", @"C:\foto2"), "foto non contiene foto2");
        Vero(Percorsi.Contiene(@"C:\", @"c:\foto"), "la radice contiene tutto");
    }

    static void P_U_copia_anche_la_cartella()
    {
        Uguale(@"D:\Backup\Foto", Percorsi.ConCartella(@"C:\Foto", @"D:\Backup"));
        Uguale(@"D:\Foto", Percorsi.ConCartella(@"C:\Foto", @"D:\"));
        Uguale(@"D:\Backup\foto", Percorsi.ConCartella(@"C:\Foto", @"D:\Backup\foto"), "nome già presente");
        Uguale(@"D:\Backup", Percorsi.ConCartella(@"E:\", @"D:\Backup"), "disco intero");
        Uguale(@"D:\Backup", Percorsi.ConCartella(@"\\nas\foto", @"D:\Backup"), "condivisione intera");
        Uguale(@"\\nas\foto\2024", Percorsi.ConCartella(@"C:\x\2024", @"\\nas\foto"));
    }

    static void P_U_impostazioni_predefinite()
    {
        var o = new OpzioniCopia { Origine = @"C:\a", Destinazione = @"D:\b", EscludiFileSistema = false };
        Uguale(@"C:\a D:\b /E /XJ /R:2 /W:2", Riga(o));
        o.SoloFile = "un file.txt";
        Uguale("C:\\a D:\\b \"un file.txt\" /E /XJ /R:2 /W:2", Riga(o));
    }

    static void P_U_opzioni_combinate()
    {
        var o = new OpzioniCopia { Origine = @"E:\", Destinazione = @"D:\Copia di E", Sposta = true, SoloPiuRecenti = true };
        o.CartelleEscluse = OpzioniCopia.DividiElenco(" Vecchi backup ; temp;", "x");
        string r = Riga(o);
        Vero(r.Contains(" /XO ") && r.Contains(" /MOV "), "/XO e /MOV insieme: " + r);
        Vero(r.Contains("\"Vecchi backup\" temp"), "spazi conservati: " + r);
        Vero(r.Contains(" Thumbs.db desktop.ini"), "Thumbs.db: " + r);
        Vero(r.StartsWith("E:\\ \"D:\\Copia di E\" "), "radice del disco: " + r);
        Vero(r.Contains("\"E:\\System Volume Information\""), "cartelle di Windows escluse: " + r);
        Vero(!Riga(o, true).Contains("/MOV"), "l'anteprima non sposta mai");
        Uguale("\"D:\\a b\\\\\"", ComandoRobocopy.Quota(@"D:\a b\"));
    }

    static void P_U_opzioni_vietate()
    {
        foreach (string v in new[] { "/MIR", "/PURGE", "a;/MOVE", "*", "*.*", "a|b" })
            Rifiuta(() => OpzioniCopia.DividiElenco(v, "x"), v);
        var o = new OpzioniCopia { Origine = @"C:\a", Destinazione = @"D:\b" };
        foreach (string v in new[] { "/MIR", "/purge", "-MIR", "/MOVE", "/MOV", "/JOB:x" })
        {
            o.CartelleEscluse = new List<string> { v };
            Rifiuta(() => ComandoRobocopy.Argomenti(o, false), v);
        }
    }

    static void P_U_lettura_registro()
    {
        foreach (string parola in new[] { "ERROR", "ERRORE", "FEHLER" })
        {
            var l = new LettoreRegistro(false);
            l.Aggiungi("\uFEFF\r\n\t\t\t         100\tC:\\da\\a b.txt\r\n  0%  \r 50.0%  \r");
            Uguale(50L, l.ByteElaborati);
            l.Aggiungi("100%  \r\n\t\t\t  1000\tC:\\da\\è.txt\r\n2024/01/02 10:00:00 " + parola + " 32 (0x00000020) Copia C:\\da\\è.txt\r\ntesto\r\n\r\n");
            l.Aggiungi("\t\t\t  1000\tC:\\da\\è.txt\r\n 10,0%\r");
            Uguale(2, l.FileIniziati);
            Uguale(200L, l.ByteElaborati);
            Uguale(1, l.Errori.Count);
            Uguale(32, l.Errori[0].Codice);
            Uguale(@"C:\da\è.txt", l.Errori[0].Percorso);
            l.Aggiungi("\r\n    Dirs :  3 1 2 0 0 0\r\n   Files :  5 4 0 0 1 0\r\n   Bytes :  9 8 0 0 1 0\r\n   Times :   0:00:00   0:00:00   0:00:00   0:00:00\r\n");
            Uguale(3, l.Totali.Count);
            Uguale(4L, l.Totali[1][1]);
        }
    }

    static void P_U_cartelle_pericolose()
    {
        var o = Nuova("pericolose");
        Directory.CreateDirectory(o.Origine + @"\da");
        Rifiuta(() => Percorsi.Verifica(o.Origine, o.Origine.ToUpperInvariant()), "stessa cartella");
        Rifiuta(() => Percorsi.Verifica(o.Origine, o.Origine + @"\x\y"), "destinazione dentro origine");
        Rifiuta(() => Percorsi.Verifica(o.Origine, Path.GetDirectoryName(o.Origine)), "scriverebbe sull'origine");
        Rifiuta(() => Percorsi.Verifica(o.Origine + "-manca", o.Destinazione), "origine mancante");
        Percorsi.Verifica(o.Origine, o.Origine + "2");
    }

    static void P_U_lingue()
    {
        Func<string, string> valori = t => string.Join(",", System.Text.RegularExpressions.Regex.Matches(t, @"\{\d\}").Cast<System.Text.RegularExpressions.Match>().Select(m => m.Value).Distinct().OrderBy(v => v));
        foreach (var t in Testi.Tutti)
        {
            Uguale(Lingua.Codici.Length, t.Value.Length, t.Key + " traduzioni");
            string[] it = t.Value[0].Split('|');
            for (int i = 0; i < t.Value.Length; i++)
            {
                string cosa = t.Key + " " + Lingua.Codici[i];
                string[] forme = t.Value[i].Split('|');
                Uguale(it.Length, forme.Length, cosa + " forme");
                for (int f = 0; f < forme.Length; f++)
                {
                    Vero(forme[f].Trim().Length > 0, cosa + " non vuoto");
                    Uguale(valori(it[f]), valori(forme[f]), cosa + " valori");
                    Uguale(it[f].Count(c => c == '\n'), forme[f].Count(c => c == '\n'), cosa + " righe");
                    Uguale(it[f].Contains('_') && !it[f].Contains("node_"), forme[f].Contains('_') && !forme[f].Contains("node_"), cosa + " tasto rapido");
                }
            }
        }
        foreach (var c in new[] { "it-CH:it", "de-AT:de", "es-MX:es", "fr-CA:fr", "en-US:en", "pt-BR:en", "ja-JP:en" })
            Uguale(c.Split(':')[1], Lingua.Riconosci(System.Globalization.CultureInfo.GetCultureInfo(c.Split(':')[0])), c);
        try
        {
            Lingua.Imposta("fr");
            Uguale("0 fichier copié en 3 s.", Lingua.N("copiati", 0, "", "3 s"));
            Uguale("Attention\u00a0: 2 fichiers", Lingua.N("ante.recenti", 2).Substring(0, 22));
            Lingua.Imposta("de");
            Uguale("1.234 Dateien kopiert (5 MB) in 3 s.", Lingua.N("copiati", 1234, " (5 MB)", "3 s"));
            Uguale("Zugriff verweigert (Fehler 5)", Motivi.Testo(5));
            Lingua.Imposta("en");
            Uguale("1 file copied in 3 s.", Lingua.N("copiati", 1, "", "3 s"));
            Rifiuta(() => OpzioniCopia.DividiElenco("/MIR", Lingua.T("tra.cartelle")), "/MIR in inglese");
        }
        finally { Lingua.Imposta("it"); }
    }

    static void P_U_menu_tasto_destro()
    {
        string chiave = @"Software\Robocopia-prove-" + Guid.NewGuid().ToString("N");
        try
        {
            var m = new MenuContestuale(@"C:\Programmi miei\Robocopia.exe", chiave);
            Vero(!m.Presente, "assente all'inizio");
            m.Installa();
            Vero(m.Presente && m.Aggiornato, "installato");
            Vero(!new MenuContestuale(@"D:\altro.exe", chiave).Aggiornato, "si accorge se il programma è stato spostato");
            using (var k = Registry.CurrentUser.OpenSubKey(chiave + @"\Drive\shell\Robocopia\command"))
                Uguale("\"C:\\Programmi miei\\Robocopia.exe\" \"%1\\.\"", (string)k.GetValue(""));
            try
            {
                Lingua.Imposta("de");
                m.Installa();
                using (var k = Registry.CurrentUser.OpenSubKey(chiave + @"\Directory\shell\Robocopia")) Uguale("Mit Robocopia kopieren…", (string)k.GetValue(""));
            }
            finally { Lingua.Imposta("it"); }
            m.Rimuovi();
            Vero(!m.Presente, "rimosso");
            m.Rimuovi();
        }
        finally { Registry.CurrentUser.DeleteSubKeyTree(chiave, false); }
    }

    // ---------- Con Robocopy ----------

    static void P_A_copia_semplice()
    {
        var o = Nuova("copia semplice");
        string[] nomi = { "a.txt", @"con spazi\è così.txt", @"b\日本 😀.txt", @"b\c\Thumbs.db", @"b\100% [x] & (y).txt" };
        foreach (string n in nomi) Scrivi(o.Origine + "\\" + n, "contenuto di " + n);
        Directory.CreateDirectory(o.Origine + @"\vuota");
        Scrivi(o.Destinazione + @"\solo qui.txt", "da non toccare");
        var a = Operazione.Analizza(o, Registri(o), null, CancellationToken.None);
        Uguale(4, a.File, "file in anteprima");
        Vero(Directory.GetFileSystemEntries(o.Destinazione).Length == 1, "l'anteprima non scrive");
        var r = Copia(o);
        Uguale(Esito.Riuscita, r.Esito, r.Nota);
        Uguale(4L, r.FileCopiati, "copiati");
        Uguale(a.Byte, r.ByteCopiati, "byte");
        foreach (string n in nomi)
            if (n.EndsWith("Thumbs.db")) Vero(!File.Exists(o.Destinazione + "\\" + n), "Thumbs.db escluso");
            else Uguale("contenuto di " + n, File.ReadAllText(o.Destinazione + "\\" + n));
        Vero(Directory.Exists(o.Destinazione + @"\vuota"), "cartella vuota copiata");
        Uguale("da non toccare", File.ReadAllText(o.Destinazione + @"\solo qui.txt"));
        r = Copia(o);
        Uguale(Esito.Riuscita, r.Esito, "seconda copia");
        Uguale(0L, r.FileCopiati, "seconda copia");
    }

    static void P_B_file_bloccato() { Bloccato("file bloccato"); }
    static void P_B_file_bloccato_robocopy_difettoso() { Difettoso(() => Bloccato("bloccato difettoso")); }
    static void P_B_file_sbloccato_in_tempo() { Sbloccato("sbloccato", false); }
    static void P_B_file_sbloccato_robocopy_difettoso() { Difettoso(() => Sbloccato("sbloccato difettoso", false)); }
    static void P_B_sposta_sbloccato_robocopy_difettoso() { Difettoso(() => Sbloccato("sposta difettoso", true)); }

    static void P_B_annulla_durante_attesa_robocopy_difettoso()
    {
        Difettoso(() =>
        {
            var o = Nuova("annulla attesa");
            o.Attesa = 30;
            Scrivi(o.Origine + @"\a.txt", "a");
            var t = Stopwatch.StartNew();
            using (var c = new CancellationTokenSource())
            using (new FileStream(o.Origine + @"\a.txt", FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                c.CancelAfter(1500);
                Uguale(Esito.Annullata, Copia(o, c.Token).Esito);
            }
            Vero(t.Elapsed.TotalSeconds < 15, "l'attesa si interrompe subito");
        });
    }

    /// <summary>Vale solo per il Robocopy finto; con quello vero la prova resta uguale a quella normale.</summary>
    static void Difettoso(Action prova)
    {
        Environment.SetEnvironmentVariable("FINTO_ERRORE2", "1");
        try { prova(); } finally { Environment.SetEnvironmentVariable("FINTO_ERRORE2", null); }
    }

    static void Bloccato(string nome)
    {
        var o = Nuova(nome);
        Scrivi(o.Origine + @"\a.txt", "a"); Scrivi(o.Origine + @"\bloccato è.txt", "b"); Scrivi(o.Origine + @"\z\c.txt", "c");
        Riepilogo r;
        var t = Stopwatch.StartNew();
        using (new FileStream(o.Origine + @"\bloccato è.txt", FileMode.Open, FileAccess.ReadWrite, FileShare.None)) r = Copia(o);
        Vero(t.Elapsed.TotalSeconds > 1.8, "fa i 2 tentativi richiesti");
        Vero(t.Elapsed.TotalSeconds < 25, "si arrende dopo i tentativi, non riprova all'infinito");
        Uguale(Esito.ConErrori, r.Esito);
        Uguale(1, r.Falliti.Count, "falliti");
        Uguale(o.Origine + @"\bloccato è.txt", r.Falliti[0].Percorso);
        Vero(r.Falliti[0].Motivo.Contains("32"), r.Falliti[0].Motivo);
        Uguale(2L, r.FileCopiati, "gli altri sono copiati");
    }

    static void Sbloccato(string nome, bool sposta)
    {
        var o = Nuova(nome);
        o.Tentativi = 5;
        o.Sposta = sposta;
        string f = o.Origine + @"\sotto cartella\a è (1).txt";
        Scrivi(f, "abc"); Scrivi(o.Origine + @"\altro.txt", "altro");
        var blocco = new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        using (new Timer(_ => blocco.Dispose(), null, 1800, Timeout.Infinite))
        {
            var r = Copia(o);
            Uguale(Esito.Riuscita, r.Esito, r.Nota);
            Uguale(0, r.Falliti.Count, "falliti");
            Uguale(1, r.Recuperati, "recuperati");
            Uguale(2L, r.FileCopiati, "copiati");
            Uguale(8L, r.ByteCopiati, "byte");
        }
        Uguale("abc", File.ReadAllText(o.Destinazione + @"\sotto cartella\a è (1).txt"));
        Uguale(!sposta, File.Exists(f), "file nell'origine");
        Uguale(0, Interruzione.Leggi(Registri(o)).Count, "appunti rimasti");
    }

    static void P_C_solo_piu_recenti_e_sposta()
    {
        var o = Nuova("recenti e sposta");
        Scrivi(o.Origine + @"\vecchio.txt", "origine vecchia", 48); Scrivi(o.Destinazione + @"\vecchio.txt", "destinazione nuova");
        Scrivi(o.Origine + @"\nuovo.txt", "origine nuova"); Scrivi(o.Destinazione + @"\nuovo.txt", "destinazione vecchia", 48);
        var a = Operazione.Analizza(o, Registri(o), null, CancellationToken.None);
        Uguale(2, a.Sostituiti, "sostituiti"); Uguale(1, a.PiuRecentiInDestinazione, "più recenti");
        Uguale(@"vecchio.txt", a.Voci[0].Percorso, "il più rischioso per primo");
        o.SoloPiuRecenti = true; o.Sposta = true;
        var r = Copia(o);
        Uguale(Esito.Riuscita, r.Esito, r.Nota);
        Uguale("destinazione nuova", File.ReadAllText(o.Destinazione + @"\vecchio.txt"));
        Uguale("origine vecchia", File.ReadAllText(o.Origine + @"\vecchio.txt"), "il file saltato resta nell'origine");
        Uguale("origine nuova", File.ReadAllText(o.Destinazione + @"\nuovo.txt"));
        Vero(!File.Exists(o.Origine + @"\nuovo.txt"), "il file spostato non è più nell'origine");
    }

    static void P_C_sposta_con_file_bloccato()
    {
        var o = Nuova("sposta bloccato");
        o.Sposta = true; o.Tentativi = 1;
        Scrivi(o.Origine + @"\a.txt", "a"); Scrivi(o.Origine + @"\b.txt", "b");
        Riepilogo r;
        // Leggibile ma non eliminabile: la copia riesce, l'eliminazione no.
        using (new FileStream(o.Origine + @"\b.txt", FileMode.Open, FileAccess.Read, FileShare.Read)) r = Copia(o);
        Vero(!File.Exists(o.Origine + @"\a.txt") && File.Exists(o.Destinazione + @"\a.txt"), "a spostato");
        Vero(File.Exists(o.Origine + @"\b.txt"), "b ancora nell'origine");
        Uguale(Esito.ConErrori, r.Esito, r.Nota);
        Uguale(1, r.Falliti.Count, "falliti");
    }

    static void P_C_esclusioni()
    {
        var o = Nuova("esclusioni");
        foreach (string n in new[] { @"Vecchi backup\a.txt", @"Vecchi\a.txt", @"x\Vecchi backup\a.txt", "b.tmp", "appunti vecchi.txt", "c.txt" }) Scrivi(o.Origine + "\\" + n, "x");
        o.CartelleEscluse = OpzioniCopia.DividiElenco("Vecchi backup", "x");
        o.FileEsclusi = OpzioniCopia.DividiElenco("*.tmp; appunti vecchi.txt", "x");
        var r = Copia(o);
        Uguale(Esito.Riuscita, r.Esito, r.Nota);
        var trovati = Directory.GetFiles(o.Destinazione, "*", SearchOption.AllDirectories).Select(f => Percorsi.Relativo(o.Destinazione, f)).OrderBy(f => f, StringComparer.Ordinal);
        Uguale(@"Vecchi\a.txt|c.txt", string.Join("|", trovati));
    }

    static void P_C_parallelo()
    {
        var o = Nuova("parallelo");
        o.Parallelo = true;
        for (int i = 0; i < 60; i++) Scrivi(o.Origine + @"\d" + i % 7 + @"\f" + i + ".txt", new string('x', 1000 + i));
        Avanzamento ultimo = null;
        var r = Copia(o, default(CancellationToken), p => ultimo = p);
        Uguale(Esito.Riuscita, r.Esito, r.Nota);
        Uguale(60L, r.FileCopiati);
        Uguale(60, Directory.GetFiles(o.Destinazione, "*", SearchOption.AllDirectories).Length);
        Vero(ultimo == null || ultimo.File <= 60, "conteggio non oltre il totale");
    }

    static void P_D_annulla() { Annulla("annulla", false); }
    static void P_D_annulla_parallelo() { Annulla("annulla parallelo", true); }

    static void Annulla(string nome, bool parallelo)
    {
        var o = Nuova(nome);
        o.Parallelo = parallelo;
        var caso = new Random(7);
        var blocco = new byte[8 << 20];
        int quanti = parallelo ? 64 : 40;
        for (int i = 0; i < quanti; i++)
        {
            string f = o.Origine + @"\" + i.ToString("00") + ".bin";
            caso.NextBytes(blocco);
            File.WriteAllBytes(f, blocco);
            File.SetLastWriteTimeUtc(f, DateTime.UtcNow.AddDays(-3));
        }
        Environment.SetEnvironmentVariable("FINTO_LENTO", "20");
        try
        {
            using (var c = new CancellationTokenSource())
            {
                var r = Copia(o, c.Token, p => c.Cancel());
                if (r.Esito == Esito.Riuscita) throw new Saltata("la copia è finita prima di poterla annullare");
                Uguale(Esito.Annullata, r.Esito, r.Nota);
            }
        }
        finally { Environment.SetEnvironmentVariable("FINTO_LENTO", null); }
        Uguale(quanti, Directory.GetFiles(o.Origine).Length, "origine intatta");
        Vero(Diversi(o) > 0, "fermata prima della fine");
        // Il file rimasto a metà non deve sembrare "più recente", o resterebbe rovinato.
        var a = Operazione.Analizza(o, Registri(o), null, CancellationToken.None);
        Uguale(0, a.PiuRecentiInDestinazione, "file a metà scambiati per più recenti");
        o.SoloPiuRecenti = true;
        a = Operazione.Analizza(o, Registri(o), null, CancellationToken.None);
        var fine = Operazione.Copia(o, Registri(o), null, CancellationToken.None, a.RimastiAMeta);
        Uguale(Esito.Riuscita, fine.Esito, fine.Nota);
        Uguale(0, Diversi(o), "file diversi dopo aver ripetuto la copia");
        Uguale(0, Interruzione.Leggi(Registri(o)).Count, "appunti rimasti");
    }

    static int Diversi(OpzioniCopia o)
    {
        return Directory.GetFiles(o.Origine).Count(f =>
        {
            string d = o.Destinazione + "\\" + Path.GetFileName(f);
            return !File.Exists(d) || !File.ReadAllBytes(f).SequenceEqual(File.ReadAllBytes(d));
        });
    }

    static void P_D_programma_chiuso_di_colpo()
    {
        var o = Nuova("chiuso di colpo");
        Scrivi(o.Origine + @"\a meta.txt", "contenuto intero", 48);
        Scrivi(o.Origine + @"\tuo.txt", "vecchio", 48);
        // Modificato dall'utente un'ora fa: è davvero più recente e va conservato.
        Scrivi(o.Destinazione + @"\tuo.txt", "modificato da te");
        Directory.CreateDirectory(Registri(o));
        string registro = Registri(o) + @"\finto.log";
        Interruzione.Inizia(Registri(o), o.Destinazione, registro);
        File.WriteAllText(o.Destinazione + @"\a meta.txt", "conten");
        File.WriteAllText(registro, "");
        foreach (bool recenti in new[] { false, true })
        {
            o.SoloPiuRecenti = recenti;
            var p = Operazione.Analizza(o, Registri(o), null, CancellationToken.None);
            Uguale(1, p.RimastiAMeta.Count, "file a metà riconosciuti");
            Uguale(recenti ? 0 : 1, p.PiuRecentiInDestinazione, "più recenti");
            Uguale(recenti ? 1 : 2, p.File, "file da copiare");
            Uguale("conten", File.ReadAllText(o.Destinazione + @"\a meta.txt"), "l'anteprima non tocca nulla");
        }
        var a = Operazione.Analizza(o, Registri(o), null, CancellationToken.None);
        var r = Operazione.Copia(o, Registri(o), null, CancellationToken.None, a.RimastiAMeta);
        Uguale(Esito.Riuscita, r.Esito, r.Nota);
        Uguale("contenuto intero", File.ReadAllText(o.Destinazione + @"\a meta.txt"));
        Uguale("modificato da te", File.ReadAllText(o.Destinazione + @"\tuo.txt"));
    }

    static void P_D_conflitto_file_cartella()
    {
        var o = Nuova("conflitto");
        Scrivi(o.Origine + @"\nome", "sono un file"); Directory.CreateDirectory(o.Destinazione + @"\nome");
        Vero(Copia(o).Esito != Esito.Riuscita, "non va dichiarata riuscita");
    }

    static void P_D_origine_scomparsa()
    {
        var o = Nuova("scomparsa");
        Directory.Delete(o.Origine);
        var r = Operazione.Copia(o, Registri(o), null, CancellationToken.None);
        Uguale(Esito.NonRiuscita, r.Esito);
        Vero(!string.IsNullOrEmpty(r.Nota), "spiega il motivo");
    }

    static void P_D_registro_dentro_origine()
    {
        var o = Nuova("registro interno");
        Scrivi(o.Origine + @"\a.txt", "a");
        var r = Operazione.Copia(o, o.Origine + @"\registri", null, CancellationToken.None);
        Uguale(Esito.Riuscita, r.Esito, r.Nota);
        Uguale(1L, r.FileCopiati);
    }

    static void P_D_collegamento_junction()
    {
        var o = Nuova("junction");
        string fuori = Path.GetDirectoryName(o.Origine) + @"\fuori";
        Scrivi(fuori + @"\segreto.txt", "x"); Scrivi(o.Origine + @"\a.txt", "a");
        string j = o.Origine + @"\collegamento";
        using (var p = Process.Start(new ProcessStartInfo("cmd.exe", "/c mklink /J \"" + j + "\" \"" + fuori + "\"") { UseShellExecute = false, CreateNoWindow = true })) p.WaitForExit();
        if (!Directory.Exists(j) || (File.GetAttributes(j) & FileAttributes.ReparsePoint) == 0) throw new Saltata("mklink /J non disponibile qui");
        try
        {
            var r = Copia(o);
            Uguale(Esito.Riuscita, r.Esito, r.Nota);
            Vero(!File.Exists(o.Destinazione + @"\collegamento\segreto.txt"), "/XJ non segue il collegamento");
        }
        finally { Directory.Delete(j); }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool DefineDosDevice(int opzioni, string disco, string cartella);

    static void P_D_radice_del_disco()
    {
        var o = Nuova("radice");
        Scrivi(o.Origine + @"\sotto cartella\a.txt", "a");
        string cartella = o.Origine;
        char lettera = "ZYXWVUTSRQPONMLKJ".First(c => !Directory.GetLogicalDrives().Any(d => d[0] == c));
        if (!DefineDosDevice(0, lettera + ":", cartella)) throw new Saltata("impossibile creare un disco virtuale qui");
        try
        {
            if (!Directory.Exists(lettera + @":\sotto cartella")) throw new Saltata("disco virtuale non disponibile qui");
            File.SetAttributes(cartella, FileAttributes.Directory | FileAttributes.Hidden | FileAttributes.System);
            o.Origine = Percorsi.Normalizza(lettera + ":", "origine");
            var r = Operazione.Copia(o, Path.Combine(Path.GetDirectoryName(cartella), "registri"), null, CancellationToken.None);
            Uguale(Esito.Riuscita, r.Esito, r.Nota);
            Uguale("a", File.ReadAllText(o.Destinazione + @"\sotto cartella\a.txt"));
            Vero((File.GetAttributes(o.Destinazione) & FileAttributes.Hidden) == 0, "la destinazione resta visibile");
        }
        finally
        {
            File.SetAttributes(cartella, FileAttributes.Directory);
            DefineDosDevice(2 | 4, lettera + ":", cartella);
        }
    }
}
