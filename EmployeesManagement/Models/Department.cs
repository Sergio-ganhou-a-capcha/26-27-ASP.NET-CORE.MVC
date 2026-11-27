using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
  public class Department
  {
    public int Id { get; set; }
      
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;
      
    [Required(ErrorMessage = "a localização é obrigatório.")]
    [StringLength(200)]
    public string Localizacao { get; set; } = string.Empty;
      
    public bool Ativo { get; set; } = false;
  }
}
