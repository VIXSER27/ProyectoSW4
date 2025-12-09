using System;
namespace ConsumirLogin.Models
{
    public class Pedido
    {
        public int id_pedido { get; set; }
        public string usuario { get; set; }
        public string medicamento { get; set; }
        public int cantidad { get; set; }
        public decimal total { get; set; }
        public DateTime fecha { get; set; }
    }
}

