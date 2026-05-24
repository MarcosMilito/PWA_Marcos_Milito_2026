using Futbol_Para_Todos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Futbol_Para_Todos.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Clubes()
        {
            return View();
        }

        public IActionResult Tablas()
        {
            List<EquipoTabla> equipos = new List<EquipoTabla>
            {
                new EquipoTabla { Posicion = 1, Equipo = "Rosario Central", PJ = 25, G = 13, E = 11, P = 1, GF = 31, GC = 12, DG = 19, Pts = 50 },
                new EquipoTabla { Posicion = 2, Equipo = "River", PJ = 26, G = 13, E = 10, P = 3, GF = 38, GC = 18, DG = 20, Pts = 49 },
                new EquipoTabla { Posicion = 3, Equipo = "Argentinos", PJ = 26, G = 13, E = 8, P = 5, GF = 36, GC = 17, DG = 19, Pts = 47 },
                new EquipoTabla { Posicion = 4, Equipo = "Boca", PJ = 26, G = 13, E = 8, P = 5, GF = 37, GC = 19, DG = 18, Pts = 47 },
                new EquipoTabla { Posicion = 5, Equipo = "Riestra", PJ = 26, G = 12, E = 10, P = 4, GF = 27, GC = 13, DG = 14, Pts = 46 }
            };

            return View(equipos);
        }

        public IActionResult Destacados()
        {
            List<JugadorDestacado> goleadores = new List<JugadorDestacado>
            {
                new JugadorDestacado { Posicion = 1, Nombre = "Adrián Martínez", Equipo = "Racing Club", Partidos = 11, Cantidad = 9 },
                new JugadorDestacado { Posicion = 2, Nombre = "Tomás Molina", Equipo = "Argentinos Juniors", Partidos = 16, Cantidad = 8 },
                new JugadorDestacado { Posicion = 3, Nombre = "Miguel Merentiel", Equipo = "Boca Juniors", Partidos = 16, Cantidad = 6 }
            };

            List<JugadorDestacado> asistencias = new List<JugadorDestacado>
            {
                new JugadorDestacado { Posicion = 1, Nombre = "Sebastián Villa", Equipo = "Independiente Rivadavia", Partidos = 16, Cantidad = 4 },
                new JugadorDestacado { Posicion = 2, Nombre = "Éver Banega", Equipo = "Newell's Old Boys", Partidos = 15, Cantidad = 4 },
                new JugadorDestacado { Posicion = 3, Nombre = "Víctor Malcorra", Equipo = "Rosario Central", Partidos = 12, Cantidad = 4 }
            };

            ViewBag.Asistencias = asistencias;

            return View(goleadores);
        }

        public IActionResult Proximos()
        {
            List<Partido> partidos = new List<Partido>
            {
                new Partido
                {
                    Fecha = "Viernes 17 de octubre de 2025",
                    Encuentro = "Racing Club vs Aldosivi",
                    Hora = "19:00",
                    Lugar = "Estadio Presidente Perón, Avellaneda",
                    Mapa = "https://www.google.com/maps?q=Estadio%20Presidente%20Per%C3%B3n%20Avellaneda%20Argentina&output=embed"
                },
                new Partido
                {
                    Fecha = "Sábado 18 de octubre de 2025",
                    Encuentro = "Boca Juniors vs Belgrano",
                    Hora = "18:00",
                    Lugar = "La Bombonera, Buenos Aires",
                    Mapa = "https://www.google.com/maps?q=Estadio%20Alberto%20J%20Armando%20La%20Bombonera&output=embed"
                },
                new Partido
                {
                    Fecha = "Sábado 18 de octubre de 2025",
                    Encuentro = "Talleres vs River Plate",
                    Hora = "22:15",
                    Lugar = "Mario Alberto Kempes, Córdoba",
                    Mapa = "https://www.google.com/maps?q=Estadio%20Mario%20Alberto%20Kempes%20C%C3%B3rdoba&output=embed"
                }
            };

            return View(partidos);
        }

        public IActionResult Tienda()
        {
            List<Producto> productos = new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Camiseta River Plate", Tipo = "Camiseta", Precio = 85000, Imagen = "https://celadasa.vtexassets.com/arquivos/ids/561570-800-auto?v=638852494792630000&width=800&height=auto&aspect=true" },
                new Producto { Id = 2, Nombre = "Buzo Boca Juniors", Tipo = "Buzo", Precio = 120000, Imagen = "https://redsport.vtexassets.com/arquivos/ids/1210784/BUZO-ADIDAS-ENTRENAMIENTO-CON-CAPUCHA-DE-BOCA-JUNIORS-TIRO-25-COMPETITION.jpg?v=638863726452100000" },
                new Producto { Id = 3, Nombre = "Botines Adidas", Tipo = "Botines", Precio = 140000, Imagen = "https://img.pacifiko.com/PROD/resize/1/500x500/YTNkYzE1MT_1_1747626012.jpeg" },
                new Producto { Id = 4, Nombre = "Campera Racing Club", Tipo = "Campera", Precio = 160000, Imagen = "https://locademia.racingclub.com.ar/Image/0/2000_2000-campera_con_capucha_negra_talle_S_10.jpg" }
            };

            return View(productos);
        }

        [HttpPost]
        public IActionResult Contacto()
        {
            return RedirectToAction("Gracias");
        }

        public IActionResult Gracias()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
