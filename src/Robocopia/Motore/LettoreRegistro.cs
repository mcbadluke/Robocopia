using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Robocopia.Motore
{
    public class ErroreRobocopy
    {
        public int Codice;
        public string Percorso;
        public string Riga;
    }

    /// <summary>
    /// Interpreta il registro di Robocopy mentre viene scritto. Robocopy traduce i messaggi nella lingua di
    /// Windows, quindi qui si guardano solo numeri, percorsi e codici, mai le parole.
    /// </summary>
    public class LettoreRegistro
    {
        const string InizioPercorso = @"(?:[A-Za-z]:\\|\\\\)";
        static readonly Regex RxErrore = new Regex(@"^\s*\d{4}/\d\d/\d\d \d\d:\d\d:\d\d \S.*? (\d+) \(0x[0-9A-Fa-f]{8}\)(.*)$");
        static readonly Regex RxPercorso = new Regex(InizioPercorso + ".*$");
        static readonly Regex RxPercentuale = new Regex(@"^\s*(\d{1,3}(?:[.,]\d+)?)%\s*$");
        static readonly Regex RxFile = new Regex(@"^\s*(?:\d{1,3}(?:[.,]\d+)?%\s+)?(\d+)\s+(" + InizioPercorso + @".*?)\s*$");
        static readonly Regex RxTotali = new Regex(@"^[^:]+:\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)\s*$");

        readonly bool _parallelo;
        readonly StringBuilder _riga = new StringBuilder();
        readonly HashSet<string> _visti = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long _dimensioneCorrente;

        public readonly List<ErroreRobocopy> Errori = new List<ErroreRobocopy>();
        /// <summary>Le righe della tabella finale: cartelle, file, byte. Colonne: totale, copiati, saltati, non corrispondenti, falliti, extra.</summary>
        public readonly List<long[]> Totali = new List<long[]>();
        /// <summary>Gli ultimi file iniziati: in una copia interrotta, quelli a metà sono qui.</summary>
        public readonly Queue<string> Ultimi = new Queue<string>();
        public event Action<string, long> NuovoFile;

        public string FileCorrente { get; private set; }
        public double PercentualeFile { get; private set; }
        public int FileIniziati { get { return _visti.Count; } }
        long _bytePrecedenti;
        public long ByteElaborati
        {
            get { return _bytePrecedenti + (long)(_dimensioneCorrente * (PercentualeFile / 100.0)); }
        }

        public LettoreRegistro(bool parallelo) { _parallelo = parallelo; }

        public void Aggiungi(string testo)
        {
            foreach (char c in testo)
            {
                if (c == '\r' || c == '\n') Chiudi();
                else if (c != '\uFEFF') _riga.Append(c);
            }
        }

        public void Chiudi()
        {
            if (_riga.Length == 0) return;
            string r = _riga.ToString();
            _riga.Clear();
            if (r.Trim().Length > 0) Elabora(r);
        }

        void Elabora(string r)
        {
            Match m = RxPercentuale.Match(r);
            if (m.Success)
            {
                double p = double.Parse(m.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
                PercentualeFile = Math.Min(100, p);
                return;
            }
            m = RxErrore.Match(r);
            if (m.Success)
            {
                int codice;
                int.TryParse(m.Groups[1].Value, out codice);
                Match p = RxPercorso.Match(m.Groups[2].Value);
                Errori.Add(new ErroreRobocopy { Codice = codice, Percorso = p.Success ? p.Value.TrimEnd() : null, Riga = r.Trim() });
                return;
            }
            m = RxFile.Match(r);
            if (m.Success)
            {
                string percorso = m.Groups[2].Value;
                long dimensione;
                if (percorso.EndsWith("\\") || !long.TryParse(m.Groups[1].Value, out dimensione)) return;
                bool nuovo = _visti.Add(percorso);
                if (!nuovo)
                {
                    // Nuovo tentativo sullo stesso file: non va contato due volte.
                    if (string.Equals(percorso, FileCorrente, StringComparison.OrdinalIgnoreCase)) PercentualeFile = 0;
                    return;
                }
                _bytePrecedenti += _dimensioneCorrente;
                FileCorrente = percorso;
                Ultimi.Enqueue(percorso);
                if (Ultimi.Count > 32) Ultimi.Dequeue();
                _dimensioneCorrente = dimensione;
                PercentualeFile = _parallelo ? 100 : 0;
                if (NuovoFile != null) NuovoFile(percorso, dimensione);
                return;
            }
            m = RxTotali.Match(r);
            if (m.Success && Totali.Count < 3)
            {
                var t = new long[6];
                for (int i = 0; i < 6; i++) long.TryParse(m.Groups[i + 1].Value, out t[i]);
                Totali.Add(t);
            }
        }
    }
}
