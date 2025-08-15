using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    class AccesoDatos
    {

        private const string RutaBD = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CLINICA;Integrated Security=True";

        public AccesoDatos() 
        {
        }
        public SqlConnection ObtenerConexion()
        {
            SqlConnection sqlConnection = new SqlConnection(RutaBD);
            try
            {
                sqlConnection.Open();
                return sqlConnection;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        private SqlDataAdapter obtenerDA(string consulta, SqlConnection sqlConnection)
        {
            SqlDataAdapter adapter = null;
            try
            {
                adapter = new SqlDataAdapter(consulta, sqlConnection);
                return adapter;
            }
            catch (Exception ex) { return adapter; }
        }
        public DataTable obtenerTabla(string nombreTabla, string consulta)
        {
            DataSet dataSet = new DataSet();
            SqlConnection conexion = ObtenerConexion();
            SqlDataAdapter adapter = obtenerDA(consulta, conexion);
            adapter.Fill(dataSet, nombreTabla);
            conexion.Close();
            return dataSet.Tables[nombreTabla];
        }

        public DataTable obtenerTablaxParametro(string consultaSQL, params SqlParameter[] parametros)
        {
            DataTable dt = new DataTable(); //crear una instancuia de DataTable
            SqlConnection conexion = ObtenerConexion();//abrir conexion
            //conexion.Open();
            SqlCommand cmd = new SqlCommand(consultaSQL, conexion); //creamos un SQLcommand y le pasamos la consulta y la conexion
            foreach (SqlParameter parametro in parametros) //Le cargamos los parametros
            {
                cmd.Parameters.Add(parametro);
            } 
            SqlDataAdapter da = new SqlDataAdapter(cmd); //creamos la instacia da y le pasamos el cmd
            da.Fill(dt);//cargamos el dt 
            conexion.Close();//cerramos la conexion
            return dt;
        }
        public Boolean existe(string consulta, params SqlParameter[] parametros) //al tener distintas firmas podemos sobrecargar la función
        {
            bool estado = false;

            SqlConnection Conexion = ObtenerConexion(); //## importante
            SqlCommand cmd = new SqlCommand(consulta, Conexion);
            foreach (SqlParameter parametro in parametros)
            {
                cmd.Parameters.Add(parametro);
            }

            SqlDataReader datos = cmd.ExecuteReader();
            if (datos.Read())
            {
                estado = true;
            }

            datos.Close(); //importante, son recursos diferentes sino no se cierra me bloqueo una que otra cosnulta
            Conexion.Close();

            return estado;
        }
        public Boolean existe(String consulta) //dejamos la base por las dudas, pero es mejor que emepecemos a trabajar con parametros 
        {
            Boolean estado = false;
            SqlConnection Conexion = ObtenerConexion();
            SqlCommand cmd = new SqlCommand(consulta, Conexion);
            SqlDataReader datos = cmd.ExecuteReader();
            if (datos.Read())
            {
                estado = true;
            }
            return estado;
        }

        public int ejecutarProcedimientoAlmacenado(SqlCommand cmd, string nombreProcedimientoAlmacenado)
        {
            int filasAfectadas;
            SqlConnection conexion = ObtenerConexion();
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand = cmd;
            sqlCommand.Connection = conexion;
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = nombreProcedimientoAlmacenado;
            filasAfectadas = sqlCommand.ExecuteNonQuery();
            conexion.Close();
            return filasAfectadas;
        }

    }
}

