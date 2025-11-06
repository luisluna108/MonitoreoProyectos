using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MonitoreoProyectos.Models
{
    [Table("Proyectos")]
    public class Proyecto
    {
        [Key]
        [Required(ErrorMessage = "El nombre del proyecto es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre del Proyecto")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Inicio")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "El estado general es obligatorio")]
        [StringLength(50, ErrorMessage = "El estado no puede exceder 50 caracteres")]
        [Display(Name = "Estado General")]
        public string EstadoGeneral { get; set; }
    }
}