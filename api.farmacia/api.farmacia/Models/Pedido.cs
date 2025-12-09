using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("pedidos")]
public class Pedido
{
    [Key]
    [Column("id_pedido")]
    public int id_pedido { get; set; }

    [Required]
    [StringLength(100)]
    [Column("usuario")]
    public string usuario { get; set; }

    [Required]
    [StringLength(100)]
    [Column("medicamento")]
    public string medicamento { get; set; }

    [Required]
    [Column("cantidad")]
    public int cantidad { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal total { get; set; }

    [Required]
    [Column("fecha")]
    public DateTime fecha { get; set; }
}
