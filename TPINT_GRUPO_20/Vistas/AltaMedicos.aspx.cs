using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;
using Entidades;
using System.Security.Cryptography;

namespace Vistas
{
    public partial class AltaMedicos : System.Web.UI.Page
    {
        private NegocioMedico negocioMedico = new NegocioMedico();
        private NegocioPaciente negocioPaciente = new NegocioPaciente();
        private NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
        private NegocioUsuarios negocioUsuario = new NegocioUsuarios();
        private NegocioTurno negocioTurno = new NegocioTurno();
        
        
        protected void Page_Load(object sender, EventArgs e)
        {

            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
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
                cargarDDLEspecialidad();
                string legajo = negocioMedico.obtenerLegajoMedico();
                lbl_legajo.Text = legajo;

                DateTime fechaActual = DateTime.Today;
                fechaActual =  fechaActual.AddDays(1);               
                lblHorarios.Text += "  " + fechaActual.ToShortDateString() + " " + (int)fechaActual.DayOfWeek;

            }
        }

        protected void BtnAgregarHorarios_Click(object sender, EventArgs e)
        {
            string legajo = "M034";
            TimeSpan horaInicio = TimeSpan.Parse(ddl_horaInicio.SelectedValue);
            TimeSpan horaFin = TimeSpan.Parse(ddl_horaFin.SelectedValue);

            List<int>dias = new List<int>();

                   
            foreach(ListItem listItem in cbl_dias.Items)
            {
                if (listItem.Selected)
                {
                    dias.Add(Convert.ToInt32(listItem.Value));
                }
            }      

            bool ok = negocioMedico.AgregarDiayHorarioAtencion(legajo, horaInicio, horaFin, dias.ToArray());//recibe un vec de enteros, por eso lo convertis
            if (ok) {lbl_horarios.Text = "Horarios agregados con exito";}
            else {lbl_horarios.Text = "ERROR"; }
        }

        protected void BtnCrearUsuario_Click(object sender, EventArgs e)
        {
            lblMsjDNI.Text = string.Empty;
            lblMsj.Text = string.Empty;


            Page.Validate();
            if (!Page.IsValid)
                return;

            //string legajo = txt_legajo.Text;
            string legajo = negocioMedico.obtenerLegajoMedico();
            string dni = txt_dniMedico.Text;
            bool checkDNI = negocioMedico.getMedicoPorDNI(dni);
            if (checkDNI) lblMsjDNI.Text = "DNI existente";
            string nombre = txt_nombreMedico.Text;
            string apellido = txt_apellidoMedico.Text;
            string sexo = ddl_sexo.SelectedValue;
            DateTime feNac = DateTime.Parse(txt_fechaNacimiento.Text);
            string nac = txt_nacionalidad.Text;
            string dire = txt_direccion.Text;
            string tel = txt_telefono.Text;
            string idLoc = ddl_Localidad.SelectedValue;
            string mail = txt_mail.Text;
            string idEspecialidad = ddl_especialidad.SelectedValue;
            //string idUser = txt_nombreUsuario.Text; //Solo de prueba

            Medico medico = new Medico(legajo, dni, nombre, apellido, sexo, feNac, nac, dire, tel, idLoc, mail, idEspecialidad);
            //bool ok = negocioMedico.altaMedico(medico);
            
            if (altaUser() && !checkDNI)
            {
                altaExitosa();
                negocioMedico.altaMedico(medico);
                lblMsj.Text = "Medico guardado correctamente.";
                limpiar();
            }
            else
            {
                lblMsj.Text = "revisar datos.";
            }

        }
        private bool altaUser()
        {
            string nombreUser = txt_nombreUsuario.Text;
            string contraseniaUser = txt_contraseña.Text;
            string contraseniaUser_2 = txt_RepContraseña.Text;

            // 1. Validar si el usuario ya existe (Validación Temprana)
            if (negocioUsuario.ExisteUsuario(nombreUser))
            {
                lblMsj_nombreUser.Text = "Nombre de Usuario ya registrado";
                lblMsj_altaUsuario.Text = ""; // Limpiar mensaje de alta previo si existiera
                return false;
            }
            // Si el usuario NO existe, limpiar el mensaje de "ya registrado"
            lblMsj_nombreUser.Text = "Nombre de Usuario Correcto";

            // 2. Validar que las contraseñas coincidan (Validación Temprana)
            if (contraseniaUser != contraseniaUser_2)
            {
                lblMsj_altaUsuario.Text = "Las contraseñas no coinciden";
                return false;
            }
            return true;
        }


        private void altaExitosa()
        {
            bool altaExitosa = negocioUsuario.agregarUsuario(txt_nombreUsuario.Text,txt_contraseña.Text, false);
            //correcion de la muestra (estaba guardando el nombre del medico en luagr del usuario)
            if (altaExitosa)
            {
                lblMsj_altaUsuario.Text = "Usuario creado con éxito";
     
            }
            else
            {
                lblMsj_altaUsuario.Text = "ERROR al dar de alta al usuario";
            }
        }

        private void limpiar()
        {
            string legajo = negocioMedico.obtenerLegajoMedico();
            lbl_legajo.Text = legajo;
            txt_dniMedico.Text = string.Empty;
            lblMsjDNI.Text = string.Empty;
            txt_nombreMedico.Text = string.Empty;
            txt_apellidoMedico.Text = string.Empty;
            txt_nacionalidad.Text = string.Empty;
            txt_fechaNacimiento.Text = string.Empty;
            txt_nombreUsuario.Text= string.Empty;
            txt_contraseña.Text = string.Empty;
            txt_RepContraseña.Text = string.Empty;
            txt_direccion.Text = string.Empty;
            txt_mail.Text = string.Empty;
            txt_telefono.Text = string.Empty;
            ddl_Provincia.SelectedIndex = 0 ;
            ddl_Localidad.SelectedIndex = 0;
            ddl_especialidad.SelectedIndex = 0;           
        }

// hay que llevarlo a entidad -------------------------------------------
private void cargarDDLEspecialidad()
        {
            DataTable dtEspecialidad = negocioEspecialidad.getEspecialidades();
            if (dtEspecialidad.Rows.Count > 0)
            {
                ddl_especialidad.DataSource = dtEspecialidad;
                ddl_especialidad.DataTextField = "NOMBRE_ESP";
                ddl_especialidad.DataValueField = "ID_ESPECIALIDAD_ESP";
                ddl_especialidad.DataBind();
                ddl_especialidad.Items.Insert(0, new ListItem("--Seleccione una Especialidad", "0"));
            }
            else
            {
                ddl_especialidad.DataBind();
                ddl_especialidad.Items.Insert(0, new ListItem("--Error--", "0")); ;
            }
        }

        private void cargarDDL()
        {
            DataTable dtProv = negocioPaciente.getProvincias();
            if (dtProv.Rows.Count > 0)
            {
                ddl_Provincia.DataSource = dtProv;
                ddl_Provincia.DataTextField = "NOMBRE_PROV";
                ddl_Provincia.DataValueField = "ID_PROVINCIA_PROV";
                ddl_Provincia.DataBind();
                ddl_Provincia.Items.Insert(0, new ListItem("--Seleccione una Provincia", "0"));
            }
            else
            {
                ddl_Provincia.DataBind();
                ddl_Provincia.Items.Insert(0, new ListItem("--Error--", "0"));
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

        protected void ddl_Provincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            string idProvinciaSeleccionada = ddl_Provincia.SelectedValue;
            cargarLocalidades(ddl_Localidad, idProvinciaSeleccionada);
        }

        protected void bnt_Generar_turnos_Agosto_Click(object sender, EventArgs e)
        {
            DateTime inicioAgosto = new DateTime(2025, 8, 1);
            DateTime finAgosto = new DateTime(2025, 8, 7);

            negocioTurno.generarTurnosAgosto(inicioAgosto, finAgosto);
        }

        protected void cvDias_ServerValidate(object source, ServerValidateEventArgs args)
        {
 
            // Verificar si al menos un item está seleccionado
            args.IsValid = cbl_dias.Items.Cast<ListItem>().Any(li => li.Selected);
        }
        //probando aporte
    
    }

}