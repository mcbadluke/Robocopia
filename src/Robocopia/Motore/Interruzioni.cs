using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Robocopia.Motore
{
    /// <summary>
    /// Se la copia viene interrotta, il file in corso resta a metà in destinazione con la data di quel momento:
    /// sembrerebbe "più recente" dell'originale e verrebbe conservato così, rovinato.
    /// Per riconoscerlo, ogni copia lascia un appunto finché non arriva in fondo. L'appunto sopravvive anche
    /// alla chiusura forzata del programma o a un'interruzione di corrente.
    /// </summary>
    public class Interruzione
    {
        const string Prefisso = "incorso-";
        static readonly TimeSpan Tolleranza = TimeSpan.FromSeconds(2);
        /// <summary>Data assegnata ai file a metà: così risultano vecchi e vengono ricopiati.</summary>
        static readonly DateTime DataVecchia = new DateTime(1980, 1, 2, 0, 0, 0, DateTimeKind.Utc);

        string _appunto, _registro;
        DateTime _inizio;
        DateTime? _fine;
        public string Destinazione { get; private set; }

        public static Interruzione Inizia(string cartella, string destinazione, string registro)
        {
            var i = new Interruzione
            {
                Destinazione = destinazione, _registro = registro, _inizio = DateTime.UtcNow,
                _appunto = Path.Combine(cartella, Prefisso + Guid.NewGuid().ToString("N") + ".txt"),
            };
            i.Salva();
            return i;
        }

        void Salva()
        {
            File.WriteAllLines(_appunto, new[]
            {
                Destinazione, _registro, _inizio.Ticks.ToString(CultureInfo.InvariantCulture),
                _fine.HasValue ? _fine.Value.Ticks.ToString(CultureInfo.InvariantCulture) : "",
            });
        }

        public void Interrotta()
        {
            _fine = DateTime.UtcNow;
            Salva();
        }

        /// <summary>La copia è arrivata in fondo: gli appunti sulla stessa destinazione non servono più.</summary>
        public void Conclusa(string cartella)
        {
            foreach (var i in Leggi(cartella).Where(i => Percorsi.Contiene(Destinazione, i.Destinazione)))
                try { File.Delete(i._appunto); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }

        public static List<Interruzione> Leggi(string cartella)
        {
            var trovate = new List<Interruzione>();
            foreach (string f in Directory.GetFiles(cartella, Prefisso + "*.txt"))
            {
                try
                {
                    string[] r = File.ReadAllLines(f);
                    long inizio, fine;
                    if (r.Length < 4 || !long.TryParse(r[2], out inizio)) continue;
                    var i = new Interruzione { _appunto = f, Destinazione = r[0], _registro = r[1], _inizio = new DateTime(inizio, DateTimeKind.Utc) };
                    // Senza una fine il programma si è chiuso di colpo: vale l'ultima scrittura nel registro.
                    if (long.TryParse(r[3], out fine)) i._fine = new DateTime(fine, DateTimeKind.Utc);
                    else if (File.Exists(i._registro)) i._fine = File.GetLastWriteTimeUtc(i._registro);
                    else continue;
                    trovate.Add(i);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return trovate;
        }

        /// <summary>
        /// Vero se il file è stato scritto durante la copia interrotta senza essere completato.
        /// Un file completato ha la data dell'originale; uno modificato dall'utente ha una data fuori dall'intervallo.
        /// </summary>
        public bool RimastoAMeta(string origine, string destinazione)
        {
            if (!Percorsi.Contiene(Destinazione, destinazione)) return false;
            try
            {
                var a = new FileInfo(Percorsi.Esteso(destinazione));
                var da = new FileInfo(Percorsi.Esteso(origine));
                return a.Exists && da.Exists
                    && Math.Abs((a.LastWriteTimeUtc - da.LastWriteTimeUtc).TotalSeconds) > 2
                    && a.LastWriteTimeUtc >= _inizio - Tolleranza
                    && a.LastWriteTimeUtc <= (_fine ?? DateTime.UtcNow) + Tolleranza;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        public static void SegnaDaRicopiare(string destinazione)
        {
            try { File.SetLastWriteTimeUtc(Percorsi.Esteso(destinazione), DataVecchia); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
