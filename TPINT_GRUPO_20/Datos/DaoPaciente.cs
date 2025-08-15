using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Datos
{
    public class DaoPaciente
    {
        AccesoDatos accesoDatos = new AccesoDatos();
        public DataTable getPacientes()
        {
            string consulta = @"SELECT DNI_PAC, NOMBRE_PAC, APELLIDO_PAC, SEXO_PAC, 
            NACIONALIDAD_PAC,FECHA_NAC_PAC, NOMBRE_PROV, NOMBRE_LOC, DIRECCION_PAC, 
            MAIL_PAC, TELEFONO_PAC 
            FROM (PACIENTES INNER JOIN LOCALIDADES 
            ON PACIENTES.ID_LOCALIDAD_PAC = LOCALIDADES.ID_LOCALIDAD_LOC
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV)";
            //Si le pongo el @ adelante se pueden hacer saltos de linea para 
            //que la consulta sea mas legible 

            DataTable tablaPacientes = accesoDatos.obtenerTabla("Pacientes", consulta);
            return tablaPacientes;
        }
        public DataTable getPacientesActivos()
        {
            string consulta = @"SELECT DNI_PAC, NOMBRE_PAC, APELLIDO_PAC, SEXO_PAC, 
            NACIONALIDAD_PAC,FECHA_NAC_PAC, NOMBRE_PROV, NOMBRE_LOC, DIRECCION_PAC, 
            MAIL_PAC, TELEFONO_PAC 
            FROM (PACIENTES INNER JOIN LOCALIDADES 
            ON PACIENTES.ID_LOCALIDAD_PAC = LOCALIDADES.ID_LOCALIDAD_LOC
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV)
            WHERE ACTIVO_PAC = 1";
            //Si le pongo el @ adelante se pueden hacer saltos de linea para 
            //que la consulta sea mas legible 

            DataTable tablaPacientes = accesoDatos.obtenerTabla("Pacientes", consulta);
            return tablaPacientes;
        }
        public DataTable getPacienteNombreCompleto()
        {
            string consulta = @"SELECT DNI_PAC, (NOMBRE_PAC + ' ' + APELLIDO_PAC) AS NOMBRE_PAC
            FROM PACIENTES 
            WHERE ACTIVO_PAC = 1";
            //Si le pongo el @ adelante se pueden hacer saltos de linea para 
            //que la consulta sea mas legible 

            DataTable tablaPacientes = accesoDatos.obtenerTabla("Pacientes", consulta);
            return tablaPacientes;
        }

        public DataTable getPacientePorDNI(string dni)
        {
            string consulta = @"SELECT DNI_PAC, NOMBRE_PAC, APELLIDO_PAC, SEXO_PAC, 
            NACIONALIDAD_PAC,FECHA_NAC_PAC, NOMBRE_PROV, NOMBRE_LOC, DIRECCION_PAC, 
            MAIL_PAC, TELEFONO_PAC 
            FROM PACIENTES INNER JOIN LOCALIDADES 
            ON PACIENTES.ID_LOCALIDAD_PAC = LOCALIDADES.ID_LOCALIDAD_LOC
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV
            WHERE DNI_PAC = @dni";

            SqlParameter parametro = new SqlParameter("@dni", dni);
            return accesoDatos.obtenerTablaxParametro(consulta, parametro);
        }
        public bool existePaciente(string dni)
        {
            bool existe = false;
            using (SqlConnection conn = accesoDatos.ObtenerConexion())
            {
                string query = "SELECT COUNT(1) FROM PACIENTES WHERE DNI_PAC = @dni";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@dni", dni);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar()); // Devuelve el número de filas
                existe = cantidad > 0;
            }
            return existe;
        }

        private void ArmarParametrosPaciente(ref SqlCommand comando, Paciente paciente)
        {
            comando.Parameters.Add("@DNI_PAC", SqlDbType.VarChar, 8).Value=paciente._dni;
            comando.Parameters.Add("@NOMBRE_PAC", SqlDbType.VarChar, 50).Value = paciente._nombre;
            comando.Parameters.Add("@APELLIDO_PAC", SqlDbType.VarChar, 50).Value = paciente._apellido;
            comando.Parameters.Add("@SEXO_PAC", SqlDbType.VarChar, 10).Value = paciente._sexo;
            comando.Parameters.Add("@FECHA_NAC_PAC", SqlDbType.Date).Value = paciente._fechaNacimineto;
            comando.Parameters.Add("@NACIONALIDAD_PAC", SqlDbType.VarChar, 20).Value = paciente._nacionalidad;
            comando.Parameters.Add("@DIRECCION_PAC", SqlDbType.VarChar, 50).Value = paciente._direccion;
            comando.Parameters.Add("@TELEFONO_PAC", SqlDbType.VarChar, 20).Value = paciente._telefono;
            comando.Parameters.Add("@ID_LOCALIDAD_PAC", SqlDbType.VarChar, 10).Value = paciente._idLocalidad;
            comando.Parameters.Add("@MAIL_PAC", SqlDbType.VarChar, 30).Value = paciente._mail;

        }
        public bool ActualizarPac(Paciente paciente)
        {
            SqlCommand sqlCommand = new SqlCommand();
            ArmarParametrosPaciente(ref sqlCommand, paciente);
            int FilasInsertadas = accesoDatos.ejecutarProcedimientoAlmacenado(sqlCommand, "spActualizarPaciente3");
            if (FilasInsertadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void ArmarParametrosBajaPaciente(ref SqlCommand comando, Paciente paciente)
        {
            SqlParameter parametro = new SqlParameter();
            parametro = comando.Parameters.Add("@DNI_PAC", SqlDbType.VarChar, 8);
            parametro.Value = paciente._dni;
        }

        public bool bajaPac(Paciente paciente)
        {
            SqlCommand sqlCommand = new SqlCommand();
            ArmarParametrosBajaPaciente(ref sqlCommand, paciente);
            int FilasInsertadas = accesoDatos.ejecutarProcedimientoAlmacenado(sqlCommand, "spBajaPaciente");
            if (FilasInsertadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool altaPac(Paciente paciente)
        {
            SqlCommand sqlCommand = new SqlCommand();
            ArmarParametrosPaciente(ref sqlCommand, paciente);
            int FilasInsertadas = accesoDatos.ejecutarProcedimientoAlmacenado(sqlCommand, "spAltaPaciente");
            if (FilasInsertadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //-----------DDL-------------------- //llevar a otro archivo, no corresponden acá
        public DataTable getLocalidades()
        {
            //string consulta = "SELECT ID_LOCALIDAD_LOC,NOMBRE_LOC FROM LOCALIDADES WHERE ID_LOCALIDAD_LOC = 'L99'";
            string consulta = "SELECT ID_LOCALIDAD_LOC,NOMBRE_LOC FROM LOCALIDADES";
            DataTable tablaProvincias = accesoDatos.obtenerTabla("Localidades", consulta);
            return tablaProvincias;
        }
        public DataTable getLocalidadesPorProv(string idProvincia)
        {
            string consulta = @"SELECT ID_LOCALIDAD_LOC,NOMBRE_LOC FROM LOCALIDADES 
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV
            WHERE ID_PROVINCIA_LOC = '" + idProvincia + "'";
            DataTable tablaProvincias = accesoDatos.obtenerTabla("LocalidadesPorProvincia", consulta);
            return tablaProvincias;
        }
        public DataTable getProvincias()
        {
            //Consulta para probar si funciona el error al cargar el ddlProvincia en el GridView al editar(Se busca un IdProvincia que no existe)
            //string consulta = " SELECT ID_PROVINCIA_PROV,NOMBRE_PROV FROM PROVINCIAS WHERE ID_PROVINCIA_PROV = 'P16'";

            string consulta = "SELECT ID_PROVINCIA_PROV,NOMBRE_PROV FROM PROVINCIAS";
            DataTable tablaProvincias = accesoDatos.obtenerTabla("Provincias", consulta);
            return tablaProvincias;
        }
        //---------------------------------
    }
}
