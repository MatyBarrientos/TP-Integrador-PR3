using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Datos
{
    public class DaoReporte
    {
        AccesoDatos ds = new AccesoDatos();

        public DaoReporte() { }

        public DataTable ObtenerPorcentajeAsistencia(DateTime desde, DateTime hasta)
        {
            // Consulta para obtener el porcentaje de asistencia y ausencias
            // Usamos SUM y COUNT para calcular el porcentaje de presentes y ausentes
            string consulta = @"SELECT 
                SUM(CASE WHEN ASISTENCIA_T = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS PorcentajePresentes,
                SUM(CASE WHEN ASISTENCIA_T = 0 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS PorcentajeAusentes
               FROM TURNOS
               WHERE FECHA_T BETWEEN @desde AND @hasta
                AND DNI_PAC_T is not NULL ";

            // Parametros para la consulta
            SqlParameter pDesde = new SqlParameter("@desde", SqlDbType.Date) { Value = desde.Date };
            SqlParameter pHasta = new SqlParameter("@hasta", SqlDbType.Date) { Value = hasta.Date };
            //lo pasamos a una lista y lo pasamos como un parametro en este caso un vector (por las dudas)
            List<SqlParameter> vector= new List<SqlParameter>();
            vector.Add(pDesde);
            vector.Add(pHasta);

            return ds.obtenerTablaxParametro(consulta, vector.ToArray());
        }

        public DataTable ObtenerMedicosMasTurnos(DateTime desde, DateTime hasta)
        {
            // Consulta agrupo por legajo de médico y nombre, contando los turnos
            string consulta = @"SELECT t.LEGAJO_MED_T AS Legajo, m.NOMBRE_MED + ' ' + m.APELLIDO_MED AS Medico, COUNT(*) AS Turnos
            FROM TURNOS t
            INNER JOIN MEDICOS m ON t.LEGAJO_MED_T = m.LEGAJO_MED
            WHERE t.FECHA_T BETWEEN @desde AND @hasta 
            AND m.ACTIVO_MED = 1
            AND t.DNI_PAC_T is not NULL
            GROUP BY t.LEGAJO_MED_T, m.NOMBRE_MED, m.APELLIDO_MED
            ORDER BY Turnos DESC
            ";

            SqlParameter pDesde = new SqlParameter("@desde", SqlDbType.Date) { Value = desde.Date };
            SqlParameter pHasta = new SqlParameter("@hasta", SqlDbType.Date) { Value = hasta.Date };

            return ds.obtenerTablaxParametro(consulta, pDesde, pHasta);
        }

        public DataTable ObtenerEspecialidadesMasSolicitadas(DateTime desde, DateTime hasta)
        {
            // Consulta que une las tablas Turnos, Medicos y Especialidades para contar las especialidades más solicitadas
            string consulta = @"SELECT e.NOMBRE_ESP AS Especialidad, COUNT(*) AS VecesSolicitada
                    FROM TURNOS t
                    INNER JOIN MEDICOS m ON t.LEGAJO_MED_T = m.LEGAJO_MED
                    INNER JOIN ESPECIALIDADES e ON m.ID_ESPECIALIDAD_MED = e.ID_ESPECIALIDAD_ESP
                    WHERE t.FECHA_T BETWEEN @desde AND @hasta
                    AND m.ACTIVO_MED = 1
                    AND t.DNI_PAC_T is not NULL
                    GROUP BY e.NOMBRE_ESP
                    ORDER BY VecesSolicitada DESC";


            SqlParameter pDesde = new SqlParameter("@desde", SqlDbType.Date) { Value = desde.Date };
            SqlParameter pHasta = new SqlParameter("@hasta", SqlDbType.Date) { Value = hasta.Date };

            return ds.obtenerTablaxParametro(consulta, pDesde, pHasta);
        }

        
    }
}
