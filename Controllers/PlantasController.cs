using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VargasTarea5.Models;

namespace VargasTarea5.Controllers
{
    public class PlantasController : Controller
    {
        public IActionResult Index()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Models", "PlantasPeru.json");
            var json = System.IO.File.ReadAllText(filePath);
            var plantas = JsonSerializer.Deserialize<List<Planta>>(json);
            return View(plantas);
        }
    }
}
