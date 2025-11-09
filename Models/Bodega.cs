using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiBodegas.Models
{
    [Table("bodegas")]
    public class Bodega
    {
        [Key]
        [Column("id_bodega")]
        public int IdBodega { get; set; }

        [Required]
        [Column("nombre")]
        [StringLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [Column("direccion")]
        [StringLength(150)]
        public string Direccion { get; set; } = "";

        [Required]
        [Column("telefono")]
        [StringLength(20)]
        public string Telefono { get; set; } = "";

        [Column("estado")]
        public sbyte Estado { get; set; } = 1;

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
