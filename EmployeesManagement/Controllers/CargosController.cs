using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class CargosController : Controller
    {
        /*
    public IActionResult Index()
    {
        return View();
    }*/
        private readonly ApplicationDbContext _context;
        public CargosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var listaCargos = await _context.Cargos.ToListAsync();
            var listaCargos2 = await _context.Cargos.OrderBy(e => e.Cargo).ToListAsync();
            return View(listaCargos);
        }

        public IActionResult Info()
        {
            return View();
        }

        // GET: /Employees/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cargos cargos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cargos);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargos);
        }



        // GET: /Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cargos = await _context.Cargos.FindAsync(id);
            if (cargos == null) return NotFound();
            return View(cargos);
        }
        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cargos cargos)
        {
            if (id != cargos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(cargos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargos);
        }







        // GET: /Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cargos = await _context.Cargos.FirstOrDefaultAsync(m => m.Id == id);
            if (cargos == null) return NotFound();
            return View(cargos);
        }

        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cargos = await _context.Cargos.FindAsync(id);
            if (cargos != null)
            {
                _context.Cargos.Remove(cargos);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}