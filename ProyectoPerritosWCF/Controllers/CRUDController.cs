/// SEMANA 10
/// JOSEPH MAURICIO MONDRAGON MORENO
/// SISTEMAS COMPUTACIONALES

using ProyectoPerritosWCF.Data;
using ProyectoPerritosWCF.Models;
using System;
using System.Net.Mail;
using System.Web.Mvc;

namespace ProyectoPerritosWCF.Controllers
{
    public class CRUDController : Controller
    {

        [HttpGet]
        public ActionResult Administracion()
        {
            // Recuperar el administrador que inició sesión.
            ViewBag.Administrador =
                Session["Administrador"];

            // Modelo encargado del CRUD de usuarios.
            UsuarioCRUD crud =
                new UsuarioCRUD();

            // Crear el ViewModel que utilizará la vista.
            AdministracionViewModel modelo =
                new AdministracionViewModel();

            // Inicializar el formulario vacío.
            modelo.Usuario =
                new UsuarioCRUDModel();

            // Obtener todos los usuarios registrados.
            modelo.ListaUsuarios =
                crud.ObtenerTodosLosUsuarios();

            return VistaAdministracion(modelo);
        }

        [HttpPost]
        public ActionResult Administracion(
    UsuarioCRUDModel usuario,
    string accion)
        {
            // Objeto para acceder a la base de datos.
            UsuarioCRUD crud =
                new UsuarioCRUD();

            // Objeto encargado del registro de la bitácora.
            BitacoraCRUD bitacoraCrud =
                new BitacoraCRUD();

            // Crear el ViewModel que se enviará nuevamente a la vista.
            AdministracionViewModel modelo =
                new AdministracionViewModel();

            // Cargar siempre la tabla de usuarios.
            modelo.ListaUsuarios =
                crud.ObtenerTodosLosUsuarios();

            // =====================================================
            // ACCIONES DEL CRUD.
            // =====================================================

            // =========
            // CONSULTAR
            // =========
            if (accion == "Consultar")
            {
                // Validar que se haya capturado un ID.
                if (usuario.ID_USUARIO == 0)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                        "Debe ingresar un ID para realizar la consulta.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    return VistaAdministracion(modelo);
                }

                // Validar que el ID sea mayor que cero.
                if (usuario.ID_USUARIO < 0)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                    "El ID debe ser mayor que cero.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Conservar únicamente el ID capturado.
                    modelo.Usuario.ID_USUARIO =
                        usuario.ID_USUARIO;

                    return VistaAdministracion(modelo);
                }

                // Buscar el usuario por ID.
                UsuarioCRUDModel usuarioConsultado =
                    crud.ConsultarUsuarioPorId(
                        usuario.ID_USUARIO);

                if (usuarioConsultado != null)
                {
                    // Limpiar los datos enviados por el formulario.
                    ModelState.Clear();

                    // Llenar el formulario con los datos encontrados.
                    modelo.Usuario =
                        usuarioConsultado;
                }

                else
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    // Informar que el usuario no existe.
                    ViewBag.ErrorID =
                        "No existe un usuario con el ID especificado.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Conservar únicamente el ID capturado.
                    modelo.Usuario.ID_USUARIO =
                        usuario.ID_USUARIO;
                }
            }

            // =========
            // REGISTRAR
            // =========
            else if (accion == "Registrar")
            {
                // Validar que el campo ID permanezca vacío.
                // El ID es generado automáticamente por la base de datos.
                if (usuario.ID_USUARIO != 0)
                {
                    ViewBag.ErrorID =
                        "El ID se genera automáticamente.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que el nombre haya sido capturado.
                if (string.IsNullOrWhiteSpace(usuario.NOMBRE))
                {
                    ViewBag.ErrorNombre =
                        "Debe ingresar el nombre.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que el apellido paterno haya sido capturado.
                if (string.IsNullOrWhiteSpace(usuario.APELLIDO_PATERNO))
                {
                    ViewBag.ErrorApellidoPaterno =
                        "Debe ingresar el apellido paterno.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que el apellido materno haya sido capturado.
                if (string.IsNullOrWhiteSpace(usuario.APELLIDO_MATERNO))
                {
                    ViewBag.ErrorApellidoMaterno =
                        "Debe ingresar el apellido materno.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que la edad se encuentre
                // dentro del rango permitido.
                if (usuario.EDAD < 1 ||
                    usuario.EDAD > 120)
                {
                    ViewBag.ErrorEdad =
                        "La edad debe estar entre 1 y 120 años.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que se haya seleccionado un género.
                if (string.IsNullOrWhiteSpace(usuario.GENERO))
                {
                    ViewBag.ErrorGenero =
                        "Debe seleccionar un género.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que el correo electrónico haya sido capturado.
                if (string.IsNullOrWhiteSpace(usuario.EMAIL))
                {
                    ViewBag.ErrorEmail =
                        "Debe ingresar un correo electrónico.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar el formato del correo electrónico.
                try
                {
                    MailAddress correo =
                        new MailAddress(usuario.EMAIL);
                }
                catch
                {
                    ViewBag.ErrorEmail =
                        "Debe ingresar un correo electrónico válido.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que la confirmación del correo electrónico
                // haya sido capturada.
                if (string.IsNullOrWhiteSpace(usuario.CONFIRMAR_EMAIL))
                {
                    ViewBag.ErrorConfirmarEmail =
                        "Debe confirmar el correo electrónico.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que ambos correos electrónicos coincidan.
                if (usuario.EMAIL != usuario.CONFIRMAR_EMAIL)
                {
                    ViewBag.ErrorConfirmarEmail =
                        "Los correos electrónicos no coinciden.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que la contraseña haya sido capturada.
                if (string.IsNullOrWhiteSpace(usuario.PASSWORD))
                {
                    ViewBag.ErrorPassword =
                        "Debe ingresar una contraseña.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que la confirmación de la contraseña
                // haya sido capturada.
                if (string.IsNullOrWhiteSpace(usuario.CONFIRMAR_PASSWORD))
                {
                    ViewBag.ErrorConfirmarPassword =
                        "Debe confirmar la contraseña.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Validar que ambas contraseñas coincidan.
                if (usuario.PASSWORD != usuario.CONFIRMAR_PASSWORD)
                {
                    ViewBag.ErrorConfirmarPassword =
                        "Las contraseñas no coinciden.";

                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Registrar el nuevo usuario y obtener
                // el ID generado por MySQL.
                int idGenerado =
                    crud.RegistrarUsuario(usuario);

                if (idGenerado > 0)
                {
                    // Asignar el ID generado al usuario.
                    usuario.ID_USUARIO =
                        idGenerado;

                    // Crear el objeto que posteriormente será
                    // registrado en la bitácora.
                    BitacoraModel bitacora =
                        CrearBitacora(
                            usuario,
                            "Registro");

                    // Registrar el movimiento en la bitácora.
                    bool movimientoRegistrado =
                        bitacoraCrud.RegistrarMovimiento(
                            bitacora);

                    // Mostrar el movimiento realizado en la vista.
                    modelo.Movimiento =
                        bitacora.TIPO_MOVIMIENTO;

                    modelo.Fecha =
                        bitacora.FECHA.ToString("dd/MM/yyyy");

                    modelo.Hora =
                        bitacora.HORA.ToString(@"hh\:mm\:ss");

                    // Clase CSS que se aplicará al TextBox.
                    ViewBag.ClaseMovimiento =
                        "movimiento-registrar";

                    // Limpiar los datos enviados por el formulario.
                    ModelState.Clear();

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Actualizar la tabla de usuarios.
                    modelo.ListaUsuarios =
                        crud.ObtenerTodosLosUsuarios();
                }
                else
                {
                    // Conservar la información capturada en el formulario.
                    modelo.Usuario =
                        usuario;
                }
            }

            // ==========
            // ACTUALIZAR
            // ==========
            else if (accion == "Actualizar")
            {
                // Validar que se haya capturado un ID.
                if (usuario.ID_USUARIO == 0)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                        "Debe ingresar un ID para realizar la actualización.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    return VistaAdministracion(modelo);
                }

                // Validar que el ID sea mayor que cero.
                if (usuario.ID_USUARIO < 0)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                        "El ID debe ser mayor que cero.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Conservar únicamente el ID capturado.
                    modelo.Usuario.ID_USUARIO =
                        usuario.ID_USUARIO;

                    return VistaAdministracion(modelo);
                }

                // Verificar que el ID exista en la base de datos.
                UsuarioCRUDModel usuarioExistente =
                    crud.ConsultarUsuarioPorId(
                        usuario.ID_USUARIO);

                if (usuarioExistente == null)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                        "No existe un usuario con el ID especificado.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Conservar únicamente el ID capturado.
                    modelo.Usuario.ID_USUARIO =
                        usuario.ID_USUARIO;

                    return VistaAdministracion(modelo);
                }

                // Conservar el nombre actual si no fue modificado.
                if (string.IsNullOrWhiteSpace(usuario.NOMBRE))
                {
                    usuario.NOMBRE =
                        usuarioExistente.NOMBRE;
                }

                // Conservar el apellido paterno actual si no fue modificado.
                if (string.IsNullOrWhiteSpace(usuario.APELLIDO_PATERNO))
                {
                    usuario.APELLIDO_PATERNO =
                        usuarioExistente.APELLIDO_PATERNO;
                }

                // Conservar el apellido materno actual si no fue modificado.
                if (string.IsNullOrWhiteSpace(usuario.APELLIDO_MATERNO))
                {
                    usuario.APELLIDO_MATERNO =
                        usuarioExistente.APELLIDO_MATERNO;
                }

                // Conservar la edad actual si no fue modificada.
                if (usuario.EDAD == 0)
                {
                    usuario.EDAD =
                        usuarioExistente.EDAD;
                }

                // Conservar el género actual si no fue modificado.
                if (string.IsNullOrWhiteSpace(usuario.GENERO))
                {
                    usuario.GENERO =
                        usuarioExistente.GENERO;
                }

                // Conservar el correo electrónico actual
                // si no fue modificado.
                if (string.IsNullOrWhiteSpace(usuario.EMAIL))
                {
                    usuario.EMAIL =
                        usuarioExistente.EMAIL;
                }

                // Validar únicamente si el correo electrónico fue modificado.
                if (usuario.EMAIL != usuarioExistente.EMAIL)
                {
                    // Validar el formato del nuevo correo electrónico.
                    try
                    {
                        MailAddress correo =
                            new MailAddress(usuario.EMAIL);
                    }
                    catch
                    {
                        ViewBag.ErrorEmail =
                            "Debe ingresar un correo electrónico válido.";

                        modelo.Usuario =
                            usuario;

                        return VistaAdministracion(modelo);
                    }

                    // Validar que se haya capturado la confirmación.
                    if (string.IsNullOrWhiteSpace(usuario.CONFIRMAR_EMAIL))
                    {
                        ViewBag.ErrorConfirmarEmail =
                            "Debe confirmar el correo electrónico.";

                        modelo.Usuario =
                            usuario;

                        return VistaAdministracion(modelo);
                    }

                    // Validar que ambos correos coincidan.
                    if (usuario.EMAIL != usuario.CONFIRMAR_EMAIL)
                    {
                        ViewBag.ErrorConfirmarEmail =
                            "Los correos electrónicos no coinciden.";

                        modelo.Usuario =
                            usuario;

                        return VistaAdministracion(modelo);
                    }
                }

                // Validar únicamente si se capturó una nueva contraseña.
                if (!string.IsNullOrWhiteSpace(usuario.PASSWORD))
                {
                    // Validar que se haya capturado la confirmación
                    // de la contraseña.
                    if (string.IsNullOrWhiteSpace(usuario.CONFIRMAR_PASSWORD))
                    {
                        ViewBag.ErrorConfirmarPassword =
                            "Debe confirmar la contraseña.";

                        modelo.Usuario =
                            usuario;

                        return VistaAdministracion(modelo);
                    }

                    // Validar que ambas contraseñas coincidan.
                    if (usuario.PASSWORD != usuario.CONFIRMAR_PASSWORD)
                    {
                        ViewBag.ErrorConfirmarPassword =
                            "Las contraseñas no coinciden.";

                        modelo.Usuario =
                            usuario;

                        return VistaAdministracion(modelo);
                    }
                }

                // Verificar si realmente hubo cambios
                // en la información del usuario.
                bool huboCambios =
                       usuario.NOMBRE != usuarioExistente.NOMBRE
                    || usuario.APELLIDO_PATERNO != usuarioExistente.APELLIDO_PATERNO
                    || usuario.APELLIDO_MATERNO != usuarioExistente.APELLIDO_MATERNO
                    || usuario.EDAD != usuarioExistente.EDAD
                    || usuario.GENERO != usuarioExistente.GENERO
                    || usuario.EMAIL != usuarioExistente.EMAIL
                    || !string.IsNullOrWhiteSpace(usuario.PASSWORD);

                // Verificar si el usuario realizó algún cambio.
                if (!huboCambios)
                {
                    // Mostrar el movimiento realizado en la vista.
                    modelo.Movimiento =
                        "Sin cambios detectados";

                    modelo.Fecha =
                        DateTime.Now.ToString("dd/MM/yyyy");

                    modelo.Hora =
                        DateTime.Now.ToString("HH:mm:ss");

                    // Conservar la información mostrada en el formulario.
                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }

                // Actualizar la información del usuario.
                bool actualizacionExitosa =
                    crud.ActualizarUsuario(usuario);

                if (actualizacionExitosa)
                {
                    // Obtener nuevamente el usuario actualizado
                    // desde la base de datos.
                    UsuarioCRUDModel usuarioActualizado =
                        crud.ConsultarUsuarioPorId(
                            usuario.ID_USUARIO);

                    // Crear el objeto que posteriormente será
                    // registrado en la bitácora.
                    BitacoraModel bitacora =
                        CrearBitacora(
                            usuarioActualizado,
                            "Actualización");

                    // Registrar el movimiento en la bitácora.
                    bitacoraCrud.RegistrarMovimiento(
                        bitacora);

                    // Mostrar el movimiento realizado en la vista.
                    modelo.Movimiento =
                        bitacora.TIPO_MOVIMIENTO;

                    modelo.Fecha =
                        bitacora.FECHA.ToString("dd/MM/yyyy");

                    modelo.Hora =
                        bitacora.HORA.ToString(@"hh\:mm\:ss");

                    // Limpiar los datos enviados por el formulario.
                    ModelState.Clear();

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Actualizar la tabla de usuarios.
                    modelo.ListaUsuarios =
                        crud.ObtenerTodosLosUsuarios();
                }
                else
                {
                    // Conservar la información capturada en el formulario.
                    modelo.Usuario =
                        usuario;
                }
            }

            // ========
            // ELIMINAR
            // ========
            else if (accion == "Eliminar")
            {
                // Validar que se haya capturado un ID.
                if (usuario.ID_USUARIO == 0)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                        "Debe ingresar un ID para realizar la eliminación.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    return VistaAdministracion(modelo);
                }

                // Validar que el ID sea mayor que cero.
                if (usuario.ID_USUARIO < 0)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    ViewBag.ErrorID =
                        "El ID debe ser mayor que cero.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Conservar únicamente el ID capturado.
                    modelo.Usuario.ID_USUARIO =
                        usuario.ID_USUARIO;

                    return VistaAdministracion(modelo);
                }

                // Verificar que el usuario exista.
                UsuarioCRUDModel usuarioConsultado =
                    crud.ConsultarUsuarioPorId(
                        usuario.ID_USUARIO);

                if (usuarioConsultado == null)
                {
                    // Limpiar los datos almacenados en el ModelState.
                    ModelState.Clear();

                    // Informar que el usuario no existe.
                    ViewBag.ErrorID =
                        "No existe un usuario con el ID especificado.";

                    // Inicializar nuevamente el formulario.
                    LimpiarFormulario(modelo);

                    // Conservar únicamente el ID capturado.
                    modelo.Usuario.ID_USUARIO =
                        usuario.ID_USUARIO;

                    return VistaAdministracion(modelo);
                }

                // Crear el objeto que posteriormente será
                // registrado en la bitácora.
                BitacoraModel bitacora =
                    CrearBitacora(
                        usuarioConsultado,
                        "Eliminar");

                // Registrar el movimiento en la bitácora.
                bool movimientoRegistrado =
                    bitacoraCrud.RegistrarMovimiento(
                        bitacora);

                // Verificar que el movimiento haya sido
                // registrado correctamente.
                if (movimientoRegistrado)
                {
                    // Eliminar el usuario mediante su ID.
                    bool eliminacionExitosa =
                        crud.EliminarUsuario(
                            usuario.ID_USUARIO);

                    if (eliminacionExitosa)
                    {
                        // Mostrar el movimiento realizado en la vista.
                        modelo.Movimiento =
                            bitacora.TIPO_MOVIMIENTO;

                        modelo.Fecha =
                            bitacora.FECHA.ToString("dd/MM/yyyy");

                        modelo.Hora =
                            bitacora.HORA.ToString(@"hh\:mm\:ss");

                        // Limpiar los datos enviados por el formulario.
                        ModelState.Clear();

                        // Inicializar nuevamente el formulario.
                        LimpiarFormulario(modelo);

                        // Actualizar la tabla de usuarios.
                        modelo.ListaUsuarios =
                            crud.ObtenerTodosLosUsuarios();
                    }
                    else
                    {
                        // Conservar la información capturada en el formulario.
                        modelo.Usuario =
                            usuario;
                    }
                }
                else
                {
                    // Informar que no fue posible registrar
                    // el movimiento en la bitácora.
                    ViewBag.ErrorBitacora =
                        "No fue posible registrar el movimiento en la bitácora.";

                    // Conservar la información capturada.
                    modelo.Usuario =
                        usuario;

                    return VistaAdministracion(modelo);
                }
            }

            // ========
            // LIMPIAR
            // ========
            else if (accion == "Limpiar")
            {
                // Limpiar los datos almacenados en el ModelState.
                ModelState.Clear();

                // Inicializar nuevamente el formulario.
                modelo.Usuario =
                    new UsuarioCRUDModel();

                // Actualizar la tabla de usuarios.
                modelo.ListaUsuarios =
                    crud.ObtenerTodosLosUsuarios();

                return VistaAdministracion(modelo);
            }

            // ======================================
            // OTRAS ACCIONES
            // ======================================
            else
            {
                modelo.Usuario =
                    usuario;
            }
            return VistaAdministracion(modelo);
        }

        // ==========================================
        // Devuelve la vista de Administración.
        // ==========================================
        private ActionResult VistaAdministracion(
            AdministracionViewModel modelo)
        {
            return View(
                "~/Views/Home/Administracion.cshtml",
                modelo);
        }

        // ==========================================
        // Crea un objeto BitacoraModel con la información del usuario y el tipo de movimiento.
        // ==========================================
        private BitacoraModel CrearBitacora(
    UsuarioCRUDModel usuario,
    string tipoMovimiento)
        {
            BitacoraModel bitacora =
                new BitacoraModel();

            bitacora.ID_USUARIO =
                usuario.ID_USUARIO;

            bitacora.NOMBRE =
                usuario.NOMBRE;

            bitacora.APELLIDO_PATERNO =
                usuario.APELLIDO_PATERNO;

            bitacora.APELLIDO_MATERNO =
                usuario.APELLIDO_MATERNO;

            bitacora.EDAD =
                usuario.EDAD;

            bitacora.GENERO =
                usuario.GENERO;

            bitacora.EMAIL =
                usuario.EMAIL;

            bitacora.PASSWORD =
                usuario.PASSWORD;

            bitacora.ADMINISTRADOR =
                Session["Administrador"].ToString();

            bitacora.TIPO_MOVIMIENTO =
                tipoMovimiento;

            bitacora.FECHA =
                DateTime.Now.Date;

            bitacora.HORA =
                DateTime.Now.TimeOfDay;

            return bitacora;
        }

        // ==========================================
        // Inicializa nuevamente el formulario.
        // ==========================================
        private void LimpiarFormulario(
            AdministracionViewModel modelo)
        {
            modelo.Usuario =
                new UsuarioCRUDModel();
        }
    }

}