using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class ABMLPacientes : System.Web.UI.Page
    {
        private NegocioPaciente negocioPaciente = new NegocioPaciente();

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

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

                CargarGvPacientesActivos();
            }
        }
        private void CargarGvPacientes()
        {
            gvPacientes.AllowPaging = false;
            gvPacientes.DataSource = negocioPaciente.getPacientes();
            gvPacientes.DataBind();
        }
        private void CargarGvPacientesActivos()
        {
            gvPacientes.AllowPaging = true;
            gvPacientes.DataSource = negocioPaciente.getActivos();
            gvPacientes.DataBind();
        }
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            lblMsj.Text = "";
            Paciente paciente = new Paciente();
            paciente._dni = txtDni.Text;
            DataTable dt = negocioPaciente.getPacienteDNI(paciente);
            if (dt.Rows.Count > 0)
            {
                gvPacientes.DataSource = dt;
                gvPacientes.DataBind();
            }
            else
            {
                lblMsj.Text = "Paciente no encontrado";
                gvPacientes.DataSource = dt;
                gvPacientes.DataBind();
            }
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtDni.Text = string.Empty;
            lblMsj.Text = "";
            CargarGvPacientes();
        }
        protected void btnMostrarTodosActivos_Click(object sender, EventArgs e)
        {
            gvPacientes.AllowPaging = true;
            CargarGvPacientesActivos();
        }
        protected void gvPacientes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvPacientes.EditIndex = e.NewEditIndex;
            CargarGvPacientes();
        }

        protected void gvPacientes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvPacientes.EditIndex = -1;
            CargarGvPacientes();
        }

        protected void gvPacientes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //OBTENGO LOS CONTROLES
            DropDownList ddlProvincia = (DropDownList)e.Row.FindControl("ddl_eit_Prov");
            DropDownList ddlLocalidades = (DropDownList)e.Row.FindControl("ddl_eit_Loc");

            if (ddlProvincia != null)
            {
                //CARGO LAS PROVINCIAS
                DataTable dtProv = negocioPaciente.getProvincias();
                if (dtProv.Rows.Count > 0)
                {
                    ddlProvincia.DataSource = dtProv;
                    ddlProvincia.DataTextField = "NOMBRE_PROV";
                    ddlProvincia.DataValueField = "ID_PROVINCIA_PROV";
                    ddlProvincia.DataBind();

                    // Agrego después de DataBind para que no se borre
                    ddlProvincia.Items.Insert(0, new ListItem("-- Seleccione provincia --", "0"));
                    ddlProvincia.SelectedIndex = 0;


                    //Cargar el ddl localidades solo para mostrar
                    ddlLocalidades.Items.Insert(0, new ListItem("-- No hay localidades --", "0"));
                    ddlLocalidades.SelectedIndex = 0;
                }
                else
                {
                    ddlProvincia.DataBind();
                    ddlProvincia.Items.Insert(0, new ListItem("--Error--", ""));
                }

            }
            
        }
        private void cargarLocalidades(DropDownList ddlLocalidades, string idProvincia)
        {
            ddlLocalidades.Items.Clear();
            DataTable dtLoc = negocioPaciente.getLocalidadesPorProvincia(idProvincia);
            if (dtLoc.Rows.Count > 0)
            {
                ddlLocalidades.DataSource = dtLoc;
                ddlLocalidades.DataTextField = "NOMBRE_LOC";
                ddlLocalidades.DataValueField = "ID_LOCALIDAD_LOC";
                ddlLocalidades.DataBind();
            }
            else
            {
                ddlLocalidades.Items.Insert(0, new ListItem("-- No hay localidades --", "0"));
            }
        }
        protected void gvPacientes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {

                        // Validación manual
            Page.Validate("Grupo2");
            if (!Page.IsValid)
            {
                e.Cancel = true;
                return;
            }

            string dni = ((Label)gvPacientes.Rows[e.RowIndex].FindControl("lbl_eit_dni")).Text;
            string nombre = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_nombre")).Text;
            string apellido = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_apellido")).Text;
            string sexo = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_sexo")).Text;
            DateTime fechaNac = DateTime.Parse(((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_FechaNac")).Text);
            string nacionalidad = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_Nac")).Text;
            string direccion = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_direccion")).Text;
            string telefono = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_Tel")).Text;
            string idProvincia = ((DropDownList)gvPacientes.Rows[e.RowIndex].FindControl("ddl_eit_Prov")).SelectedValue;
            string idLocalidad = ((DropDownList)gvPacientes.Rows[e.RowIndex].FindControl("ddl_eit_Loc")).SelectedValue;
            string mail = ((TextBox)gvPacientes.Rows[e.RowIndex].FindControl("txt_eit_mail")).Text;

            Paciente paciente = new Paciente(dni, nombre, apellido, sexo, fechaNac, nacionalidad, direccion, telefono, idLocalidad, mail);
            negocioPaciente.actualizarPaciente(paciente);
            gvPacientes.EditIndex = -1;
            CargarGvPacientes();

        }

        protected void gvPacientes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string dni = ((Label)gvPacientes.Rows[e.RowIndex].FindControl("lbl_it_dni")).Text;
            Paciente paciente = new Paciente(dni);
            negocioPaciente.bajaPaciente(paciente);
            CargarGvPacientes();
        }

        protected void ddl_eit_Prov_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Este evento se dispara cuando el usuario cambia la provincia en el modo edición
            DropDownList ddlProvincia = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddlProvincia.NamingContainer; // Obtener la fila actual del GridView
            DropDownList ddlLocalidad = (DropDownList)row.FindControl("ddl_eit_Loc");

            string idProvinciaSeleccionada = ddlProvincia.SelectedValue;

            // Recargar las localidades basándose en la provincia seleccionada
            cargarLocalidades(ddlLocalidad, idProvinciaSeleccionada);

        }

        protected void btnXLS_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=Pacientes.xls");
            Response.Charset = "UTF-8";
            Response.ContentEncoding = Encoding.UTF8;

            //vamos a desactivar las opciones de los gv así no salen en el excel (paginacion, botones de baja y modificación)

            gvPacientes.AllowPaging = false;
            gvPacientes.AutoGenerateEditButton = false;
            gvPacientes.AutoGenerateDeleteButton = false;

            CargarGvPacientes();


            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            //con esto le decimos a excel que está codificado, sino tiene caracteres de otras codificaciones
            Response.Write("<meta http-equiv='Content-Type' content='text/html; charset=UTF-8'/>");

            gvPacientes.RenderControl(hw);

            Response.Output.Write(sw.ToString());
            Response.End();

        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void gvPacientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPacientes.PageIndex = e.NewPageIndex;
            CargarGvPacientesActivos();
        }
    }
}