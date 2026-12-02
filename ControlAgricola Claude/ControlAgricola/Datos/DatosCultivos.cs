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
    internal class DatosCultivos
    {
        //--Obtiene el siguiente id disponible de la tabla
        public static int SiguienteId()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select ISNULL(MAX(id), 0) + 1 from Cultivos";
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
        public static bool Guardar(Cultivo cul)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Insert into Cultivos Values(" +
                             cul.id + ", '" +
                             cul.nombre + "', '" +
                             cul.nombreCientifico + "', " +
                             cul.estado + ")";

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

        //--Actualiza el registro en la base de datos
        public static bool Modificar(Cultivo cul)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Update Cultivos Set " +
                             "nombre = '" + cul.nombre + "', " +
                             "nombreCientifico = '" + cul.nombreCientifico + "', " +
                             "estado = " + cul.estado + " " +
                             "Where id = " + cul.id;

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

        //--Elimina el registro de la base de datos
        public static bool Borrar(int id)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Delete from Cultivos Where id = " + id;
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

        // Revisa si el cultivo está en algún lote o paquete
        public static bool EstaEnUso(int id)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select (Select COUNT(*) from Lotes where idCultivo = " + id + ") + " +
                             "(Select COUNT(*) from Paquetes where idCultivo = " + id + ")";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                int cantidad = (int)comando.ExecuteScalar();//--consulta que devuelve un solo valor
                conex.Desconectar();//--Cerramos la conexion a la base de datos

                return cantidad > 0;//--true si hay registros que lo usan
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
        }
        //--Busca un registro y lo devuelve como objeto
        public static Cultivo Consultar(string nombre)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Cultivos where nombre = '" + nombre + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Cultivo cul = new Cultivo();
                    cul.id = (int)dr["id"];
                    cul.nombre = (string)dr["nombre"];
                    cul.nombreCientifico = (string)dr["nombreCientifico"];
                    cul.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return cul;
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

        //--Devuelve todos los registros para mostrarlos en la tabla
        public static DataTable Listar()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select id as Id, nombre as Nombre, nombreCientifico as [Nombre Cientifico], " +
                             "CASE WHEN estado = 1 THEN 'Activo' ELSE 'Inactivo' END as Estado " +
                             "from Cultivos";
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

        // Solo los cultivos activos, para llenar los ComboBox
        public static List<Cultivo> ListarActivos()
        {
            List<Cultivo> lista = new List<Cultivo>();
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Cultivos where estado = 1";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Recorre cada registro que devolvio la consulta
                while (dr.Read())
                {
                    Cultivo cul = new Cultivo();
                    cul.id = (int)dr["id"];
                    cul.nombre = (string)dr["nombre"];
                    cul.nombreCientifico = (string)dr["nombreCientifico"];
                    cul.estado = (int)dr["estado"];
                    lista.Add(cul);//--Agrega el objeto a la lista
                }
                conex.Desconectar();//--Cerramos la conexion a la base de datos
            }
            catch (Exception ex)//--Si ocurre un error en la base de datos
            {
                //--message box para mostrar el error
                MessageBox.Show(ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return lista;
        }
    }
}
