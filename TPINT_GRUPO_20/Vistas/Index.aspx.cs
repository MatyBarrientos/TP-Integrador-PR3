using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class InicioAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Usuario usuario = null;

                if (Session["UsuarioAdmin"] != null)
                {
                    usuario = Session["UsuarioAdmin"] as Usuario;
                }     
                else
                {
                    Response.Redirect("Login.aspx");
                }
 
                lblNombreUsuario.Text = usuario.NombreUsuario;
            }
        }

        protected void imgBtnMedicos_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("ABMLMedicos.aspx");
        }

        protected void imgBtnPacientes_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("ABMLPacientes.aspx");
        }

        protected void imgBtnTurnos_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Turnos.aspx");
        }

        protected void imgBtnReportes_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Reportes.aspx");
        }

        protected void imgBtnAltaMed_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("AltaMedicos.aspx");
        }

        protected void imgBtnAltaPac_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("AltaPacientes.aspx");
        }
        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
           
        }
    }
}