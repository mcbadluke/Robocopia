using System;
using System.IO;
using Microsoft.Win32;
using Robocopia.Motore;

namespace Robocopia
{
    /// <summary>
    /// Voce "Copia con Robocopia", nella lingua scelta, nel menu del tasto destro su cartelle, dischi e sfondo di una cartella.
    /// Vale solo per l'utente corrente (HKEY_CURRENT_USER), quindi non servono diritti di amministratore.
    /// </summary>
    public class MenuContestuale
    {
        const string Nome = "Robocopia";
        // Il "\." finale serve per i dischi: "E:\" tra virgolette verrebbe letto male, "E:\\." no.
        static readonly string[][] Voci =
        {
            new[] { @"Directory\shell", "%1" },
            new[] { @"Directory\Background\shell", "%V" },
            new[] { @"Drive\shell", "%1" },
        };

        readonly string _base;
        readonly string _exe;

        public MenuContestuale(string exe, string chiaveBase = @"Software\Classes") { _exe = exe; _base = chiaveBase; }

        string Comando(string segnaposto) { return "\"" + _exe + "\" \"" + segnaposto + "\\.\""; }

        public void Installa()
        {
            foreach (var v in Voci)
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(_base + "\\" + v[0] + "\\" + Nome))
                {
                    k.SetValue("", Lingua.T("menu.voce"));
                    k.SetValue("Icon", "\"" + _exe + "\"");
                    using (RegistryKey c = k.CreateSubKey("command")) c.SetValue("", Comando(v[1]));
                }
        }

        public void Rimuovi()
        {
            foreach (var v in Voci)
                Registry.CurrentUser.DeleteSubKeyTree(_base + "\\" + v[0] + "\\" + Nome, false);
        }

        public bool Presente { get { return ComandoAttuale(Voci[0][0]) != null; } }

        /// <summary>Falso se la voce manca o se punta a una posizione in cui il programma non c'è più.</summary>
        public bool Aggiornato
        {
            get
            {
                foreach (var v in Voci)
                    if (!string.Equals(ComandoAttuale(v[0]), Comando(v[1]), StringComparison.OrdinalIgnoreCase)) return false;
                return true;
            }
        }

        string ComandoAttuale(string gruppo)
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(_base + "\\" + gruppo + "\\" + Nome + "\\command"))
                return k == null ? null : k.GetValue("") as string;
        }
    }
}
