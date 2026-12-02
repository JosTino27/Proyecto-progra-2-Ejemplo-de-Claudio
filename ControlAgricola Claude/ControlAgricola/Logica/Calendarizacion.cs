using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlAgricola.Datos;
using ControlAgricola.Objetos;

namespace ControlAgricola.Logica
{
    //--Proceso para calcular el calendario de aplicaciones de un cultivo
    //--fecha de la aplicación = fecha de siembra del lote + días después de siembra
    internal class Calendarizacion
    {
        //--Revisa que el cultivo tenga lotes y paquetes activos, devuelve el error o ""
        public static string Validar(int idCultivo)
        {
            string error = "";//--Acumula los errores encontrados

            List<Lote> lotes = DatosLotes.ListarActivosPorCultivo(idCultivo);//--Lotes activos del cultivo
            if (lotes.Count == 0)//--Sin lotes no hay que calendarizar
            {
                error = "El cultivo no tiene lotes activos. ";
            }

            List<PaqueteDetalle> detalles = DatosPaquetes.ListarDetallesActivosPorCultivo(idCultivo);//--Aplicaciones de los paquetes activos
            if (detalles.Count == 0)//--Sin paquetes no hay aplicaciones
            {
                error = error + "El cultivo no tiene paquetes de aplicaciones activos.";
            }

            return error;//--Vacio si todo esta bien
        }

        //--Borra el calendario anterior del cultivo y lo vuelve a calcular
        //--Devuelve cuántas aplicaciones se programaron
        public static int Calcular(int idCultivo)
        {
            List<Lote> lotes = DatosLotes.ListarActivosPorCultivo(idCultivo);//--Lotes activos del cultivo
            List<PaqueteDetalle> detalles = DatosPaquetes.ListarDetallesActivosPorCultivo(idCultivo);//--Aplicaciones de los paquetes activos

            DatosCalendario.BorrarPorCultivo(idCultivo);//--Borra el calendario anterior del cultivo

            int id = DatosCalendario.SiguienteId();//--Primer id libre del calendario
            int cantidad = 0;//--Cuenta las aplicaciones programadas

            //--Por cada lote se programan todas las aplicaciones de los paquetes
            foreach (Lote lote in lotes)
            {
                foreach (PaqueteDetalle detalle in detalles)
                {
                    Calendario cal = new Calendario();//--Un registro por lote y por aplicacion
                    cal.id = id;
                    cal.idLote = lote.id;
                    cal.idPaquete = detalle.idPaquete;
                    cal.idAplicacion = detalle.idAplicacion;
                    cal.diasDespuesSiembra = detalle.diasDespuesSiembra;
                    cal.fecha = lote.fechaSiembra.AddDays(detalle.diasDespuesSiembra);//--Fecha = siembra + dias despues de siembra

                    if (DatosCalendario.Guardar(cal))//--Si se guardo pasa al siguiente id
                    {
                        id++;
                        cantidad++;
                    }
                }
            }

            return cantidad;//--Total programado
        }
    }
}
