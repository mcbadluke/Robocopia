using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Robocopia.Motore
{
    public static class ComandoRobocopy
    {
        /// <summary>Percorso completo: evita di avviare per sbaglio un altro robocopy.exe trovato nel PATH.</summary>
        public static string Eseguibile
        {
            get { return Path.Combine(Environment.SystemDirectory, "robocopy.exe"); }
        }

        static readonly string[] Vietati = { "MIR", "PURGE", "MOVE", "JOB", "MOT", "MON", "RH", "SAVE" };

        /// <summary>Le opzioni scelte dall'utente, valide sia per l'anteprima sia per la copia.</summary>
        public static List<string> Argomenti(OpzioniCopia o, bool soloElenco)
        {
            var a = new List<string> { o.Origine, o.Destinazione };
            if (o.SoloFile != null) a.Add(o.SoloFile);
            if (o.Sottocartelle) a.Add("/E");
            if (o.SaltaGiunzioni) a.Add("/XJ");
            // In anteprima non si copia nulla: riprovare farebbe solo perdere tempo.
            a.Add("/R:" + (soloElenco ? 0 : o.Tentativi));
            a.Add("/W:" + (soloElenco ? 0 : o.Attesa));
            if (o.SoloPiuRecenti) { a.Add("/XO"); a.Add("/FFT"); }
            if (o.Sposta && !soloElenco) a.Add("/MOV");
            if (o.Parallelo && !soloElenco) { a.Add("/MT:8"); a.Add("/NP"); }

            var file = new List<string>();
            if (o.EscludiFileSistema) { file.Add("Thumbs.db"); file.Add("desktop.ini"); }
            file.AddRange(o.FileEsclusi);
            if (file.Count > 0) { a.Add("/XF"); a.AddRange(file); }

            var cartelle = new List<string>(o.CartelleEscluse);
            if (Percorsi.RadiceDisco(o.Origine))
            {
                // Cartelle riservate a Windows, presenti in ogni disco e non leggibili.
                cartelle.Add(o.Origine + "System Volume Information");
                cartelle.Add(o.Origine + "$RECYCLE.BIN");
            }
            if (cartelle.Count > 0) { a.Add("/XD"); a.AddRange(cartelle); }
            if (soloElenco) a.Add("/L");
            Controlla(a, o.Sposta && !soloElenco);
            return a;
        }

        /// <summary>
        /// Opzioni che cambiano solo il formato del registro, così da poterlo leggere in ogni lingua di Windows:
        /// dimensioni in byte, percorsi completi, niente descrizioni tradotte.
        /// /XX toglie dall'elenco i file presenti solo nella destinazione, che non vengono mai toccati.
        /// </summary>
        public static List<string> ArgomentiConRegistro(OpzioniCopia o, bool soloElenco, string registro, bool accoda = false)
        {
            var a = Argomenti(o, soloElenco);
            // Il registro è aperto durante la copia: se sta dentro l'origine va escluso o risulterebbe "in uso".
            string cartella = Path.GetDirectoryName(registro);
            if (Percorsi.Contiene(o.Origine, cartella)) { a.Add("/XD"); a.Add(cartella); }
            a.AddRange(new[] { "/XX", "/BYTES", "/FP", "/NDL", "/NC", "/NJH", (accoda ? "/UNILOG+:" : "/UNILOG:") + registro });
            return a;
        }

        /// <summary>Ultima difesa: nessuna opzione che cancella può arrivare a Robocopy.</summary>
        static void Controlla(List<string> argomenti, bool spostamentoRichiesto)
        {
            foreach (string arg in argomenti.Skip(2))
            {
                if (!arg.StartsWith("/") && !arg.StartsWith("-")) continue;
                string nome = arg.Substring(1).Split(':')[0].ToUpperInvariant();
                if (Vietati.Contains(nome) || (nome == "MOV" && !(spostamentoRichiesto && arg == "/MOV")))
                    throw new ErroreUtente(Lingua.T("opzione.vietata", arg));
            }
        }

        public static string RigaDiComando(IEnumerable<string> argomenti)
        {
            return string.Join(" ", argomenti.Select(Quota));
        }

        /// <summary>
        /// Virgolette secondo le regole di Windows: le barre prima della virgoletta finale vanno raddoppiate,
        /// altrimenti "E:\" verrebbe letto come E:" e si mangerebbe l'argomento successivo.
        /// </summary>
        public static string Quota(string arg)
        {
            if (arg.Length > 0 && arg.IndexOfAny(new[] { ' ', '\t', '"', '&', '^', '%', '(', ')', ',', ';', '=' }) < 0)
                return arg;
            var sb = new StringBuilder("\"");
            int barre = 0;
            foreach (char c in arg)
            {
                if (c == '\\') { barre++; continue; }
                sb.Append('\\', c == '"' ? barre * 2 + 1 : barre);
                barre = 0;
                sb.Append(c);
            }
            return sb.Append('\\', barre * 2).Append('"').ToString();
        }
    }
}
