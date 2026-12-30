using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace Robocopia
{
    /// <summary>
    /// Segue l'aspetto scelto in Windows: chiaro o scuro, colore principale, contrasto elevato.
    /// Dove Windows lo offre (11, versione 22H2 e successive) lo sfondo della finestra è Mica.
    /// </summary>
    static class Tema
    {
        const string ChiaveTema = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        const string ChiaveAccento = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent";

        // Nome, colore chiaro, colore scuro.
        static readonly string[][] Colori =
        {
            new[] { "Sfondo",      "#F3F3F3", "#202020" },
            new[] { "Scheda",      "#C8FFFFFF", "#0FFFFFFF" },
            new[] { "Bordo",       "#14000000", "#1AFFFFFF" },
            new[] { "BordoForte",  "#80000000", "#8BFFFFFF" },
            new[] { "Campo",       "#D9FFFFFF", "#0FFFFFFF" },
            new[] { "Passaggio",   "#0A000000", "#0FFFFFFF" },
            new[] { "Traccia",     "#1F000000", "#26FFFFFF" },
            new[] { "Pannello",    "#FFFFFF", "#2B2B2B" },
            new[] { "Testo",       "#1A1A1A", "#FFFFFF" },
            new[] { "TestoTenue",  "#5A5A5A", "#C8C8C8" },
            new[] { "Successo",    "#0F7B0F", "#6CCB5F" },
            new[] { "Attenzione",  "#8F5300", "#FCD116" },
            new[] { "Errore",      "#C42B1C", "#FF99A4" },
        };

        public static bool Scuro { get; private set; }

        public static void Applica()
        {
            Scuro = Convert.ToInt32(Leggi(ChiaveTema, "AppsUseLightTheme", 1), CultureInfo.InvariantCulture) == 0;
            foreach (var c in Colori) Imposta(c[0], (Color)ColorConverter.ConvertFromString(c[Scuro ? 2 : 1]));
            Color accento = Accento();
            Imposta("Accento", accento);
            Imposta("SuAccento", Contrasto(accento, Colors.White) >= 4.5 ? Colors.White : Colors.Black);
            Imposta("SuStato", Scuro ? Colors.Black : Colors.White);
            if (SystemParameters.HighContrast)
            {
                var h = new Dictionary<string, Color>
                {
                    { "Sfondo", SystemColors.WindowColor }, { "Scheda", SystemColors.WindowColor }, { "Campo", SystemColors.WindowColor },
                    { "Pannello", SystemColors.WindowColor }, { "Passaggio", SystemColors.WindowColor }, { "Traccia", SystemColors.WindowColor },
                    { "Bordo", SystemColors.WindowTextColor }, { "BordoForte", SystemColors.WindowTextColor },
                    { "Testo", SystemColors.WindowTextColor }, { "TestoTenue", SystemColors.WindowTextColor },
                    { "Successo", SystemColors.WindowTextColor }, { "Attenzione", SystemColors.WindowTextColor }, { "Errore", SystemColors.WindowTextColor },
                    { "Accento", SystemColors.HighlightColor }, { "SuAccento", SystemColors.HighlightTextColor }, { "SuStato", SystemColors.WindowColor },
                };
                foreach (var v in h) Imposta(v.Key, v.Value);
            }
        }

        /// <summary>Barra del titolo e sfondo. Se Mica non c'è resta lo sfondo pieno.</summary>
        public static void VestiFinestra(Window f)
        {
            var sorgente = (HwndSource)PresentationSource.FromVisual(f);
            if (sorgente == null) return;
            int build;
            int.TryParse(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion", "CurrentBuildNumber", "0") as string, out build);
            int scuro = Scuro ? 1 : 0;
            if (build >= 19041) DwmSetWindowAttribute(sorgente.Handle, 20, ref scuro, 4);
            bool mica = false;
            if (build >= 22621 && !SystemParameters.HighContrast)
            {
                int tipo = 2;
                var margini = new Margini { Sinistra = -1, Destra = -1, Sopra = -1, Sotto = -1 };
                mica = DwmExtendFrameIntoClientArea(sorgente.Handle, ref margini) == 0
                    && DwmSetWindowAttribute(sorgente.Handle, 38, ref tipo, 4) == 0;
            }
            sorgente.CompositionTarget.BackgroundColor = mica ? Colors.Transparent : ((SolidColorBrush)Application.Current.Resources["Sfondo"]).Color;
            if (mica) f.Background = Brushes.Transparent;
            else f.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "Sfondo");
        }

        static void Imposta(string nome, Color c)
        {
            var b = new SolidColorBrush(c);
            b.Freeze();
            Application.Current.Resources[nome] = b;
        }

        /// <summary>La sfumatura del colore di Windows adatta al tema, come fanno le app di sistema.</summary>
        static Color Accento()
        {
            var p = Leggi(ChiaveAccento, "AccentPalette", null) as byte[];
            int i = (Scuro ? 1 : 4) * 4;
            if (p != null && p.Length >= i + 3) return Color.FromRgb(p[i], p[i + 1], p[i + 2]);
            return Scuro ? Color.FromRgb(0x60, 0xCD, 0xFF) : Color.FromRgb(0x00, 0x5F, 0xB8);
        }

        static double Contrasto(Color a, Color b)
        {
            double x = Luminanza(a), y = Luminanza(b);
            return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
        }

        static double Luminanza(Color c) { return 0.2126 * c.ScR + 0.7152 * c.ScG + 0.0722 * c.ScB; }

        static object Leggi(string chiave, string nome, object predefinito)
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(chiave))
                return k == null ? predefinito : k.GetValue(nome, predefinito);
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Margini { public int Sinistra, Destra, Sopra, Sotto; }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr finestra, int attributo, ref int valore, int dimensione);
        [DllImport("dwmapi.dll")]
        static extern int DwmExtendFrameIntoClientArea(IntPtr finestra, ref Margini margini);
    }
}
