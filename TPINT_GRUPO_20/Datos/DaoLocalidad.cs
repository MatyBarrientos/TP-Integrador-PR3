using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DaoLocalidad
    {
        AccesoDatos accesoDatos = new AccesoDatos();
        public DataTable getLocalidades()
        {
            //string consulta = "SELECT ID_LOCALIDAD_LOC,NOMBRE_LOC FROM LOCALIDADES WHERE ID_LOCALIDAD_LOC = 'L99'";
            string consulta = "SELECT ID_LOCALIDAD_LOC,NOMBRE_LOC FROM LOCALIDADES";
            DataTable tablaProvincias = accesoDatos.obtenerTabla("Localidades", consulta);
            return tablaProvincias;
        }
    }
}