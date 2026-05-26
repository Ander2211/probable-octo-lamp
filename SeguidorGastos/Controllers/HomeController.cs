using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeguidorGastos.Models;

namespace SeguidorGastos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly DatabaseContext _context;

        public HomeController(ILogger<HomeController> logger, DatabaseContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Gastos()
        {
            var allGastos = _context.Gastos.ToList();
            return View(allGastos);
        }

        public IActionResult EditarCrearGasto(int? id)
        {

            if (id!=null)
            {
                var gastodb = _context.Gastos.SingleOrDefault(gasto => gasto.id == id);
                return View(gastodb);
            }
            return View();
        }

        
        public IActionResult EliminarGasto(int? id)
        {
            if (id == null || id == 0)
            {
                return BadRequest();
            }

            var gastodb = _context.Gastos.Find(id.Value);
            if (gastodb == null)
            {
                return NotFound();
            }

            _context.Gastos.Remove(gastodb);
            _context.SaveChanges();
            return RedirectToAction("Gastos");
        }

        public IActionResult CreaEditarGastoForm( Gasto model)
        {
            if(model.id == 0)
            {
                _context.Gastos.Add(model);
            }
            else
            {
                _context.Gastos.Update(model);
            }

            _context.SaveChanges();

            return RedirectToAction("Gastos");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
