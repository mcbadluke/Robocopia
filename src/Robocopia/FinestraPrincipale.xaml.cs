using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using Robocopia.Motore;

namespace Robocopia
{
    public partial class FinestraPrincipale : Window
    {
        static readonly CultureInfo It = CultureInfo.GetCultureInfo("it-IT");
        readonly MenuContestuale _menu = new MenuContestuale(App.Exe);
        readonly bool _pronta;
        CancellationTokenSource _annulla;
        TaskCompletionSource<int> _dialogo;
        bool _attendeConferma, _chiudi;
        DispatcherTimer _spegnimento;
        string _registro;

        public FinestraPrincipale(string origine)
        {
            InitializeComponent();
            CaricaImpostazioni(Impostazioni.Leggi());
            if (!string.IsNullOrWhiteSpace(origine))
            {
                try { txtOrigine.Text = Percorsi.Normalizza(origine, "origine"); }
                catch (ErroreUtente) { txtOrigine.Text = origine; }
            }
            SourceInitialized += (s, e) => Tema.VestiFinestra(this);
            SystemEvents.UserPreferenceChanged += TemaCambiato;
            Closed += (s, e) => SystemEvents.UserPreferenceChanged -= TemaCambiato;
            Scorrimento.Attiva(scorriOpzioni);
            Scorrimento.Attiva(elenco);
            _pronta = true;
            AggiornaMenu();
            Aggiorna();
        }

        void TemaCambiato(object s, UserPreferenceChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() => { Tema.Applica(); Tema.VestiFinestra(this); }));
        }

        // ---------- Opzioni ----------

        void CaricaImpostazioni(Dictionary<string, string> d)
        {
            var p = new OpzioniCopia();
            Func<string, bool, bool> si = (k, pred) => d.ContainsKey(k) ? d[k] == "1" : pred;
            Func<string, string, string> testo = (k, pred) => d.ContainsKey(k) ? d[k] : pred;
            chkCartella.IsChecked = si("cartella", true);
            chkSottocartelle.IsChecked = si("sottocartelle", p.Sottocartelle);
            chkGiunzioni.IsChecked = si("junction", p.SaltaGiunzioni);
            chkRecenti.IsChecked = si("recenti", p.SoloPiuRecenti);
            chkParallelo.IsChecked = si("parallelo", p.Parallelo);
            chkSistema.IsChecked = si("sistema", p.EscludiFileSistema);
            txtTentativi.Text = testo("tentativi", p.Tentativi.ToString());
            txtAttesa.Text = testo("attesa", p.Attesa.ToString());
            txtCartelle.Text = testo("cartelle", "");
            txtFile.Text = testo("file", "");
            chkSposta.IsChecked = false;
            chkSpegni.IsChecked = false;
        }

        void SalvaImpostazioni()
        {
            Func<CheckBox, string> si = c => c.IsChecked == true ? "1" : "0";
            Impostazioni.Scrivi(new Dictionary<string, string>
            {
                { "cartella", si(chkCartella) },
                { "sottocartelle", si(chkSottocartelle) }, { "junction", si(chkGiunzioni) },
                { "recenti", si(chkRecenti) }, { "parallelo", si(chkParallelo) }, { "sistema", si(chkSistema) },
                { "tentativi", txtTentativi.Text.Trim() }, { "attesa", txtAttesa.Text.Trim() },
                { "cartelle", txtCartelle.Text }, { "file", txtFile.Text },
            });
        }

        void RipristinaPredefinite(object s, RoutedEventArgs e)
        {
            CaricaImpostazioni(new Dictionary<string, string>());
            Aggiorna();
        }

        static int Numero(string testo, string cosa)
        {
            int n;
            if (!int.TryParse(testo.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out n))
                throw new ErroreUtente("Scrivi un numero da 0 a 999 per " + cosa + ".");
            return n;
        }

        OpzioniCopia LeggiOpzioni()
        {
            string origine = Percorsi.Normalizza(txtOrigine.Text, "origine");
            string destinazione = Percorsi.Normalizza(txtDestinazione.Text, "destinazione");
            return new OpzioniCopia
            {
                Origine = origine,
                Destinazione = chkCartella.IsChecked == true ? Percorsi.ConCartella(origine, destinazione) : destinazione,
                Sottocartelle = chkSottocartelle.IsChecked == true,
                SaltaGiunzioni = chkGiunzioni.IsChecked == true,
                SoloPiuRecenti = chkRecenti.IsChecked == true,
                Parallelo = chkParallelo.IsChecked == true,
                Sposta = chkSposta.IsChecked == true,
                EscludiFileSistema = chkSistema.IsChecked == true,
                Tentativi = Numero(txtTentativi.Text, "i tentativi"),
                Attesa = Numero(txtAttesa.Text, "i secondi di attesa"),
                CartelleEscluse = OpzioniCopia.DividiElenco(txtCartelle.Text, "le cartelle da escludere"),
                FileEsclusi = OpzioniCopia.DividiElenco(txtFile.Text, "i file da escludere"),
            };
        }

        void Cambiato(object s, RoutedEventArgs e) { if (_pronta) Aggiorna(); }

        void Aggiorna()
        {
            btnAvvia.Content = chkSposta.IsChecked == true ? "Sposta i file…" : "Avvia copia";
            try
            {
                OpzioniCopia o = LeggiOpzioni();
                txtComando.Text = "robocopy " + ComandoRobocopy.RigaDiComando(ComandoRobocopy.Argomenti(o, false));
                chkCartella.Tag = "I file finiranno in " + o.Destinazione;
            }
            catch (ErroreUtente ex)
            {
                txtComando.Text = ex.Message;
                chkCartella.Tag = chkCartella.IsChecked == true ? "In destinazione viene creata una cartella con lo stesso nome"
                    : "I file finiscono direttamente nella destinazione";
            }
        }

        void Sfoglia(object s, RoutedEventArgs e)
        {
            bool origine = s == btnOrigine;
            TextBox campo = origine ? txtOrigine : txtDestinazione;
            string scelta = SelettoreCartella.Scegli(this, origine ? "Cartella di origine" : "Cartella di destinazione", campo.Text);
            if (scelta != null) campo.Text = scelta;
        }

        void SopraCampo(object s, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            e.Effects = DragDropEffects.Link & e.AllowedEffects;
            if (e.Effects == DragDropEffects.None) e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }

        void Rilascia(object s, DragEventArgs e)
        {
            var voci = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (voci == null || voci.Length == 0) return;
            e.Handled = true;
            if (voci.Length == 1 && Directory.Exists(voci[0])) ((TextBox)s).Text = voci[0];
            else Avvisa("Trascina una sola cartella, non un file.");
        }

        // ---------- Menu del tasto destro ----------

        void AggiornaMenu()
        {
            bool presente = _menu.Presente, aggiornato = _menu.Aggiornato;
            statoMenu.Text = !presente ? "Voce non installata"
                : aggiornato ? "Installata: la trovi in Mostra altre opzioni"
                : "La voce apre una copia di Robocopia in un'altra posizione";
            btnInstallaMenu.Content = presente ? "Aggiorna" : "Aggiungi";
            btnInstallaMenu.Visibility = aggiornato ? Visibility.Collapsed : Visibility.Visible;
            btnRimuoviMenu.Visibility = presente ? Visibility.Visible : Visibility.Collapsed;
        }

        void InstallaMenu(object s, RoutedEventArgs e) { ModificaMenu(_menu.Installa); }
        void RimuoviMenu(object s, RoutedEventArgs e) { ModificaMenu(_menu.Rimuovi); }

        void ModificaMenu(Action azione)
        {
            try { azione(); }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is System.Security.SecurityException)
            { Avvisa("Windows non ha permesso la modifica del menu.\n" + ex.Message); }
            AggiornaMenu();
        }

        // ---------- Anteprima e copia ----------

        async void MostraAnteprima(object s, RoutedEventArgs e) { await Esegui(false); }
        async void Avvia(object s, RoutedEventArgs e) { await Esegui(true); }

        async Task Esegui(bool copia)
        {
            OpzioniCopia o;
            bool spegni = chkSpegni.IsChecked == true;
            try
            {
                o = LeggiOpzioni();
                ComandoRobocopy.Argomenti(o, false);
                Cursor = System.Windows.Input.Cursors.Wait;
                // Un disco di rete spento può far aspettare: la verifica non deve bloccare la finestra.
                vistaPreparazione.IsEnabled = false;
                await Task.Run(() => Percorsi.Verifica(o.Origine, o.Destinazione));
            }
            catch (ErroreUtente ex) { Avvisa(ex.Message); return; }
            finally { Cursor = null; vistaPreparazione.IsEnabled = true; }

            SalvaImpostazioni();
            _annulla = new CancellationTokenSource();
            MostraEsecuzione(o);
            try
            {
                Anteprima a = await Task.Run(() => Operazione.Analizza(o, Impostazioni.Registri, SulloSchermo(p =>
                {
                    Dettaglio(N(p.File, "file trovato", "file trovati") + " finora");
                }), _annulla.Token));
                if (a.Annullata) { Indietro(null, null); return; }
                if (!copia) { MostraRisultatoAnteprima(a); return; }
                barra.IsIndeterminate = false;
                txtStato.Text = "In attesa di conferma";
                Dettaglio(N(a.File, "file", "file") + (o.Sposta ? " da spostare, " : " da copiare, ") + Dimensione(a.Byte) + ".");
                if (!await Conferma(o, a)) { Indietro(null, null); return; }

                txtStato.Text = o.Sposta ? "Spostamento in corso…" : "Copia in corso…";
                barra.Value = 0;
                Dettaglio("");
                dati.Visibility = Visibility.Visible;
                var orologio = Stopwatch.StartNew();
                Riepilogo r = await Task.Run(() => Operazione.Copia(o, Impostazioni.Registri,
                    SulloSchermo(p => MostraAvanzamento(p, a, orologio.Elapsed)), _annulla.Token, a.RimastiAMeta));
                Impostazioni.SfoltisciRegistri();
                MostraRiepilogo(o, r);
                // Si spegne solo se è andato tutto bene: mai dopo un errore o un annullamento.
                if (spegni && r.Esito == Esito.Riuscita) AvviaSpegnimento();
                else if (spegni) txtDettaglio.Text += "\nIl PC resta acceso perché la copia non è andata a buon fine.";
            }
            catch (Exception ex) when (ex is ErroreUtente || ex is IOException || ex is UnauthorizedAccessException || ex is Win32Exception)
            {
                MostraErrore(ex.Message);
            }
            finally
            {
                _annulla.Dispose();
                _annulla = null;
                chkSposta.IsChecked = false;
                chkSpegni.IsChecked = false;
                Aggiorna();
                if (_chiudi) _ = Dispatcher.BeginInvoke(new Action(Close));
            }
        }

        /// <summary>Porta gli aggiornamenti dal thread della copia a quello della finestra, ignorando quelli arrivati tardi.</summary>
        Action<Avanzamento> SulloSchermo(Action<Avanzamento> mostra)
        {
            CancellationTokenSource mia = _annulla;
            return p => Dispatcher.BeginInvoke(new Action(() =>
            {
                if (_annulla == mia && !mia.IsCancellationRequested && btnAnnulla.IsVisible) mostra(p);
            }));
        }

        async Task<bool> Conferma(OpzioniCopia o, Anteprima a)
        {
            _attendeConferma = true;
            try
            {
                if (a.PiuRecentiInDestinazione > 0)
                {
                    int scelta = await Chiedi("Conservare i file più recenti?",
                        N(a.PiuRecentiInDestinazione, "file in destinazione è più recente dell'originale e verrebbe sovrascritto con una versione più vecchia.",
                            "file in destinazione sono più recenti degli originali e verrebbero sovrascritti con versioni più vecchie."),
                        0, "Conserva i più recenti", "Sovrascrivi", "Annulla");
                    if (scelta == 2) return false;
                    if (scelta == 0)
                    {
                        o.SoloPiuRecenti = true;
                        a.File -= a.PiuRecentiInDestinazione;
                        a.Byte -= a.BytePiuRecenti;
                    }
                }
                if (!o.Sposta) return true;
                return await Chiedi("Spostare " + N(a.File, "file", "file") + "?",
                    "Da " + o.Origine + "\na " + o.Destinazione + " (" + Dimensione(a.Byte) + ").\n\n"
                    + "Ogni file viene eliminato dall'origine dopo essere stato copiato. Le cartelle vuote e i file saltati restano nell'origine.",
                    1, "Sposta", "Annulla") == 0;
            }
            finally { _attendeConferma = false; }
        }

        void Annulla(object s, RoutedEventArgs e)
        {
            if (_annulla == null) return;
            _annulla.Cancel();
            btnAnnulla.IsEnabled = false;
            txtStato.Text = "Annullamento in corso…";
        }

        // ---------- Schermate ----------

        void MostraEsecuzione(OpzioniCopia o)
        {
            vistaPreparazione.Visibility = Visibility.Collapsed;
            vistaEsecuzione.Visibility = Visibility.Visible;
            txtStato.Text = "Analisi delle cartelle…";
            txtPercorsi.Text = o.Origine + "  →  " + o.Destinazione;
            Dettaglio("");
            Corrente(null);
            tondoStato.Visibility = dati.Visibility = Visibility.Collapsed;
            txtQuota.Text = datoFile.Text = datoByte.Text = datoTempo.Text = "";
            barra.Visibility = Visibility.Visible;
            barra.IsIndeterminate = true;
            pannelloElenco.Visibility = Visibility.Hidden;
            btnAnnulla.Visibility = Visibility.Visible;
            btnAnnulla.IsEnabled = true;
            btnIndietro.Visibility = btnRegistro.Visibility = btnCopiaElenco.Visibility = Visibility.Collapsed;
        }

        void Dettaglio(string testo)
        {
            txtDettaglio.Text = testo;
            txtDettaglio.Visibility = testo.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        void Corrente(string file)
        {
            txtFileCorrente.Text = file ?? "";
            txtFileCorrente.Visibility = string.IsNullOrEmpty(file) ? Visibility.Collapsed : Visibility.Visible;
        }

        void Concludi(string titolo, string colore, string icona)
        {
            txtStato.Text = titolo;
            cerchioStato.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, colore);
            iconaStato.Data = (Geometry)FindResource(icona);
            tondoStato.Visibility = Visibility.Visible;
            dati.Visibility = Visibility.Collapsed;
            txtQuota.Text = "";
            barra.IsIndeterminate = false;
            barra.Visibility = Visibility.Collapsed;
            Corrente(null);
            btnAnnulla.Visibility = Visibility.Collapsed;
            btnIndietro.Visibility = Visibility.Visible;
            btnIndietro.Focus();
        }

        void Elenca(string titolo, System.Collections.IEnumerable righe)
        {
            titoloElenco.Text = titolo;
            elenco.ItemsSource = righe;
            pannelloElenco.Visibility = Visibility.Visible;
            btnCopiaElenco.Visibility = Visibility.Visible;
        }

        void MostraAvanzamento(Avanzamento p, Anteprima a, TimeSpan trascorso)
        {
            double quota = a.Byte > 0 ? Math.Min(1.0, (double)p.Byte / a.Byte) : a.File > 0 ? Math.Min(1.0, (double)p.File / a.File) : 0;
            barra.Value = quota * 100;
            txtQuota.Text = Math.Floor(quota * 100).ToString("0", It) + "%";
            datoFile.Text = p.File.ToString("N0", It) + " di " + a.File.ToString("N0", It);
            datoByte.Text = Dimensione(p.Byte) + " di " + Dimensione(a.Byte);
            datoTempo.Text = trascorso.TotalSeconds > 5 && quota > 0.02
                ? "circa " + Durata(TimeSpan.FromSeconds(trascorso.TotalSeconds * (1 - quota) / quota)) : "calcolo in corso…";
            Corrente(p.FileCorrente);
        }

        void MostraRisultatoAnteprima(Anteprima a)
        {
            Concludi(a.File == 0 ? "Nessun file da copiare" : "Anteprima: " + N(a.File, "file", "file") + " da copiare, " + Dimensione(a.Byte), "Accento", "IconaElenco");
            Dettaglio("Nessun file è stato toccato."
                + (a.Sostituiti > 0 ? " In destinazione ne " + (a.Sostituiti == 1 ? "verrebbe sostituito 1" : "verrebbero sostituiti " + a.Sostituiti.ToString("N0", It)) + "." : "")
                + (a.PiuRecentiInDestinazione > 0 ? "\nAttenzione: " + N(a.PiuRecentiInDestinazione, "file in destinazione è più recente dell'originale.", "file in destinazione sono più recenti degli originali.") : ""));
            var righe = a.NonLeggibili.Concat(a.Voci.Select(v => new Fallito
            {
                Percorso = v.Percorso,
                Motivo = (v.Stato == StatoFile.Nuovo ? "Nuovo" : v.Stato == StatoFile.Sostituisce ? "Sostituisce quello in destinazione"
                    : v.Stato == StatoFile.RimastoAMeta ? "Rifà un file rimasto a metà" : "Sostituisce un file PIÙ RECENTE")
                    + ", " + Dimensione(v.Dimensione),
            })).ToList();
            if (righe.Count > 0)
                Elenca(a.File > a.Voci.Count ? "Primi " + a.Voci.Count.ToString("N0", It) + " file" : "Che cosa succede", righe);
        }

        void MostraRiepilogo(OpzioniCopia o, Riepilogo r)
        {
            string nome = o.Sposta ? "Spostamento" : "Copia";
            string fine = o.Sposta ? "o" : "a";
            switch (r.Esito)
            {
                case Esito.Riuscita: Concludi(nome + " riuscit" + fine, "Successo", "IconaSpunta"); break;
                case Esito.ConErrori: Concludi(nome + " completat" + fine + " con errori", "Errore", "IconaAvviso"); break;
                case Esito.Annullata: Concludi(nome + " annullat" + fine, "Attenzione", "IconaAvviso"); break;
                default: Concludi(nome + " non riuscit" + fine, "Errore", "IconaCroce"); break;
            }
            var t = new StringBuilder();
            t.Append(N(r.FileCopiati, o.Sposta ? "file spostato" : "file copiato", o.Sposta ? "file spostati" : "file copiati"))
                .Append(r.ByteCopiati >= 0 ? " (" + Dimensione(r.ByteCopiati) + ")" : "").Append(" in ").Append(Durata(r.Durata)).Append('.');
            if (r.FileSaltati > 0) t.Append("\n").Append(N(r.FileSaltati, "file saltato: già uguale, escluso o più recente in destinazione.", "file saltati: già uguali, esclusi o più recenti in destinazione."));
            if (r.Falliti.Count > 0) t.Append("\n").Append(N(r.Falliti.Count, "elemento non riuscito", "elementi non riusciti")).Append(": vedi l'elenco qui sotto.");
            if (r.Recuperati > 0) t.Append("\n").Append(N(r.Recuperati, "elemento riuscito", "elementi riusciti")).Append(" dopo un nuovo tentativo.");
            if (r.Nota != null) t.Append("\n").Append(r.Nota);
            if (r.Esito == Esito.Annullata) t.Append("\nRipetendo la copia si riparte dai file mancanti.");
            Dettaglio(t.ToString());
            _registro = r.Registro;
            btnRegistro.Visibility = File.Exists(_registro) ? Visibility.Visible : Visibility.Collapsed;
            if (r.Falliti.Count > 0) Elenca("File non riusciti", r.Falliti);
        }

        void MostraErrore(string messaggio)
        {
            Concludi("Operazione non riuscita", "Errore", "IconaCroce");
            Dettaglio(messaggio);
        }

        void Indietro(object s, RoutedEventArgs e)
        {
            FermaSpegnimento();
            elenco.ItemsSource = null;
            vistaEsecuzione.Visibility = Visibility.Collapsed;
            vistaPreparazione.Visibility = Visibility.Visible;
        }

        void ApriRegistro(object s, RoutedEventArgs e)
        {
            try { Process.Start(new ProcessStartInfo("notepad.exe", ComandoRobocopy.Quota(_registro)) { UseShellExecute = false }); }
            catch (Win32Exception ex) { Avvisa("Impossibile aprire il registro.\n" + ex.Message); }
        }

        void CopiaElenco(object s, RoutedEventArgs e)
        {
            var righe = elenco.ItemsSource as IEnumerable<Fallito>;
            if (righe == null) return;
            try { Clipboard.SetText(string.Join("\r\n", righe.Select(r => r.Percorso + "\t" + r.Motivo))); }
            catch (System.Runtime.InteropServices.ExternalException) { Avvisa("Gli appunti sono occupati da un altro programma: riprova."); }
        }

        async void InChiusura(object s, CancelEventArgs e)
        {
            FermaSpegnimento();
            if (_annulla == null) return;
            // Chiudere la finestra lascerebbe Robocopy al lavoro di nascosto: prima si interrompe.
            e.Cancel = true;
            if (_chiudi) return;
            if (_attendeConferma) { _chiudi = true; _dialogo.TrySetResult(-1); return; }
            if (await Chiedi("Interrompere l'operazione?", "C'è un'operazione in corso. I file già copiati restano in destinazione.",
                1, "Interrompi e chiudi", "Continua") != 0) return;
            _chiudi = true;
            if (_annulla == null) Close(); else Annulla(null, null);
        }

        // ---------- Spegnimento ----------

        void AvviaSpegnimento()
        {
            int secondi = 60;
            Action mostra = () => txtSpegnimento.Text = "Il PC si spegne tra " + secondi + " secondi.";
            mostra();
            pannelloSpegnimento.Visibility = Visibility.Visible;
            _spegnimento = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _spegnimento.Tick += (s, e) =>
            {
                secondi--;
                mostra();
                if (secondi > 0) return;
                FermaSpegnimento();
                // Senza /f: i programmi con documenti non salvati possono ancora fermare lo spegnimento.
                try { Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "shutdown.exe"), "/s /t 0") { UseShellExecute = false, CreateNoWindow = true }); }
                catch (Win32Exception ex) { Avvisa("Impossibile spegnere il PC.\n" + ex.Message); }
            };
            _spegnimento.Start();
        }

        void AnnullaSpegnimento(object s, RoutedEventArgs e) { FermaSpegnimento(); }

        void FermaSpegnimento()
        {
            if (_spegnimento != null) _spegnimento.Stop();
            _spegnimento = null;
            pannelloSpegnimento.Visibility = Visibility.Collapsed;
        }

        // ---------- Testi ----------

        void Avvisa(string testo) { _ = Chiedi("Attenzione", testo, 0, "Ho capito"); }

        /// <summary>
        /// Domanda dentro la finestra. Restituisce l'indice del pulsante scelto; l'ultimo è sempre la rinuncia, anche con Esc.
        /// Il pulsante in evidenza è quello che si attiva premendo Invio.
        /// </summary>
        async Task<int> Chiedi(string titolo, string testo, int evidenza, params string[] pulsanti)
        {
            if (_dialogo != null) _dialogo.TrySetResult(-1);
            var mio = _dialogo = new TaskCompletionSource<int>();
            titoloDialogo.Text = titolo;
            testoDialogo.Text = testo;
            pulsantiDialogo.Children.Clear();
            for (int i = 0; i < pulsanti.Length; i++)
            {
                int indice = i;
                var b = new Button { Content = pulsanti[i], Margin = new Thickness(8, 4, 0, 4), MinWidth = 90 };
                if (i == evidenza) b.Style = (Style)FindResource("Principale");
                b.Click += (s, e) => mio.TrySetResult(indice);
                pulsantiDialogo.Children.Add(b);
            }
            contenuto.IsEnabled = false;
            velo.Visibility = Visibility.Visible;
            _ = Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() => { if (_dialogo == mio) pulsantiDialogo.Children[evidenza].Focus(); }));
            int scelta = await mio.Task;
            if (_dialogo == mio)
            {
                _dialogo = null;
                velo.Visibility = Visibility.Collapsed;
                contenuto.IsEnabled = true;
            }
            return scelta < 0 ? pulsanti.Length - 1 : scelta;
        }

        void TastoDialogo(object s, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Escape || _dialogo == null) return;
            e.Handled = true;
            _dialogo.TrySetResult(-1);
        }

        static string N(long n, string uno, string tanti) { return n.ToString("N0", It) + " " + (n == 1 ? uno : tanti); }

        static string Dimensione(long b)
        {
            if (b < 1024) return b + " byte";
            string[] unita = { "KB", "MB", "GB", "TB" };
            double v = b;
            int i = -1;
            do { v /= 1024; i++; } while (v >= 1023.95 && i < 3);
            return v.ToString(v < 10 ? "0.0" : "0", It) + " " + unita[i];
        }

        static string Durata(TimeSpan t)
        {
            if (t.TotalSeconds < 60) return Math.Max(1, (int)Math.Round(t.TotalSeconds)) + " s";
            if (t.TotalMinutes < 60) return (int)t.TotalMinutes + " min " + t.Seconds + " s";
            return (int)t.TotalHours + " h " + t.Minutes + " min";
        }
    }
}
