// Imitazione minima di Robocopy, usata solo per provare Robocopia dove Windows non c'è (Wine su Linux).
// Scrive il registro con messaggi in italiano. NON sostituisce le prove con il Robocopy vero e non va distribuita.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

static class Finto
{
    static readonly HashSet<string> Op = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    static readonly List<string> Xf = new List<string>(), Xd = new List<string>();
    static readonly long[,] T = new long[3, 6];
    static int _r = 1000000, _w = 30, _lento;
    static StreamWriter _log;
    static string _da, _a, _solo;
    // Imita le versioni di Robocopy che danno errore 2 per un file in uso e non riprovano.
    static readonly bool Difettoso = Environment.GetEnvironmentVariable("FINTO_ERRORE2") == "1";

    static int Main(string[] args)
    {
        List<string> elenco = null; string log = null; bool accoda = false;
        foreach (string x in args.Skip(2))
        {
            if (x == args[2] && !x.StartsWith("/")) { _solo = x; continue; }
            if (!x.StartsWith("/")) { if (elenco == null) { Console.WriteLine("ERRORE : parametro non valido: " + x); return 16; } elenco.Add(x); continue; }
            elenco = null;
            string u = x.ToUpperInvariant();
            if (u == "/XF") elenco = Xf; else if (u == "/XD") elenco = Xd;
            else if (u.StartsWith("/R:")) _r = int.Parse(x.Substring(3));
            else if (u.StartsWith("/W:")) _w = int.Parse(x.Substring(3));
            else if (u.StartsWith("/UNILOG+:")) { log = x.Substring(9); accoda = true; }
            else if (u.StartsWith("/UNILOG:")) log = x.Substring(8);
            else Op.Add(u);
        }
        int.TryParse(Environment.GetEnvironmentVariable("FINTO_LENTO"), out _lento);
        _da = args[0]; _a = args[1];
        if (_da.Length == 2) { Console.WriteLine("ERRORE : " + _da + " indica la cartella corrente"); return 16; }
        using (_log = new StreamWriter(new FileStream(log, accoda ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.Read), new UnicodeEncoding(false, true)) { AutoFlush = true })
        {
            if (!Directory.Exists(_da)) { Errore(2, "Accesso alla directory di origine in corso", _da.TrimEnd('\\') + "\\"); return 16; }
            Cartella(_da, _a);
            _log.WriteLine("\r\n------------------------------------------------------------------------------\r\n");
            _log.WriteLine("               Totale   Copiato   Ignorato Mancata corrispondenza OPERAZIONE NON RIUSCITA     Extra");
            string[] n = { "Directory", "     File", "     Byte" };
            for (int i = 0; i < 3; i++) _log.WriteLine(n[i] + ": " + string.Join(" ", Enumerable.Range(0, 6).Select(c => T[i, c].ToString().PadLeft(9))));
            _log.WriteLine("    Durata:   0:00:01   0:00:00                       0:00:00   0:00:00");
        }
        return (T[1, 1] > 0 ? 1 : 0) | (T[0, 3] + T[1, 3] > 0 ? 4 : 0) | (T[0, 4] + T[1, 4] > 0 ? 8 : 0);
    }

    static bool Escluso(List<string> l, string percorso)
    {
        return l.Any(m => string.Equals(m, percorso, StringComparison.OrdinalIgnoreCase) ||
            Regex.IsMatch(Path.GetFileName(percorso), "^" + Regex.Escape(m).Replace(@"\*", ".*").Replace(@"\?", ".") + "$", RegexOptions.IgnoreCase));
    }

    static void Errore(int codice, string cosa, string percorso)
    {
        _log.WriteLine(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) + " ERRORE " + codice + " (0x" + codice.ToString("X8") + ") " + cosa + " " + percorso);
        _log.WriteLine("Messaggio di sistema.\r\n");
    }

    static void Cartella(string da, string a)
    {
        T[0, 0]++;
        bool elenco = Op.Contains("/L");
        if (File.Exists(a)) { T[0, 3]++; return; }
        if (!Directory.Exists(a) && !elenco) { Directory.CreateDirectory(a); T[0, 1]++; }
        foreach (string f in Directory.GetFiles(da, _solo ?? "*")) FileSingolo(f, Path.Combine(a, Path.GetFileName(f)), elenco);
        if (!Op.Contains("/E")) return;
        foreach (string d in Directory.GetDirectories(da))
        {
            if (Escluso(Xd, d)) continue;
            if (Op.Contains("/XJ") && (File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) continue;
            Cartella(d, Path.Combine(a, Path.GetFileName(d)));
        }
    }

    static void FileSingolo(string da, string a, bool elenco)
    {
        var fi = new FileInfo(da);
        T[1, 0]++; T[2, 0] += fi.Length;
        var fa = new FileInfo(a);
        double s = fa.Exists ? (fa.LastWriteTimeUtc - fi.LastWriteTimeUtc).TotalSeconds : 0;
        bool uguale = fa.Exists && fa.Length == fi.Length && Math.Abs(s) < (Op.Contains("/FFT") ? 2.01 : 0.01);
        if (Escluso(Xf, da) || uguale || (Op.Contains("/XO") && fa.Exists && s > 0)) { T[1, 2]++; T[2, 2] += fi.Length; return; }
        if (Directory.Exists(a)) { T[1, 3]++; T[2, 3] += fi.Length; return; }
        long lung = fi.Length;
        for (int t = 0; ; t++)
        {
            if (Op.Contains("/MT:8") && !elenco) _log.Write("100% ");
            _log.WriteLine("\t\t\t" + lung.ToString().PadLeft(12) + "\t" + da);
            if (elenco) { T[1, 1]++; T[2, 1] += lung; return; }
            try
            {
                if (!Op.Contains("/NP")) _log.Write("  0%  \r");
                using (var i = new FileStream(da, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var o = new FileStream(a, FileMode.Create))
                {
                    // Come Robocopy: spazio riservato subito e data attuale finché la copia non è completa.
                    o.SetLength(lung);
                    var b = new byte[1 << 20]; int n; long fatti = 0;
                    while ((n = i.Read(b, 0, b.Length)) > 0)
                    {
                        o.Write(b, 0, n); fatti += n;
                        if (_lento > 0) Thread.Sleep(_lento);
                        if (!Op.Contains("/NP")) _log.Write((100.0 * fatti / lung).ToString("0.0").PadLeft(5) + "%  \r");
                    }
                }
                File.SetLastWriteTimeUtc(a, fi.LastWriteTimeUtc);
                if (!Op.Contains("/NP")) _log.WriteLine("100%  ");
                if (Op.Contains("/MOV")) File.Delete(da);
                T[1, 1]++; T[2, 1] += lung;
                return;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Errore(e is IOException ? Difettoso ? 2 : 32 : 5, "Copia del file in corso", da);
                if (t >= _r || Difettoso) { _log.WriteLine("ERRORE: SUPERATO IL LIMITE DEI TENTATIVI.\r\n"); T[1, 4]++; T[2, 4] += lung; return; }
                _log.WriteLine("In attesa di " + _w + " secondi... Nuovo tentativo in corso...");
                Thread.Sleep(_w * 1000);
            }
        }
    }
}
