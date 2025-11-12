using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

/// <summary>
/// Biblioteca Digital Unificada
/// Implementación según especificaciones:
/// - Clases: Contenido (abstract), ContenidoVisual (abstract), ContenidoAuditivo (abstract), Pelicula, Cancion
/// - Operaciones: ObtenerTasaCompresion, Describir, Reproducir
/// - Validaciones: Duración >= 1 minuto; bitrate/resolución/otros con clamping a 0 cuando procede.
/// - Salida de consola diseñada para reproducir el formato de las capturas proporcionadas.
/// 
/// Comentarios de OOP incluidos en los lugares pertinentes (herencia, abstracción, encapsulación, polimorfismo).
/// </summary>
namespace BibliotecaDigital
{
    // ===========================
    // Clase base: Contenido
    // - Abstracción: define la interfaz común para todos los tipos de contenidos.
    // - Encapsulación: Duracion es un campo privado expuesto vía propiedad con validación.
    // - Polimorfismo: métodos virtuales/abstractos que las subclases implementan/reescriben.
    // ===========================
    abstract class Contenido
    {
        // Título (propiedad automática pública)
        public string Titulo { get; set; }

        // Campo privado para la duración en minutos. Debe ser >= 1.0.
        private double duracionMinutos;
        public double Duracion
        {
            get => duracionMinutos;
            set => duracionMinutos = value < 1.0 ? 1.0 : value; // validación: mínimo 1 minuto
        }

        // Constructor protegido: usado por las subclases.
        protected Contenido(string titulo, double duracionMinutos)
        {
            Titulo = titulo ?? string.Empty;
            Duracion = duracionMinutos;
        }

        // Obtener la tasa de compresión (definida por cada familia de contenidos).
        // Abstracción: obliga a las subclases a definir cómo se calcula la tasa de compresión.
        public abstract double ObtenerTasaCompresion();

        // Describir: devuelve una cadena con tipo, título y duración.
        // Se implementa por cada subclase para incluir el tipo correcto (PELÍCULA / CANCIÓN).
        public abstract string Describir();

        // Reproducir: simula la reproducción; implementado por subclases.
        public abstract void Reproducir();
    }

    // ===========================
    // ContenidoVisual (abstracto)
    // - Añade resolución y lógica de tasa de compresión para contenidos visuales.
    // - Hereda de Contenido: uso de herencia para reutilizar atributos comunes.
    // ===========================
    abstract class ContenidoVisual : Contenido
    {
        // Resolución como texto (ej. "4K", "2160p", "1080p", "480p")
        private string resolucionPantalla;
        public string ResolucionPantalla
        {
            get => resolucionPantalla;
            set => resolucionPantalla = value ?? string.Empty;
        }

        protected ContenidoVisual(string titulo, double duracionMinutos, string resolucion)
            : base(titulo, duracionMinutos)
        {
            ResolucionPantalla = resolucion;
        }

        // Implementación de la tasa de compresión específica para visuales:
        // - 0.6 si resolución es 4K o superior (detectamos "4K" o valores >= 2160p)
        // - 0.9 en cualquier otro caso
        public override double ObtenerTasaCompresion()
        {
            var r = ResolucionPantalla?.Trim().ToUpperInvariant() ?? string.Empty;

            if (r.Contains("4K"))
                return 0.6;

            // intentar parsear algo del tipo "2160p", "1080p", etc.
            if (r.EndsWith("P"))
            {
                var numberPart = r.Substring(0, r.Length - 1);
                if (int.TryParse(numberPart, out int vertical))
                {
                    if (vertical >= 2160)
                        return 0.6;
                }
            }

            return 0.9;
        }
    }

    // ===========================
    // ContenidoAuditivo (abstracto)
    // - Añade bitrate y lógica de tasa de compresión para contenidos auditivos.
    // ===========================
    abstract class ContenidoAuditivo : Contenido
    {
        // Bitrate en kbps
        private int bitrateKbps;
        public int BitrateKbps
        {
            get => bitrateKbps;
            set => bitrateKbps = value < 0 ? 0 : value; // no negativo
        }

        protected ContenidoAuditivo(string titulo, double duracionMinutos, int bitrateKbps)
            : base(titulo, duracionMinutos)
        {
            BitrateKbps = bitrateKbps;
        }

        // Tasa de compresión = 1.0 - (Bitrate / 500)
        public override double ObtenerTasaCompresion()
        {
            return 1.0 - (BitrateKbps / 500.0);
        }
    }

    // ===========================
    // Pelicula
    // - Propiedad Director con validación: si longitud < 5 => "Desconocido"
    // - Reproducir: imprime el formato indicado.
    // ===========================
    class Pelicula : ContenidoVisual
    {
        private string director;
        public string Director
        {
            get => director;
            set
            {
                // Si la longitud del valor proporcionado es inferior a 5 -> "Desconocido"
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 5)
                    director = "Desconocido";
                else
                    director = value.Trim();
            }
        }

        public Pelicula(string titulo, double duracionMinutos, string resolucionPantalla, string director)
            : base(titulo, duracionMinutos, resolucionPantalla)
        {
            Director = director;
        }

        // Describir (polimorfismo): formato "PELÍCULA: {Titulo} ({Duracion} minutos)"
        public override string Describir()
        {
            return $"PELÍCULA: {Titulo} ({(int)Duracion} minutos)";
        }

        // Reproducir: salida según el enunciado
        public override void Reproducir()
        {
            Console.WriteLine($"*** INICIO DE PELÍCULA: {Titulo} ***");
            Console.WriteLine("[INFO] Cargando componentes visuales.");
            Console.WriteLine($"[CRÉDITO] Director: {Director}");

            if (Duracion < 60.0)
                Console.WriteLine("--> Es un cortometraje");

            Console.WriteLine("...");
            Console.WriteLine($"[INFO] Tasa de compresión reportada: {ObtenerTasaCompresion():0.###}");
            Console.WriteLine($"*** REPRODUCCIÓN FINALIZADA: {Titulo} ***");
        }
    }

    // ===========================
    // Cancion
    // - Propiedad Licencia. Si es "Protegida" se muestra advertencia.
    // - Reproducir: salida según el enunciado
    // ===========================
    class Cancion : ContenidoAuditivo
    {
        private string licencia;
        public string Licencia
        {
            get => licencia;
            set => licencia = value ?? string.Empty;
        }

        public Cancion(string titulo, double duracionMinutos, int bitrateKbps, string licencia)
            : base(titulo, duracionMinutos, bitrateKbps)
        {
            Licencia = licencia;
        }

        // Describir (polimorfismo): formato "CANCIÓN: {Titulo} ({Duracion} minutos)"
        public override string Describir()
        {
            return $"CANCIÓN: {Titulo} ({(int)Duracion} minutos)";
        }

        public override void Reproducir()
        {
            Console.WriteLine($"*** INICIO DE CANCIÓN: {Titulo} ***");
            Console.WriteLine($"[INFO] Bitrate utilizado: {BitrateKbps} kbps");

            if (Licencia.Trim().Equals("Protegida", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("¡ADVERTENCIA! Pago de royalties aplicado");
            }

            Console.WriteLine("...");
            Console.WriteLine($"[INFO] Tasa de compresión reportada: {ObtenerTasaCompresion():0.###}");
            Console.WriteLine($"*** REPRODUCCIÓN FINALIZADA: {Titulo} ***");
        }
    }

    // ===========================
    // Programa principal: menú de consola
    // - Pre-carga 8 contenidos según especificación del ejercicio.
    // - Permite listar y reproducir contenidos.
    // ===========================
    class Program
    {
        static void Main()
        {
            // Aseguramos formato de números como en las capturas (coma decimal).
            var culture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            var catalogo = new List<Contenido>
            {
                // Dos películas del ejemplo
                new Pelicula("Interstellar", 169.0, "4K", "Christopher Nolan"),
                new Pelicula("Feast", 7.0, "480p", "Patrick Osborne"),

                // Dos canciones del ejemplo
                new Cancion("Bohemian Rhapsody", 6.0, 320, "Protegida"),
                new Cancion("The House of the Rising Sun", 5.0, 128, "Libre"),

                // Dos nuevas películas (una con director "Pep" que debe convertirse a "Desconocido")
                new Pelicula("Una Aventura", 125.0, "1080p", "PedroAlmodovar"),
                new Pelicula("Pep en el Cine", 95.0, "720p", "Pep"), // director "Pep" -> "Desconocido"

                // Dos nuevas canciones (una con duración 0.5 que se ajustará a 1 minuto)
                new Cancion("Minuto Ínfimo", 0.5, 64, "Libre"), // duracion ajustada a 1
                new Cancion("Nuevo Éxito", 3.0, 192, "Protegida")
            };

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("MENÚ:");
                Console.WriteLine("1) Ver catálogo");
                Console.WriteLine("2) Reproducir un contenido del catálogo");
                Console.WriteLine("3) Salir");
                Console.Write("Elige opción: ");
                var opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        VerCatalogo(catalogo);
                        break;
                    case "2":
                        ReproducirContenido(catalogo);
                        break;
                    case "3":
                        Console.WriteLine("Gracias por usar la Biblioteca Digital Unificada. ¡Adiós!");
                        return;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        // Lista y describe todos los contenidos del catálogo.
        static void VerCatalogo(List<Contenido> catalogo)
        {
            Console.WriteLine();
            Console.WriteLine("CATÁLOGO:");
            for (int i = 0; i < catalogo.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {catalogo[i].Describir()}");
            }
        }

        // Muestra el catálogo, solicita selección y reproduce el contenido elegido.
        static void ReproducirContenido(List<Contenido> catalogo)
        {
            Console.WriteLine();
            Console.WriteLine("CATÁLOGO:");
            for (int i = 0; i < catalogo.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {catalogo[i].Describir()}");
            }

            Console.Write("Selecciona número a reproducir: ");
            var entrada = Console.ReadLine()?.Trim();

            if (!int.TryParse(entrada, out int seleccion))
            {
                Console.WriteLine("Entrada no válida.");
                return;
            }

            if (seleccion < 1 || seleccion > catalogo.Count)
            {
                Console.WriteLine("Número fuera de rango.");
                return;
            }

            Console.WriteLine();
            // Reproducimos (polimorfismo: la llamada a Reproducir ejecuta la versión adecuada).
            catalogo[seleccion - 1].Reproducir();
        }
    }
}