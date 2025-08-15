using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class ProvinciaNegocio
    {
        private DaoProvincia daoProv = new DaoProvincia();

        public DataTable getProvincias()
        {
            DataTable dtProvincia = daoProv.getProvincias();
            return dtProvincia;
        }
    }
}
