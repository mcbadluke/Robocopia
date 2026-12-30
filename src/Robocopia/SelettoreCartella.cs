using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Robocopia
{
    /// <summary>La finestra moderna di Windows per scegliere una cartella, che .NET Framework non offre direttamente.</summary>
    static class SelettoreCartella
    {
        const uint SoloCartelle = 0x20, SoloFileSystem = 0x40;
        const uint NomeFileSystem = 0x80058000;

        public static string Scegli(Window finestra, string titolo, string iniziale)
        {
            var d = (IFileDialog)new FileOpenDialog();
            try
            {
                uint opzioni;
                d.GetOptions(out opzioni);
                d.SetOptions(opzioni | SoloCartelle | SoloFileSystem);
                d.SetTitle(titolo);
                IShellItem partenza;
                Guid id = typeof(IShellItem).GUID;
                if (!string.IsNullOrWhiteSpace(iniziale) && SHCreateItemFromParsingName(iniziale.Trim(), IntPtr.Zero, ref id, out partenza) == 0)
                    d.SetFolder(partenza);
                if (d.Show(new WindowInteropHelper(finestra).Handle) != 0) return null;
                IShellItem scelta;
                d.GetResult(out scelta);
                string percorso;
                scelta.GetDisplayName(NomeFileSystem, out percorso);
                return percorso;
            }
            finally { Marshal.ReleaseComObject(d); }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SHCreateItemFromParsingName(string percorso, IntPtr contesto, ref Guid id, out IShellItem elemento);

        [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")]
        class FileOpenDialog { }

        [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItem
        {
            void BindToHandler(IntPtr a, ref Guid b, ref Guid c, out IntPtr d);
            void GetParent(out IShellItem a);
            void GetDisplayName(uint forma, [MarshalAs(UnmanagedType.LPWStr)] out string nome);
            void GetAttributes(uint a, out uint b);
            void Compare(IShellItem a, uint b, out int c);
        }

        // L'ordine dei metodi è quello dell'interfaccia di Windows: non va cambiato.
        [ComImport, Guid("42f85136-db7e-439c-85f1-e4075d135fc8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IFileDialog
        {
            [PreserveSig] int Show(IntPtr finestra);
            void SetFileTypes(uint a, IntPtr b);
            void SetFileTypeIndex(uint a);
            void GetFileTypeIndex(out uint a);
            void Advise(IntPtr a, out uint b);
            void Unadvise(uint a);
            void SetOptions(uint opzioni);
            void GetOptions(out uint opzioni);
            void SetDefaultFolder(IShellItem a);
            void SetFolder(IShellItem cartella);
            void GetFolder(out IShellItem a);
            void GetCurrentSelection(out IShellItem a);
            void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string a);
            void GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string a);
            void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string titolo);
            void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string a);
            void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string a);
            void GetResult(out IShellItem elemento);
        }
    }
}
