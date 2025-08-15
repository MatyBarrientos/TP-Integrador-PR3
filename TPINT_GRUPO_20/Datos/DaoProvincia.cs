using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DaoProvincia
    {
        AccesoDatos accesoDatos = new AccesoDatos();
        public DataTable getProvincias()
        {
            //Consulta para probar si funciona el error al cargar el ddlProvincia en el GridView al editar(Se busca un IdProvincia que no existe)
            //string consulta = " SELECT ID_PROVINCIA_PROV,NOMBRE_PROV FROM PROVINCIAS WHERE ID_PROVINCIA_PROV = 'P16'";

            string consulta = "SELECT ID_PROVINCIA_PROV,NOMBRE_PROV FROM PROVINCIAS";
            DataTable tablaProvincias = accesoDatos.obtenerTabla("Provincias", consulta);
            return tablaProvincias;
        }
    }
}