using System;
using System.Linq;
using System.Windows;
using Robocopia.Motore;

namespace Robocopia
{
    public partial class App : Application
    {
        public static string Exe { get { return typeof(App).Assembly.Location; } }

        /// <summary>Carica i testi come risorse "t.chiave", usate dalla finestra con DynamicResource. Null: lingua di Windows.</summary>
        public static void CambiaLingua(string codice)
        {
            Lingua.Imposta(codice);
            foreach (string chiave in Testi.Tutti.Keys) Current.Resources["t." + chiave] = Lingua.T(chiave);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            CambiaLingua(Impostazioni.Lingua);
            // Per installare o togliere la voce del menu da riga di comando, senza aprire la finestra.
            if (e.Args.Contains("--installa-menu") || e.Args.Contains("--rimuovi-menu"))
            {
                int codice = 0;
                try
                {
                    var menu = new MenuContestuale(Exe);
                    if (e.Args.Contains("--installa-menu")) menu.Installa(); else menu.Rimuovi();
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException || ex is System.IO.IOException || ex is System.Security.SecurityException) { codice = 1; }
                Shutdown(codice);
                return;
            }
            Tema.Applica();
            MainWindow = new FinestraPrincipale(e.Args.FirstOrDefault());
            MainWindow.Show();
        }
    }
}
