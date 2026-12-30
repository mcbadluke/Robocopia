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
using static Robocopia.Motore.Lingua;

namespace Robocopia
{
    public partial class FinestraPrincipale : Window
    {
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
                try { txtOrigine.Text = Percorsi.Normalizza(origine, T("campo.origine")); }
                catch (ErroreUtente) { txtOrigine.Text = origine; }
            }
            SourceInitialized += (s, e) => Tema.VestiFinestra(this);
            SystemEvents.UserPreferenceChanged += TemaCambiato;
            Closed += (s, e) => SystemEvents.UserPreferenceChanged -= TemaCambiato;
            Scorrimento.Attiva(scorriOpzioni);
            Scorrimento.Attiva(elenco);
            _pronta = true;
            AggiornaTesti();
        }

        // ---------- Lingua ----------

        void ScegliLingua(object s, RoutedEventArgs e)
        {
            var menu = new ContextMenu { PlacementTarget = btnLingua, Placement = System.Windows.Controls.Primitives.PlacementMode.Top };
            for (int i = 0; i < Codici.Length; i++)
            {
                string codice = Codici[i];
                var voce = new MenuItem { Header = Nomi[i], IsChecked = codice == Codice };
                voce.Click += (x, y) => CambiaLingua(codice);
                menu.Items.Add(voce);
                if (voce.IsChecked) menu.Opened += (x, y) => voce.Focus();
            }
            menu.IsOpen = true;
        }

        void CambiaLingua(string codice)
        {
            // La voce del tasto destro cambia lingua solo se è quella di questa copia del programma.
            bool voce = _menu.Presente && _menu.Aggiornato;
            Impostazioni.Lingua = codice;
            App.CambiaLingua(codice);
            if (voce) ModificaMenu(_menu.Installa);
            AggiornaTesti();
        }

        /// <summary>I testi fissi si aggiornano da soli; questi dipendono anche dalle scelte fatte.</summary>
        void AggiornaTesti()
        {
            Language = System.Windows.Markup.XmlLanguage.GetLanguage(Cultura.Name);
            nomeLingua.Text = Nome;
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
            var d = new Dictionary<string, string>
            {
                { "cartella", si(chkCartella) },
                { "sottocartelle", si(chkSottocartelle) }, { "junction", si(chkGiunzioni) },
                { "recenti", si(chkRecenti) }, { "parallelo", si(chkParallelo) }, { "sistema", si(chkSistema) },
                { "tentativi", txtTentativi.Text.Trim() }, { "attesa", txtAttesa.Text.Trim() },
                { "cartelle", txtCartelle.Text }, { "file", txtFile.Text },
            };
            if (Impostazioni.Lingua != null) d["lingua"] = Impostazioni.Lingua;
            Impostazioni.Scrivi(d);
        }

        void RipristinaPredefinite(object s, RoutedEventArgs e)
        {
            CaricaImpostazioni(new Dictionary<string, string>());
            Aggiorna();
        }

        static int Numero(string testo, string errore)
        {
            int n;
            if (!int.TryParse(testo.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out n))
                throw new ErroreUtente(T(errore));
            return n;
        }

        OpzioniCopia LeggiOpzioni()
        {
            string origine = Percorsi.Normalizza(txtOrigine.Text, T("campo.origine"));
            string destinazione = Percorsi.Normalizza(txtDestinazione.Text, T("campo.destinazione"));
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
                Tentativi = Numero(txtTentativi.Text, "num.tentativi"),
                Attesa = Numero(txtAttesa.Text, "num.attesa"),
                CartelleEscluse = OpzioniCopia.DividiElenco(txtCartelle.Text, T("tra.cartelle")),
                FileEsclusi = OpzioniCopia.DividiElenco(txtFile.Text, T("tra.file")),
            };
        }

        void Cambiato(object s, RoutedEventArgs e) { if (_pronta) Aggiorna(); }

        void Aggiorna()
        {
            btnAvvia.Content = chkSposta.IsChecked == true ? T("avvia.sposta") : T("avvia.copia");
            try
            {
                OpzioniCopia o = LeggiOpzioni();
                txtComando.Text = "robocopy " + ComandoRobocopy.RigaDiComando(ComandoRobocopy.Argomenti(o, false));
                chkCartella.Tag = T("cartella.dove", o.Destinazione);
            }
            catch (ErroreUtente ex)
            {
                txtComando.Text = ex.Message;
                chkCartella.Tag = chkCartella.IsChecked == true ? T("cartella.si")
                    : T("cartella.no");
            }
        }

        void Sfoglia(object s, RoutedEventArgs e)
        {
            bool origine = s == btnOrigine;
            TextBox campo = origine ? txtOrigine : txtDestinazione;
            string scelta = SelettoreCartella.Scegli(this, origine ? T("selettore.origine") : T("selettore.destinazione"), campo.Text);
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
            else Avvisa(T("una.cartella"));
        }

        // ---------- Menu del tasto destro ----------

        void AggiornaMenu()
        {
            bool presente = _menu.Presente, aggiornato = _menu.Aggiornato;
            statoMenu.Text = !presente ? T("menu.assente")
                : aggiornato ? T("menu.presente")
                : T("menu.altrove");
            btnInstallaMenu.Content = presente ? T("menu.aggiorna") : T("menu.aggiungi");
            btnInstallaMenu.Visibility = aggiornato ? Visibility.Collapsed : Visibility.Visible;
            btnRimuoviMenu.Visibility = presente ? Visibility.Visible : Visibility.Collapsed;
        }

        void InstallaMenu(object s, RoutedEventArgs e) { ModificaMenu(_menu.Installa); }
        void RimuoviMenu(object s, RoutedEventArgs e) { ModificaMenu(_menu.Rimuovi); }

        void ModificaMenu(Action azione)
        {
            try { azione(); }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is System.Security.SecurityException)
            { Avvisa(T("menu.errore", ex.Message)); }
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
                    Dettaglio(N("trovati", p.File));
                }), _annulla.Token));
                if (a.Annullata) { Indietro(null, null); return; }
                if (!copia) { MostraRisultatoAnteprima(a); return; }
                barra.IsIndeterminate = false;
                txtStato.Text = T("attesa");
                Dettaglio(N(o.Sposta ? "da.spostare" : "da.copiare", a.File, Dimensione(a.Byte)));
                if (!await Conferma(o, a)) { Indietro(null, null); return; }

                txtStato.Text = T(o.Sposta ? "in.corso.sposta" : "in.corso.copia");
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
                else if (spegni) txtDettaglio.Text += "\n" + T("resta.acceso");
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
                    int scelta = await Chiedi(T("chiedi.recenti"),
                        N("chiedi.recenti.testo", a.PiuRecentiInDestinazione),
                        0, T("conserva"), T("sovrascrivi"), T("annulla.semplice"));
                    if (scelta == 2) return false;
                    if (scelta == 0)
                    {
                        o.SoloPiuRecenti = true;
                        a.File -= a.PiuRecentiInDestinazione;
                        a.Byte -= a.BytePiuRecenti;
                    }
                }
                if (!o.Sposta) return true;
                return await Chiedi(N("chiedi.sposta", a.File),
                    T("chiedi.sposta.testo", o.Origine, o.Destinazione, Dimensione(a.Byte)),
                    1, T("sposta.conferma"), T("annulla.semplice")) == 0;
            }
            finally { _attendeConferma = false; }
        }

        void Annulla(object s, RoutedEventArgs e)
        {
            if (_annulla == null) return;
            _annulla.Cancel();
            btnAnnulla.IsEnabled = false;
            txtStato.Text = T("annullamento");
        }

        // ---------- Schermate ----------

        void MostraEsecuzione(OpzioniCopia o)
        {
            vistaPreparazione.Visibility = Visibility.Collapsed;
            vistaEsecuzione.Visibility = Visibility.Visible;
            txtStato.Text = T("analisi");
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
            txtQuota.Text = T("percento", Math.Floor(quota * 100));
            datoFile.Text = T("x.di.y", p.File.ToString("N0", Cultura), a.File.ToString("N0", Cultura));
            datoByte.Text = T("x.di.y", Dimensione(p.Byte), Dimensione(a.Byte));
            datoTempo.Text = trascorso.TotalSeconds > 5 && quota > 0.02
                ? T("circa", Durata(TimeSpan.FromSeconds(trascorso.TotalSeconds * (1 - quota) / quota))) : T("calcolo");
            Corrente(p.FileCorrente);
        }

        void MostraRisultatoAnteprima(Anteprima a)
        {
            Concludi(a.File == 0 ? T("ante.nessuno") : N("ante.titolo", a.File, Dimensione(a.Byte)), "Accento", "IconaElenco");
            Dettaglio(T("ante.intatti")
                + (a.Sostituiti > 0 ? " " + N("ante.sostituiti", a.Sostituiti) : "")
                + (a.PiuRecentiInDestinazione > 0 ? "\n" + N("ante.recenti", a.PiuRecentiInDestinazione) : ""));
            var righe = a.NonLeggibili.Concat(a.Voci.Select(v => new Fallito
            {
                Percorso = v.Percorso,
                Motivo = T(v.Stato == StatoFile.Nuovo ? "stato.nuovo" : v.Stato == StatoFile.Sostituisce ? "stato.sostituisce"
                    : v.Stato == StatoFile.RimastoAMeta ? "stato.meta" : "stato.recente", Dimensione(v.Dimensione)),
            })).ToList();
            if (righe.Count > 0)
                Elenca(a.File > a.Voci.Count ? T("ante.primi", a.Voci.Count.ToString("N0", Cultura)) : T("ante.elenco"), righe);
        }

        void MostraRiepilogo(OpzioniCopia o, Riepilogo r)
        {
            string nome = o.Sposta ? "sposta" : "copia";
            switch (r.Esito)
            {
                case Esito.Riuscita: Concludi(T(nome + ".riuscita"), "Successo", "IconaSpunta"); break;
                case Esito.ConErrori: Concludi(T(nome + ".errori"), "Errore", "IconaAvviso"); break;
                case Esito.Annullata: Concludi(T(nome + ".annullata"), "Attenzione", "IconaAvviso"); break;
                default: Concludi(T(nome + ".fallita"), "Errore", "IconaCroce"); break;
            }
            var t = new StringBuilder();
            t.Append(N(o.Sposta ? "spostati" : "copiati", r.FileCopiati, r.ByteCopiati >= 0 ? " (" + Dimensione(r.ByteCopiati) + ")" : "", Durata(r.Durata)));
            if (r.FileSaltati > 0) t.Append("\n").Append(N("saltati", r.FileSaltati));
            if (r.Falliti.Count > 0) t.Append("\n").Append(N("falliti", r.Falliti.Count));
            if (r.Recuperati > 0) t.Append("\n").Append(N("recuperati", r.Recuperati));
            if (r.Nota != null) t.Append("\n").Append(r.Nota);
            if (r.Esito == Esito.Annullata) t.Append("\n" + T("riparte"));
            Dettaglio(t.ToString());
            _registro = r.Registro;
            btnRegistro.Visibility = File.Exists(_registro) ? Visibility.Visible : Visibility.Collapsed;
            if (r.Falliti.Count > 0) Elenca(T("elenco.falliti"), r.Falliti);
        }

        void MostraErrore(string messaggio)
        {
            Concludi(T("op.fallita"), "Errore", "IconaCroce");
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
            catch (Win32Exception ex) { Avvisa(T("registro.errore", ex.Message)); }
        }

        void CopiaElenco(object s, RoutedEventArgs e)
        {
            var righe = elenco.ItemsSource as IEnumerable<Fallito>;
            if (righe == null) return;
            try { Clipboard.SetText(string.Join("\r\n", righe.Select(r => r.Percorso + "\t" + r.Motivo))); }
            catch (System.Runtime.InteropServices.ExternalException) { Avvisa(T("appunti.occupati")); }
        }

        async void InChiusura(object s, CancelEventArgs e)
        {
            FermaSpegnimento();
            if (_annulla == null) return;
            // Chiudere la finestra lascerebbe Robocopy al lavoro di nascosto: prima si interrompe.
            e.Cancel = true;
            if (_chiudi) return;
            if (_attendeConferma) { _chiudi = true; _dialogo.TrySetResult(-1); return; }
            if (await Chiedi(T("chiedi.interrompi"), T("chiedi.interrompi.testo"),
                1, T("interrompi"), T("continua")) != 0) return;
            _chiudi = true;
            if (_annulla == null) Close(); else Annulla(null, null);
        }

        // ---------- Spegnimento ----------

        void AvviaSpegnimento()
        {
            int secondi = 60;
            Action mostra = () => txtSpegnimento.Text = N("spegne.tra", secondi);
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
                catch (Win32Exception ex) { Avvisa(T("spegne.errore", ex.Message)); }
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

        void Avvisa(string testo) { _ = Chiedi(T("attenzione"), testo, 0, T("capito")); }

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

        static string Dimensione(long b)
        {
            string[] unita = T("unita").Split('|');
            if (b < 1024) return b + " " + unita[0];
            double v = b;
            int i = 0;
            do { v /= 1024; i++; } while (v >= 1023.95 && i < 4);
            return v.ToString(v < 10 ? "0.0" : "0", Cultura) + " " + unita[i];
        }

        static string Durata(TimeSpan t)
        {
            if (t.TotalSeconds < 60) return Math.Max(1, (int)Math.Round(t.TotalSeconds)) + " s";
            if (t.TotalMinutes < 60) return (int)t.TotalMinutes + " min " + t.Seconds + " s";
            return (int)t.TotalHours + " h " + t.Minutes + " min";
        }
    }
}
