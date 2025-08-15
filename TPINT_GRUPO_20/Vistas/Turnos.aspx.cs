using Entidades;
using Negocio;
using System;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class Turnos : System.Web.UI.Page
    {
        private NegocioPaciente negocioPaciente = new NegocioPaciente();
        private NegocioMedico negocioMedico = new NegocioMedico();
        private NegocioTurno negocioTurno = new NegocioTurno();
        private NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Usuario usuario = null;

                if (Session["UsuarioAdmin"] != null)
                {
                    usuario = Session["UsuarioAdmin"] as Usuario;
                }
                else if (Session["UsuarioMedico"] != null)
                {
                    usuario = Session["UsuarioMedico"] as Usuario;
                }
                else
                {
                    Response.Redirect("Login.aspx");
                }

                lblNombreUsuario.Text = usuario.NombreUsuario;
                CargarDatos();
            }
        }
        protected void CargarDatos()
        {
            CargarPacientes();
            CargarEspecialidades();
        }


        protected void CargarPacientes()
        {
            ddlPaciente.DataSource = negocioPaciente.getNombreCompleto();
            ddlPaciente.DataTextField = "NOMBRE_PAC";
            ddlPaciente.DataValueField = "DNI_PAC";
            ddlPaciente.DataBind();

            ddlPaciente.Items.Insert(0, new ListItem("--Seleccione un Paciente--", ""));
        }

        protected void CargarEspecialidades()
        {
            DataTable especialidades = negocioEspecialidad.getEspecialidades();
            ddlEspecialidad.DataSource = especialidades;
            ddlEspecialidad.DataTextField = "NOMBRE_ESP";
            ddlEspecialidad.DataValueField = "ID_ESPECIALIDAD_ESP";
            ddlEspecialidad.DataBind();
            ddlEspecialidad.Items.Insert(0, new ListItem("--Seleccione una Especialidad--", ""));
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
           ddlMedico.Items.Clear();
           ddlDia.Items.Clear();
           ddlHorario.Items.Clear();
           string especialidad = ddlEspecialidad.SelectedValue;
           lblEspecialidad.Text = especialidad;


            ddlMedico.DataSource = negocioMedico.getMedicosPorEspecialidad(especialidad);
            ddlMedico.DataTextField = "NOMBRE_MED";
            ddlMedico.DataValueField = "LEGAJO_MED";
            ddlMedico.DataBind();
            ddlMedico.Items.Insert(0, new ListItem("--Seleccione Médico--", ""));
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDia.Items.Clear();
            ddlHorario.Items.Clear();

            DataTable diasDisponibles = negocioTurno.getDiasDisponible(ddlMedico.SelectedValue);
            ddlDia.DataSource = diasDisponibles;
            ddlDia.DataTextField = "FECHA_T";
            ddlDia.DataValueField = "FECHA_T";
            ddlDia.DataBind();
            ddlDia.Items.Insert(0, new ListItem("--Seleccione Día--", ""));

            //TENDRIAMOS QUE USAR UN DataReader DIRECTAMENTE, SERIA MEJOR
        }

        protected void ddlDia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlHorario.Items.Clear();

            if (string.IsNullOrEmpty(ddlMedico.SelectedValue) || string.IsNullOrEmpty(ddlDia.SelectedValue))
                return;

            // Tenemos que pasarlo nuevamente a DateTime ya que antes para mostrarlo sin el horario tuvimos que convertirlo en string
            DateTime dia = Convert.ToDateTime(ddlDia.SelectedValue); 

            DataTable horasDisponibles = negocioTurno.getHorariosDisponibles2(ddlMedico.SelectedValue, dia);

            ddlHorario.DataSource = horasDisponibles;
            ddlHorario.DataTextField = "HORA_T";
            ddlHorario.DataValueField = "ID_TURNO_T"; //CLAVE!!!!!!!
            ddlHorario.DataBind();
            ddlHorario.Items.Insert(0, new ListItem("--Seleccione Hora--", ""));
        }

        protected void btnTurno_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlPaciente.SelectedValue) ||
            string.IsNullOrEmpty(ddlEspecialidad.SelectedValue) ||
            string.IsNullOrEmpty(ddlMedico.SelectedValue) ||
            string.IsNullOrEmpty(ddlDia.SelectedValue) ||
            string.IsNullOrEmpty(ddlHorario.SelectedValue) ||
            string.IsNullOrEmpty(txtObservacion.Text))
            {
                lblMensaje.Text = "Complete todos los campos para asignar el turno.";
                return;
            }
            //ahora solo necesitamos el ID_TURNO_T Y EL DNI_PAC_T!
            string idTurnoAsignado = ddlHorario.SelectedValue;
            string dniPaciente = ddlPaciente.SelectedValue;
            //bool ok = negocioTurno.asignarTurno(idTurnoAsignado, dniPaciente);
            string observacion = txtObservacion.Text;
            bool ok = negocioTurno.asignarTurno(idTurnoAsignado, dniPaciente, observacion);

            if (ok)
            {
                lblMensaje.Text = "TURNO AGREGADO CON EXITO";
                limpiar();
                CargarDatos();
            }
            else
            {
                lblMensaje.Text = "ERROR";
            }

        }
        private void limpiar()
        {
            ddlPaciente.Items.Clear();
            ddlEspecialidad.Items.Clear();
            ddlMedico.Items.Clear();
            ddlDia.Items.Clear();
            ddlHorario.Items.Clear();
            txtObservacion.Text = string.Empty;
        }

        protected void btn_generarTurnos_Click(object sender, EventArgs e)
        {
            DateTime inicioAgosto = new DateTime(2025, 8, 1);
            DateTime finAgosto = new DateTime(2025, 8, 31);
            if (inicioAgosto <= finAgosto)
            {
                negocioTurno.generarTurnosAgosto(inicioAgosto, finAgosto);
            }
        }
    }
}