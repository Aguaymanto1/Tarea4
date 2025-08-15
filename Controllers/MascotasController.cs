using Microsoft.AspNetCore.Mvc;
using Tarea4.Models;

namespace Tarea4.Controllers
{
    public class MascotasController : Controller
    {
        private static readonly string[] Razas =
        {
            "Labrador Retriever", "Pastor Alemán", "Golden Retriever", "Bulldog Inglés",
            "Poodle", "Beagle", "Chihuahua", "Shih Tzu", "Husky Siberiano", "Boxer",
            "Dálmata", "Cocker Spaniel", "Akita Inu", "Border Collie", "Pug",
            "Persa", "Siamés", "Maine Coon", "Bengalí", "Ragdoll",
            "Sphynx", "Abisinio", "Azul Ruso", "Gato Común Europeo"
        };

        private static readonly string[] Tamanos = { "Pequeño", "Mediano", "Grande" };

        public IActionResult Index()
        {
            var mascotas = new List<Mascota>();
            var rand = new Random();

            for (int i = 1; i <= 120; i++)
            {
                var raza = Razas[rand.Next(Razas.Length)];
                var tamano = Tamanos[rand.Next(Tamanos.Length)];

                var peso = tamano switch
                {
                    "Pequeño" => $"{rand.Next(2, 6)}.{rand.Next(0, 9)} kg",
                    "Mediano" => $"{rand.Next(7, 20)}.{rand.Next(0, 9)} kg",
                    _ => $"{rand.Next(21, 45)}.{rand.Next(0, 9)} kg"
                };

                var edad = $"{rand.Next(1, 15)} años";

                mascotas.Add(new Mascota
                {
                    Nombre = $"{raza} {i}",
                    Raza = raza,
                    Tamano = tamano,
                    Peso = peso,
                    Edad = edad
                });
            }

            return View(mascotas);
        }
    }
}
