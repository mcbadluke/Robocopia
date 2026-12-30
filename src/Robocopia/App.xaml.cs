using System;
using System.Linq;
using System.Windows;

namespace Robocopia
{
    public partial class App : Application
    {
        public static string Exe { get { return typeof(App).Assembly.Location; } }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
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
