using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControlAgricola.Objetos;
using System.Data;

namespace ControlAgricola.Datos
{
    internal class DatosUsuarios
    {
        // Usuario que inició sesión (se usa en el menú principal)
        public static Usuario usuarioActual;

        //--Obtiene el siguiente id disponible de la tabla
        public static int SiguienteId()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select ISNULL(MAX(id), 0) + 1 from Usuarios";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                int siguiente = (int)comando.ExecuteScalar();//--consulta que devuelve un solo valor
                conex.Desconectar();//--Cerramos la conexion a la base de datos
                return siguiente;
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
        }

        //--Inserta el registro en la base de datos
        public static bool Guardar(Usuario usr)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Insert into Usuarios Values(" +
                             usr.id + ", '" +
                             usr.identificacion + "', '" +
                             usr.nombreCompleto + "', '" +
                             usr.nomUsuario + "', '" +
                             usr.clave + "', " +
                             usr.idRol + ", " +
                             usr.estado + ")";

                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                int cantidad = comando.ExecuteNonQuery();//--consulta que no es de seleccion
                conex.Desconectar();//--Cerramos la conexion a la base de datos

                if (cantidad == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        //--Actualiza el registro en la base de datos
        public static bool Modificar(Usuario usr)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Update Usuarios Set " +
                             "nombreCompleto = '" + usr.nombreCompleto + "', " +
                             "nomUsuario = '" + usr.nomUsuario + "', " +
                             "clave = '" + usr.clave + "', " +
                             "idRol = " + usr.idRol + ", " +
                             "estado = " + usr.estado + " " +
                             "Where id = " + usr.id;

                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                int cantidad = comando.ExecuteNonQuery();//--consulta que no es de seleccion
                conex.Desconectar();//--Cerramos la conexion a la base de datos

                if (cantidad == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        //--Elimina el registro de la base de datos
        public static bool Borrar(int id)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Delete from Usuarios Where id = " + id;
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                int cantidad = comando.ExecuteNonQuery();//--consulta que no es de seleccion
                conex.Desconectar();//--Cerramos la conexion a la base de datos

                return cantidad == 1;//--true si se afecto un registro
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        // Busca un usuario por identificación
        public static Usuario Consultar(string identificacion)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Usuarios where identificacion = '" + identificacion + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Usuario usr = new Usuario();
                    usr.id = (int)dr["id"];
                    usr.identificacion = (string)dr["identificacion"];
                    usr.nombreCompleto = (string)dr["nombreCompleto"];
                    usr.nomUsuario = (string)dr["nomUsuario"];
                    usr.clave = (string)dr["clave"];
                    usr.idRol = (int)dr["idRol"];
                    usr.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return usr;
                }
                else
                {
                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return null;
                }
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        // Busca un usuario por nombre de usuario (para que no se repita)
        public static Usuario ConsultarNomUsuario(string nomUsuario)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Usuarios where nomUsuario = '" + nomUsuario + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Usuario usr = new Usuario();
                    usr.id = (int)dr["id"];
                    usr.identificacion = (string)dr["identificacion"];
                    usr.nombreCompleto = (string)dr["nombreCompleto"];
                    usr.nomUsuario = (string)dr["nomUsuario"];
                    usr.clave = (string)dr["clave"];
                    usr.idRol = (int)dr["idRol"];
                    usr.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return usr;
                }
                else
                {
                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return null;
                }
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        // Busca el usuario que coincida con el nombre de usuario y la clave (para el login)
        public static Usuario Login(string nomUsuario, string clave)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Usuarios where nomUsuario = '" + nomUsuario + "' " +
                             "and clave = '" + clave + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Usuario usr = new Usuario();
                    usr.id = (int)dr["id"];
                    usr.identificacion = (string)dr["identificacion"];
                    usr.nombreCompleto = (string)dr["nombreCompleto"];
                    usr.nomUsuario = (string)dr["nomUsuario"];
                    usr.clave = (string)dr["clave"];
                    usr.idRol = (int)dr["idRol"];
                    usr.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return usr;
                }
                else
                {
                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return null;
                }
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        // Lista para la tabla, con el tipo de usuario y el estado en palabras
        public static DataTable Listar()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select u.id as Id, u.identificacion as Identificacion, " +
                             "u.nombreCompleto as Nombre, u.nomUsuario as Usuario, r.nombre as Tipo, " +
                             "CASE WHEN u.estado = 1 THEN 'Activo' ELSE 'Inactivo' END as Estado " +
                             "from Usuarios u inner join Roles r on u.idRol = r.id";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta
                DataTable tabla = new DataTable();//--Tabla donde se cargan los datos
                tabla.Load(dr);//--Cargado en una tabla los datos de la consulta sql
                conex.Desconectar();//--Cerramos la conexion a la base de datos
                return tabla;
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }
    }
}
