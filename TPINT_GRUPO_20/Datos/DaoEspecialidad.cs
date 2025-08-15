using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DaoEspecialidad
    {
        AccesoDatos accesoDatos = new AccesoDatos();

        public DataTable getEspecialidades()
        {
            string consulta = @"SELECT ID_ESPECIALIDAD_ESP, NOMBRE_ESP FROM ESPECIALIDADES";
            return accesoDatos.obtenerTabla("ESPECIALIDADES", consulta);
        }
    }
}

