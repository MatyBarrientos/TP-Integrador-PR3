using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class MenuMedico : System.Web.UI.Page
    {
        private NegocioTurno negocioturno = new NegocioTurno();
        private NegocioMedico NegocioMedico=new NegocioMedico();
        private NegocioPaciente NegocioPaciente = new NegocioPaciente();

        //Al igual que con el Page_Load del Usuario Administrador, le cambie al del usuario medico
        //-Brunillo

        //-------------------------------

        //PARA USO DE TESTING:

        //USUARIO MEDICO: jrodrig
        //PASSWORD: pass456

        //-------------------------------
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            if (!IsPostBack)
            {
                Usuario usuario = null;

                if (Session["UsuarioMedico"] != null)
                {
                    usuario = Session["UsuarioMedico"] as Usuario;
                }
                else
                {
                    Response.Redirect("Login.aspx");
                }

                lblNombreUsuario.Text = usuario.NombreUsuario;
                cargarGvTurnos();
            }
        }

        //Creamos el boton de cerrar sesion para que sea mas intuitivo
        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session["UsuarioMedico"] = null; //no olivdade de vaciar o anular la session (por las moscas)

            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");


        }

        private void cargarGvTurnos()
        {
            gvTurnos.Visible = true;
            gvTurnos.DataSource = negocioturno.getTurnos();
            gvTurnos.DataBind();
        }
        protected void gvTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            cargarGvTurnos();
        }
        protected void gvTurnos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            lblMjs.Visible = false;

            if (e.CommandName == "asistencia")
            {
                //bueno,barato y bonito. buen uso del CommandArgument

                string idTurno = Convert.ToString(e.CommandArgument);
                negocioturno.CambiarEstado(idTurno);
                cargarGvTurnos();
            }
            else if (e.CommandName == "guardarObservacion")
            {
                GridViewRow fila = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                TextBox txtObs = (TextBox)fila.FindControl("txtObservacion");

                if (txtObs != null)
                {
                    string nuevaObservacion = txtObs.Text;
                    string idTurno = e.CommandArgument.ToString();

                    try
                    {
                        negocioturno.ActualizarObservacion(idTurno, nuevaObservacion);
                        cargarGvTurnos();
                        lblMjs.Visible = true;
                        lblMjs.Text = "Observación actualizada con éxito.";
                    }
                    catch (ArgumentException ex)
                    {
                        lblMjs.Text = "Error en la actualización: " + ex.Message;
                    }
                    catch (Exception ex)
                    {
                        lblMjs.Text = "Error inesperado: " + ex.Message;
                    }
                }
            }
        }
        protected void gvTurnos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool asistencia = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "ASISTENCIA_T"));

                // Cambia el fondo de la fila
                if (asistencia)
                {
                    e.Row.BackColor = System.Drawing.Color.LightGreen; // Verde claro
                }
                else
                {
                    e.Row.BackColor = System.Drawing.Color.LightCoral; // Rojo claro
                }

                // Recorre las celdas y les pone color de texto negro, excepto al botón
                foreach (TableCell cell in e.Row.Cells)
                {
                    foreach (Control control in cell.Controls)
                    {
                        if (control is LinkButton btn && btn.ID == "btnAsistencia")
                        {
                            btn.ForeColor = System.Drawing.Color.Black; // El botón queda negro
                        }
                    }

                    // Cambia el color del texto (de todo lo demás) a negro
                    cell.ForeColor = System.Drawing.Color.Black;
                }
            }
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            vistaGV();
            cargarGvTurnos();
            txtDNI.Text = string.Empty;
            lblMjs.Text = string.Empty;
            lblMjs.Visible = false;
        }

        protected void btnApellido_Click(object sender, EventArgs e)
        {
            vistaGV();
            Page.Validate();
            if (!Page.IsValid)
                return;

            string DNI = txtDNI.Text;
            gvTurnos.DataSource = negocioturno.getTurnosDNI(DNI);
            gvTurnos.DataBind();
            if (gvTurnos.Rows.Count == 0)
            {
                lblMjs.Visible = true;
                lblMjs.Text = "No hay resultados para ' <strong>"+DNI+"</strong> '"; //es una etiqueta equivalente a un bold o negrita
            }
        }

        protected void btnCambioPassword_Click(object sender, EventArgs e)
        {
            vistaCambioPassword();
        }


        public void vistaGV()
        {
            lblMjs.Text=string.Empty;
            lblMjs.Visible = false;
            //Oculto los lbl
            lblPassword.Visible = false;
            lblRePassword.Visible = false;

            //Oculto los txtbox
            txtbPassword.Text = string.Empty;
            txtbPassword.Visible = false;
            txtbRePassword.Text = string.Empty;
            txtbRePassword.Visible = false;

            //oculto los validadores
            rfvPassword.Visible = false;
            rfvRePassword.Visible=false;
            vs2.Visible = false;

            //Por las dudas muestro el gv y los rfv
            gvTurnos.Visible = true;
            rfvApellido.Visible = true;
            vs1.Visible = true;

            //muestro el boton aca el del cambio

            btnCambioPassword.Visible = true;
            btnConfirmar.Visible = false;


        }
        public void vistaCambioPassword()
        {
            //oculto el gv y el mjs para las busquedas
            gvTurnos.Visible = false;
            lblMjs.Text=string.Empty;
            lblMjs.Visible=false;

            //btn oculto
            btnCambioPassword.Visible = false;

            //oculto los validadores del apellido
            rfvApellido.Visible = false;
            vs1.Visible = false;

            //muestro validadores del cambio de password (están oculto por defecto)
            rfvPassword.Visible = true;
            rfvRePassword.Visible = true;
            cvPasswords.Visible = true;
            vs2.Visible = true;

            btnConfirmar.Visible = true;

            //muestro los txtbox y los label (también están oculto por defecto)
            lblPassword.Visible = true;
            lblRePassword.Visible = true;

            txtbPassword.Visible = true;
            txtbRePassword.Visible = true;
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
          
            Usuario usuario = (Usuario)Session["UsuarioMedico"];

            Page.Validate();
            if (!Page.IsValid) return;

            string password = txtbPassword.Text;

            NegocioUsuarios negocioUsuarios = new NegocioUsuarios();
            bool cambio = negocioUsuarios.cambiarPassword(password, usuario);

            if (cambio)
            {
                lblMjs.Visible = true;
                lblMjs.Text = "<strong><i> Cambio realizado con exito </i></strong>";
            }


        }
    }
}