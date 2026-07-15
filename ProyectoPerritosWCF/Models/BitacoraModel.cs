/// SEMANA 10
/// JOSEPH MAURICIO MONDRAGON MORENO
/// SISTEMAS COMPUTACIONALES
/// 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoPerritosWCF.Models
{
    /// Modelo que representa un registro
    /// de la tabla tbl_bitacora_jmmm.
    public class BitacoraModel
    {
        // Identificador único del movimiento.
        public int ID_BITACORA { get; set; }

        // Usuario afectado por el movimiento.
        public int ID_USUARIO { get; set; }

        // Nombre del usuario.
        public string NOMBRE { get; set; }

        // Apellido paterno.
        public string APELLIDO_PATERNO { get; set; }

        // Apellido materno.
        public string APELLIDO_MATERNO { get; set; }

        // Edad del usuario.
        public int EDAD { get; set; }

        // Género del usuario.
        public string GENERO { get; set; }

        // Correo electrónico.
        public string EMAIL { get; set; }

        // Contraseña.
        public string PASSWORD { get; set; }

        // Administrador que realizó el movimiento.
        public string ADMINISTRADOR { get; set; }

        // Tipo de movimiento realizado.
        public string TIPO_MOVIMIENTO { get; set; }

        // Fecha del movimiento.
        public DateTime FECHA { get; set; }

        // Hora del movimiento.
        public TimeSpan HORA { get; set; }
    }
}