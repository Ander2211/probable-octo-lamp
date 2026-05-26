using System.ComponentModel.DataAnnotations;

namespace SeguidorGastos.Models
{
    public class Gasto
    {
        public int id { get; set; }
        public double valor { get; set; }

        [Required]
        public string? descripcion { get; set;} 


    }
}
