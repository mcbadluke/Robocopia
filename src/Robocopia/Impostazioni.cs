using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Robocopia
{
    /// <summary>
    /// Ricorda le scelte tra un avvio e l'altro in un piccolo file di testo.
    /// Spostamento e spegnimento non vengono mai ricordati: vanno scelti ogni volta.
    /// </summary>
    public static class Impostazioni
    {
        public static readonly string Cartella = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Robocopia");
        public static readonly string Registri = Path.Combine(Cartella, "registri");
        static readonly string Percorso = Path.Combine(Cartella, "impostazioni.txt");

        /// <summary>Codice della lingua scelta, o null per seguire Windows. Si salva da sola, senza toccare le altre scelte.</summary>
        public static string Lingua
        {
            get { string l; return Leggi().TryGetValue("lingua", out l) ? l : null; }
            set { var d = Leggi(); d["lingua"] = value; Scrivi(d); }
        }

        public static Dictionary<string, string> Leggi()
        {
            var d = new Dictionary<string, string>();
            try
            {
                if (!File.Exists(Percorso)) return d;
                foreach (string riga in File.ReadAllLines(Percorso))
                {
                    int i = riga.IndexOf('=');
                    if (i > 0) d[riga.Substring(0, i)] = riga.Substring(i + 1);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return d;
        }

        public static void Scrivi(Dictionary<string, string> valori)
        {
            try
            {
                Directory.CreateDirectory(Cartella);
                File.WriteAllLines(Percorso, valori.Select(v => v.Key + "=" + v.Value));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>Tiene gli ultimi 30 registri creati da Robocopia.</summary>
        public static void SfoltisciRegistri()
        {
            try
            {
                if (!Directory.Exists(Registri)) return;
                foreach (string f in Directory.GetFiles(Registri, "Robocopia_*.log").OrderByDescending(f => f, StringComparer.Ordinal).Skip(30))
                    File.Delete(f);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
