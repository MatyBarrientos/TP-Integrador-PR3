using System;

namespace Entidades
{
    public class Medico
    {
        public Medico() { }
        //hay que definir otro constructor para cuando tengamos que agregar otro medico dentro de la bdd
        public Medico(string iduser)
        {
            IdUser = iduser;
        }
        public Medico(string dni, string nombre, string apellido, string sexo, DateTime fechaNac, string nacionalidad, string direccion, string telefono, string idLocalidad, string mail)
        {
            this.Dni = dni;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Sexo = sexo;
            this.Nacionalidad = nacionalidad;
            this.FechaNacimiento = fechaNac;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.IdLocalidad = idLocalidad;
            this.Mail = mail;
        }
        public Medico(string leg, string dni, string nombre, string apellido, string sexo, DateTime fechaNac, string nacionalidad, string direccion, string telefono, string idLocalidad, string mail, string idEspecialidad)
        {
            Legajo = leg;
            Dni = dni;
            Nombre = nombre;
            Apellido = apellido;
            Sexo = sexo;
            FechaNacimiento = fechaNac;
            Nacionalidad = nacionalidad;
            Direccion = direccion;
            Telefono = telefono;
            IdLocalidad = idLocalidad;
            Mail = mail;
            IdEspecialidad = idEspecialidad;
            //IdUser = idUser;
        }

        public string Legajo { get; set; }
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Sexo { get; set; }
        public string Nacionalidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; }
        public string IdLocalidad { get; set; }
        public string Telefono { get; set; }
        public string Mail { get; set; }
        public string IdEspecialidad { get; set; }
        public bool Activo { get; set; }
        public string IdUser { get; set; }
    }
}
