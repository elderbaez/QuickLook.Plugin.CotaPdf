// Complemento auxiliar, solo para pruebas: cada 700 ms guarda lo que muestra la ventana de
// QuickLook en la carpeta de la variable COTA_CAPTURAS. No se incluye en el .qlplugin.
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using QuickLook.Common.Plugin;

namespace QuickLook.Plugin.Captura
{
    public sealed class Plugin : IViewer
    {
        private static DispatcherTimer _reloj;

        public int Priority { get { return int.MinValue; } }
        public bool CanHandle(string path) { return false; }
        public void Prepare(string path, ContextObject context) { }
        public void View(string path, ContextObject context) { }
        public void Cleanup() { }

        public void Init()
        {
            string carpeta = Environment.GetEnvironmentVariable("COTA_CAPTURAS");
            if (carpeta == null || _reloj != null) return;
            _reloj = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
            _reloj.Tick += (s, e) =>
            {
                foreach (Window w in Application.Current.Windows.OfType<Window>().Where(v => v.IsVisible && v.GetType().Name == "ViewerWindow"))
                {
                    var b = new RenderTargetBitmap((int)w.ActualWidth, (int)w.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                    b.Render(w);
                    var png = new PngBitmapEncoder();
                    png.Frames.Add(BitmapFrame.Create(b));
                    string nombre = string.Concat((w.Title ?? "").Split(Path.GetInvalidFileNameChars()));
                    using (FileStream f = File.Create(Path.Combine(carpeta, "dentro " + nombre + ".png"))) png.Save(f);
                }
            };
            _reloj.Start();
        }
    }
}
