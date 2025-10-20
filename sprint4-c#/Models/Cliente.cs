using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sprint4_c_.Models;

public class Cliente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Phone]
    [MaxLength(20)]
    public string? Telefone { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    // Relacionamento
    public int InstituicaoId { get; set; }
    public Instituicao? Instituicao { get; set; }
}
