using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Robocopia.Motore
{
    /// <summary>Lingua dell'interfaccia. I testi sono in Testi.cs, uno accanto all'altro nelle cinque lingue.</summary>
    public static class Lingua
    {
        /// <summary>Nello stesso ordine delle colonne di Testi.cs.</summary>
        public static readonly string[] Codici = { "it", "en", "es", "fr", "de" };
        public static readonly string[] Nomi = { "Italiano", "English", "Español", "Français", "Deutsch" };
        static readonly string[] Culture = { "it-IT", "en-GB", "es-ES", "fr-FR", "de-DE" };

        static int _attuale;
        public static string Codice { get { return Codici[_attuale]; } }
        public static string Nome { get { return Nomi[_attuale]; } }
        public static CultureInfo Cultura { get; private set; }

        static Lingua() { Imposta("it"); }

        /// <summary>Usa la lingua indicata o, se non è tra quelle disponibili, quella di Windows.</summary>
        public static void Imposta(string codice)
        {
            _attuale = Array.IndexOf(Codici, codice);
            if (_attuale < 0) _attuale = Array.IndexOf(Codici, Riconosci(CultureInfo.CurrentUICulture));
            // Lo spazio stretto usato in francese per le migliaia manca nel carattere del programma.
            var c = new CultureInfo(Culture[_attuale], false);
            c.NumberFormat.NumberGroupSeparator = c.NumberFormat.NumberGroupSeparator.Replace('\u202f', '\u00a0');
            Cultura = CultureInfo.ReadOnly(c);
        }

        /// <summary>"de-AT" diventa "de"; per le lingue che non ci sono si usa l'inglese.</summary>
        public static string Riconosci(CultureInfo c)
        {
            return Codici.Contains(c.TwoLetterISOLanguageName) ? c.TwoLetterISOLanguageName : "en";
        }

        public static bool Esiste(string chiave) { return Testi.Tutti.ContainsKey(chiave); }

        public static string T(string chiave, params object[] valori)
        {
            string t = Testi.Tutti[chiave][_attuale];
            if (Codice == "fr") t = SpaziFrancesi(t);
            return valori.Length == 0 ? t : string.Format(Cultura, t, valori);
        }

        /// <summary>Testo con singolare e plurale separati da "|"; {0} è il numero, gli altri valori seguono.</summary>
        public static string N(string chiave, long n, params object[] valori)
        {
            string[] forme = T(chiave).Split('|');
            bool singolare = n == 1 || (n == 0 && Codice == "fr");
            return string.Format(Cultura, forme[singolare ? 0 : 1], new object[] { n.ToString("N0", Cultura) }.Concat(valori).ToArray());
        }

        /// <summary>In francese lo spazio prima di questi segni non deve andare a capo.</summary>
        static string SpaziFrancesi(string t)
        {
            foreach (string s in new[] { ":", ";", "?", "!", "»", "%" }) t = t.Replace(" " + s, "\u00a0" + s);
            return t.Replace("« ", "«\u00a0");
        }
    }
}
