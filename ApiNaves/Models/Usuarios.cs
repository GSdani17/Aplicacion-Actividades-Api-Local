using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiNaves.Models
{
    [Table("CO70048")]
    public class Usuarios
    {
        [Key] 
        public string Cod_Jefe_Nave { get; set; }

        [Required]
        public string Usuario { get; set; }

        [Required]
        public string Contraseña { get; set; }
    }
}