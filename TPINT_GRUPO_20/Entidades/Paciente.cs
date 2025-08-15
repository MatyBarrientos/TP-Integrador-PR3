using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Paciente
    {
        public Paciente()
        {

        }
        public Paciente(string dni)
        {
            _dni = dni;
        }

        public Paciente(string dni, string nombre, string apellido, string sexo, DateTime FeNac, string nac, string dire, string tel,/*string prov,*/string loc, string mail/*,bool estado*/)
        {
            _dni = dni;
            _nombre = nombre;
            _apellido = apellido;
            _sexo = sexo;
            _fechaNacimineto = FeNac;
            _nacionalidad = nac;
            _direccion = dire;
            _telefono = tel;
            //_idProvincia = prov;
            _idLocalidad = loc;
            _mail = mail;
            //_estado = estado;
        }

        public string _dni { get; set; }
        public string _nombre { get; set; }
        public string _apellido { get; set; }
        public string _sexo { get; set; }
        public DateTime _fechaNacimineto { get; set; }
        public string _nacionalidad { get; set; }
        public string _direccion { get; set; }
        public string _telefono { get; set; }
        //public string _idProvincia { get; set; }
        public string _idLocalidad { get; set; }
        public string _mail { get; set; }
        public bool _estado { get; set; }

    }
}
