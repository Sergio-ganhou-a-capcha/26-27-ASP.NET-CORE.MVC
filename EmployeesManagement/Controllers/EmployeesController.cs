using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class EmployeesController : Controller
        {
            /*
        public IActionResult Index()
        {
            return View();
        }*/
        private readonly ApplicationDbContext _context;
        public EmployeesController(ApplicationDbContext context)
        {
        _context = context;
        }
        public async Task<IActionResult> Index()
        {
        var listaEmpregados = await _context.Employees.ToListAsync();
        return View(listaEmpregados);
        }

        public IActionResult Info()
        {
            return View();
        }
    }
}