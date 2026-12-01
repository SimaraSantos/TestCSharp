using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestCSharp.Models;

[Table("T_TESTE_PRODUTO")]
public class Produto
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Column(TypeName = "NUMBER(10,2)")]
    public decimal Preco { get; set; }
}