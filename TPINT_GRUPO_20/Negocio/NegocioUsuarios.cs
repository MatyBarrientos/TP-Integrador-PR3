using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;

namespace Negocio
{
    public class NegocioUsuarios
    {
        public bool validarUsuario(string nombreUsuario, string contrasena)
        {
            DaoUsuarios dao = new DaoUsuarios();
            return dao.validarUsuario(nombreUsuario, contrasena);
        }

        public bool getTipoUsuario(string nombreUsuario)
        {
            DaoUsuarios dao = new DaoUsuarios();
            return dao.getTipoUsuario(nombreUsuario);
        }

        public bool ExisteUsuario(string nombreUsuario)
        {
            DaoUsuarios dao = new DaoUsuarios();
            return dao.ExisteUsuario(nombreUsuario);
        }

        public bool agregarUsuario(string nombreUsuario, string contrasena, bool admin)
        {
            DaoUsuarios dao = new DaoUsuarios();
            Usuario usuario = new Usuario();

            // formateo el ID
            int idCont = CountUsuarios() + 1;
            usuario.IdUsuario = "U" + idCont.ToString("D3");   // como nuestros usuarios son Uxxx lo paso a ese estilo
            usuario.NombreUsuario = nombreUsuario;
            usuario.Contraseña = contrasena;
            usuario.TipoUsuario = admin; // true para administrador, false para medico 

            int result = dao.agregarUsuario(usuario);
            return result > 0;
        }
        public bool cambiarPassword(string password, Usuario user)
        {
            DaoUsuarios dao = new DaoUsuarios();
            return dao.cambiarPassword(password, user);
        }

        public int CountUsuarios()
        {
            DaoUsuarios dao = new DaoUsuarios();
            return dao.CountUsuarios();
        }
        

        public Usuario GetUsuario(string nombreUsuario)
        {
            DaoUsuarios dao = new DaoUsuarios();
            return dao.GetUsuario(nombreUsuario);
        }
    }
}
