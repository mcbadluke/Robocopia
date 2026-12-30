using System.ComponentModel;

namespace Robocopia.Motore
{
    public static class Motivi
    {
        /// <summary>Spiega un codice di errore di Windows; per quelli meno comuni usa il testo di Windows, nella sua lingua.</summary>
        public static string Testo(int codice)
        {
            string chiave = "err." + codice;
            return Lingua.T("err", Lingua.Esiste(chiave) ? Lingua.T(chiave) : new Win32Exception(codice).Message, codice);
        }
    }
}
