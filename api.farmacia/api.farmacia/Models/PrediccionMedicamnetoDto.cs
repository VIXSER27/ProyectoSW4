using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiLogin.Models
{
    public class PrediccionMedicamentoDto
    {
        [Required]
        public string medicamento { get; set; }

        public int totalVendido { get; set; }

        public string mensaje { get; set; }
    }
}
