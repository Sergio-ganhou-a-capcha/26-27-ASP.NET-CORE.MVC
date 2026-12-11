using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
public class Cargos
    {
    public int Id { get; set; }


    [Required(ErrorMessage = "o nome do cargo é obrigatório.")]
    [StringLength(200)]
    public string Cargo { get; set; } = string.Empty;
    public bool Activo { get; set; } = false;
    }
}