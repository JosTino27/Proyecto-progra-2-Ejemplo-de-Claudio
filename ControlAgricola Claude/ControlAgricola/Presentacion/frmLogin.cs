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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();//--Carga los controles del diseño
        }

        //--Al abrir la ventana
        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        //--Valida los campos e inicia sesión si el usuario existe y está activo
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string error = "";//--Acumula los campos que faltan

            //--Validar usuario
            if (txtUsuario.Text.Equals(""))//--Campo vacio
            {
                error += " --Usuario-- ";
            }
            //--Validar clave
            if (txtClave.Text.Equals(""))//--Campo vacio
            {
                error += " --Clave-- ";
            }

            //--Si hay campos vacios
            if (!error.Equals(""))
            {
                MessageBox.Show("Debe completar los campos de: " + error,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            else
            {
                //--Comprobar usuario y clave en la base de datos
                Usuario usuario = DatosUsuarios.Login(txtUsuario.Text, txtClave.Text);

                if (usuario == null)//--No existe o la clave no coincide
                {
                    MessageBox.Show("Usuario o clave incorrectos.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                }
                else if (usuario.estado == 0)//--Usuario inactivo no puede entrar
                {
                    MessageBox.Show("El usuario está inactivo, no puede ingresar.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                }
                else
                {
                    DatosUsuarios.usuarioActual = usuario;//--Guarda quien inicio sesion
                    frmPrincipal menu = new frmPrincipal();
                    menu.ShowDialog();//--Abre el menu principal
                    txtClave.Text = "";//--Al cerrar sesion borra la clave
                }
            }
        }

        //--Boton salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();//--Cierra toda la aplicacion
        }
    }
}
