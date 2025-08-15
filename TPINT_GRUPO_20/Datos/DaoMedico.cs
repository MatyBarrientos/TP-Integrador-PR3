using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{

    public class DaoMedico
    {
        AccesoDatos accesoDatos = new AccesoDatos();


        public DataTable getMedicos()
        {
            string consulta = @"SELECT
            LEGAJO_MED, DNI_MED, NOMBRE_MED, APELLIDO_MED, SEXO_MED, 
            NACIONALIDAD_MED, FECHA_NAC_MED, DIRECCION_MED, 
            NOMBRE_PROV , NOMBRE_LOC , TELEFONO_MED, MAIL_MED, 
            NOMBRE_ESP, ID_USER_MED, ACTIVO_MED
            FROM MEDICOS 
            INNER JOIN LOCALIDADES ON ID_LOCALIDAD_MED = ID_LOCALIDAD_LOC
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV 
            INNER JOIN ESPECIALIDADES ON ID_ESPECIALIDAD_MED = ID_ESPECIALIDAD_ESP"
            ;
            //ver si este y el de pacientes y ususarios no los volvemos sp, son un tanto largos y  dificil de leer en este contexto

            DataTable tablaMedicos = accesoDatos.obtenerTabla("Medicos", consulta);
            return tablaMedicos;
        }

        public DataTable getMedicosActivos()
        {
            string consulta = @"SELECT
            LEGAJO_MED, DNI_MED, NOMBRE_MED, APELLIDO_MED, SEXO_MED, 
            NACIONALIDAD_MED, FECHA_NAC_MED, DIRECCION_MED, 
            NOMBRE_PROV , NOMBRE_LOC , TELEFONO_MED, MAIL_MED, 
            NOMBRE_ESP, ID_USER_MED, ACTIVO_MED
            FROM MEDICOS 
            INNER JOIN LOCALIDADES ON ID_LOCALIDAD_MED = ID_LOCALIDAD_LOC
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV 
            INNER JOIN ESPECIALIDADES ON ID_ESPECIALIDAD_MED = ID_ESPECIALIDAD_ESP
            WHERE ACTIVO_MED=1"
            ;
            //ver si este y el de pacientes y ususarios no los volvemos sp, son un tanto largos y  dificil de leer en este contexto

            DataTable tablaMedicos = accesoDatos.obtenerTabla("Medicos", consulta);
            return tablaMedicos;
        }

        public DataTable getMedicoPorLegajo(string legajo)
        {
            string consulta = @"SELECT
            LEGAJO_MED, DNI_MED, NOMBRE_MED, APELLIDO_MED, SEXO_MED, 
            NACIONALIDAD_MED, FECHA_NAC_MED, DIRECCION_MED, 
            NOMBRE_PROV , NOMBRE_LOC , TELEFONO_MED, MAIL_MED, 
            NOMBRE_ESP, ID_USER_MED, ACTIVO_MED
            FROM MEDICOS 
            INNER JOIN LOCALIDADES ON ID_LOCALIDAD_MED = ID_LOCALIDAD_LOC
            INNER JOIN PROVINCIAS ON ID_PROVINCIA_LOC = ID_PROVINCIA_PROV 
            INNER JOIN ESPECIALIDADES ON ID_ESPECIALIDAD_MED = ID_ESPECIALIDAD_ESP
            WHERE LEGAJO_MED = @legajo AND ACTIVO_MED = 1";


            SqlParameter parametro = new SqlParameter("@legajo", legajo);
            return accesoDatos.obtenerTablaxParametro(consulta, parametro);
        }

        public DataTable getMedicoPorEspecialidad(string especialidad)
        {
            DataTable dataTable = new DataTable();
            string consulta = @"SELECT (NOMBRE_MED + ' ' + APELLIDO_MED) AS NOMBRE_MED, LEGAJO_MED
                                FROM MEDICOS
                                INNER JOIN ESPECIALIDADES ON ID_ESPECIALIDAD_MED = ID_ESPECIALIDAD_ESP
                                WHERE ID_ESPECIALIDAD_MED = @especialidad AND ACTIVO_MED = 1";

            SqlParameter parametro = new SqlParameter("@especialidad", especialidad);
            return accesoDatos.obtenerTablaxParametro(consulta, parametro);
        }

        public string getEspecialidadPorMedico(string legajo)
        {
            DataTable dataTable = new DataTable();
            string consulta = @"SELECT ID_ESPECIALIDAD_MED FROM MEDICOS
                                WHERE LEGAJO_MED = @LEGAJO_MED AND ACTIVO_MED = 1";

            SqlParameter parametro = new SqlParameter("@LEGAJO_MED", legajo);
            dataTable =  accesoDatos.obtenerTablaxParametro(consulta, parametro);
            if (dataTable.Rows.Count > 0)
            {
                string idEspecialidad = dataTable.Rows[0]["ID_ESPECIALIDAD_MED"].ToString();
                return idEspecialidad;
            }
            else return null;
        }
        public bool existeMedicoDNI(string dni)
        {

            SqlParameter parametro = new SqlParameter("@dni", dni);
            String consulta = @"Select * from Medicos where DNI_MED = @dni";
            return accesoDatos.existe(consulta, parametro);
        }

        public bool existeMedicoLegajo(string legajo)
        {

            SqlParameter parametro = new SqlParameter("@legajo", legajo);
            String consulta = @"Select * from Medicos where LEGAJO_MED = @legajo";
            return accesoDatos.existe(consulta, parametro);
        }

        public void eliminarMedico(string legajo)
        {
            string consulta = @"UPDATE MEDICOS SET ACTIVO_MED = 0 WHERE LEGAJO_MED = @legajo";
            SqlParameter parametro = new SqlParameter("@legajo", legajo);
            accesoDatos.obtenerTablaxParametro(consulta, parametro);
        }
        private void armarParametrosMedico_2(ref SqlCommand comando, Medico medico)
        {
            SqlParameter parametro = new SqlParameter();
            parametro = comando.Parameters.Add("@LEGAJO_MED", SqlDbType.VarChar, 8);
            parametro.Value = medico.Legajo;
            parametro = comando.Parameters.Add("@DNI_MED", SqlDbType.VarChar, 8);
            parametro.Value = medico.Dni;
            parametro = comando.Parameters.Add("@NOMBRE_MED", SqlDbType.VarChar, 50);
            parametro.Value = medico.Nombre;
            parametro = comando.Parameters.Add("@APELLIDO_MED", SqlDbType.VarChar, 50);
            parametro.Value = medico.Apellido;
            parametro = comando.Parameters.Add("@SEXO_MED", SqlDbType.VarChar, 10);
            parametro.Value = medico.Sexo;
            parametro = comando.Parameters.Add("@FECHA_NAC_MED", SqlDbType.Date);
            parametro.Value = medico.FechaNacimiento;
            parametro = comando.Parameters.Add("@NACIONALIDAD_MED", SqlDbType.VarChar, 20);
            parametro.Value = medico.Nacionalidad;
            parametro = comando.Parameters.Add("@DIRECCION_MED", SqlDbType.VarChar, 50);
            parametro.Value = medico.Direccion;
            parametro = comando.Parameters.Add("@ID_LOCALIDAD_MED", SqlDbType.VarChar, 10);
            parametro.Value = medico.IdLocalidad;
            parametro = comando.Parameters.Add("@TELEFONO_MED", SqlDbType.VarChar, 20);
            parametro.Value = medico.Telefono;
            parametro = comando.Parameters.Add("@MAIL_MED", SqlDbType.VarChar, 30);
            parametro.Value = medico.Mail;
            parametro = comando.Parameters.Add("@ID_ESPECIALIDAD_MED", SqlDbType.VarChar, 8);
            parametro.Value = medico.IdEspecialidad;
            //parametro = comando.Parameters.Add("@ACTIVO_MED", SqlDbType.Bit);
            //parametro.Value = medico.Activo;
            parametro = comando.Parameters.Add("@ID_USER_MED", SqlDbType.VarChar, 8);
            parametro.Value = medico.IdUser;
        }

        public bool altaMedico(Medico medico)
        {
            SqlCommand cmd = new SqlCommand();
            armarParametrosMedico_2(ref cmd, medico);
            int filasAfectadas = accesoDatos.ejecutarProcedimientoAlmacenado(cmd, "spAltaMedico");
            if (filasAfectadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void agregarMedico(Medico medico)
        {
            //jazZ era más sencillo trabajar con una instancia de nuestra clase Medico, cree una Y le definí  un par de propiedades.
            //Buen dato el de usar la clase DateTime para la fecha

            string consulta = @"INSERT INTO MEDICOS 
                                (DNI_MED, NOMBRE_MED, APELLIDO_MED, SEXO_MED, NACIONALIDAD_MED, FECHA_NAC_MED,
                                 DIRECCION_MED, ID_LOCALIDAD_MED, TELEFONO_MED, ID_ESPECIALIDAD_MED, ACTIVO_MED, ID_USER_MED)
                                VALUES (@dni, @nombre, @apellido, @sexo, @nac, @fechaNac, @dir, @loc, @tel, @esp, 1, @user)";
            //reemplazar por un sp y usar el metodo de acceso a datos

            SqlConnection conexion = accesoDatos.ObtenerConexion();
            SqlCommand cmd = new SqlCommand(consulta, conexion);
            armarParametrosMedicos(ref cmd, medico);
            cmd.ExecuteNonQuery();
            conexion.Close();

        }

        public void armarParametrosMedicos(ref SqlCommand comando, Medico medico)
        {

            comando.Parameters.Add("@dni", SqlDbType.VarChar, 8).Value = medico.Dni;
            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 50).Value = medico.Nombre;
            comando.Parameters.Add("@apellido", SqlDbType.VarChar, 50).Value = medico.Apellido;
            comando.Parameters.Add("@sexo", SqlDbType.VarChar, 10).Value = medico.Sexo;
            comando.Parameters.Add("@nac", SqlDbType.VarChar, 20).Value = medico.Nacionalidad;
            comando.Parameters.Add("@fechaNac", SqlDbType.Date).Value = medico.FechaNacimiento;
            comando.Parameters.Add("@dir", SqlDbType.VarChar, 50).Value = medico.Direccion;
            comando.Parameters.Add("@loc", SqlDbType.VarChar, 10).Value = medico.IdLocalidad;
            comando.Parameters.Add("@tel", SqlDbType.VarChar, 20).Value = medico.Telefono;

        }
        public bool modificarMedico(Medico medico) //int legajo, string nombre, string apellido, string telefono
        {

            SqlCommand sqlCommand = new SqlCommand();
            armarParametrosMedicos(ref sqlCommand, medico);
            int FilasInsertadas = accesoDatos.ejecutarProcedimientoAlmacenado(sqlCommand, "sp_ActualizarMedico");
            if (FilasInsertadas == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string ObtenerUltimoLegMedico()
        {
            string consulta = @"SELECT TOP 1 LEGAJO_MED FROM MEDICOS
                              ORDER BY LEGAJO_MED DESC";
            DataTable dt = accesoDatos.obtenerTabla("MEDICOS", consulta);
            string ultimoIdUser = Convert.ToString(dt.Rows[0][0]);
            return ultimoIdUser;
        }
        //idea tomada de Marcos (usuario)
        public int CountMedicos()
        {
            string consulta = "SELECT COUNT(*) FROM MEDICOS";
            DataTable dt = accesoDatos.obtenerTabla("MEDICOS", consulta);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        ///////////////////////////////////////////
        ///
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
            WHERE ID_PROVINCIA_LOC = @idLxP";
            SqlParameter parameter = new SqlParameter(@"idLxP", idProvincia);
            DataTable tablaProvincias = accesoDatos.obtenerTablaxParametro(consulta, parameter);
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
        public void CambiarEstadoEnBD(string idMedico)
        {
            using (SqlConnection conn = accesoDatos.ObtenerConexion())
            {
                string query = @"
                                UPDATE Medicos
                                SET ACTIVO_MED = CASE WHEN ACTIVO_MED = 1 THEN 0 ELSE 1 END
                                WHERE LEGAJO_MED = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idMedico);


                cmd.ExecuteNonQuery();
            }

        }

        public int altaDiasAtencion(string legajo, TimeSpan hInicio, TimeSpan hFin, int []dia)
        {


            int filasafectadas = 0;

            for (int i = 0; i < dia.Length; i++)
            {
            string consulta = @"INSERT INTO DIAS_DE_ATENCION_MEDICO 
            (LEGAJO_MED_DA,HORA_INICIO_DA,HORA_FIN_DA,DIA_DE_SEMANA_DA,HABILITADO_DA)
             VALUES(@LEGAJO_MED_DA, @HORA_INICIO_DA, @HORA_FIN_DA, @DIA_DE_SEMANA_DA,1)";

            SqlConnection conexion = accesoDatos.ObtenerConexion();
            SqlCommand cmd = new SqlCommand(consulta, conexion);
            SqlParameter parametro = new SqlParameter();

            parametro = cmd.Parameters.Add("@LEGAJO_MED_DA", SqlDbType.VarChar, 8);
            parametro.Value = legajo;
            parametro = cmd.Parameters.Add("@HORA_INICIO_DA", SqlDbType.Time, 5);
            parametro.Value = hInicio;
            parametro = cmd.Parameters.Add("@HORA_FIN_DA", SqlDbType.Time, 5);
            parametro.Value = hFin;
            parametro = cmd.Parameters.Add("@DIA_DE_SEMANA_DA", SqlDbType.TinyInt);
            parametro.Value = dia[i];
            filasafectadas += cmd.ExecuteNonQuery();

            conexion.Close();
            }
            return filasafectadas;

        }
    }
}
