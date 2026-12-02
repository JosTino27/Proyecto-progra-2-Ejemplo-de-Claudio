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
    public partial class frmLotes : Form
    {
        List<Cultivo> cultivosActivos = new List<Cultivo>();//--Lista global de la ventana
        bool buscado = false;//--true cuando se busca un registro

        public frmLotes()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Llena el ComboBox solo con los cultivos activos
        private void frmLotes_Load(object sender, EventArgs e)
        {
            cultivosActivos = DatosCultivos.ListarActivos();//--Solo los registros con estado activo
            cboCultivo.Items.Clear();//--Limpia el combo

            //--Agrega cada nombre al combo
            foreach (Cultivo cultivo in cultivosActivos)
            {
                cboCultivo.Items.Add(cultivo.nombre);
            }

            limpiarCampos();//--Deja los campos listos para un nuevo registro
            cargarTabla();//--Refresca la tabla
        }

        //--Llena la tabla con los registros de la base de datos
        private void cargarTabla()
        {
            dgvLotes.DataSource = null;//--Limpia la tabla antes de volver a llenarla
            dgvLotes.DataSource = DatosLotes.Listar();//--Toma la lista como esta en DB y la muestra
        }

        //--Limpia la pantalla para un registro nuevo
        private void limpiarCampos()
        {
            txtId.Text = DatosLotes.SiguienteId().ToString();//--Muestra el siguiente id disponible
            txtNombre.Clear();//--Limpia el campo
            txtHectareaje.Clear();//--Limpia el campo
            txtBusqueda.Clear();//--Limpia el campo
            cboCultivo.SelectedIndex = -1;//--Sin seleccion
            cboDia.SelectedIndex = -1;//--Sin seleccion
            cboMes.SelectedIndex = -1;//--Sin seleccion
            cboAnio.SelectedIndex = -1;//--Sin seleccion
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
            if (cboCultivo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                error += " --Cultivo-- ";
            }
            if (txtHectareaje.Text.Equals(""))//--Campo vacio
            {
                error += " --Hectareaje-- ";
            }
            if (!fechaValida(cboDia, cboMes, cboAnio))
            {
                error += " --Fecha de siembra-- ";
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

        //--Muestra un mensaje de aviso, para no repetir el MessageBox en cada validación
        private void mostrarAviso(string mensaje)
        {
            MessageBox.Show(mensaje,
                "Aviso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
        }

        //--Pasa los datos de la pantalla a un objeto
        private Lote armarLote()
        {
            Lote lote = new Lote();//--Objeto donde se pasan los datos de la pantalla
            lote.id = int.Parse(txtId.Text);//--Convierte el id a numero
            lote.nombre = txtNombre.Text;
            lote.idCultivo = cultivosActivos[cboCultivo.SelectedIndex].id;//--El combo tiene la misma posicion que la lista
            lote.hectareaje = decimal.Parse(txtHectareaje.Text);//--Convierte el texto a decimal
            lote.fechaSiembra = armarFecha(cboDia, cboMes, cboAnio);//--Une dia, mes y anio

            if (cboEstado.Text.Equals("Activo"))
            {
                lote.estado = 1;//--1 = Activo
            }
            else
            {
                lote.estado = 0;//--0 = Inactivo
            }

            return lote;
        }

        //--Guarda un registro nuevo
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string error = validarCampos();//--Revisa los campos obligatorios

            if (buscado == true)//--Si ya se busco, el registro ya existe
            {
                mostrarAviso("Este lote ya existe, use el botón Modificar.");
            }
            else if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
            }
            else if (!esDecimal(txtHectareaje.Text))//--Valida que sea numero
            {
                mostrarAviso("El hectareaje debe ser un número (use coma para los decimales).");
            }
            else if (DatosLotes.Consultar(txtNombre.Text) != null)//--No se permiten registros repetidos
            {
                mostrarAviso("Ya existe un lote con ese nombre.");
            }
            else
            {
                Lote lote = armarLote();//--Arma el objeto con los datos digitados

                if (lote.hectareaje <= 0)//--No puede ser cero ni negativo
                {
                    mostrarAviso("El hectareaje debe ser mayor a cero.");
                }
                else if (DatosLotes.Guardar(lote))//--Guarda en la base de datos
                {
                    MessageBox.Show("Lote agregado correctamente.",
                        "Lotes",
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
                mostrarAviso("Debe ingresar el nombre del lote para buscar.");
                return;
            }

            Lote existe = DatosLotes.Consultar(txtBusqueda.Text);//--Busca por el texto digitado

            if (existe == null)//--No se encontro el registro
            {
                mostrarAviso("No se encontró un lote con ese nombre.");
                return;
            }

            //--Pasa los datos del objeto a la pantalla
            txtId.Text = existe.id.ToString();
            txtNombre.Text = existe.nombre;
            txtHectareaje.Text = existe.hectareaje.ToString();

            //--Buscar en qué posición del combo está el cultivo del lote
            cboCultivo.SelectedIndex = -1;//--Sin seleccion
            //--Busca la posicion del registro dentro del combo
            for (int i = 0; i < cultivosActivos.Count; i++)
            {
                if (cultivosActivos[i].id == existe.idCultivo)
                {
                    cboCultivo.SelectedIndex = i;//--Lo selecciona en el combo
                }
            }

            cboDia.SelectedIndex = existe.fechaSiembra.Day - 1;//--El combo empieza en 0
            cboMes.SelectedIndex = existe.fechaSiembra.Month - 1;//--El combo empieza en 0
            cboAnio.Text = existe.fechaSiembra.Year.ToString();//--Selecciona el anio

            if (existe.estado == 1)//--Muestra el estado en el combo
            {
                cboEstado.Text = "Activo";
            }
            else
            {
                cboEstado.Text = "Inactivo";
            }

            buscado = true;//--Se marca que hay un registro cargado

            if (cboCultivo.SelectedIndex == -1)//--No hay nada seleccionado
            {
                mostrarAviso("El cultivo de este lote está inactivo, seleccione otro cultivo si lo va a modificar.");
            }
            if (cboAnio.SelectedIndex == -1)//--No hay nada seleccionado
            {
                mostrarAviso("El año de siembra (" + existe.fechaSiembra.Year + ") no está en la lista, seleccione el año si lo va a modificar.");
            }
        }

        //--Modifica el registro buscado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (buscado == false)//--Primero hay que buscar el registro
            {
                mostrarAviso("Debe buscar un lote para modificar.");
                return;
            }

            string error = validarCampos();//--Revisa los campos obligatorios

            if (!error.Equals(""))//--Si hay campos vacios
            {
                mostrarAviso("Debe completar los campos de: " + error);
                return;
            }
            if (!esDecimal(txtHectareaje.Text))//--Valida que sea numero
            {
                mostrarAviso("El hectareaje debe ser un número (use coma para los decimales).");
                return;
            }

            Lote otroLote = DatosLotes.Consultar(txtNombre.Text);//--Busca si ya existe otro con ese dato

            if (otroLote != null && otroLote.id != int.Parse(txtId.Text))//--Ese dato pertenece a otro registro
            {
                mostrarAviso("Ya existe otro lote con ese nombre.");
            }
            else
            {
                Lote lote = armarLote();//--Arma el objeto con los datos digitados

                if (lote.hectareaje <= 0)//--No puede ser cero ni negativo
                {
                    mostrarAviso("El hectareaje debe ser mayor a cero.");
                }
                else if (DatosLotes.Modificar(lote))//--Actualiza en la base de datos
                {
                    MessageBox.Show("Lote modificado correctamente. Si cambió la fecha de siembra vuelva a calcular el calendario.",
                        "Lotes",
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
                mostrarAviso("Debe buscar un lote para eliminar.");
                return;
            }

            if (DatosLotes.EstaEnUso(int.Parse(txtId.Text)))//--No se puede borrar si otro registro lo usa
            {
                mostrarAviso("No se puede eliminar porque el lote ya tiene aplicaciones en el calendario. Cámbielo a Inactivo.");
                return;
            }

            //--Pide confirmacion antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea eliminar el lote " + txtNombre.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)//--Si confirmo la eliminacion
            {
                if (DatosLotes.Borrar(int.Parse(txtId.Text)))//--Elimina de la base de datos
                {
                    MessageBox.Show("Lote eliminado correctamente.",
                        "Lotes",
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
