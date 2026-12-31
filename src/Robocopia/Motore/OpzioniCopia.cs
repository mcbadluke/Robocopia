using System;
using System.Collections.Generic;
using System.Linq;

namespace Robocopia.Motore
{
    public class OpzioniCopia
    {
        public string Origine;
        public string Destinazione;
        /// <summary>Se indicato, copia soltanto questo file dell'origine.</summary>
        public string SoloFile;

        // Impostazioni predefinite: /E /XJ /R:2 /W:2
        public bool Sottocartelle = true;
        public bool SaltaGiunzioni = true;
        public int Tentativi = 2;
        public int Attesa = 2;

        public bool SoloPiuRecenti;
        public bool Sposta;
        public bool Parallelo;
        public bool EscludiFileSistema = true;
        public List<string> CartelleEscluse = new List<string>();
        public List<string> FileEsclusi = new List<string>();

        /// <summary>
        /// Divide un elenco separato da punto e virgola. Gli spazi dentro i nomi restano.
        /// Un nome che comincia con "/" verrebbe letto da Robocopy come un'opzione (per esempio /MIR): si rifiuta.
        /// </summary>
        public static List<string> DividiElenco(string testo, string cosa)
        {
            var voci = (testo ?? "").Split(new[] { ';', '\r', '\n' })
                .Select(v => v.Trim().Trim('"').Trim())
                .Where(v => v.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            foreach (string v in voci)
            {
                if (v.IndexOfAny(new[] { '/', '"', '<', '>', '|' }) >= 0 || v.Any(char.IsControl))
                    throw new ErroreUtente(Lingua.T("escl.invalido", cosa, v));
                if (v.Trim('*', '?', '.', '\\').Length == 0)
                    throw new ErroreUtente(Lingua.T("escl.tutto", cosa, v));
            }
            return voci;
        }
    }
}
