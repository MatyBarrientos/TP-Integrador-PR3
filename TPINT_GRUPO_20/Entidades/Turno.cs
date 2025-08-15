using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Turno
    {
        public string IdTurno { get; set; }
        public string DniPaciente { get; set; }
        public string IdEspecialidad { get; set; }
        public string LegajoMed { get; set; }
        public string Fecha { get; set; }
        public string Hora { get; set; }
        public bool Asistencia { get; set; }
        public string Observacion { get; set; }
        //
        public DateTime Fecha2 { get; set; }
        public TimeSpan Hora2 { get; set; }

        public Turno(string dniPaciente, string idEspecialidad, string legajoMed, string fecha, string hora, bool asistencia, string observacion)
        {
  
            this.DniPaciente = dniPaciente;
            this.IdEspecialidad = idEspecialidad;
            this.LegajoMed = legajoMed;
            this.Fecha = fecha;
            this.Hora = hora;
            this.Asistencia = asistencia;
            this.Observacion = observacion;
        }
        public Turno() { }

    }
}
