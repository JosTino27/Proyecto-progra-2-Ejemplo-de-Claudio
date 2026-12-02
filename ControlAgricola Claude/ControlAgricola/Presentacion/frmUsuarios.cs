using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControlAgricola.Datos;
using ControlAgricola.Objetos;

namespace ControlAgricola.Presentacion
{
    public partial class frmUsuarios : Form
    {
        //--Se pone en true cuando se busca un usuario (para modificar o eliminar)
        bool buscado = false;//--true cuando se busca un registro

        public frmUsuarios()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Al abrir la ventana
        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            limpiarCampos();//--Deja los campos listos para un nuevo registro
            cargarTabla();//--Refresca la tabla
        }

        //--Refresca la tabla con los usuarios de la base de datos
        private void cargarTabla()
        {
            dgvUsuarios.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvUsuarios.DataSource = DatosUsuarios.Listar();//--Toma la lista como esta en DB y la muestra
        }

        //--Deja el formulario vacío y con el siguiente id
        private void limpiarCampos()
        {
            txtId.Text = DatosUsuarios.SiguienteId().ToString();//--Muestra el siguiente id disponible
            txtIdentificacion.Clear();//--Limpia el campo
            txtNombreCompleto.Clear();//--Limpia el campo
            txtNomUsuario.Clear();//--Limpia el campo
            txtClave.Clear();//--Limpia el campo
            txtBusqueda.Clear();//--Limpia el campo
            cboTipoUsuario.SelectedIndex = -1;//--Sin seleccion
            cboEstado.SelectedIndex = -1;//--Sin seleccion
            txtIdentificacion.Enabled = true;//--Se puede escribir la identificacion
            buscado = false;//--No hay ningun registro buscado
        }

        //--Revisa los campos obligatorios y devuelve los que faltan
        private string validarCampos()
        {
            string error = "";//--Acumula los campos que faltan

            if (txtIdentificacion.Text.Equals(""))//--Campo vacio
            {
                error += " --Identificación-- ";
            }
            if (txtNombreCompleto.Text.Equals(""))//--Campo vacio
            {
                error += " --Nombre completo-- ";
            }
            if (txtNomUsuario.Text.Equals(""))//--Campo vacio
            {
                error += " --Usuario-- ";
            }
            if (txtClave.Text.Equals(""))//--Campo vacio
            {
                error += " --Clave-- ";
            }
            if (cboTipoUsuario.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Tipo de usuario-- ";
            }
            if (cboEstado.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Estado-- ";
            }

            return error;//--Si esta vacio no hay errores
        }

        //--Crea el objeto usuario con lo que hay en la ventana
        private Usuario armarUsuario()
        {
            Usuario usuario = new Usuario();//--Objeto donde se pasan los datos de la pantalla
            usuario.id = int.Parse(txtId.Text);//--Convierte el id a numero
            usuario.identificacion = txtIdentificacion.Text;
            usuario.nombreCompleto = txtNombreCompleto.Text;
            usuario.nomUsuario = txtNomUsuario.Text;
            usuario.clave = txtClave.Text;
            usuario.idRol = cboTipoUsuario.SelectedIndex + 1;//--1 = Administrador, 2 = Digitador

            if (cboEstado.Text.Equals("Activo"))
            {
                usuario.estado = 1;//--1 = Activo
            }
            else
            {
                usuario.estado = 0;//--0 = Inactivo
            }

            return usuario;
        }

        //--Guarda un registro nuevo
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string error = validarCampos();//--Revisa los campos obligatorios

            if (buscado == true)//--Si ya se busco, el registro ya existe
            {
                MessageBox.Show("Este usuario ya existe, use el botón Modificar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else if (!error.Equals(""))//--Si hay campos vacios
            {
                MessageBox.Show("Debe completar los campos de: " + error,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else if (DatosUsuarios.Consultar(txtIdentificacion.Text) != null)//--No se permiten registros repetidos
            {
                MessageBox.Show("Ya existe un usuario con esa identificación.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else if (DatosUsuarios.ConsultarNomUsuario(txtNomUsuario.Text) != null)//--No se permiten registros repetidos
            {
                MessageBox.Show("Ya existe un usuario con ese nombre de usuario.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else
            {
                Usuario usuario = armarUsuario();//--Arma el objeto con los datos digitados

                if (DatosUsuarios.Guardar(usuario))//--Guarda en la base de datos
                {
                    MessageBox.Show("Usuario agregado correctamente.",
                        "Usuarios",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    cargarTabla();//--Refresca la tabla
                    limpiarCampos();//--Deja los campos listos para un nuevo registro
                }
            }
        }

        //--Busca un usuario por identificación y carga sus datos para modificar o eliminar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBusqueda.Text.Equals(""))//--Debe escribir que buscar
            {
                MessageBox.Show("Debe ingresar una identificación para buscar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            Usuario existe = DatosUsuarios.Consultar(txtBusqueda.Text);//--Busca por el texto digitado

            if (existe == null)//--No se encontro el registro
            {
                MessageBox.Show("No se encontró un usuario con esa identificación.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            //--Pasa los datos del objeto a la pantalla
            txtId.Text = existe.id.ToString();
            txtIdentificacion.Text = existe.identificacion;
            txtNombreCompleto.Text = existe.nombreCompleto;
            txtNomUsuario.Text = existe.nomUsuario;
            txtClave.Text = existe.clave;
            cboTipoUsuario.SelectedIndex = existe.idRol - 1;//--El combo empieza en 0

            if (existe.estado == 1)//--Muestra el estado en el combo
            {
                cboEstado.Text = "Activo";
            }
            else
            {
                cboEstado.Text = "Inactivo";
            }

            txtIdentificacion.Enabled = false;//--La identificacion no se cambia al modificar
            buscado = true;//--Se marca que hay un registro cargado
        }

        //--Modifica el registro buscado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (buscado == false)//--Primero hay que buscar el registro
            {
                MessageBox.Show("Debe buscar un usuario por identificación para modificar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            string error = validarCampos();//--Revisa los campos obligatorios
            Usuario otroUsuario = DatosUsuarios.ConsultarNomUsuario(txtNomUsuario.Text);//--Busca si ya existe otro con ese dato

            if (!error.Equals(""))//--Si hay campos vacios
            {
                MessageBox.Show("Debe completar los campos de: " + error,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else if (otroUsuario != null && otroUsuario.id != int.Parse(txtId.Text))//--Ese dato pertenece a otro registro
            {
                MessageBox.Show("Ya existe otro usuario con ese nombre de usuario.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else
            {
                Usuario usuario = armarUsuario();//--Arma el objeto con los datos digitados

                if (DatosUsuarios.Modificar(usuario))//--Actualiza en la base de datos
                {
                    MessageBox.Show("Usuario modificado correctamente.",
                        "Usuarios",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    cargarTabla();//--Refresca la tabla
                    limpiarCampos();//--Deja los campos listos para un nuevo registro
                }
            }
        }

        //--Elimina el registro buscado
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (buscado == false)//--Primero hay que buscar el registro
            {
                MessageBox.Show("Debe buscar un usuario por identificación para eliminar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }
            if (int.Parse(txtId.Text) == DatosUsuarios.usuarioActual.id)//--No puede borrarse a si mismo
            {
                MessageBox.Show("No se puede eliminar el usuario que ha iniciado sesión.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            //--Pide confirmacion antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea eliminar el usuario " + txtNomUsuario.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)//--Si confirmo la eliminacion
            {
                if (DatosUsuarios.Borrar(int.Parse(txtId.Text)))//--Elimina de la base de datos
                {
                    MessageBox.Show("Usuario eliminado correctamente.",
                        "Usuarios",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    cargarTabla();//--Refresca la tabla
                    limpiarCampos();//--Deja los campos listos para un nuevo registro
                }
            }
        }

        //--Boton limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();//--Deja los campos listos para un nuevo registro
        }

        //--Boton salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();//--Cierra la ventana
        }
    }
}
