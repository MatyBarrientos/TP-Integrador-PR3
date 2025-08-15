using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Negocio
{
    public class NegocioTurno
    {

        private DaoTurno daoTurno = new DaoTurno();

        public DataTable getTurnos()
        {
            return daoTurno.getTurnos();
        }

        public DataTable getDiasDisponible(string LegajoMed)
        {

            return daoTurno.getDiasDisponible2(LegajoMed);
        }

        public DataTable getTurnosApellido(string apellido)
        {
            return daoTurno.getTurnosPaciente(apellido);
        }

        public bool AltaTurno(Turno turno)
        {
            int FilasInsertadas = daoTurno.AltaTurno(turno);

            if (FilasInsertadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public DataTable getTurnosDNI(string dni)
        {
            return daoTurno.getTurnoDni(dni);
        }

        public void ActualizarObservacion(string idTurno, string observacion)
        {

            // La conversión fue exitosa, ahora llama a la capa de datos
            daoTurno.ActualizarObservacion(idTurno, observacion);

        }

        public void CambiarEstado(string idTurno)
        {
            // Este método debería ejecutar un UPDATE para cambiar el estado de turno
            // Ejemplo: si está en 1 lo pone en 0, y si está en 0 lo pone en 1
            daoTurno.CambiarEstadoEnBD(idTurno);
        }

        public string[] getHorariosDisponibles(string LegajoMed, DateTime fecha)
        {
            return daoTurno.getHorariosDisponibles(LegajoMed, fecha);
        }
        public DataTable getHorariosDisponibles2(string LegajoMed, DateTime fecha)
        {
            return daoTurno.getHorariosDisponibles2(LegajoMed, fecha);
        }


        ////ISA
        //public void generarTurnosAgosto(DateTime fechaInicio, DateTime FechaFin)
        //{
        //    int numeroDiaSemana;
        //    while (fechaInicio <= FechaFin)
        //    {
        //        numeroDiaSemana = ObtenerNumeroDiaSemana(fechaInicio);
        //        daoTurno.crearTurnos(fechaInicio, numeroDiaSemana);

        //        fechaInicio = fechaInicio.AddDays(1);
        //    }

        //    //DateTime fechaActual = DateTime.Today;
        //    //fechaActual = fechaActual.AddDays(1);
        //    //lblHorarios.Text += "  " + fechaActual.ToShortDateString() + " " + (int)fechaActual.DayOfWeek;
        //}

        public void generarTurnosAgosto(DateTime fechaInicio, DateTime FechaFin)
        {
            DaoMedico dao = new DaoMedico();
            DataTable medicos = dao.getMedicosActivos(); // Debe devolver LEGAJO_MED de cada médico activo

            foreach (DataRow medico in medicos.Rows)
            {
                string legajo = medico["LEGAJO_MED"].ToString();
                DateTime fecha = fechaInicio;

                while (fecha <= FechaFin)
                {
                    int numeroDiaSemana = (int)fecha.DayOfWeek;
                    daoTurno.crearTurnosPorMedico(legajo, fecha, numeroDiaSemana);
                    fecha = fecha.AddDays(1);
                }
            }
        }
        private int ObtenerNumeroDiaSemana(DateTime fecha)
        {
            return (int)fecha.DayOfWeek;
        }
        //public bool asignarTurno(string idTurno, string dniPaciente)
        //{
        //    int FilasInsertadas = daoTurno.asignarTurno(idTurno, dniPaciente);

        //    if (FilasInsertadas == 1)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }

        //}

        public bool asignarTurno(string idTurno, string dniPaciente, string observacion)
        {
            int FilasInsertadas = daoTurno.asignarTurno(idTurno, dniPaciente, observacion);

            if (FilasInsertadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
