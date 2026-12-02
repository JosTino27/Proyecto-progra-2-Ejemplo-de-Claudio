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
    public partial class frmAgroquimicos : Form
    {
        bool buscado = false;//--true cuando se busca un registro

        public frmAgroquimicos()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Al abrir la ventana
        private void frmAgroquimicos_Load(object sender, EventArgs e)
        {
            limpiarCampos();//--Deja los campos listos para un nuevo registro
            cargarTabla();//--Refresca la tabla
        }

        //--Llena la tabla con los registros de la base de datos
        private void cargarTabla()
        {
            dgvAgroquimicos.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvAgroquimicos.DataSource = DatosAgroquimicos.Listar();//--Toma la lista como esta en DB y la muestra
        }

        //--Limpia la pantalla para un registro nuevo
        private void limpiarCampos()
        {
            txtId.Text = DatosAgroquimicos.SiguienteId().ToString();//--Muestra el siguiente id disponible
            txtNombreComercial.Clear();//--Limpia el campo
            txtReactivo.Clear();//--Limpia el campo
            txtDosis.Clear();//--Limpia el campo
            txtBusqueda.Clear();//--Limpia el campo
            cboTipo.SelectedIndex = -1;//--Sin seleccion
            cboUnidad.SelectedIndex = -1;//--Sin seleccion
            cboEstado.SelectedIndex = -1;//--Sin seleccion
            buscado = false;//--No hay ningun registro buscado
        }

        //--Revisa los campos obligatorios y devuelve los que faltan
        private string validarCampos()
        {
            string error = "";//--Acumula los campos que faltan

            if (txtNombreComercial.Text.Equals(""))//--Campo vacio
            {
                error += " --Nombre comercial-- ";
            }
            if (txtReactivo.Text.Equals(""))//--Campo vacio
            {
                error += " --Reactivo-- ";
            }
            if (cboTipo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Tipo-- ";
            }
            if (txtDosis.Text.Equals(""))//--Campo vacio
            {
                error += " --Dosis x Hectárea-- ";
            }
            if (cboUnidad.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Unidad-- ";
            }
            if (cboEstado.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Estado-- ";
            }

            return error;//--Si esta vacio no hay errores
        }

        //--Revisa que el texto sea un número, puede tener una coma para los decimales
        private bool esDecimal(string texto)
        {
            int comas = 0;//--Cuenta cuantas comas tiene el texto

            //--Revisa caracter por caracter
            foreach (char c in texto)
            {
                if (c.ToString().Equals(","))//--Es una coma
                {
                    comas++;
                }
                else if (!"0123456789".Contains(c.ToString()))//--No es numero
                {
                    return false;//--No es valido
                }
            }

            if (comas > 1 || texto.Equals(","))//--Solo se permite una coma
            {
                return false;//--No es valido
            }

            return true;//--Paso la validacion
        }

        //--Muestra un mensaje de aviso
        private void mostrarAviso(string mensaje)
        {
            MessageBox.Show(mensaje,
                "Aviso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
        }

        //--Pasa los datos de la pantalla a un objeto
        private Agroquimico armarAgroquimico()
        {
            Agroquimico agroquimico = new Agroquimico();//--Objeto donde se pasan los datos de la pantalla
            agroquimico.id = int.Parse(txtId.Text);//--Convierte el id a numero
            agroquimico.nombreComercial = txtNombreComercial.Text;
            agroquimico.reactivo = txtReactivo.Text;
            agroquimico.idTipo = cboTipo.SelectedIndex + 1;//--El id del tipo es la posicion + 1
            agroquimico.dosisHectarea = decimal.Parse(txtDosis.Text);//--Convierte el texto a decimal
            agroquimico.idUnidad = cboUnidad.SelectedIndex + 1;//--1 = Litros, 2 = Kilogramos

            if (cboEstado.Text.Equals("Activo"))
            {
                agroquimico.estado = 1;//--1 = Activo
            }
            else
            {
                agroquimico.estado = 0;//--0 = Inactivo
            }

            return agroquimico;
        }

        //--Guarda un registro nuevo
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string error = validarCampos();//--Revisa los campos obligatorios

            if (buscado == true)//--Si ya se busco, el registro ya existe
            {
                mostrarAviso("Este agroquímico ya existe, use el botón Modificar.");
            }
            else if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
            }
            else if (!esDecimal(txtDosis.Text))//--Valida que sea numero
            {
                mostrarAviso("La dosis debe ser un número (use coma para los decimales).");
            }
            else if (DatosAgroquimicos.Consultar(txtNombreComercial.Text) != null)//--No se permiten registros repetidos
            {
                mostrarAviso("Ya existe un agroquímico con ese nombre comercial.");
            }
            else
            {
                Agroquimico agroquimico = armarAgroquimico();//--Arma el objeto con los datos digitados

                if (agroquimico.dosisHectarea <= 0)//--No puede ser cero ni negativo
                {
                    mostrarAviso("La dosis debe ser mayor a cero.");
                }
                else if (DatosAgroquimicos.Guardar(agroquimico))//--Guarda en la base de datos
                {
                    MessageBox.Show("Agroquímico agregado correctamente.",
                        "Agroquímicos",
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
                mostrarAviso("Debe ingresar el nombre comercial para buscar.");
                return;
            }

            Agroquimico existe = DatosAgroquimicos.Consultar(txtBusqueda.Text);//--Busca por el texto digitado

            if (existe == null)//--No se encontro el registro
            {
                mostrarAviso("No se encontró un agroquímico con ese nombre.");
                return;
            }

            //--Pasa los datos del objeto a la pantalla
            txtId.Text = existe.id.ToString();
            txtNombreComercial.Text = existe.nombreComercial;
            txtReactivo.Text = existe.reactivo;
            cboTipo.SelectedIndex = existe.idTipo - 1;//--El combo empieza en 0
            txtDosis.Text = existe.dosisHectarea.ToString();
            cboUnidad.SelectedIndex = existe.idUnidad - 1;//--El combo empieza en 0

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
                mostrarAviso("Debe buscar un agroquímico para modificar.");
                return;
            }

            string error = validarCampos();//--Revisa los campos obligatorios

            if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
                return;
            }
            if (!esDecimal(txtDosis.Text))//--Valida que sea numero
            {
                mostrarAviso("La dosis debe ser un número (use coma para los decimales).");
                return;
            }

            Agroquimico otro = DatosAgroquimicos.Consultar(txtNombreComercial.Text);//--Busca si ya existe otro con ese dato

            if (otro != null && otro.id != int.Parse(txtId.Text))//--Ese dato pertenece a otro registro
            {
                mostrarAviso("Ya existe otro agroquímico con ese nombre comercial.");
            }
            else
            {
                Agroquimico agroquimico = armarAgroquimico();//--Arma el objeto con los datos digitados

                if (agroquimico.dosisHectarea <= 0)//--No puede ser cero ni negativo
                {
                    mostrarAviso("La dosis debe ser mayor a cero.");
                }
                else if (DatosAgroquimicos.Modificar(agroquimico))//--Actualiza en la base de datos
                {
                    MessageBox.Show("Agroquímico modificado correctamente.",
                        "Agroquímicos",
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
                mostrarAviso("Debe buscar un agroquímico para eliminar.");
                return;
            }

            if (DatosAgroquimicos.EstaEnUso(int.Parse(txtId.Text)))//--No se puede borrar si otro registro lo usa
            {
                mostrarAviso("No se puede eliminar porque el agroquímico está en una aplicación. Cámbielo a Inactivo.");
                return;
            }

            //--Pide confirmacion antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea eliminar el agroquímico " + txtNombreComercial.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)//--Si confirmo la eliminacion
            {
                if (DatosAgroquimicos.Borrar(int.Parse(txtId.Text)))//--Elimina de la base de datos
                {
                    MessageBox.Show("Agroquímico eliminado correctamente.",
                        "Agroquímicos",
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
