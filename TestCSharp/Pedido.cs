using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestCSharp.Models;

[Table("T_TESTE_PEDIDO")]
public class Pedido
{
    [Key]
    [Column("ID_PEDIDO")]
    public int Id { get; set; }

    [Required]
    [Column("DT_PEDIDO")]
    public DateTime DataPedido { get; set; } = DateTime.Now;

    [Required]
    [Column("VL_TOTAL", TypeName = "NUMBER(10,2)")]
    public decimal ValorTotal { get; set; }

    // Chave estrangeira ligando o Pedido ao Cliente
    [Required]
    [Column("ID_CLIENTE")]
    public int ClienteId { get; set; }

    [ForeignKey("ClienteId")]
    public Cliente? Cliente { get; set; }
}