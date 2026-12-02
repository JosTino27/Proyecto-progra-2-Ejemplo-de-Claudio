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
    internal class DatosAgroquimicos
    {
        //--Obtiene el siguiente id disponible de la tabla
        public static int SiguienteId()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select ISNULL(MAX(id), 0) + 1 from Agroquimicos";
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
        public static bool Guardar(Agroquimico agr)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Insert into Agroquimicos Values(" +
                agr.id + ", '" +
                agr.nombreComercial + "', '" +
                agr.reactivo + "', " +
                agr.idTipo + ", " +
                agr.dosisHectarea.ToString().Replace(",", ".") + ", " +
                agr.idUnidad + ", " +
                agr.estado + ")";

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
        public static bool Modificar(Agroquimico agr)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Update Agroquimicos Set " +
                "nombreComercial = '" + agr.nombreComercial + "', " +
                "reactivo = '" + agr.reactivo + "', " +
                "idTipo = " + agr.idTipo + ", " +
                "dosisHectarea = " + agr.dosisHectarea.ToString().Replace(",", ".") + ", " +
                "idUnidad = " + agr.idUnidad + ", " +
                "estado = " + agr.estado + " " +
                "Where id = " + agr.id;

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
                string sql = "Delete from Agroquimicos Where id = " + id;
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

        // Revisa si el agroquímico está en alguna aplicación
        public static bool EstaEnUso(int id)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select COUNT(*) from AplicacionDetalle where idAgroquimico = " + id;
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
        public static Agroquimico Consultar(string nombreComercial)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Agroquimicos where nombreComercial = '" + nombreComercial + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Agroquimico agr = new Agroquimico();
                    agr.id = (int)dr["id"];
                    agr.nombreComercial = (string)dr["nombreComercial"];
                    agr.reactivo = (string)dr["reactivo"];
                    agr.idTipo = (int)dr["idTipo"];
                    agr.dosisHectarea = (decimal)dr["dosisHectarea"];
                    agr.idUnidad = (int)dr["idUnidad"];
                    agr.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return agr;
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

        // Lista para la tabla, con el tipo, la unidad y el estado en palabras
        public static DataTable Listar()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select a.id as Id, a.nombreComercial as [Nombre Comercial], a.reactivo as Reactivo, " +
                             "t.nombre as Tipo, a.dosisHectarea as [Dosis x Ha], u.nombre as Unidad, " +
                             "CASE WHEN a.estado = 1 THEN 'Activo' ELSE 'Inactivo' END as Estado " +
                             "from Agroquimicos a " +
                             "inner join TiposAgroquimico t on a.idTipo = t.id " +
                             "inner join UnidadesMedida u on a.idUnidad = u.id";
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

        // Solo los agroquímicos activos, con el nombre de la unidad, para el ComboBox
        public static List<Agroquimico> ListarActivos()
        {
            List<Agroquimico> lista = new List<Agroquimico>();
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select a.*, u.nombre as unidad from Agroquimicos a " +
                             "inner join UnidadesMedida u on a.idUnidad = u.id " +
                             "where a.estado = 1";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Recorre cada registro que devolvio la consulta
                while (dr.Read())
                {
                    Agroquimico agr = new Agroquimico();
                    agr.id = (int)dr["id"];
                    agr.nombreComercial = (string)dr["nombreComercial"];
                    agr.reactivo = (string)dr["reactivo"];
                    agr.idTipo = (int)dr["idTipo"];
                    agr.dosisHectarea = (decimal)dr["dosisHectarea"];
                    agr.idUnidad = (int)dr["idUnidad"];
                    agr.unidad = (string)dr["unidad"];
                    agr.estado = (int)dr["estado"];
                    lista.Add(agr);//--Agrega el objeto a la lista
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
