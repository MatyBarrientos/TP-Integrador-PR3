using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;

namespace Negocio
{
    public class NegocioPaciente
    {
        private DaoPaciente daoPaciente = new DaoPaciente();

        public DataTable getPacientes()
        {
            return daoPaciente.getPacientes();
        }
        public DataTable getActivos()
        {
            return daoPaciente.getPacientesActivos();
        }
        public DataTable getPacienteDNI(Paciente paciente)
        {
            return daoPaciente.getPacientePorDNI(paciente._dni);
        }

        public bool existeDNI(Paciente paciente)
        {
            
            return daoPaciente.existePaciente(paciente._dni);
        }
        public bool actualizarPaciente(Paciente paciente)
        { 

            return daoPaciente.ActualizarPac(paciente);

  

        }
        public bool bajaPaciente(Paciente paciente)
        {
            return daoPaciente.bajaPac(paciente);

        }
        public bool altaPaciente(Paciente paciente)
        {
            if (!existeDNI(paciente))
            {
                return daoPaciente.altaPac(paciente);
        }
            else
                return false; 
        }

        public DataTable getLocalidades()
        {
            DataTable dtLocalidades = daoPaciente.getLocalidades();
            return dtLocalidades;
        }
        public DataTable getLocalidadesPorProvincia(string idProvincia)
        {
            //VALIDAR EL ID
            DataTable dtLocalidadesPorProv = daoPaciente.getLocalidadesPorProv(idProvincia);
            return dtLocalidadesPorProv;
        }

        public DataTable getProvincias()
        {
            DataTable dtProvincia = daoPaciente.getProvincias();
            return dtProvincia;
        }
        public DataTable getNombreCompleto()
        {
            return daoPaciente.getPacienteNombreCompleto();
        }
    }
}