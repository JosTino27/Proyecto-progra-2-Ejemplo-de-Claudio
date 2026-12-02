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
    public partial class frmPaquetes : Form
    {
        List<Cultivo> cultivosActivos = new List<Cultivo>();//--Lista global de la ventana
        List<Aplicacion> aplicacionesActivas = new List<Aplicacion>();//--Lista global de la ventana
        List<PaqueteDetalle> detallesTemporales = new List<PaqueteDetalle>();//--Lista global de la ventana
        bool buscado = false;//--true cuando se busca un registro

        public frmPaquetes()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Llena los ComboBox solo con los cultivos y aplicaciones activos
        private void frmPaquetes_Load(object sender, EventArgs e)
        {
            cultivosActivos = DatosCultivos.ListarActivos();//--Solo los registros con estado activo
            aplicacionesActivas = DatosAplicaciones.ListarActivas();//--Solo los registros con estado activo
            cboCultivo.Items.Clear();//--Limpia el combo
            cboAplicacion.Items.Clear();//--Limpia el combo

            //--Agrega cada nombre al combo
            foreach (Cultivo cultivo in cultivosActivos)
            {
                cboCultivo.Items.Add(cultivo.nombre);
            }

            //--Agrega cada nombre al combo
            foreach (Aplicacion aplicacion in aplicacionesActivas)
            {
                cboAplicacion.Items.Add(aplicacion.nombre);
            }

            limpiarCampos();//--Deja los campos listos para un nuevo registro
            cargarTabla();//--Refresca la tabla
        }

        //--Llena la tabla con los registros de la base de datos
        private void cargarTabla()
        {
            dgvPaquetes.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvPaquetes.DataSource = DatosPaquetes.Listar();//--Toma la lista como esta en DB y la muestra
        }

        //--Refresca la tabla de aplicaciones del paquete
        //--(se pasa a FilaDetallePaquete para que no se vean los id)
        private void cargarDetalles()
        {
            List<FilaDetallePaquete> filas = new List<FilaDetallePaquete>();//--Filas que se van a mostrar

            //--Recorre la lista temporal
            foreach (PaqueteDetalle detalle in detallesTemporales)
            {
                FilaDetallePaquete fila = new FilaDetallePaquete();//--Fila solo con datos legibles (sin id)
                fila.Aplicacion = detalle.aplicacion;
                fila.Dias = detalle.diasDespuesSiembra;
                filas.Add(fila);//--Agrega la fila a la lista
            }

            dgvDetalle.DataSource = null;//--Limpia la tabla antes de volver a llenarla

            if (filas.Count > 0)//--Solo se muestra si hay datos
            {
                dgvDetalle.DataSource = filas;
            }
        }

        //--Limpia la pantalla para un registro nuevo
        private void limpiarCampos()
        {
            txtId.Text = DatosPaquetes.SiguienteId().ToString();//--Muestra el siguiente id disponible
            txtNombre.Clear();//--Limpia el campo
            txtDias.Clear();//--Limpia el campo
            txtBusqueda.Clear();//--Limpia el campo
            cboCultivo.SelectedIndex = -1;//--Sin seleccion
            cboEstado.SelectedIndex = -1;//--Sin seleccion
            cboAplicacion.SelectedIndex = -1;//--Sin seleccion

            detallesTemporales = new List<PaqueteDetalle>();//--Vacia la lista temporal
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
            if (cboCultivo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Cultivo-- ";
            }
            if (cboEstado.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Estado-- ";
            }
            if (detallesTemporales.Count == 0)//--Debe tener al menos un detalle
            {
                error += " --Al menos una aplicación-- ";
            }

            return error;//--Si esta vacio no hay errores
        }

        //--Revisa que el texto solo tenga números
        private bool esNumero(string texto)
        {
            if (texto.Equals(""))//--Texto vacio
            {
                return false;//--No es valido
            }

            //--Revisa caracter por caracter
            foreach (char c in texto)
            {
                if (!"0123456789".Contains(c.ToString()))//--No es numero
                {
                    return false;//--No es valido
                }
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

        //--Agrega la aplicación con sus días a la lista temporal del paquete
        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (cboAplicacion.SelectedIndex == -1)//--No hay nada seleccionado
            {
                mostrarAviso("Seleccione una aplicación.");
                return;
            }

            if (!esNumero(txtDias.Text))//--Valida que sea numero
            {
                mostrarAviso("Los días después de siembra deben ser un número entero.");
                return;
            }

            Aplicacion aplicacion = aplicacionesActivas[cboAplicacion.SelectedIndex];//--El combo tiene la misma posicion que la lista
            int dias = int.Parse(txtDias.Text);//--Dias despues de siembra

            //--Revisa que no este repetido en la lista
            foreach (PaqueteDetalle existente in detallesTemporales)
            {
                if (existente.idAplicacion == aplicacion.id && existente.diasDespuesSiembra == dias)
                {
                    mostrarAviso("Esa aplicación ya está en el paquete para ese día.");
                    return;
                }
            }

            PaqueteDetalle detalle = new PaqueteDetalle();//--Objeto donde se pasan los datos de la pantalla
            detalle.idPaquete = int.Parse(txtId.Text);//--Convierte el id a numero
            detalle.idAplicacion = aplicacion.id;
            detalle.aplicacion = aplicacion.nombre;
            detalle.diasDespuesSiembra = dias;

            detallesTemporales.Add(detalle);//--Se agrega a la lista temporal (aun no se guarda en DB)
            cargarDetalles();//--Refresca la tabla de detalle
        }

        //--Quita de la lista la aplicación seleccionada en el día escrito
        private void btnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (cboAplicacion.SelectedIndex == -1 || !esNumero(txtDias.Text))
            {
                mostrarAviso("Seleccione la aplicación y escriba los días que desea quitar.");
                return;
            }

            Aplicacion aplicacion = aplicacionesActivas[cboAplicacion.SelectedIndex];//--El combo tiene la misma posicion que la lista
            int dias = int.Parse(txtDias.Text);//--Dias despues de siembra
            PaqueteDetalle encontrado = null;//--Aqui queda el detalle a quitar

            //--Recorre la lista temporal
            foreach (PaqueteDetalle detalle in detallesTemporales)
            {
                if (detalle.idAplicacion == aplicacion.id && detalle.diasDespuesSiembra == dias)
                {
                    encontrado = detalle;//--Lo encontro
                }
            }

            if (encontrado == null)//--No estaba en la lista
            {
                mostrarAviso("Esa aplicación no está en el paquete para ese día.");
                return;
            }

            detallesTemporales.Remove(encontrado);//--Lo quita de la lista
            cargarDetalles();//--Refresca la tabla de detalle
        }

        //--Pasa los datos de la pantalla a un objeto
        private Paquete armarPaquete()
        {
            Paquete paquete = new Paquete();//--Objeto donde se pasan los datos de la pantalla
            paquete.id = int.Parse(txtId.Text);//--Convierte el id a numero
            paquete.nombre = txtNombre.Text;
            paquete.idCultivo = cultivosActivos[cboCultivo.SelectedIndex].id;//--El combo tiene la misma posicion que la lista

            if (cboEstado.Text.Equals("Activo"))
            {
                paquete.estado = 1;//--1 = Activo
            }
            else
            {
                paquete.estado = 0;//--0 = Inactivo
            }

            return paquete;
        }

        //--Guarda las aplicaciones de la lista temporal en la base de datos
        private void guardarDetalles(int idPaquete)
        {
            //--Recorre la lista temporal
            foreach (PaqueteDetalle detalle in detallesTemporales)
            {
                detalle.idPaquete = idPaquete;//--Lo liga al encabezado
                DatosPaquetes.GuardarDetalle(detalle);//--Guarda el detalle en la base de datos
            }
        }

        //--Guarda el paquete junto con todas sus aplicaciones
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string error = validarCampos();//--Revisa los campos obligatorios

            if (buscado == true)//--Si ya se busco, el registro ya existe
            {
                mostrarAviso("Este paquete ya existe, use el botón Modificar.");
            }
            else if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
            }
            else if (DatosPaquetes.Consultar(txtNombre.Text) != null)//--No se permiten registros repetidos
            {
                mostrarAviso("Ya existe un paquete con ese nombre.");
            }
            else
            {
                Paquete paquete = armarPaquete();//--Arma el objeto con los datos digitados

                if (DatosPaquetes.Guardar(paquete))//--Guarda en la base de datos
                {
                    guardarDetalles(paquete.id);

                    MessageBox.Show("Paquete guardado correctamente con " + detallesTemporales.Count + " aplicación(es).",
                        "Paquetes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    cargarTabla();//--Refresca la tabla
                    limpiarCampos();//--Deja los campos listos para un nuevo registro
                }
            }
        }

        //--Busca un paquete y carga sus datos y sus aplicaciones
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBusqueda.Text.Equals(""))//--Debe escribir que buscar
            {
                mostrarAviso("Debe ingresar el nombre del paquete para buscar.");
                return;
            }

            Paquete existe = DatosPaquetes.Consultar(txtBusqueda.Text);//--Busca por el texto digitado

            if (existe == null)//--No se encontro el registro
            {
                mostrarAviso("No se encontró un paquete con ese nombre.");
                return;
            }

            //--Pasa los datos del objeto a la pantalla
            txtId.Text = existe.id.ToString();
            txtNombre.Text = existe.nombre;

            //--Buscar en qué posición del combo está el cultivo del paquete
            cboCultivo.SelectedIndex = -1;//--Sin seleccion
            //--Busca la posicion del registro dentro del combo
            for (int i = 0; i < cultivosActivos.Count; i++)
            {
                if (cultivosActivos[i].id == existe.idCultivo)
                {
                    cboCultivo.SelectedIndex = i;//--Lo selecciona en el combo
                }
            }

            if (existe.estado == 1)//--Muestra el estado en el combo
            {
                cboEstado.Text = "Activo";
            }
            else
            {
                cboEstado.Text = "Inactivo";
            }

            detallesTemporales = DatosPaquetes.ConsultarDetalles(existe.id);//--Trae el detalle guardado en la DB
            cargarDetalles();//--Refresca la tabla de detalle
            buscado = true;//--Se marca que hay un registro cargado

            if (cboCultivo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                mostrarAviso("El cultivo de este paquete está inactivo, seleccione otro cultivo si lo va a modificar.");
            }
        }

        //--Modifica el registro buscado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (buscado == false)//--Primero hay que buscar el registro
            {
                mostrarAviso("Debe buscar un paquete para modificar.");
                return;
            }

            string error = validarCampos();//--Revisa los campos obligatorios
            Paquete otro = DatosPaquetes.Consultar(txtNombre.Text);//--Busca si ya existe otro con ese dato

            if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
            }
            else if (otro != null && otro.id != int.Parse(txtId.Text))//--Ese dato pertenece a otro registro
            {
                mostrarAviso("Ya existe otro paquete con ese nombre.");
            }
            else
            {
                Paquete paquete = armarPaquete();//--Arma el objeto con los datos digitados

                if (DatosPaquetes.Modificar(paquete))//--Actualiza en la base de datos
                {
                    //--Se borran las aplicaciones anteriores y se guardan las de la lista
                    DatosPaquetes.BorrarDetalles(paquete.id);//--Borra el detalle (primero por la llave foranea)
                    guardarDetalles(paquete.id);

                    MessageBox.Show("Paquete modificado correctamente. Vuelva a calcular el calendario del cultivo.",
                        "Paquetes",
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
                mostrarAviso("Debe buscar un paquete para eliminar.");
                return;
            }

            int id = int.Parse(txtId.Text);//--Convierte el id a numero

            if (DatosPaquetes.EstaEnUso(id))//--No se puede borrar si otro registro lo usa
            {
                mostrarAviso("No se puede eliminar porque el paquete ya se usó en el calendario. Cámbielo a Inactivo.");
                return;
            }

            //--Pide confirmacion antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea eliminar el paquete " + txtNombre.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)//--Si confirmo la eliminacion
            {
                DatosPaquetes.BorrarDetalles(id);//--Borra el detalle (primero por la llave foranea)

                if (DatosPaquetes.Borrar(id))//--Elimina de la base de datos
                {
                    MessageBox.Show("Paquete eliminado correctamente.",
                        "Paquetes",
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
