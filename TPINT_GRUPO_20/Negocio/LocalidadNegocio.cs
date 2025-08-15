using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class LocalidadNegocio
    {
        private DaoLocalidad daoLoc = new DaoLocalidad();

        public DataTable getLocalidades()
        {
            DataTable dtLocalidades = daoLoc.getLocalidades();
            return dtLocalidades;
        }
    }
}
