using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;
using Entidades;

namespace Vistas
{
    public partial class FormularioLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            NegocioUsuarios negocioUsuarios = new NegocioUsuarios();

            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            // validacion de usuario y contra
            bool existe = negocioUsuarios.validarUsuario(usuario, contrasena);

            if (existe)
            {
                // si es admin es true
                bool esAdmin = negocioUsuarios.getTipoUsuario(usuario);
                Usuario usuarioLogueado = negocioUsuarios.GetUsuario(usuario);

                if (esAdmin)
                {
                    Session["UsuarioAdmin"] = usuarioLogueado;
                    Response.Redirect("Index.aspx");
                }
                else
                {
                    Session["UsuarioMedico"] = usuarioLogueado;
                    Response.Redirect("MenuMedico.aspx");
                }
            }
            else
            {
                lblMensaje.Text = "Usuario o contraseña incorrectos";
            }
        }
    }
}