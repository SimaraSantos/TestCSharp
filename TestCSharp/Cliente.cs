using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestCSharp.Models;

[Table("T_TESTE_CLIENTE")]
public class Cliente
{
    [Key]
    [Column("ID_CLIENTE")]
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    [Column("NM_CLIENTE")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Column("DS_EMAIL")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    [Column("NR_TELEFONE")]
    public string? Telefone { get; set; }
}