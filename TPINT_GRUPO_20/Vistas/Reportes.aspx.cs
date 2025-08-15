using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class Reportes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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
            }
        }

        private void MostrarPorcentajePresentismo(DateTime desde, DateTime hasta)
        {
            NegocioReporte negocio = new NegocioReporte();
            DataTable tabla = negocio.ObtenerPorcentajeAsistencia(desde, hasta);

            // si hay datos, mostramos los porcentajes

            if (tabla.Rows.Count > 0)
            {
                double porcentajePresente = Convert.ToDouble(tabla.Rows[0]["PorcentajePresentes"]);
                double porcentajeAusente = Convert.ToDouble(tabla.Rows[0]["PorcentajeAusentes"]);

                // mostramos el resultado en el label
                lblResultado.Text = "Presentes: " + porcentajePresente.ToString("F2") + "% - Ausentes: " + porcentajeAusente.ToString("F2") + "%";

            }
            else
            {
                // si no hay datos para ese rango
                lblResultado.Text = "No se encontraron datos en ese rango de fechas.";
            }

            lblResultado.Visible = true;
            GridViewReporte.Visible = false;// ocultamos el GridView si no se usa
        }

        private void MostrarMedicosConMasTurnos(DateTime desde, DateTime hasta)
        {
            // obtenemos los medicos con mass turnos
            NegocioReporte negocio = new NegocioReporte();
            DataTable tabla = negocio.ObtenerMedicosMasTurnos(desde, hasta);

            if (tabla.Rows.Count > 0)
            {
                // mostramos los datos en el GridView
                GridViewReporte.DataSource = tabla;
                GridViewReporte.DataBind();
                GridViewReporte.Visible = true;
                lblResultado.Visible = false;
            }
            else
            {
                lblResultado.Text = "No hay datos para mostrar.";
                lblResultado.Visible = true;
                GridViewReporte.Visible = false;
            }
        }

        private void MostrarEspecialidadesSolicitadas(DateTime desde, DateTime hasta)
        {
            // obtenemos las especialidades mas solicitadas
            NegocioReporte negocio = new NegocioReporte();
            DataTable tabla = negocio.ObtenerEspecialidadesMasSolicitadas(desde, hasta);

            if (tabla.Rows.Count > 0)
            {
                // mostramos los datos en el GridView
                GridViewReporte.DataSource = tabla;
                GridViewReporte.DataBind();
                GridViewReporte.Visible = true;
                lblResultado.Visible = false;
            }
            else
            {
                lblResultado.Text = "No hay datos para mostrar.";
                lblResultado.Visible = true;
                GridViewReporte.Visible = false;
            }
        }


        protected void btnReporte_Click(object sender, EventArgs e)
        {
            DateTime desde, hasta;
            // se obtiene lo que se selecciono en el DropDownList

            string tipoReporte = ddlTipoReporte.SelectedValue;

            // Nos fijamos que las fechas sean validas

            if (!DateTime.TryParse(txtDesde.Text, out desde) || !DateTime.TryParse(txtHasta.Text, out hasta))
            {
                lblResultado.Text = "Debe ingresar un rango de fechas válido.";
                lblResultado.Visible = true;
                return;
            }

            //dependiendo que selecciono se ejecuta el reporte 
            if (tipoReporte == "1")
            {
                MostrarMedicosConMasTurnos(desde, hasta);

            }
            else if (tipoReporte == "2")
            {
                MostrarEspecialidadesSolicitadas(desde, hasta);

            }
            else if (tipoReporte == "3")
            {
                MostrarPorcentajePresentismo(desde, hasta);

            }
            else
            {
                //si no seleccionaron nada valido aparece esto 
                lblResultado.Text = "Seleccione un tipo de reporte válido.";
                lblResultado.Visible = true;
                GridViewReporte.Visible = false;
            }
        }
    }
}