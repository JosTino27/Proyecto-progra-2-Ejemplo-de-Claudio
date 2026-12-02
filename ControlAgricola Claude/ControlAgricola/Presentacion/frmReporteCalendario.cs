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

namespace ControlAgricola.Presentacion
{
    public partial class frmReporteCalendario : Form
    {
        public frmReporteCalendario()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Al abrir la ventana
        private void frmReporteCalendario_Load(object sender, EventArgs e)
        {
            limpiarCampos();//--Limpia la pantalla
            cboAnio.Text = DateTime.Now.Year.ToString();//--Por defecto el anio actual
        }

        //--Muestra las aplicaciones de todo el año y marca los días en el calendario
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (cboAnio.SelectedIndex == -1)//--No hay nada seleccionado
            {
                MessageBox.Show("Debe seleccionar el año.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            int anio = int.Parse(cboAnio.Text);//--Anio escogido
            DataTable tabla = DatosCalendario.ListarPorAnio(anio);//--Fecha, Lote, Cultivo y Aplicacion del anio

            dgvReporte.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvReporte.DataSource = tabla;//--Muestra el reporte

            if (tabla != null)
            {
                txtTotal.Text = tabla.Rows.Count.ToString();//--Cantidad de aplicaciones
            }

            //--Marcar en negrita los días que tienen aplicaciones
            List<DateTime> fechas = DatosCalendario.FechasPorAnio(anio);//--Dias que tienen aplicaciones
            calAplicaciones.RemoveAllBoldedDates();//--Quita las marcas anteriores

            //--Marca cada fecha en negrita
            foreach (DateTime fecha in fechas)
            {
                calAplicaciones.AddBoldedDate(fecha);
            }
            calAplicaciones.UpdateBoldedDates();//--Refresca el calendario

            if (fechas.Count > 0)//--Si hay aplicaciones en el anio
            {
                //--Se pone el calendario en el primer día con aplicaciones
                calAplicaciones.SetDate(fechas[0]);
            }
            else
            {
                MessageBox.Show("No hay aplicaciones programadas en ese año.",
                    "Reporte",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
            }
        }

        //--Al hacer clic en un día se muestran solo las aplicaciones de ese día
        private void calAplicaciones_DateSelected(object sender, DateRangeEventArgs e)
        {
            DataTable tabla = DatosCalendario.ListarPorFecha(e.Start);//--e.Start es el dia seleccionado

            dgvReporte.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvReporte.DataSource = tabla;//--Muestra el reporte

            if (tabla != null)
            {
                txtTotal.Text = tabla.Rows.Count.ToString();//--Cantidad de aplicaciones
            }
        }

        //--Boton limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();//--Limpia la pantalla
        }

        //--Boton salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();//--Cierra la ventana
        }

        //--Limpia la pantalla del reporte
        private void limpiarCampos()
        {
            cboAnio.SelectedIndex = -1;//--Sin seleccion
            dgvReporte.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            calAplicaciones.RemoveAllBoldedDates();
            calAplicaciones.UpdateBoldedDates();
            txtTotal.Text = "0";//--Total en cero
        }

        private void calAplicaciones_DateChanged(object sender, DateRangeEventArgs e)
        {

        }
    }
}
