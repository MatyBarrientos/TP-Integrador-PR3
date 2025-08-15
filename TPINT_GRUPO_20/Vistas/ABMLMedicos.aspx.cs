using Entidades;
using Negocio;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class ABMLMedicos : System.Web.UI.Page
    {
        private NegocioMedico negocioMedico = new NegocioMedico();


        protected void Page_Load(object sender, EventArgs e)
        {
            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            //para evitar errores con los validadores del gv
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
                CargarGvMedicosActivos();
            }
        }
        private void CargarGvMedicos()
        {
         
            gvMedicos.DataSource = negocioMedico.getMedicos();
            gvMedicos.DataBind();


        }

        private void CargarGvMedicosActivos()
        {
          
            txtLegajo.Text = string.Empty;
            lblMsj.Text = "";
            
            gvMedicos.DataSource = negocioMedico.getActivos();
            gvMedicos.DataBind();
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            gvMedicos.AllowPaging = false;
            CargarGvMedicos(); 
        }

        protected void btnMostrarTodosActivos_Click(object sender, EventArgs e)
        {
            gvMedicos.AllowPaging = true;
            CargarGvMedicosActivos();
        }
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            lblMsj.Text = "";
            Entidades.Medico medico = new Entidades.Medico();
            medico.Legajo = txtLegajo.Text;
            DataTable dt = negocioMedico.getMedicoPorLegajo(medico.Legajo);
            if (dt.Rows.Count > 0)
            {
                gvMedicos.DataSource = dt;
                gvMedicos.DataBind();
            }
            else
            {
                lblMsj.Text = "Medico no encontrado";
                gvMedicos.DataSource = dt;
                gvMedicos.DataBind();
            }
        }


        protected void gvMedicos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvMedicos.EditIndex = e.NewEditIndex;
            CargarGvMedicosActivos();
        }

        protected void gvMedicos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvMedicos.EditIndex = -1;
            CargarGvMedicosActivos();
        }

        protected void gvMedicos_RowDataBound(object sender, GridViewRowEventArgs e)
        {


            //OBTENGO LOS CONTROLES
            DropDownList ddlProvincia = (DropDownList)e.Row.FindControl("eit_ddl_provincia");
            DropDownList ddlLocalidades = (DropDownList)e.Row.FindControl("eit_ddl_localidades");

            
            if (ddlProvincia != null)
            {
                //CARGO LAS PROVINCIAS
                DataTable dtProv = negocioMedico.getProvincias();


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
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //// Obtener el valor de la columna ACTIVO_MED
                //object activoValue = DataBinder.Eval(e.Row.DataItem, "ACTIVO_MED");

                //if (activoValue != DBNull.Value)
                //{
                   // bool esActivo = Convert.ToBoolean(activoValue);
                    bool esActivo = (Boolean)DataBinder.Eval(e.Row.DataItem,"ACTIVO_MED");
                    e.Row.BackColor = System.Drawing.Color.White;
                    if (esActivo)
                    {
                        // Verde para activo
                        
                        e.Row.ForeColor = System.Drawing.Color.Black;
                    }
                    else
                    {
                        // Rojo para inactivo
                        
                        e.Row.ForeColor = System.Drawing.Color.Red;
                    }
               // }
            }
        }


        protected void gvMedicos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Validación manual
            Page.Validate("Grupo1");
            if (!Page.IsValid)
            {
                e.Cancel = true;
                return;
            }

            
            string dni = (((Label)gvMedicos.Rows[e.RowIndex].FindControl("eit_lbl_DNI")).Text);
            string nombre = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_Nombre")).Text;
            string apellido = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_Apellido")).Text;
            string sexo = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_Sexo")).Text;
            DateTime fechaNac = DateTime.Parse(((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_FnD")).Text);
            string nacionalidad = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_Nacionalidad")).Text;
            string direccion = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_Direcc")).Text;
            string telefono = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_Tel")).Text;
            string idProvincia = ((DropDownList)gvMedicos.Rows[e.RowIndex].FindControl("eit_ddl_provincia")).SelectedValue;
            string idLocalidad = ((DropDownList)gvMedicos.Rows[e.RowIndex].FindControl("eit_ddl_localidades")).SelectedValue;
            string mail = ((TextBox)gvMedicos.Rows[e.RowIndex].FindControl("eit_txtb_mail")).Text;

            
            Medico medico = new Medico(dni, nombre, apellido, sexo, fechaNac, nacionalidad, direccion, telefono, idLocalidad, mail);
            negocioMedico.actualizarMedico(medico);

            // Finalizar edición y recargar grilla
            gvMedicos.EditIndex = -1;
            CargarGvMedicosActivos();
        }

        protected void gvMedicos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string legajo = (((Label)gvMedicos.Rows[e.RowIndex].FindControl("it_lbl_Legajo")).Text);
            negocioMedico.eliminarMedico(legajo);
            CargarGvMedicosActivos();
        }



        protected void eit_ddl_provincia_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Este evento se dispara cuando el usuario cambia la provincia en el modo edición
            DropDownList ddlProvincia = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddlProvincia.NamingContainer; // Obtener la fila actual del GridView
            DropDownList ddlLocalidad = (DropDownList)row.FindControl("eit_ddl_localidades");
           

            string idProvinciaSeleccionada = ddlProvincia.SelectedValue;

            // Recargar las localidades basándose en la provincia seleccionada
            
            cargarLocalidades(ddlLocalidad, idProvinciaSeleccionada);

        }
        private void cargarLocalidades(DropDownList ddlLocalidades, string idProvincia)
        {

            ddlLocalidades.Items.Clear();
            DataTable dtLoc = negocioMedico.getLocalidadesPorProvincia(idProvincia);

            if (dtLoc.Rows.Count > 0)
            {
                ddlLocalidades.DataSource = dtLoc;
                ddlLocalidades.DataTextField = "NOMBRE_LOC";
                ddlLocalidades.DataValueField = "ID_LOCALIDAD_LOC";
                ddlLocalidades.DataBind();
                ddlLocalidades.Items.Insert(0, new ListItem("-- Seleccione localidad --", "0"));
            }
            else
            {
                ddlLocalidades.Items.Insert(0, new ListItem("-- No hay localidades --", "0"));
            }
        }

        //el método es recontra generico podemos hacerlo tambien para pacientes
        //ojo que solo lo vea los admin

        //idea sacada de "https://www.youtube.com/watch?v=L_v2nIdcOOY&t=213s"
        protected void btnXLS_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=Medicos.xls");
            Response.Charset = "UTF-8";
            Response.ContentEncoding = Encoding.UTF8;

            //vamos a desactivar las opciones de los gv así no salen en el excel (paginacion, botones de baja y modificación)

            gvMedicos.AllowPaging = false;
            gvMedicos.AutoGenerateEditButton = false;
            gvMedicos.AutoGenerateDeleteButton = false;
            gvMedicos.Columns[gvMedicos.Columns.Count - 1].Visible = false;


              CargarGvMedicos();
           
       
          


                StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            //con esto le decimos a excel que está codificado, sino tiene caracteres de otras codificaciones
            Response.Write("<meta http-equiv='Content-Type' content='text/html; charset=UTF-8'/>");

            gvMedicos.RenderControl(hw);

            Response.Output.Write(sw.ToString());
            Response.End();

        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void txtLegajo_TextChanged(object sender, EventArgs e)
        {

        }

        protected void gvMedicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMedicos.PageIndex = e.NewPageIndex;
            CargarGvMedicosActivos();
        }
        protected void gvMedicos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CambiarEstado")
            {
                string idMedico = Convert.ToString(e.CommandArgument);

                // Acá llamás a tu lógica de negocio para cambiar el estado
                negocioMedico.CambiarEstado(idMedico); // Debe alternar activo/inactivo en la base de datos

                // Refrescás la grilla
                CargarGvMedicosActivos();
            }
        }

        protected void gvMedicos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


    }
}