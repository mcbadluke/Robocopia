using System.Collections.Generic;
using System.ComponentModel;

namespace Robocopia.Motore
{
    public static class Motivi
    {
        static readonly Dictionary<int, string> Testi = new Dictionary<int, string>
        {
            { 2, "File non trovato" },
            { 3, "Percorso non trovato" },
            { 5, "Accesso negato" },
            { 19, "Disco protetto da scrittura" },
            { 21, "Disco non pronto" },
            { 32, "File in uso da un altro programma" },
            { 33, "File bloccato da un altro programma" },
            { 53, "Percorso di rete non trovato" },
            { 59, "Errore di rete" },
            { 64, "Connessione di rete interrotta" },
            { 67, "Nome di rete non trovato" },
            { 112, "Spazio insufficiente sulla destinazione" },
            { 121, "La rete non risponde" },
            { 123, "Nome di file non valido per la destinazione" },
            { 206, "Nome o percorso troppo lungo" },
            { 223, "File troppo grande per il disco di destinazione" },
            { 1326, "Nome utente o password non corretti" },
        };

        public static string Testo(int codice)
        {
            string t;
            if (!Testi.TryGetValue(codice, out t)) t = new Win32Exception(codice).Message;
            return t + " (errore " + codice + ")";
        }
    }
}
