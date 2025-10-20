using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sprint4_c_.Models;

public class Instituicao
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(14)]
    public string? CNPJ { get; set; }

    [MaxLength(200)]
    public string? Endereco { get; set; }

    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
