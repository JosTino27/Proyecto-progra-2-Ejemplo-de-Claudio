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
    internal class DatosLotes
    {
        //--Obtiene el siguiente id disponible de la tabla
        public static int SiguienteId()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select ISNULL(MAX(id), 0) + 1 from Lotes";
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
        public static bool Guardar(Lote lot)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                // El decimal se pasa con punto porque SQL no entiende la coma
                string sql = "Insert into Lotes Values(" +
                             lot.id + ", '" +
                             lot.nombre + "', " +
                             lot.idCultivo + ", " +
                             lot.hectareaje.ToString().Replace(",", ".") + ", '" +
                             lot.fechaSiembra.ToString("yyyy-MM-dd") + "', " +
                             lot.estado + ")";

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
        public static bool Modificar(Lote lot)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Update Lotes Set " +
                             "nombre = '" + lot.nombre + "', " +
                             "idCultivo = " + lot.idCultivo + ", " +
                             "hectareaje = " + lot.hectareaje.ToString().Replace(",", ".") + ", " +
                             "fechaSiembra = '" + lot.fechaSiembra.ToString("yyyy-MM-dd") + "', " +
                             "estado = " + lot.estado + " " +
                             "Where id = " + lot.id;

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
                string sql = "Delete from Lotes Where id = " + id;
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

        // Revisa si el lote ya tiene aplicaciones en el calendario
        public static bool EstaEnUso(int id)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select COUNT(*) from Calendario where idLote = " + id;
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
        public static Lote Consultar(string nombre)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Lotes where nombre = '" + nombre + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Lote lot = new Lote();
                    lot.id = (int)dr["id"];
                    lot.nombre = (string)dr["nombre"];
                    lot.idCultivo = (int)dr["idCultivo"];
                    lot.hectareaje = (decimal)dr["hectareaje"];
                    lot.fechaSiembra = (DateTime)dr["fechaSiembra"];
                    lot.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return lot;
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

        // Lista para la tabla, con el nombre del cultivo en vez del id
        public static DataTable Listar()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select l.id as Id, l.nombre as Nombre, c.nombre as Cultivo, " +
                             "l.hectareaje as Hectareaje, CONVERT(varchar(10), l.fechaSiembra, 103) as [Fecha Siembra], " +
                             "CASE WHEN l.estado = 1 THEN 'Activo' ELSE 'Inactivo' END as Estado " +
                             "from Lotes l inner join Cultivos c on l.idCultivo = c.id";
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

        // Lotes activos de un cultivo (se usan para calendarizar)
        public static List<Lote> ListarActivosPorCultivo(int idCultivo)
        {
            List<Lote> lista = new List<Lote>();
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Lotes where estado = 1 and idCultivo = " + idCultivo;
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Recorre cada registro que devolvio la consulta
                while (dr.Read())
                {
                    Lote lot = new Lote();
                    lot.id = (int)dr["id"];
                    lot.nombre = (string)dr["nombre"];
                    lot.idCultivo = (int)dr["idCultivo"];
                    lot.hectareaje = (decimal)dr["hectareaje"];
                    lot.fechaSiembra = (DateTime)dr["fechaSiembra"];
                    lot.estado = (int)dr["estado"];
                    lista.Add(lot);//--Agrega el objeto a la lista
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
