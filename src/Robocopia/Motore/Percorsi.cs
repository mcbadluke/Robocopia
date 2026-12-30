using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Robocopia.Motore
{
    /// <summary>Errore da mostrare così com'è all'utente.</summary>
    public class ErroreUtente : Exception
    {
        public ErroreUtente(string messaggio) : base(messaggio) { }
    }

    public static class Percorsi
    {
        /// <summary>
        /// Porta un percorso in forma completa e univoca. "E:" ed "E:\" diventano entrambi "E:\":
        /// per Robocopy "E:" da solo significa "cartella corrente del disco E", non la radice.
        /// </summary>
        public static string Normalizza(string testo, string nomeCampo)
        {
            string p = (testo ?? "").Trim().Trim('"').Trim().Replace('/', '\\');
            if (p.Length == 0)
                throw new ErroreUtente("Indica la cartella di " + nomeCampo + ".");
            if (p.StartsWith(@"\\?\") || p.StartsWith(@"\\.\"))
                throw new ErroreUtente("Il percorso di " + nomeCampo + " non può iniziare con \\\\?\\ o \\\\.\\.");
            if (p.IndexOfAny(new[] { '"', '<', '>', '|', '*', '?' }) >= 0 || p.Any(char.IsControl))
                throw new ErroreUtente("Il percorso di " + nomeCampo + " contiene caratteri non ammessi.");

            string radice, resto;
            bool rete = p.StartsWith(@"\\");
            if (rete)
            {
                string[] parti = p.Substring(2).Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
                if (parti.Length < 2)
                    throw new ErroreUtente("Il percorso di rete di " + nomeCampo + " deve avere la forma \\\\server\\condivisione.");
                radice = @"\\" + parti[0] + "\\" + parti[1];
                resto = string.Join("\\", parti.Skip(2));
            }
            else
            {
                bool disco = p.Length >= 2 && p[1] == ':' && ((p[0] >= 'A' && p[0] <= 'Z') || (p[0] >= 'a' && p[0] <= 'z'));
                if (!disco || (p.Length > 2 && p[2] != '\\'))
                    throw new ErroreUtente("Scrivi il percorso completo di " + nomeCampo + ", per esempio D:\\Backup.");
                radice = char.ToUpperInvariant(p[0]) + ":\\";
                resto = p.Substring(2);
            }
            if (resto.Contains(":"))
                throw new ErroreUtente("Il percorso di " + nomeCampo + " contiene caratteri non ammessi.");

            var segmenti = new List<string>();
            foreach (string s in resto.Split('\\'))
            {
                if (s.Length == 0 || s == ".") continue;
                if (s == "..")
                {
                    if (segmenti.Count == 0)
                        throw new ErroreUtente("Il percorso di " + nomeCampo + " non è valido.");
                    segmenti.RemoveAt(segmenti.Count - 1);
                }
                else segmenti.Add(s);
            }
            return segmenti.Count == 0 ? radice : ConBarra(radice) + string.Join("\\", segmenti);
        }

        public static bool RadiceDisco(string p) { return p.Length == 3 && p[1] == ':'; }

        public static string ConBarra(string p) { return p.EndsWith("\\") ? p : p + "\\"; }

        /// <summary>Vero se <paramref name="figlio"/> è uguale a <paramref name="padre"/> o ci sta dentro.</summary>
        public static bool Contiene(string padre, string figlio)
        {
            return ConBarra(figlio).StartsWith(ConBarra(padre), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Destinazione che comprende la cartella di origine: C:\Foto in D:\Backup diventa D:\Backup\Foto.
        /// Se la destinazione finisce già con quel nome non lo ripete, così rifare una copia non crea D:\Backup\Foto\Foto.
        /// La radice di un disco o di una condivisione non ha un nome di cartella: la destinazione resta com'è.
        /// </summary>
        public static string ConCartella(string origine, string destinazione)
        {
            string nome = NomeCartella(origine);
            if (nome == null || string.Equals(nome, NomeCartella(destinazione), StringComparison.OrdinalIgnoreCase)) return destinazione;
            return ConBarra(destinazione) + nome;
        }

        static string NomeCartella(string p)
        {
            string[] parti = p.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            return parti.Length <= (p.StartsWith(@"\\") ? 2 : 1) ? null : parti[parti.Length - 1];
        }

        public static string Relativo(string baseDir, string percorso)
        {
            string b = ConBarra(baseDir);
            return percorso.Length <= b.Length ? "" : percorso.Substring(b.Length);
        }

        /// <summary>Per i percorsi oltre 248 caratteri, che altrimenti .NET potrebbe non riuscire a leggere.</summary>
        public static string Esteso(string p)
        {
            if (p.Length < 248) return p;
            return p.StartsWith(@"\\") ? @"\\?\UNC\" + p.Substring(2) : @"\\?\" + p;
        }

        /// <summary>Blocca le combinazioni in cui la copia finirebbe per scrivere sull'origine stessa.</summary>
        public static void Verifica(string origine, string destinazione)
        {
            if (!Directory.Exists(Esteso(origine)))
                throw new ErroreUtente("La cartella di origine non esiste o non è raggiungibile:\n" + origine);
            if (File.Exists(Esteso(destinazione)))
                throw new ErroreUtente("La destinazione è un file, non una cartella:\n" + destinazione);
            if (string.Equals(origine, destinazione, StringComparison.OrdinalIgnoreCase))
                throw new ErroreUtente("Origine e destinazione sono la stessa cartella.");
            if (Contiene(origine, destinazione))
                throw new ErroreUtente("La destinazione si trova dentro l'origine: la copia includerebbe sé stessa.\nScegli una destinazione esterna.");
            if (Contiene(destinazione, origine)
                && Directory.Exists(Esteso(ConBarra(origine) + Relativo(destinazione, origine))))
                throw new ErroreUtente("Con queste cartelle la copia sovrascriverebbe file dell'origine.\nScegli un'altra destinazione.");
            string radice = destinazione.StartsWith(@"\\") ? null : destinazione.Substring(0, 3);
            if (radice != null && !Directory.Exists(radice))
                throw new ErroreUtente("Il disco di destinazione " + radice + " non è disponibile.");
        }
    }
}
