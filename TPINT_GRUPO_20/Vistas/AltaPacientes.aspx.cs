using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class AltaPacientes : System.Web.UI.Page
    {
        private NegocioPaciente negocioPaciente = new NegocioPaciente();
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            //para evitar errores con los validadores del gv
            if (!IsPostBack)
            {   
                if (Session["UsuarioAdmin"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                else
                {
                    Usuario usuario = Session["UsuarioAdmin"] as Usuario;
                    lblNombreUsuario.Text = usuario.NombreUsuario;
                }
                cargarDDL();
            }
        }
        private void cargarDDL()
        {
            DataTable dtProv = negocioPaciente.getProvincias();
            if (dtProv.Rows.Count > 0)
            {
                ddl_provincia.DataSource = dtProv;
                ddl_provincia.DataTextField = "NOMBRE_PROV";
                ddl_provincia.DataValueField = "ID_PROVINCIA_PROV";
                ddl_provincia.DataBind();
                ddl_provincia.Items.Insert(0, new ListItem("--Seleccione una Provincia", "0"));
            }
            else
            {
                ddl_provincia.DataBind();
                ddl_provincia.Items.Insert(0, new ListItem("--Error--", "0"));
            }
        }

        protected void Btn_AgregarPaciente_Click(object sender, EventArgs e)
        {
            lblMsj.Visible = false;
            Page.Validate();
            if (!Page.IsValid)
                return;

            string dni = txt_dni.Text;
            string nombre = txt_nombre.Text;
            string apellido = txt_apellido.Text;
            string sexo = ddl_sexo.SelectedItem.Text;
            DateTime fechaNac = DateTime.Parse(txt_fechaNac.Text);
            string nacionalidad = txt_nacionalidad.Text;
            string direccion = txt_direccion.Text;
            string telefono = txt_telefono.Text;
            string idLocalidad = ddl_localidad.SelectedValue;
            string mail = txt_mail.Text;

            Paciente paciente = new Paciente(dni, nombre, apellido, sexo, fechaNac, nacionalidad, direccion, telefono, idLocalidad, mail);
            
            bool ok = negocioPaciente.altaPaciente(paciente);
            if (ok)
            {
                lblMsj.Visible = true;
                lblMsj.Text = "PACIENTE AGREGADO CON EXITO";
            }
            else
            {
                lblMsj.Visible = true;

                lblMsj.Text = "DNI ya existente";
            }
        }

        protected void ddl_provincia_SelectedIndexChanged(object sender, EventArgs e)
        {

            string idProvinciaSeleccionada = ddl_provincia.SelectedValue;

            // Recargar las localidades basándose en la provincia seleccionada
            cargarLocalidades(ddl_localidad, idProvinciaSeleccionada);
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
    }
}