using System.ComponentModel.DataAnnotations;

namespace ApiNaves.Models
{
    public class PermisosModel
    {
        public string NombreCompleto { get; set; }
        public string Nom_Actividad { get; set; }
        public string Nom_lote { get; set; }
        public string Nave { get; set; }
        public string Tabla { get; set; }
        public DateTime HoraInicioActividad { get; set; }
        public DateTime HoraFinalActividad { get; set; }
        public bool TienePermiso { get; set; }
        public string Cod_empleado { get; set; }
        public string Cod_lote { get; set; }
        public string Cod_avance { get; set; }
        public string Cod_actividad { get; set; }
        public string Cod_nave { get; set; }
        public int Cod_tabla { get; set; }
        public string Cod_Jefe_Nave { get; set; }
        public DateTime Fecha_proceso { get; set; }
    }

    public class SolicitudPermiso
    {
        [Required]
        public string CodEmpleado { get; set; }
        [Required]
        public string CodLote { get; set; }
        [Required]
        public string CodAvance { get; set; }
        [Required]
        public string CodActividad { get; set; }
        [Required]
        public string CodNave { get; set; }
        [Required]
        public int CodTabla { get; set; }
        [Required]
        public string CodJefeNave { get; set; }
        [Required]
        public DateTime FechaProceso { get; set; }
    }

 public class ActividadTemporadaModel
{
    public string Nom_lote { get; set; }
    public string Nom_Actividad { get; set;}
    public string Nave { get; set; }
    public string Tabla { get; set; }
    public DateTime? HoraInicioActividad { get; set; } 
    public DateTime? HoraFinalActividad { get; set; }
    public bool SolicitoPermiso { get; set; }
    public bool TienePermiso { get; set; }
    public string Cod_empleado { get; set; }
     public string Nombre { get; set; } 
    public string Cod_lote { get; set; }
    public string Cod_avance { get; set; }
    public string Cod_actividad { get; set; }
    public string Cod_cultivo { get; set; }
    public string Cod_ubicacion { get; set; }
    public string Nom_ubicacion {get;set;}
    public string Cod_nave { get; set; }
    public int Cod_tabla { get; set; }
    public string Cod_Jefe_Nave { get; set; }
    public DateTime Fecha_proceso { get; set; }
        public int SurcosPorFila { get; set; }
}

public class SurcoModel
{
    public string Nom_actividad { get; set; }

    public string Cod_temporada { get; set; }
    public string Cod_entidad { get; set; }
    public string Cod_ubicacion { get; set; }

    public string Cod_lote { get; set; }
    public string Cod_nave { get; set; }
    public string Nave { get; set; }

    public int Cod_tabla { get; set; }

    public string Tabla { get; set; } 

    public string Cod_empleado { get; set; }

    public string Nombre { get; set; } 

    public string Digito_verificador { get; set; }

    public DateTime Fecha_proceso { get; set; }

    public string Cod_actividad { get; set; }
    public string Cod_cultivo { get; set; }
    public string Cod_avance { get; set; }

    public int No_surco { get; set; }

    public string Cod_jefe_nave { get; set; }
    public string NombreJefeNave {get; set;}

    public decimal Avance { get; set; }
}


public class LoteModel
    {
        public string Cod_lote {get; set;}
        public string Nom_lote {get; set;}
    }
}