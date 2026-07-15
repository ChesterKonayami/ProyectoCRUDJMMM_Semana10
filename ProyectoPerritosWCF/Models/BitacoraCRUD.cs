/// SEMANA 10
/// JOSEPH MAURICIO MONDRAGON MORENO
/// SISTEMAS COMPUTACIONALES

using MySql.Data.MySqlClient;
using ProyectoPerritosWCF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoPerritosWCF.Models
{
    /// Modelo encargado de realizar las
    /// operaciones de la tabla tbl_bitacora_jmmm.
    public class BitacoraCRUD
    {
        // Cadena de conexión a la base de datos.
        ConexionBD conexion = 
            new ConexionBD();

        // ==========================================
        // Registrar un movimiento en la bitácora.
        // ==========================================
        public bool RegistrarMovimiento(
            BitacoraModel bitacora)
        {
            // Obtener la conexión con la base de datos.
            MySqlConnection conexionBD =
                conexion.ObtenerConexion();

            // Consulta para registrar un movimiento
            // en la tabla de bitácora.
            string consulta =
                @"INSERT INTO tbl_bitacora_jmmm
      (
          ID_USUARIO_AFECTADO,
          NOMBRE,
          APELLIDO_PATERNO,
          APELLIDO_MATERNO,
          EDAD,
          GENERO,
          EMAIL,
          PASSWORD,
          ADMINISTRADOR,
          TIPO_MOVIMIENTO,
          FECHA,
          HORA
      )
      VALUES
      (
          @ID_USUARIO_AFECTADO,
          @NOMBRE,
          @APELLIDO_PATERNO,
          @APELLIDO_MATERNO,
          @EDAD,
          @GENERO,
          @EMAIL,
          @PASSWORD,
          @ADMINISTRADOR,
          @TIPO_MOVIMIENTO,
          @FECHA,
          @HORA
      );";

            // Crear el comando SQL.
            MySqlCommand comando =
                new MySqlCommand(
                    consulta,
                    conexionBD);

            // Asignar los valores a los parámetros.
            comando.Parameters.AddWithValue(
                "@ID_USUARIO_AFECTADO",
                bitacora.ID_USUARIO);

            comando.Parameters.AddWithValue(
                "@NOMBRE",
                bitacora.NOMBRE);

            comando.Parameters.AddWithValue(
                "@APELLIDO_PATERNO",
                bitacora.APELLIDO_PATERNO);

            comando.Parameters.AddWithValue(
                "@APELLIDO_MATERNO",
                bitacora.APELLIDO_MATERNO);

            comando.Parameters.AddWithValue(
                "@EDAD",
                bitacora.EDAD);

            comando.Parameters.AddWithValue(
                "@GENERO",
                bitacora.GENERO);

            comando.Parameters.AddWithValue(
                "@EMAIL",
                bitacora.EMAIL);

            comando.Parameters.AddWithValue(
                "@PASSWORD",
                bitacora.PASSWORD);

            comando.Parameters.AddWithValue(
                "@ADMINISTRADOR",
                bitacora.ADMINISTRADOR);

            comando.Parameters.AddWithValue(
                "@TIPO_MOVIMIENTO",
                bitacora.TIPO_MOVIMIENTO);

            comando.Parameters.AddWithValue(
                "@FECHA",
                bitacora.FECHA);

            comando.Parameters.AddWithValue(
                "@HORA",
                bitacora.HORA);

            try
            {
                // Abrir la conexión.
                conexionBD.Open();

                // Ejecutar la consulta.
                comando.ExecuteNonQuery();

                // Indicar que el registro fue exitoso.
                return true;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                // Cerrar la conexión.
                conexionBD.Close();
            }
        }
    }
}


