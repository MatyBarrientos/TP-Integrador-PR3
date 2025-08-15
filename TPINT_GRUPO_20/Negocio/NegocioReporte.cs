using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;


namespace Negocio
{
    public class NegocioReporte
    {
        DaoReporte reportesDao = new DaoReporte();

        public DataTable ObtenerPorcentajeAsistencia(DateTime desde, DateTime hasta)
        {
            DataTable dt = reportesDao.ObtenerPorcentajeAsistencia(desde, hasta);
            return dt;
        }

        public DataTable ObtenerMedicosMasTurnos(DateTime desde, DateTime hasta)
        {
            DataTable dt = reportesDao.ObtenerMedicosMasTurnos(desde, hasta);
            return dt;
        }

        public DataTable ObtenerEspecialidadesMasSolicitadas(DateTime desde, DateTime hasta)
        {
            DataTable dt = reportesDao.ObtenerEspecialidadesMasSolicitadas(desde, hasta);
            return dt;
        }
    }
}
