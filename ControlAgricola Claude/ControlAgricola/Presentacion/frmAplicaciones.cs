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
    public partial class frmAplicaciones : Form
    {
        //--Variables globales
        List<Agroquimico> agroquimicosActivos = new List<Agroquimico>();//--Agroquimicos que se ven en el combo
        List<AplicacionDetalle> detallesTemporales = new List<AplicacionDetalle>();//--Agroquimicos de la aplicacion antes de guardar
        bool buscado = false;//--true cuando se busca una aplicacion

        public frmAplicaciones()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Llena el ComboBox solo con los agroquímicos activos
        private void frmAplicaciones_Load(object sender, EventArgs e)
        {
            agroquimicosActivos = DatosAgroquimicos.ListarActivos();//--Solo los que tienen estado activo
            cboAgroquimico.Items.Clear();//--Limpia el combo

            //--Agrega el nombre de cada agroquimico al combo
            foreach (Agroquimico agroquimico in agroquimicosActivos)
            {
                cboAgroquimico.Items.Add(agroquimico.nombreComercial);
            }

            limpiarCampos();//--Deja los campos listos para un nuevo registro
            cargarTabla();//--Refresca la tabla
        }

        //--Llena la tabla con los registros de la base de datos
        private void cargarTabla()
        {
            dgvAplicaciones.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvAplicaciones.DataSource = DatosAplicaciones.Listar();//--Toma la lista como esta en DB y la muestra
        }

        //--Refresca la tabla de agroquímicos de la aplicación
        //--(se pasa a FilaDetalleAplicacion para que no se vean los id)
        private void cargarDetalles()
        {
            List<FilaDetalleAplicacion> filas = new List<FilaDetalleAplicacion>();//--Filas que se van a mostrar

            //--Por cada detalle se arma una fila solo con los datos legibles
            foreach (AplicacionDetalle detalle in detallesTemporales)
            {
                FilaDetalleAplicacion fila = new FilaDetalleAplicacion();//--Fila solo con datos legibles (sin id)
                fila.Agroquimico = detalle.agroquimico;
                fila.Dosis = detalle.dosisHectarea;
                fila.Unidad = detalle.unidad;
                filas.Add(fila);//--Agrega la fila a la lista
            }

            dgvDetalle.DataSource = null;//--Limpia la tabla antes de volver a llenarla

            if (filas.Count > 0)//--Solo se muestra si hay agroquimicos
            {
                dgvDetalle.DataSource = filas;
            }
        }

        //--Limpia la pantalla para un registro nuevo
        private void limpiarCampos()
        {
            txtId.Text = DatosAplicaciones.SiguienteId().ToString();//--Muestra el siguiente id disponible
            txtNombre.Clear();//--Limpia el campo
            txtMotivo.Clear();//--Limpia el campo
            txtBusqueda.Clear();//--Limpia el campo
            txtDosis.Clear();//--Limpia el campo
            lblUnidad.Text = "";//--Limpia la unidad
            cboEstado.SelectedIndex = -1;//--Sin seleccion
            cboAgroquimico.SelectedIndex = -1;//--Sin seleccion

            detallesTemporales = new List<AplicacionDetalle>();//--Vacia la lista de agroquimicos
            cargarDetalles();//--Refresca la tabla de detalle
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
            if (txtMotivo.Text.Equals(""))//--Campo vacio
            {
                error += " --Motivo-- ";
            }
            if (cboEstado.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Estado-- ";
            }
            if (detallesTemporales.Count == 0)//--La aplicacion debe tener agroquimicos
            {
                error += " --Al menos un agroquímico-- ";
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
                else if (!"0123456789".Contains(c.ToString()))//--Si no es numero ni coma
                {
                    return false;//--No es valido
                }
            }

            //--Solo puede tener una coma y no puede estar vacio
            if (comas > 1 || texto.Equals(",") || texto.Equals(""))//--Solo se permite una coma
            {
                return false;//--No es valido
            }

            return true;//--Es un numero valido
        }

        //--Muestra un mensaje de aviso con el texto recibido
        private void mostrarAviso(string mensaje)
        {
            MessageBox.Show(mensaje,
                "Aviso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
        }

        //--Al escoger un agroquímico se pone su dosis recomendada y su unidad
        private void cboAgroquimico_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboAgroquimico.SelectedIndex != -1)//--Si hay uno seleccionado
            {
                //--La posicion del combo es la misma que en la lista
                Agroquimico agroquimico = agroquimicosActivos[cboAgroquimico.SelectedIndex];//--El combo tiene la misma posicion que la lista
                txtDosis.Text = agroquimico.dosisHectarea.ToString();//--Dosis recomendada
                lblUnidad.Text = agroquimico.unidad;//--Litros o kilogramos
            }
        }

        //--Agrega el agroquímico a la lista temporal de la aplicación
        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (cboAgroquimico.SelectedIndex == -1)//--No hay nada seleccionado
            {
                mostrarAviso("Seleccione un agroquímico.");
                return;
            }

            if (!esDecimal(txtDosis.Text))//--Valida que la dosis sea numero
            {
                mostrarAviso("La dosis debe ser un número (use coma para los decimales).");
                return;
            }

            Agroquimico agroquimico = agroquimicosActivos[cboAgroquimico.SelectedIndex];//--Agroquimico escogido

            //--Revisa que el agroquimico no este repetido en la lista
            foreach (AplicacionDetalle existente in detallesTemporales)
            {
                if (existente.idAgroquimico == agroquimico.id)
                {
                    mostrarAviso("Ese agroquímico ya está en la aplicación.");
                    return;
                }
            }

            AplicacionDetalle detalle = new AplicacionDetalle();//--Objeto donde se pasan los datos de la pantalla
            detalle.idAplicacion = int.Parse(txtId.Text);//--Convierte el id a numero
            detalle.idAgroquimico = agroquimico.id;
            detalle.agroquimico = agroquimico.nombreComercial;
            detalle.dosisHectarea = decimal.Parse(txtDosis.Text);//--Convierte el texto a decimal
            detalle.unidad = agroquimico.unidad;

            if (detalle.dosisHectarea <= 0)//--No se permiten dosis en cero
            {
                mostrarAviso("La dosis debe ser mayor a cero.");
                return;
            }

            detallesTemporales.Add(detalle);//--Se agrega a la lista temporal (aun no se guarda en DB)
            cargarDetalles();//--Refresca la tabla de detalle
        }

        //--Quita de la lista el agroquímico seleccionado en el ComboBox
        private void btnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (cboAgroquimico.SelectedIndex == -1)//--No hay nada seleccionado
            {
                mostrarAviso("Seleccione en el ComboBox el agroquímico que desea quitar.");
                return;
            }

            Agroquimico agroquimico = agroquimicosActivos[cboAgroquimico.SelectedIndex];//--El combo tiene la misma posicion que la lista
            AplicacionDetalle encontrado = null;//--Aqui queda el detalle a quitar

            //--Busca el agroquimico dentro de la lista
            foreach (AplicacionDetalle detalle in detallesTemporales)
            {
                if (detalle.idAgroquimico == agroquimico.id)
                {
                    encontrado = detalle;//--Lo encontro
                }
            }

            if (encontrado == null)//--No estaba en la lista
            {
                mostrarAviso("Ese agroquímico no está en la aplicación.");
                return;
            }

            detallesTemporales.Remove(encontrado);//--Lo quita de la lista
            cargarDetalles();//--Refresca la tabla de detalle
        }

        //--Pasa los datos de la pantalla a un objeto Aplicacion
        private Aplicacion armarAplicacion()
        {
            Aplicacion aplicacion = new Aplicacion();//--Objeto donde se pasan los datos de la pantalla
            aplicacion.id = int.Parse(txtId.Text);//--Convierte el id a numero
            aplicacion.nombre = txtNombre.Text;
            aplicacion.motivo = txtMotivo.Text;

            if (cboEstado.Text.Equals("Activo"))
            {
                aplicacion.estado = 1;//--1 = Activo
            }
            else
            {
                aplicacion.estado = 0;//--0 = Inactivo
            }

            return aplicacion;
        }

        //--Guarda los agroquímicos de la lista temporal en la base de datos
        private void guardarDetalles(int idAplicacion)
        {
            //--Recorre la lista temporal
            foreach (AplicacionDetalle detalle in detallesTemporales)
            {
                detalle.idAplicacion = idAplicacion;//--Lo liga a la aplicacion
                DatosAplicaciones.GuardarDetalle(detalle);//--Lo guarda en la tabla AplicacionDetalle
            }
        }

        //--Guarda la aplicación junto con todos sus agroquímicos
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string error = validarCampos();//--Revisa los campos obligatorios

            if (buscado == true)//--Si ya se busco, el registro ya existe
            {
                mostrarAviso("Esta aplicación ya existe, use el botón Modificar.");
            }
            else if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
            }
            else if (DatosAplicaciones.Consultar(txtNombre.Text) != null)//--No se permiten nombres repetidos
            {
                mostrarAviso("Ya existe una aplicación con ese nombre.");
            }
            else
            {
                Aplicacion aplicacion = armarAplicacion();//--Arma el objeto con los datos digitados

                if (DatosAplicaciones.Guardar(aplicacion))//--Guarda en la base de datos
                {
                    guardarDetalles(aplicacion.id);//--Despues del encabezado se guardan los agroquimicos

                    MessageBox.Show("Aplicación guardada correctamente con " + detallesTemporales.Count + " agroquímico(s).",
                        "Aplicaciones",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    cargarTabla();//--Refresca la tabla
                    limpiarCampos();//--Deja los campos listos para un nuevo registro
                }
            }
        }

        //--Busca una aplicación y carga sus datos y sus agroquímicos
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBusqueda.Text.Equals(""))//--Debe escribir que buscar
            {
                mostrarAviso("Debe ingresar el nombre de la aplicación para buscar.");
                return;
            }

            Aplicacion existe = DatosAplicaciones.Consultar(txtBusqueda.Text);//--Busca por el texto digitado

            if (existe == null)//--No se encontro el registro
            {
                mostrarAviso("No se encontró una aplicación con ese nombre.");
                return;
            }

            //--Pasa los datos del objeto a la pantalla
            txtId.Text = existe.id.ToString();
            txtNombre.Text = existe.nombre;
            txtMotivo.Text = existe.motivo;

            if (existe.estado == 1)//--Muestra el estado en el combo
            {
                cboEstado.Text = "Activo";
            }
            else
            {
                cboEstado.Text = "Inactivo";
            }

            detallesTemporales = DatosAplicaciones.ConsultarDetalles(existe.id);//--Trae sus agroquimicos
            cargarDetalles();//--Refresca la tabla de detalle
            buscado = true;//--Se marca que hay un registro cargado
        }

        //--Modifica el registro buscado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (buscado == false)//--Primero hay que buscar el registro
            {
                mostrarAviso("Debe buscar una aplicación para modificar.");
                return;
            }

            string error = validarCampos();//--Revisa los campos obligatorios
            Aplicacion otra = DatosAplicaciones.Consultar(txtNombre.Text);//--Busca si el nombre ya se usa

            if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
            }
            else if (otra != null && otra.id != int.Parse(txtId.Text))//--El nombre es de otra aplicacion
            {
                mostrarAviso("Ya existe otra aplicación con ese nombre.");
            }
            else
            {
                Aplicacion aplicacion = armarAplicacion();//--Arma el objeto con los datos digitados

                if (DatosAplicaciones.Modificar(aplicacion))//--Actualiza en la base de datos
                {
                    //--Se borran los agroquimicos anteriores y se guardan los de la lista
                    DatosAplicaciones.BorrarDetalles(aplicacion.id);//--Borra el detalle (primero por la llave foranea)
                    guardarDetalles(aplicacion.id);

                    MessageBox.Show("Aplicación modificada correctamente.",
                        "Aplicaciones",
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
                mostrarAviso("Debe buscar una aplicación para eliminar.");
                return;
            }

            int id = int.Parse(txtId.Text);//--Convierte el id a numero

            if (DatosAplicaciones.EstaEnUso(id))//--No se puede borrar si otro registro lo usa
            {
                mostrarAviso("No se puede eliminar porque la aplicación está en un paquete o en el calendario. Cámbiela a Inactivo.");
                return;
            }

            //--Pide confirmacion antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea eliminar la aplicación " + txtNombre.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)//--Si confirmo la eliminacion
            {
                DatosAplicaciones.BorrarDetalles(id);//--Primero el detalle por la llave foranea

                if (DatosAplicaciones.Borrar(id))//--Elimina de la base de datos
                {
                    MessageBox.Show("Aplicación eliminada correctamente.",
                        "Aplicaciones",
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
