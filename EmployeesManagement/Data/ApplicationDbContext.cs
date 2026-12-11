using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Models;
namespace EmployeesManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Cargos> Cargos { get; set; }
        public DbSet<Servicos> Servicos { get; set; }
    }
}