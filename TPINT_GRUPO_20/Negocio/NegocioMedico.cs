using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;

namespace Negocio
{
    public class NegocioMedico
    {
        DaoMedico daoMedico = new DaoMedico();
        DaoUsuarios daoUsuarios = new DaoUsuarios();

        public DataTable getMedicos()
        {
            return daoMedico.getMedicos();
        }
        public DataTable getActivos()
        {
            return daoMedico.getMedicosActivos();
        }
        public DataTable getMedicosPorEspecialidad(string especialidad)
        {
            return daoMedico.getMedicoPorEspecialidad(especialidad);
        }
        //Isa
        public bool altaMedico(Medico medico)
        {

                medico.IdUser = daoUsuarios.ObtenerUltimoIDuser();
                return daoMedico.altaMedico(medico);
        }


        public string obtenerLegajoMedico()
        {  
            int idCont = daoMedico.CountMedicos() + 1;
            string ultimoLegajo = "M" + idCont.ToString("D3");   // como nuestros usuarios son Uxxx lo paso a ese estilo
            
            return ultimoLegajo;
        }

        public int CountMedico()
        {
            return daoMedico.CountMedicos();
        }
        public DataTable getMedicoPorLegajo(string legajo)
        {
            return daoMedico.getMedicoPorLegajo(legajo);
        }
        public bool getMedicoPorDNI(string DNI)
        {
            return daoMedico.existeMedicoDNI(DNI);
        }

        public void eliminarMedico(string legajo)
        {
            daoMedico.eliminarMedico(legajo);
        }
        public bool actualizarMedico(Medico medico)
        {
            return daoMedico.modificarMedico(medico);

        }

        public void agregarMedico(Medico medico)
        {
            daoMedico.agregarMedico(medico);
        }
        public void modificarMedico(Medico medico)
        {
            daoMedico.modificarMedico(medico);
        }

        public DataTable getLocalidades()
        {
            DataTable dtLocalidades = daoMedico.getLocalidades();
            return dtLocalidades;
        }
        public DataTable getLocalidadesPorProvincia(string idProvincia)
        {
            //VALIDAR EL ID
            DataTable dtLocalidadesPorProv = daoMedico.getLocalidadesPorProv(idProvincia);
            return dtLocalidadesPorProv;
        }

        public DataTable getProvincias()
        {
            DataTable dtProvincia = daoMedico.getProvincias();
            return dtProvincia;
        }
        public void CambiarEstado(string idMedico)
        {
            // Este método debería ejecutar un UPDATE para cambiar el estado
            // Ejemplo: si está en 1 lo pone en 0, y si está en 0 lo pone en 1
            daoMedico.CambiarEstadoEnBD(idMedico);
        }

        public bool AgregarDiayHorarioAtencion(string legajo, TimeSpan hInicio, TimeSpan hFin, int []dia)
        {
            int filasafectadas = daoMedico.altaDiasAtencion(legajo, hInicio, hFin, dia);
            if(filasafectadas > 0 ) return true;
            else return false;
        }
    }
}
