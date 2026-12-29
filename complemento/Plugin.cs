using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuickLook.Common.Plugin;

[assembly: AssemblyTitle("QuickLook.Plugin.CotaPdf")]
[assembly: AssemblyDescription("Vista previa de PDF con el motor de Cota PDF")]
[assembly: AssemblyVersion("0.3.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.2")]

namespace QuickLook.Plugin.CotaPdf
{
    internal static class Textos
    {
        private static readonly bool Es = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es";

        public static readonly string HojaIlegible = Es ? "Esta hoja no se puede dibujar" : "This page cannot be drawn";
        public static readonly string PideClave = Es ? "Este PDF está protegido con contraseña" : "This PDF is password protected";
        public static readonly string ClaveMala = Es ? "La contraseña no es correcta" : "Wrong password";
        public static readonly string Abrir = Es ? "Abrir" : "Open";
        public static readonly string Rueda = Es ? "Rueda del ratón" : "Mouse wheel";
        public static readonly string RuedaZoom = "Zoom";
        public static readonly string RuedaHojas = Es ? "Hojas" : "Pages";
        public static readonly string RuedaZoomAyuda = Es ? "La rueda amplía y reduce (con Ctrl, recorre las hojas)" : "The wheel zooms (with Ctrl, it scrolls)";
        public static readonly string RuedaHojasAyuda = Es ? "La rueda recorre las hojas (con Ctrl, amplía y reduce)" : "The wheel scrolls (with Ctrl, it zooms)";
    }

    public sealed class Plugin : IViewer
    {
        private Documento _doc;
        private Visor _visor;
        private ContextObject _context;
        private string _nombre;
        /// <summary>El visor de PDF de QuickLook, para lo que nuestro motor no sepa abrir.</summary>
        private IViewer _respaldo;

        /// <summary>Por delante del visor de PDF de QuickLook.</summary>
        public int Priority { get { return 10; } }

        public void Init()
        {
        }

        public bool CanHandle(string path)
        {
            return Environment.Is64BitProcess
                && path.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) && File.Exists(path);
        }

        public void Prepare(string path, ContextObject context)
        {
            _context = context;
            _nombre = Path.GetFileName(path);

            Apertura estado;
            try
            {
                estado = Documento.Abrir(path, null, out _doc);
            }
            catch (InvalidOperationException)
            {
                estado = Apertura.Error;
            }

            if (estado == Apertura.Error)
            {
                _respaldo = Respaldo();
                if (_respaldo == null)
                    throw new InvalidDataException("Cota PDF no puede abrir " + _nombre);
                _respaldo.Prepare(path, context);
            }
            else if (estado == Apertura.PideClave)
            {
                context.PreferredSize = new Size(800, 600);
            }
            else
            {
                double w = 0, h = 0;
                for (int i = 0; i < Math.Min(5, _doc.Paginas); i++)
                {
                    Size t = _doc.Tam(i);
                    w = Math.Max(w, t.Width);
                    h = Math.Max(h, t.Height);
                }
                // Tan grande como quepa en la pantalla, con la forma de la hoja.
                context.SetPreferredSizeFit(new Size(w * 10, h * 10), 0.9);
                if (_doc.Paginas > 1)
                    context.SetPreferredSizeFit(
                        new Size(context.PreferredSize.Width + Visor.AnchoMiniaturas, context.PreferredSize.Height), 0.9);
            }
        }

        public void View(string path, ContextObject context)
        {
            if (_respaldo != null)
                _respaldo.View(path, context);
            else if (_doc != null)
                Mostrar();
            else
                PedirClave(path);
        }

        public void Cleanup()
        {
            if (_respaldo != null)
                _respaldo.Cleanup();
            if (_visor != null)
                _visor.Cerrar();
            if (_doc != null)
                _doc.Soltar();
            _respaldo = null;
            _visor = null;
            _doc = null;
            _context = null;
        }

        private void Mostrar()
        {
            _visor = new Visor(_doc);
            _visor.HojaCambiada += PonerTitulo;
            _visor.Lista += () =>
            {
                if (_context != null)
                    _context.IsBusy = false;
            };
            _context.ViewerContent = _visor;
            PonerTitulo();
        }

        private void PonerTitulo()
        {
            if (_context != null)
                _context.Title = _visor.Paginas > 1
                    ? string.Format("{0} / {1}: {2}", _visor.Actual + 1, _visor.Paginas, _nombre)
                    : _nombre;
        }

        private void PedirClave(string path)
        {
            var texto = new TextBlock { Text = Textos.PideClave, FontSize = 14, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap };
            texto.SetResourceReference(TextBlock.ForegroundProperty, "WindowTextForeground");
            var clave = new PasswordBox { Margin = new Thickness(0, 12, 0, 12), Padding = new Thickness(4), FontSize = 14 };
            var boton = new Button { Content = Textos.Abrir, Padding = new Thickness(16, 5, 16, 5), HorizontalAlignment = HorizontalAlignment.Center };
            var panel = new StackPanel { Width = 280, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
            panel.Children.Add(texto);
            panel.Children.Add(clave);
            panel.Children.Add(boton);

            Action probar = () =>
            {
                if (_context == null || _doc != null)
                    return;
                if (Documento.Abrir(path, clave.Password, out _doc) == Apertura.Bien)
                {
                    _context.IsBusy = true;
                    Mostrar();
                }
                else
                {
                    texto.Text = Textos.ClaveMala;
                    clave.SelectAll();
                    clave.Focus();
                }
            };
            boton.Click += (s, e) => probar();
            clave.KeyDown += (s, e) =>
            {
                if (e.Key != Key.Enter)
                    return;
                e.Handled = true;
                probar();
            };
            panel.Loaded += (s, e) => clave.Focus();

            _context.ViewerContent = panel;
            _context.Title = _nombre;
            _context.IsBusy = false;
        }

        private static IViewer Respaldo()
        {
            Type tipo = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => string.Equals(a.GetName().Name, "QuickLook.Plugin.PdfViewer", StringComparison.OrdinalIgnoreCase))
                .Select(a => a.GetType("QuickLook.Plugin.PDFViewer.Plugin"))
                .FirstOrDefault(t => t != null);
            return tipo == null ? null : Activator.CreateInstance(tipo) as IViewer;
        }
    }
}
