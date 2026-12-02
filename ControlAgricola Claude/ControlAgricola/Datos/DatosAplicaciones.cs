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
    internal class DatosAplicaciones
    {
        //--Obtiene el siguiente id disponible de la tabla
        public static int SiguienteId()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select ISNULL(MAX(id), 0) + 1 from Aplicaciones";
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

        // Guarda los datos generales de la aplicación
        public static bool Guardar(Aplicacion apl)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Insert into Aplicaciones Values(" +
                             apl.id + ", '" +
                             apl.nombre + "', '" +
                             apl.motivo + "', " +
                             apl.estado + ")";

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

        // Guarda un agroquímico del detalle de la aplicación
        public static bool GuardarDetalle(AplicacionDetalle det)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Insert into AplicacionDetalle Values(" +
                             det.idAplicacion + ", " +
                             det.idAgroquimico + ", " +
                             det.dosisHectarea.ToString().Replace(",", ".") + ")";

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
        public static bool Modificar(Aplicacion apl)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Update Aplicaciones Set " +
                             "nombre = '" + apl.nombre + "', " +
                             "motivo = '" + apl.motivo + "', " +
                             "estado = " + apl.estado + " " +
                             "Where id = " + apl.id;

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

        // Borra todo el detalle de una aplicación (al modificar se vuelve a guardar)
        public static bool BorrarDetalles(int idAplicacion)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Delete from AplicacionDetalle Where idAplicacion = " + idAplicacion;
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                comando.ExecuteNonQuery();//--consulta que no es de seleccion
                conex.Desconectar();//--Cerramos la conexion a la base de datos
                return true;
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
                string sql = "Delete from Aplicaciones Where id = " + id;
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

        // Revisa si la aplicación está en algún paquete o en el calendario
        public static bool EstaEnUso(int id)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select (Select COUNT(*) from PaqueteDetalle where idAplicacion = " + id + ") + " +
                             "(Select COUNT(*) from Calendario where idAplicacion = " + id + ")";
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
        public static Aplicacion Consultar(string nombre)
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Aplicaciones where nombre = '" + nombre + "'";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Si encontro el registro lo pasa al objeto
                if (dr.Read())
                {
                    Aplicacion apl = new Aplicacion();
                    apl.id = (int)dr["id"];
                    apl.nombre = (string)dr["nombre"];
                    apl.motivo = (string)dr["motivo"];
                    apl.estado = (int)dr["estado"];

                    conex.Desconectar();//--Cerramos la conexion a la base de datos
                    return apl;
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

        // Devuelve los agroquímicos que componen una aplicación
        public static List<AplicacionDetalle> ConsultarDetalles(int idAplicacion)
        {
            List<AplicacionDetalle> lista = new List<AplicacionDetalle>();
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select d.*, a.nombreComercial, u.nombre as unidad " +
                             "from AplicacionDetalle d " +
                             "inner join Agroquimicos a on d.idAgroquimico = a.id " +
                             "inner join UnidadesMedida u on a.idUnidad = u.id " +
                             "where d.idAplicacion = " + idAplicacion;
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Recorre cada registro que devolvio la consulta
                while (dr.Read())
                {
                    AplicacionDetalle det = new AplicacionDetalle();
                    det.idAplicacion = (int)dr["idAplicacion"];
                    det.idAgroquimico = (int)dr["idAgroquimico"];
                    det.agroquimico = (string)dr["nombreComercial"];
                    det.dosisHectarea = (decimal)dr["dosisHectarea"];
                    det.unidad = (string)dr["unidad"];
                    lista.Add(det);//--Agrega el objeto a la lista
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

        //--Devuelve todos los registros para mostrarlos en la tabla
        public static DataTable Listar()
        {
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select a.id as Id, a.nombre as Nombre, a.motivo as Motivo, " +
                             "(Select COUNT(*) from AplicacionDetalle d where d.idAplicacion = a.id) as Agroquimicos, " +
                             "CASE WHEN a.estado = 1 THEN 'Activo' ELSE 'Inactivo' END as Estado " +
                             "from Aplicaciones a";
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

        // Solo las aplicaciones activas, para el ComboBox de paquetes
        public static List<Aplicacion> ListarActivas()
        {
            List<Aplicacion> lista = new List<Aplicacion>();
            try
            {
                //--Instancia de la clase de conexion a la base de datos
                Conexion conex = new Conexion();
                //--Comando sql para trabajar
                string sql = "Select * from Aplicaciones where estado = 1";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());//--Prepara el comando con la conexion abierta
                SqlDataReader dr = comando.ExecuteReader();//--Almacenar localmente los datos de la consulta

                //--Recorre cada registro que devolvio la consulta
                while (dr.Read())
                {
                    Aplicacion apl = new Aplicacion();
                    apl.id = (int)dr["id"];
                    apl.nombre = (string)dr["nombre"];
                    apl.motivo = (string)dr["motivo"];
                    apl.estado = (int)dr["estado"];
                    lista.Add(apl);//--Agrega el objeto a la lista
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
