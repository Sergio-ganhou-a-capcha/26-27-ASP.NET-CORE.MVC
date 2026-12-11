using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class ServicosController : Controller
    {
        /*
    public IActionResult Index()
    {
        return View();
    }*/
        private readonly ApplicationDbContext _context;
        public ServicosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var listaServicos = await _context.Servicos.ToListAsync();
            var listaServicos2 = await _context.Servicos.OrderBy(e => e.Servico).ToListAsync();
            return View(listaServicos);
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
        public async Task<IActionResult> Create(Servicos Servicos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(Servicos);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(Servicos);
        }



        // GET: /Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var Servicos = await _context.Servicos.FindAsync(id);
            if (Servicos == null) return NotFound();
            return View(Servicos);
        }
        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Servicos Servicos)
        {
            if (id != Servicos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(Servicos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(Servicos);
        }







        // GET: /Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var Servicos = await _context.Servicos.FirstOrDefaultAsync(m => m.Id == id);
            if (Servicos == null) return NotFound();
            return View(Servicos);
        }

        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var Servicos = await _context.Servicos.FindAsync(id);
            if (Servicos != null)
            {
                _context.Servicos.Remove(Servicos);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}