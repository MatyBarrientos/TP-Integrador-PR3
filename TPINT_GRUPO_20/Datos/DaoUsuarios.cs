using Datos;
using Entidades;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DaoUsuarios
    {
        AccesoDatos datos = new AccesoDatos();

        public Usuario GetUsuario(string nombreUsuario)
        {
            string consulta = "SELECT * FROM USUARIOS WHERE NAME_USER = @name";
            SqlParameter parametro = new SqlParameter("@name", nombreUsuario);
            DataTable dt = datos.obtenerTablaxParametro(consulta, parametro);

            if (dt.Rows.Count > 0)
            {
                Usuario usuario = new Usuario();
                usuario.IdUsuario = dt.Rows[0]["ID_USER"].ToString();
                usuario.NombreUsuario = dt.Rows[0]["NAME_USER"].ToString();
                usuario.Contraseña = dt.Rows[0]["PASS_USER"].ToString();
                usuario.TipoUsuario = Convert.ToBoolean(dt.Rows[0]["ADMIN_USER"]);
                return usuario;
            }
            else
            {
                return null;
            }
        }
        public bool validarUsuario(string nombreUsuario, string contrasena)
        {
            using (SqlConnection conexion = datos.ObtenerConexion())
            {
                string consulta = "SELECT * FROM USUARIOS WHERE NAME_USER = @name AND PASS_USER = @pass";
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@name", nombreUsuario);
                    cmd.Parameters.AddWithValue("@pass", contrasena);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt.Rows.Count > 0;
                }
            }
        }
        public bool ExisteUsuario(string nombreUsuario)
        {
            string consulta = "SELECT * FROM USUARIOS WHERE NAME_USER = @name";
            SqlParameter parametro = new SqlParameter("@name", nombreUsuario);
            DataTable dt = datos.obtenerTablaxParametro(consulta, parametro);
            return dt.Rows.Count > 0;
        }

        public bool getTipoUsuario(string nombreUsuario)
        {
            string consulta = "SELECT ADMIN_USER FROM USUARIOS WHERE NAME_USER = @name";
            SqlParameter parametro = new SqlParameter("@name", nombreUsuario);
            DataTable dt = datos.obtenerTablaxParametro(consulta, parametro);
            if (dt.Rows.Count > 0)
                return Convert.ToBoolean(dt.Rows[0]["ADMIN_USER"]);
            else
                return false;
        }

        public int CountUsuarios()
        {
            string consulta = "SELECT COUNT(*) FROM USUARIOS";
            DataTable dt = datos.obtenerTabla("USUARIOS", consulta);
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public string ObtenerUltimoIDuser()
        {
            string consulta = @"SELECT TOP 1 ID_USER
                               FROM USUARIOS
                               ORDER BY ID_USER DESC";
            DataTable dt = datos.obtenerTabla("USUARIOS", consulta);
            string ultimoIdUser = Convert.ToString(dt.Rows[0][0]);
            return ultimoIdUser;
        }

        public int agregarUsuario(Usuario usuario)
        {
            // sqlCommand para agregar los parametros, usando el SP de agregarUsuario
            SqlCommand cmd = new SqlCommand();
            cmd.Parameters.Add("@ID_USER", SqlDbType.VarChar, 8).Value = usuario.IdUsuario;
            cmd.Parameters.Add("@PASS_USER", SqlDbType.VarChar, 8).Value = usuario.Contraseña;
            cmd.Parameters.Add("@ADMIN_USER", SqlDbType.Bit).Value = usuario.TipoUsuario;
            cmd.Parameters.Add("@NAME_USER", SqlDbType.VarChar, 8).Value = usuario.NombreUsuario;
            return datos.ejecutarProcedimientoAlmacenado(cmd, "SpAgregarUsuario");
        }

        public bool cambiarPassword(string password, Usuario usuario) {

            string consulta = @"UPDATE USUARIOS SET PASS_USER = @password WHERE ID_USER = @id";
            SqlCommand sqlCommand = new SqlCommand(consulta,datos.ObtenerConexion());
            sqlCommand.Parameters.Add("@id",SqlDbType.VarChar,8).Value=usuario.IdUsuario;
            sqlCommand.Parameters.Add("@password", SqlDbType.VarChar, 8).Value = password;

            int filas= sqlCommand.ExecuteNonQuery();
            return filas>0;

        }
    }
}
