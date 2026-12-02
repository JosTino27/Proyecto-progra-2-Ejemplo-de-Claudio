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
    public partial class frmReporteAgroquimicos : Form
    {
        public frmReporteAgroquimicos()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Al abrir la ventana
        private void frmReporteAgroquimicos_Load(object sender, EventArgs e)
        {
            limpiarCampos();//--Limpia la pantalla
        }

        //--Muestra los agroquímicos que se van a gastar en el rango de fechas
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            //--Las dos fechas deben estar completas y existir
            if (!fechaValida(cboDiaInicial, cboMesInicial, cboAnioInicial) ||
                !fechaValida(cboDiaFinal, cboMesFinal, cboAnioFinal))
            {
                MessageBox.Show("Debe seleccionar una fecha inicial y una fecha final válidas.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            DateTime fechaInicial = armarFecha(cboDiaInicial, cboMesInicial, cboAnioInicial);//--Une dia, mes y anio
            DateTime fechaFinal = armarFecha(cboDiaFinal, cboMesFinal, cboAnioFinal);//--Une dia, mes y anio

            if (fechaInicial > fechaFinal)//--El rango debe estar en orden
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;
            }

            DataTable tabla = DatosCalendario.AgroquimicosPorRango(fechaInicial, fechaFinal);//--Cultivo, Agroquimico y Cantidad

            dgvReporte.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvReporte.DataSource = tabla;//--Muestra el reporte

            if (tabla != null && tabla.Rows.Count == 0)//--No hay datos en ese rango
            {
                MessageBox.Show("No hay aplicaciones programadas en ese rango de fechas.",
                    "Reporte",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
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
            cboDiaInicial.SelectedIndex = -1;//--Sin seleccion
            cboMesInicial.SelectedIndex = -1;//--Sin seleccion
            cboAnioInicial.SelectedIndex = -1;//--Sin seleccion
            cboDiaFinal.SelectedIndex = -1;//--Sin seleccion
            cboMesFinal.SelectedIndex = -1;//--Sin seleccion
            cboAnioFinal.SelectedIndex = -1;//--Sin seleccion
            dgvReporte.DataSource = null;//--Limpia la tabla antes de volver a llenarla
        }

        //--Revisa que la fecha esté completa y que el día exista en ese mes (incluye años bisiestos)
        private bool fechaValida(ComboBox dia, ComboBox mes, ComboBox anio)
        {
            if (dia.SelectedIndex == -1 || mes.SelectedIndex == -1 || anio.SelectedIndex == -1)//--La fecha debe estar completa
            {
                return false;//--No es valido
            }

            int numeroDia = int.Parse(dia.Text);//--Convierte el combo a numero
            int numeroMes = int.Parse(mes.Text);//--Convierte el combo a numero
            int numeroAnio = int.Parse(anio.Text);//--Convierte el combo a numero

            if (numeroMes == 4 || numeroMes == 6 || numeroMes == 9 || numeroMes == 11)//--Meses de 30 dias
            {
                return numeroDia <= 30;
            }

            if (numeroMes == 2)//--Febrero
            {
                if (numeroAnio % 4 == 0)//--Anio bisiesto
                {
                    return numeroDia <= 29;
                }
                return numeroDia <= 28;
            }

            return true;//--Paso la validacion
        }

        //--Convierte los tres ComboBox (día, mes y año) en un DateTime
        private DateTime armarFecha(ComboBox dia, ComboBox mes, ComboBox anio)
        {
            return new DateTime(int.Parse(anio.Text), int.Parse(mes.Text), int.Parse(dia.Text));//--Arma la fecha (anio, mes, dia)
        }
    }
}
