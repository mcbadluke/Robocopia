using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Robocopia
{
    /// <summary>
    /// Scorrimento proporzionale al movimento. WPF si sposta di uno scatto intero a ogni segnale della rotella:
    /// i touchpad e i mouse ad alta precisione ne mandano molti piccoli, e la pagina correva troppo.
    /// </summary>
    static class Scorrimento
    {
        const double PixelPerRiga = 16;

        public static void Attiva(Control controllo)
        {
            ScrollViewer vista = controllo as ScrollViewer;
            double meta = 0;
            bool inCorso = false;
            TimeSpan ultimo = TimeSpan.Zero;
            EventHandler passo = null;
            Action ferma = () => { CompositionTarget.Rendering -= passo; inCorso = false; };
            passo = (s, e) =>
            {
                TimeSpan ora = ((RenderingEventArgs)e).RenderingTime;
                double ms = Math.Min(50, Math.Max(1, (ora - ultimo).TotalMilliseconds));
                ultimo = ora;
                double manca = meta - vista.VerticalOffset;
                if (Math.Abs(manca) < 1 || !vista.IsVisible)
                {
                    if (vista.IsVisible) vista.ScrollToVerticalOffset(meta);
                    ferma();
                }
                else vista.ScrollToVerticalOffset(vista.VerticalOffset + manca * (1 - Math.Exp(-ms / 45)));
            };
            controllo.PreviewMouseWheel += (s, e) =>
            {
                if (vista == null) vista = Trova(controllo);
                if (vista == null || Keyboard.Modifiers != ModifierKeys.None) return;
                e.Handled = true;
                int righe = SystemParameters.WheelScrollLines;
                // -1 significa "una schermata alla volta" nelle impostazioni di Windows.
                double scatto = righe < 0 ? vista.ViewportHeight * 0.9 : righe * PixelPerRiga;
                double partenza = inCorso ? meta : vista.VerticalOffset;
                meta = Math.Max(0, Math.Min(vista.ScrollableHeight, partenza - e.Delta / 120.0 * scatto));
                if (!SystemParameters.ClientAreaAnimation)
                {
                    vista.ScrollToVerticalOffset(meta);
                    return;
                }
                if (inCorso) return;
                inCorso = true;
                ultimo = TimeSpan.Zero;
                CompositionTarget.Rendering += passo;
            };
            // Trascinare la barra o usare i tasti interrompe il movimento graduale.
            controllo.PreviewMouseDown += (s, e) => { if (inCorso) ferma(); };
            controllo.PreviewKeyDown += (s, e) => { if (inCorso) ferma(); };
        }

        static ScrollViewer Trova(DependencyObject da)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(da); i++)
            {
                DependencyObject f = VisualTreeHelper.GetChild(da, i);
                var v = f as ScrollViewer ?? Trova(f);
                if (v != null) return v;
            }
            return null;
        }
    }
}
