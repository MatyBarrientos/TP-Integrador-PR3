using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DaoTurno
    {
        AccesoDatos accesoDatos = new AccesoDatos();
        DaoMedico daoMedico = new DaoMedico();

        //INTENTO UNO PARA ACTUALIZAR LA BASE DE DATOS CON EL CONTENIDO DEL TEXTBOX
        //-Brunillo
        public void ActualizarObservacion(string idTurno, string observacion)
        {
            using (SqlConnection conn = accesoDatos.ObtenerConexion())
            {
                string query = "UPDATE Turnos SET OBSERVACION_T = @Obs WHERE ID_TURNO_T = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // **CAMBIO AQUÍ para manejar la observación vacía/nula**
                    cmd.Parameters.AddWithValue("@Obs", string.IsNullOrEmpty(observacion) ? (object)DBNull.Value : observacion); //otro check más por si es null o vacio (por las dudas)
                    cmd.Parameters.AddWithValue("@Id", idTurno);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //CREE LA CONSULTA, SI MIRAS ESTO DECIME SI ESTA BIEN HECHO 
        public DataTable getTurnos()
        {
            string consulta = @"
            SELECT
                T.ID_TURNO_T,
                T.FECHA_T,
                T.HORA_T,
                P.NOMBRE_PAC,
                P.APELLIDO_PAC,
                E.NOMBRE_ESP,
                T.ASISTENCIA_T,
                T.OBSERVACION_T,
                DNI_PAC
            FROM
                TURNOS AS T
            INNER JOIN
                PACIENTES AS P ON T.DNI_PAC_T = P.DNI_PAC
            INNER JOIN
                ESPECIALIDADES AS E ON T.ID_ESPECIALIDAD_T = E.ID_ESPECIALIDAD_ESP;"
            ;
            DataTable tablaTurnos = accesoDatos.obtenerTabla("Turnos", consulta);
            return tablaTurnos;
        }
        public DataTable getTurnoDni(string DNI)
        {
            string consulta = @"
        SELECT
            T.ID_TURNO_T,
            T.FECHA_T,
            T.HORA_T,
            P.NOMBRE_PAC,
            P.APELLIDO_PAC,
            E.NOMBRE_ESP,
            T.ASISTENCIA_T,
            T.OBSERVACION_T,
            P.DNI_PAC
        FROM
            TURNOS AS T
        INNER JOIN
            PACIENTES AS P ON T.DNI_PAC_T = P.DNI_PAC
        INNER JOIN
            ESPECIALIDADES AS E ON T.ID_ESPECIALIDAD_T = E.ID_ESPECIALIDAD_ESP
        WHERE
            P.DNI_PAC LIKE @DNI;";
            SqlParameter parametro = new SqlParameter("@DNI", "%" + DNI + "%");

            return accesoDatos.obtenerTablaxParametro(consulta, parametro);
        }
        public void crearTurnos(DateTime fecha, int numeroSemana)
        {

            TimeSpan duracionTurno = TimeSpan.FromHours(1); //Duracion del turno (1 hora)

            string consulta = @"SELECT LEGAJO_MED_DA,HORA_INICIO_DA,HORA_FIN_DA,DIA_DE_SEMANA_DA
                               FROM DIAS_DE_ATENCION_MEDICO 
                               INNER JOIN MEDICOS ON LEGAJO_MED_DA = LEGAJO_MED
                               WHERE ACTIVO_MED = 1 AND DIA_DE_SEMANA_DA = @DIA_DE_SEMANA_DA";

            SqlParameter parametro = new SqlParameter("@DIA_DE_SEMANA_DA ", numeroSemana);
            DataTable dt = accesoDatos.obtenerTablaxParametro(consulta, parametro);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow fila in dt.Rows)
                {

                    TimeSpan hrDesde = (TimeSpan)fila["HORA_INICIO_DA"];
                    TimeSpan hrhasta = (TimeSpan)fila["HORA_FIN_DA"];
                    TimeSpan horaActual = hrDesde;

                    while (horaActual.Add(duracionTurno) <= hrhasta)
                    {
                        //DateTime fechayhoraTurno = fecha.Date.Add(horaActual);

                        Turno nuevoTurno = new Turno();
                        nuevoTurno.IdTurno = proximoIDturno();
                        nuevoTurno.LegajoMed = fila["LEGAJO_MED_DA"].ToString();
                        nuevoTurno.IdEspecialidad = daoMedico.getEspecialidadPorMedico(nuevoTurno.LegajoMed);
                        nuevoTurno.Fecha2 = fecha;
                        nuevoTurno.Hora2 = horaActual; //Se va a ir incrementando en cada iteracion

                        AltaTurno2(nuevoTurno);

                        horaActual = horaActual.Add(duracionTurno); //Incrementamos la hora del turno
                    }
                }
            }
        }


        public DataTable getTurnosPaciente(string apellido)
        {
            string consulta = @"
        SELECT
            T.ID_TURNO_T,
            T.FECHA_T,
            T.HORA_T,
            P.NOMBRE_PAC,
            P.APELLIDO_PAC,
            E.NOMBRE_ESP,
            T.ASISTENCIA_T,
            T.OBSERVACION_T
        FROM
            TURNOS AS T
        INNER JOIN
            PACIENTES AS P ON T.DNI_PAC_T = P.DNI_PAC
        INNER JOIN
            ESPECIALIDADES AS E ON T.ID_ESPECIALIDAD_T = E.ID_ESPECIALIDAD_ESP
        WHERE
            P.APELLIDO_PAC LIKE @apellido;";

            SqlParameter parametro = new SqlParameter("@apellido", "%" + apellido + "%"); //OJO ACÁ LOS COMODINES ACÁ Y NO DIRECTAMENTE EN LA CONSULTA, 1HS ESTUVE
            return accesoDatos.obtenerTablaxParametro(consulta, parametro);
        }

        //ESTE CAMBIA EL ESTADO IDENTIFICADO COMO PRESENTE/AUSENTE
        public void CambiarEstadoEnBD(string idTurno)
        {
            using (SqlConnection conn = accesoDatos.ObtenerConexion())
            {
                string query = @"
                                UPDATE Turnos
                                SET ASISTENCIA_T = CASE WHEN ASISTENCIA_T = 1 THEN 0 ELSE 1 END
                                WHERE ID_TURNO_T = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idTurno);


                cmd.ExecuteNonQuery();
            }
        }


        public DataTable getDiasDisponible(string LegajoMed)
        {
            //modificar y solo traer DIAS.
            //string consulta = "SELECT * FROM DIAS_DE_ATENCION_MEDICO WHERE LEGAJO_MED_DA = @leg_med";   
            string consulta = "SELECT DIA_DE_SEMANA_DA FROM DIAS_DE_ATENCION_MEDICO  WHERE LEGAJO_MED_DA = @leg_med";   
            SqlParameter pLegajo = new SqlParameter("@leg_med", LegajoMed);

            return accesoDatos.obtenerTablaxParametro(consulta, pLegajo);
        }
        public DataTable getDiasDisponible2(string LegajoMed)
        {
            //SELECT DISTINCT PARA QUE NO ME DEVUELVA FECHAS REPETIDAS
            string consulta = "SELECT DISTINCT FECHA_T FROM TURNOS WHERE LEGAJO_MED_T = @LEGAJO_MED_T AND DNI_PAC_T IS NULL";
            SqlParameter pLegajo = new SqlParameter("@LEGAJO_MED_T", LegajoMed);

            return accesoDatos.obtenerTablaxParametro(consulta, pLegajo);
        }

        public int AltaTurno(Turno turno)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.Parameters.Add("@ID_TURNO_T",SqlDbType.VarChar,10).Value = turno.IdTurno;
            cmd.Parameters.Add("@DNI_PAC_T",SqlDbType.VarChar,8).Value= turno.DniPaciente;
            cmd.Parameters.Add("@ID_ESPECIALIDAD_T", SqlDbType.VarChar, 8).Value = turno.IdEspecialidad;
            cmd.Parameters.Add("@LEGAJO_MED_T", SqlDbType.VarChar, 8).Value=turno.LegajoMed;
            cmd.Parameters.Add("@FECHA_T",SqlDbType.Date).Value= turno.Fecha;
            cmd.Parameters.Add("@HORA_T",SqlDbType.Time,7).Value=turno.Hora; 
            cmd.Parameters.Add("@ASISTENCIA_T",SqlDbType.Bit).Value= turno.Asistencia;
            cmd.Parameters.Add("@OBSERVACION_T",SqlDbType.VarChar,100).Value= turno.Observacion;

            return accesoDatos.ejecutarProcedimientoAlmacenado(cmd, "spAltaTurno");
        }
        public int AltaTurno2(Turno turno)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.Parameters.Add("@ID_TURNO_T", SqlDbType.VarChar, 10).Value = turno.IdTurno;
            cmd.Parameters.Add("@ID_ESPECIALIDAD_T", SqlDbType.VarChar, 8).Value = turno.IdEspecialidad;
            cmd.Parameters.Add("@LEGAJO_MED_T", SqlDbType.VarChar, 8).Value = turno.LegajoMed;
            cmd.Parameters.Add("@FECHA_T", SqlDbType.Date).Value = turno.Fecha2;
            cmd.Parameters.Add("@HORA_T", SqlDbType.Time, 7).Value = turno.Hora2;
            try
            {
                // Intenta ejecutar el procedimeinto almacenado, que devuelve en N° de filas afectadas
                return accesoDatos.ejecutarProcedimientoAlmacenado(cmd, "spAltaTurno");
            }
            catch (SqlException ex)
            {
                // Los números de error para violación de clave única en SQL Server son 2627 y 2601
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    return 0;
                }
                else
                {
                    return -1;
                }
            }             
        }
        public bool verificarDuplicidadTurno(Turno turno)
        {
            string consulta = @"SELECT COUNT(*) FROM TURNOS 
                              WHERE FECHA_T = @FECHA_T AND HORA_T = @HORA_T AND LEGAJO_MED_T = @LEGAJO_MED_T";
            SqlParameter []parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("@FECHA_T", SqlDbType.Date) { Value = turno.Fecha2 };
            parametros[1] = new SqlParameter("@HORA_T", SqlDbType.Time) { Value = turno.Hora2 };
            parametros[2] = new SqlParameter("@LEGAJO_MED_T", SqlDbType.VarChar, 8) { Value = turno.LegajoMed };

            return accesoDatos.existe(consulta, parametros);//recibe un vector de SqlParameter

        }


        public string[] getHorariosDisponibles(string LegajoMed, DateTime fecha)
        {
            int[] rangoHorario = getRangoHorario(LegajoMed, fecha);

            int[] horasOcupadas = getHorasOcupadas(LegajoMed, fecha);

            int horaInicio = rangoHorario[0];
            int horaFin = rangoHorario[1];

            // Almacenamos los datos como string para subirlo mas facilmente al ddl con el formato de horario
            List<string> horasDisponiblesTemp = new List<string>();

            
             for (int hora = horaInicio; hora <= horaFin; hora++)
            {
                bool ocupado = false;
                for (int j = 0; j < horasOcupadas.Length; j++)
                {
                    if (horasOcupadas[j] == hora)
                    {
                        ocupado = true;
                        break;
                    }
                }
                if (!ocupado)
                {
                    horasDisponiblesTemp.Add(hora.ToString("D2") + ":00");
                    // Convertimos los int despues de compararlo en formato horario usando solamente hh:mm
                }
            }

            return horasDisponiblesTemp.ToArray(); 
        }

        public DataTable getHorariosDisponibles2(string LegajoMed, DateTime fecha)
        {
            string consulta = @"SELECT ID_TURNO_T, HORA_T FROM TURNOS WHERE LEGAJO_MED_T = @LEGAJO_MED_T and FECHA_T = @FECHA_T
                                AND DNI_PAC_T is null";
            SqlParameter pLegajo = new SqlParameter("@LEGAJO_MED_T", LegajoMed);
            SqlParameter pFecha = new SqlParameter("@FECHA_T", fecha);

            SqlParameter[] parametros = new SqlParameter[] { pLegajo, pFecha };
            return accesoDatos.obtenerTablaxParametro(consulta, parametros);
        }

        public int[] getRangoHorario(string LegajoMed, DateTime fecha)
        {
            string consulta = @"SELECT HORA_INICIO_DA, HORA_FIN_DA 
            FROM DIAS_DE_ATENCION_MEDICO WHERE LEGAJO_MED_DA = @leg_med AND DIA_DE_SEMANA_DA = @fecha AND HABILITADO_DA = 1";

            SqlParameter pLegajo = new SqlParameter("@leg_med", LegajoMed);
            SqlParameter pFecha = new SqlParameter("@fecha", fecha);

            DataTable dt = accesoDatos.obtenerTablaxParametro(consulta, pLegajo, pFecha);

    
            string horaInicioStr = dt.Rows[0]["HORA_INICIO_DA"].ToString();
            string horaFinStr = dt.Rows[0]["HORA_FIN_DA"].ToString();

            // Obtenemos solamente el HH del formato horario hh:mm:ss
            int horaInicio = int.Parse(horaInicioStr.Substring(0, 2));
            int horaFin = int.Parse(horaFinStr.Substring(0, 2));

            int[] rango = new int[2];
            rango[0] = horaInicio;
            rango[1] = horaFin;

            return rango; // Las horas de inicio y fin convertids en int. Ej: 08:00, 13:00 -> 8, 13
        }

        public int[] getHorasOcupadas(string legajoMedico, DateTime dia)
        {
            string consulta = @"SELECT HORA_T FROM TURNOS WHERE LEGAJO_MED_T = @leg_med AND FECHA_T = @fecha";
            SqlParameter pLegajo = new SqlParameter("@leg_med", legajoMedico);
            SqlParameter pFecha = new SqlParameter("@fecha", dia);

            DataTable dtTurnos = accesoDatos.obtenerTablaxParametro(consulta, pLegajo, pFecha);

            int[] horasOcupadas = new int[dtTurnos.Rows.Count];
            for (int i = 0; i < dtTurnos.Rows.Count; i++)
            {
                string horaStr = dtTurnos.Rows[i]["HORA_T"].ToString();
                int hora = int.Parse(horaStr.Substring(0, 2)); 
                horasOcupadas[i] = hora;
            }
            // Hacemos el for para convertir el formato horario hh:mm:ss a solamente hh en int a cada horario
            // EJ: 12:00:00 -> 12
            return horasOcupadas; // Devuelve los turnos tambien convertidos en int. Ej: 9, 10, 14
        }
        public bool generarTurnos(DateTime fecha, int numeroSemana)
        { 
            TimeSpan duracionTurno = TimeSpan.FromHours(1); //Duracion del turno (1 hora)

            string consulta = @"SELECT LEGAJO_MED_DA,HORA_INICIO_DA,HORA_FIN_DA,DIA_DE_SEMANA_DA
                               FROM DIAS_DE_ATENCION_MEDICO 
                               INNER JOIN MEDICOS ON LEGAJO_MED_DA = LEGAJO_MED
                               WHERE ACTIVO_MED = 1 AND DIA_DE_SEMANA_DA = @DIA_DE_SEMANA_DA";
            //esta consulta devuelve los horarios de atencion de TODOS LOS MEDICOS POR DIA

            SqlParameter parametro = new SqlParameter("@DIA_DE_SEMANA_DA ", numeroSemana);
            DataTable dt = accesoDatos.obtenerTablaxParametro(consulta, parametro);

            if (dt.Rows.Count == 0) //Si no hay medicos para este día, retornamos para que continue con el siguente dia
            {                
                return true;
            }
            foreach (DataRow fila in dt.Rows)
            {                    
                TimeSpan hrDesde = (TimeSpan)fila["HORA_INICIO_DA"];
                TimeSpan hrhasta = (TimeSpan)fila["HORA_FIN_DA"];
                TimeSpan horaActual = hrDesde;                    

                while (horaActual.Add(duracionTurno) <= hrhasta) //RECORRE EL RANGO HORARIO DEL MEDICO, EJ: 8 A 12
                {
                    Turno nuevoTurno = new Turno();
                    nuevoTurno.IdTurno = proximoIDturno();
                    nuevoTurno.LegajoMed = fila["LEGAJO_MED_DA"].ToString();
                    nuevoTurno.IdEspecialidad = daoMedico.getEspecialidadPorMedico(nuevoTurno.LegajoMed);
                    nuevoTurno.Fecha2 = fecha;
                    nuevoTurno.Hora2 = horaActual; //Se va a ir incrementando en cada iteracion
                    try
                    {
                        AltaTurno2(nuevoTurno);
                    }
                    catch (Exception ex)
                    { 
                        return false;
                    }
                    horaActual = horaActual.Add(duracionTurno); //Incrementamos la hora del turno
                }
            }
            return true; // Todos los turnos para este día se procesaron (insertados o omitidos por duplicado) sin errores fatales.
        }
            
    
        public int CountTurnos()
        {
            string consulta = "SELECT COUNT(*) FROM TURNOS";
            DataTable dt = accesoDatos.obtenerTabla("TURNOS", consulta);
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public string proximoIDturno()
        {
            int nuevoIDTurno = CountTurnos() + 1;
            string ultimoIdTurno = "T" + nuevoIDTurno.ToString("D9");   // como nuestros usuarios son Txxx lo paso a ese estilo
            return ultimoIdTurno;             //EL ID DE TURNO ES UN VARCHAR (10) -> T000000001
        }

        //public int asignarTurno(string idTurno, string dniPaciente)
        //{
        //    int filasafectadas = 0;

        //    string consulta = @"UPDATE TURNOS
        //                      SET DNI_PAC_T = @DNI_PAC_T
        //                      WHERE ID_TURNO_T = @ID_TURNO_T";

        //    SqlConnection conexion = accesoDatos.ObtenerConexion();
        //    SqlCommand cmd = new SqlCommand(consulta, conexion);
        //    SqlParameter parametro = new SqlParameter();

        //    parametro = cmd.Parameters.Add("@DNI_PAC_T", SqlDbType.VarChar, 8);
        //    parametro.Value = dniPaciente;
        //    parametro = cmd.Parameters.Add("@ID_TURNO_T", SqlDbType.VarChar, 10);
        //    parametro.Value = idTurno;
        //    filasafectadas = cmd.ExecuteNonQuery();

        //    conexion.Close();

        //    return filasafectadas;

        //}
        public int asignarTurno(string idTurno, string dniPaciente, string observacion)
        {
            int filasafectadas = 0;

            string consulta = @"UPDATE TURNOS
                      SET DNI_PAC_T = @DNI_PAC_T, OBSERVACION_T = @OBSERVACION_T
                      WHERE ID_TURNO_T = @ID_TURNO_T";

            SqlConnection conexion = accesoDatos.ObtenerConexion();
            SqlCommand cmd = new SqlCommand(consulta, conexion);
            SqlParameter parametro = new SqlParameter();

            parametro = cmd.Parameters.Add("@DNI_PAC_T", SqlDbType.VarChar, 8);
            parametro.Value = dniPaciente;
            parametro = cmd.Parameters.Add("@ID_TURNO_T", SqlDbType.VarChar, 10);
            parametro.Value = idTurno;
            parametro = cmd.Parameters.Add("@OBSERVACION_T", SqlDbType.VarChar, 100);
            parametro.Value = observacion;
            filasafectadas = cmd.ExecuteNonQuery();

            conexion.Close();

            return filasafectadas;

        }
        public void crearTurnosPorMedico(string legajoMed, DateTime fecha, int numeroSemana)
        {
            TimeSpan duracionTurno = TimeSpan.FromHours(1);

            string consulta = @"SELECT LEGAJO_MED_DA, HORA_INICIO_DA, HORA_FIN_DA, DIA_DE_SEMANA_DA
                        FROM DIAS_DE_ATENCION_MEDICO 
                        WHERE LEGAJO_MED_DA = @LEGAJO AND DIA_DE_SEMANA_DA = @DIA_SEMANA";

            SqlParameter[] parametros = {
        new SqlParameter("@LEGAJO", legajoMed),
        new SqlParameter("@DIA_SEMANA", numeroSemana)
    };

            DataTable dt = accesoDatos.obtenerTablaxParametro(consulta, parametros);

            foreach (DataRow fila in dt.Rows)
            {
                TimeSpan hrDesde = (TimeSpan)fila["HORA_INICIO_DA"];
                TimeSpan hrhasta = (TimeSpan)fila["HORA_FIN_DA"];
                TimeSpan horaActual = hrDesde;

                while (horaActual.Add(duracionTurno) <= hrhasta)
                {
                    Turno nuevoTurno = new Turno();
                    nuevoTurno.IdTurno = proximoIDturno();
                    nuevoTurno.LegajoMed = legajoMed;
                    nuevoTurno.IdEspecialidad = daoMedico.getEspecialidadPorMedico(legajoMed);
                    nuevoTurno.Fecha2 = fecha;
                    nuevoTurno.Hora2 = horaActual;

                    AltaTurno2(nuevoTurno);
                    horaActual = horaActual.Add(duracionTurno);
                }
            }
        }
    }
}
