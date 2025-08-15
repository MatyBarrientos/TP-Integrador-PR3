using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class NegocioEspecialidad
    {
        DaoEspecialidad dao = new DaoEspecialidad();

        public DataTable getEspecialidades()
        {
            return dao.getEspecialidades();
        }
    }
}
