using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
public class Servicos
    {
    public int Id { get; set; }
    
    [Required(ErrorMessage = "o nome do Servico é obrigatório.")]
    [StringLength(200)]
    public string Servico { get; set; } = string.Empty;

    [Range(1, 100000, ErrorMessage = "O ValorHora deve ser um valor positivo.")]
    public decimal ValorHora { get; set; }
    public bool Activo { get; set; } = false;
    }
}