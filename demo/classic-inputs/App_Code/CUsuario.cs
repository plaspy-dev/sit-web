using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using SDG.Componentes;
using System.IO;
using MySql.Data.MySqlClient;

/// <summary>
/// Descripción breve de CUsuario
/// </summary>
public class CUsuario : Usuario
{
    public CUsuario() { 
    }

    public CUsuario(string id, string nombre, int grupo, string login) : base(id,nombre,grupo, login)
    {
    }

    public override int GetPermisos(string url) {

        // es administrador
        if (m_nGrupo == 1)
            return 63;
        // el resto de usuarios
        if (url == HttpContext.Current.Request.ApplicationPath + "/eliminar.aspx" || url == HttpContext.Current.Request.ApplicationPath + "/estadisticas.aspx")
            return 0;
        if (url == HttpContext.Current.Request.ApplicationPath + "/ffg.aspx" || url == HttpContext.Current.Request.ApplicationPath + "/nff.aspx") { 
            if(m_nGrupo==32) // grupo correctores
                return 63;
        }
        return 1;
    }

    override protected Usuario ValidateUser(string usuario, string passwd) {

        if (passwd.Length > 0 && usuario.Length > 0)
        {
            CConector conector = new CConector();
            int grupo = 0;
            string id = "";
            string login = usuario;

            conector.QueryMod("USE mysql;");
            if (System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString()=="sitp")
                passwd = conector.QueryString("SELECT password FROM user WHERE user=CONCAT('p', LEFT(MD5('" + usuario.ToLower() + "'),14)) AND (password=PASSWORD(" + Query.GetValor(passwd) + ") OR password=" + Query.GetValor(passwd) + ")");
            else passwd = conector.QueryString("SELECT password FROM user WHERE user=LEFT(MD5('" + usuario.ToLower() + "'),15) AND (password=PASSWORD(" + Query.GetValor(passwd) + ") OR password=" + Query.GetValor(passwd) + ")");
            if (string.IsNullOrEmpty(passwd))
                return null;

            conector.QueryMod("USE " + System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString());

            MySqlDataReader reader = conector.Query("SELECT id,nombre,grupo,acceso FROM usuarios WHERE login='" + usuario + "' AND (estado!=-1 OR estado IS NULL)");
            if (reader != null && reader.Read())
            {
                usuario = reader["nombre"].ToString();
                id = reader["id"].ToString();
                grupo = Convert.ToInt32(reader["grupo"].ToString());

                CConector.SetCookie("usuario", login);
                CConector.SetCookie("password", Crypt.Encriptar3DES(passwd, GetKeyPassword((DateTime)reader["acceso"])), DateTime.Now.AddDays(5));
                CUsuario pUsuario = new CUsuario(id, usuario, grupo, login);

                return pUsuario;
            }
        }
        return null;
    }

    public static string ReplaceURL(string url, string variable) {

        return url.Replace("&" + variable, "").Replace("?" + variable + "&", "?").Replace("?" + variable, "");
    }

    public static string GetKeyPassword(DateTime fecha)
    {
        fecha = fecha.AddDays(-31).AddHours(-19).AddMinutes(-11);
        string key = CConector.GetMySQLDateFormat(fecha, true).Substring(0, 16);

        key = key.Replace("-", "!")
            .Replace(":", "?")
            .Replace(" ", "e")
            .Replace("1", "O")
            .Replace("0", "i")
            .Replace("5", "Z");

        return key;
    }

    public static string GetKeyUsuario(DateTime fecha) {

        fecha = fecha.AddDays(-31).AddHours(-19).AddMinutes(-11);
        string key= CConector.GetMySQLDateFormat(fecha, true).Substring(0, 16);

        key= key.Replace("-", "?")
            .Replace(":", "!")
            .Replace(" ", "s")
            .Replace("1", "i")
            .Replace("0", "O")
            .Replace("5", "s");

        return key;
    }

    public static Usuario CheckVariables(bool redirect) {

        if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["uss"]) && !string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["pass"]))
        {
            CUsuario usuario = new CUsuario();
            CConector conector = new CConector();
            MySqlDataReader reader = conector.Query("SELECT SYSDATE();");

            string szUsuario = HttpContext.Current.Request.QueryString["uss"];
            string szContrasena = HttpContext.Current.Request.QueryString["pass"];

            if (reader != null && reader.Read())
            {
                DateTime actual = (DateTime)reader[0];

                try
                {
                    szUsuario = Crypt.Desencriptar3DES(szUsuario, GetKeyUsuario(actual));
                    szContrasena = Crypt.Desencriptar3DES(szContrasena, GetKeyPassword(actual));
                }
                catch
                {
                }
            }

            usuario = (CUsuario)usuario.ValidateUser(szUsuario, szContrasena);
            if (redirect)
            {
                if (usuario != null)
                {
                    string url = HttpContext.Current.Request.Url.AbsolutePath + HttpContext.Current.Request.Url.Query;

                    url = ReplaceURL(url, "uss=" + HttpUtility.UrlEncode(HttpContext.Current.Request.QueryString["uss"]));
                    url = ReplaceURL(url, "pass=" + HttpUtility.UrlEncode(HttpContext.Current.Request.QueryString["pass"]));

                    HttpContext.Current.Response.Redirect(url);
                    HttpContext.Current.Response.End();
                } 
                // evitamos la prueba de contraseñas
                System.Threading.Thread.Sleep(3000);
                HttpContext.Current.Response.Redirect("~/Default.aspx?end=1");
                HttpContext.Current.Response.End();
            }
            return usuario;
        }
        return null;
    }

    public static Usuario CheckVariables()
    {
        return CheckVariables(true);
    }

    override protected Usuario ValidateUser()
    {
        Usuario usuario= CheckVariables();
        if (usuario != null)
            return usuario;

        CConector conector = new CConector();

        MySqlDataReader reader = conector.Query("SELECT acceso FROM usuarios WHERE login=" + Query.GetValor(CConector.GetCookie("usuario")) + " AND (estado!=-1 OR estado IS NULL)");
        if (reader != null && reader.Read())
        {
            DateTime uacceso;
            uacceso = (DateTime)reader["acceso"];
            try
            {
                return ValidateUser(
                    CConector.GetCookie("usuario")
                    , Crypt.Desencriptar3DES(CConector.GetCookie("password"), GetKeyPassword(uacceso)));
            } catch {}
        }
        return null;
    }
}
