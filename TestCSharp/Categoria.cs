using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestCSharp.Models;

[Table("T_TESTE_CATEGORIA")]
public class Categoria
{
    [Key]
    [Column("ID_CATEGORIA")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Column("NM_CATEGORIA")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(150)]
    [Column("DS_CATEGORIA")]
    public string? Descricao { get; set; }
}