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
    public partial class frmCultivos : Form
    {
        //--Se pone en true cuando se busca un cultivo (para modificar o eliminar)
        bool buscado = false;//--true cuando se busca un registro

        public frmCultivos()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Al abrir la ventana
        private void frmCultivos_Load(object sender, EventArgs e)
        {
            limpiarCampos();//--Deja los campos listos para un nuevo registro
            cargarTabla();//--Refresca la tabla
        }

        //--Llena la tabla con los registros de la base de datos
        private void cargarTabla()
        {
            dgvCultivos.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvCultivos.DataSource = DatosCultivos.Listar();//--Toma la lista como esta en DB y la muestra
        }

        //--Limpia la pantalla para un registro nuevo
        private void limpiarCampos()
        {
            txtId.Text = DatosCultivos.SiguienteId().ToString();//--Muestra el siguiente id disponible
            txtNombre.Clear();//--Limpia el campo
            txtNombreCientifico.Clear();//--Limpia el campo
            txtBusqueda.Clear();//--Limpia el campo
            cboEstado.SelectedIndex = -1;//--Sin seleccion
            buscado = false;//--No hay ningun registro buscado
        }

        //--Revisa los campos obligatorios y devuelve los que faltan
        private string validarCampos()
        {
            string error = "";//--Acumula los campos que faltan

            if (txtNombre.Text.Equals(""))//--Campo vacio
            {
                error += " --Nombre-- ";
            }
            if (txtNombreCientifico.Text.Equals(""))//--Campo vacio
            {
                error += " --Nombre científico-- ";
            }
            if (cboEstado.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Estado-- ";
            }

            return error;//--Si esta vacio no hay errores
        }

        //--Pasa los datos de la pantalla a un objeto
        private Cultivo armarCultivo()
        {
            Cultivo cultivo = new Cultivo();//--Objeto donde se pasan los datos de la pantalla
            cultivo.id = int.Parse(txtId.Text);//--Convierte el id a numero
            cultivo.nombre = txtNombre.Text;
            cultivo.nombreCientifico = txtNombreCientifico.Text;

            if (cboEstado.Text.Equals("Activo"))
            {
                cultivo.estado = 1;//--1 = Activo
            }
            else
            {
                cultivo.estado = 0;//--0 = Inactivo
            }

            return cultivo;
        }

        //--Guarda un registro nuevo
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string error = validarCampos();//--Revisa los campos obligatorios

            if (buscado == true)//--Si ya se busco, el registro ya existe
            {
                MessageBox.Show("Este cultivo ya existe, use el botón Modificar.",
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
            else if (DatosCultivos.Consultar(txtNombre.Text) != null)//--No se permiten registros repetidos
            {
                MessageBox.Show("Ya existe un cultivo con ese nombre.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else
            {
                Cultivo cultivo = armarCultivo();//--Arma el objeto con los datos digitados

                if (DatosCultivos.Guardar(cultivo))//--Guarda en la base de datos
                {
                    MessageBox.Show("Cultivo agregado correctamente.",
                        "Cultivos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    cargarTabla();//--Refresca la tabla
                    limpiarCampos();//--Deja los campos listos para un nuevo registro
                }
            }
        }

        //--Busca un registro y lo muestra en pantalla
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBusqueda.Text.Equals(""))//--Debe escribir que buscar
            {
                MessageBox.Show("Debe ingresar el nombre del cultivo para buscar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            Cultivo existe = DatosCultivos.Consultar(txtBusqueda.Text);//--Busca por el texto digitado

            if (existe == null)//--No se encontro el registro
            {
                MessageBox.Show("No se encontró un cultivo con ese nombre.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            //--Pasa los datos del objeto a la pantalla
            txtId.Text = existe.id.ToString();
            txtNombre.Text = existe.nombre;
            txtNombreCientifico.Text = existe.nombreCientifico;

            if (existe.estado == 1)//--Muestra el estado en el combo
            {
                cboEstado.Text = "Activo";
            }
            else
            {
                cboEstado.Text = "Inactivo";
            }

            buscado = true;//--Se marca que hay un registro cargado
        }

        //--Modifica el registro buscado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (buscado == false)//--Primero hay que buscar el registro
            {
                MessageBox.Show("Debe buscar un cultivo para modificar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            string error = validarCampos();//--Revisa los campos obligatorios
            Cultivo otroCultivo = DatosCultivos.Consultar(txtNombre.Text);//--Busca si ya existe otro con ese dato

            if (!error.Equals(""))//--Si hay campos vacios
            {
                MessageBox.Show("Debe completar los campos de: " + error,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else if (otroCultivo != null && otroCultivo.id != int.Parse(txtId.Text))//--Ese dato pertenece a otro registro
            {
                MessageBox.Show("Ya existe otro cultivo con ese nombre.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else
            {
                Cultivo cultivo = armarCultivo();//--Arma el objeto con los datos digitados

                if (DatosCultivos.Modificar(cultivo))//--Actualiza en la base de datos
                {
                    MessageBox.Show("Cultivo modificado correctamente.",
                        "Cultivos",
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
                MessageBox.Show("Debe buscar un cultivo para eliminar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            if (DatosCultivos.EstaEnUso(int.Parse(txtId.Text)))//--No se puede borrar si otro registro lo usa
            {
                MessageBox.Show("No se puede eliminar porque el cultivo está en un lote o en un paquete. Cámbielo a Inactivo.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            //--Pide confirmacion antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea eliminar el cultivo " + txtNombre.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)//--Si confirmo la eliminacion
            {
                if (DatosCultivos.Borrar(int.Parse(txtId.Text)))//--Elimina de la base de datos
                {
                    MessageBox.Show("Cultivo eliminado correctamente.",
                        "Cultivos",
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
