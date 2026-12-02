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
using ControlAgricola.Logica;
using ControlAgricola.Objetos;

namespace ControlAgricola.Presentacion
{
    public partial class frmCalendarizacion : Form
    {
        List<Cultivo> cultivosActivos = new List<Cultivo>();//--Lista global de la ventana

        public frmCalendarizacion()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Llena el ComboBox solo con los cultivos activos
        private void frmCalendarizacion_Load(object sender, EventArgs e)
        {
            cultivosActivos = DatosCultivos.ListarActivos();//--Solo los registros con estado activo
            cboCultivo.Items.Clear();//--Limpia el combo

            //--Agrega cada nombre al combo
            foreach (Cultivo cultivo in cultivosActivos)
            {
                cboCultivo.Items.Add(cultivo.nombre);
            }

            cboCultivo.SelectedIndex = -1;//--Sin seleccion
            txtTotal.Text = "0";//--Total en cero
        }

        //--Muestra en la tabla el calendario guardado del cultivo
        private void cargarTabla(int idCultivo)
        {
            DataTable tabla = DatosCalendario.ListarPorCultivo(idCultivo);//--Consulta el calendario del cultivo
            dgvCalendario.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvCalendario.DataSource = tabla;//--Muestra los datos en la tabla

            if (tabla != null)
            {
                txtTotal.Text = tabla.Rows.Count.ToString();//--Cantidad de aplicaciones
            }
        }

        //--Calcula el calendario de todos los lotes activos del cultivo
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cboCultivo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                MessageBox.Show("Seleccione un cultivo.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            int idCultivo = cultivosActivos[cboCultivo.SelectedIndex].id;//--El combo tiene la misma posicion que la lista
            string error = Calendarizacion.Validar(idCultivo);//--Revisa que tenga lotes y paquetes

            if (!error.Equals(""))//--El cultivo no tiene lotes o paquetes activos
            {
                MessageBox.Show(error,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            //--Si ya tenía calendario se pregunta antes de volverlo a calcular
            if (DatosCalendario.ContarPorCultivo(idCultivo) > 0)//--Ya tiene aplicaciones calendarizadas
            {
                //--Pide confirmacion antes de recalcular
                DialogResult respuesta = MessageBox.Show(
                    "Este cultivo ya tiene un calendario. ¿Desea calcularlo de nuevo?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.No)//--Si dijo que no, no se hace nada
                {
                    return;
                }
            }

            int cantidad = Calendarizacion.Calcular(idCultivo);//--Proceso de la capa Logica

            MessageBox.Show("Calendario calculado. Aplicaciones programadas: " + cantidad,
                "Calendarización",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );

            cargarTabla(idCultivo);//--Muestra el calendario calculado
        }

        //--Muestra el calendario que ya estaba guardado
        private void btnVer_Click(object sender, EventArgs e)
        {
            if (cboCultivo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                MessageBox.Show("Seleccione un cultivo.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            cargarTabla(cultivosActivos[cboCultivo.SelectedIndex].id);//--Id del cultivo escogido
        }

        //--Boton salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();//--Cierra la ventana
        }
    }
}
