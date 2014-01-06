using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.Componentes;
using MySql.Data.MySqlClient;
/// <summary>
/// Descripción breve de CUsuario
/// </summary>
public class CUsuario : Usuario
{
    public enum Grupos
    {
        Tecnicos=3,
    };
    public CUsuario() {}

    public CUsuario(string id, string nombre, int grupo, string login) : base (id, nombre, grupo, login)
	{
	}

    public static string GetKeyPassword(DateTime fecha)
    {
        fecha = fecha.AddDays(-31).AddHours(-19).AddMinutes(-11);
        string key = Query.GetMySQLDateFormat(fecha, true).Substring(3, 16);

        key = key.Replace("-", "!")
            .Replace(":", "?")
            .Replace(" ", "e")
            .Replace("1", "O")
            .Replace("0", "i")
            .Replace("5", "Z");

        return key;
    }

    public static void RemoveNombre(string id) {
        Cache.Remove("un_" + id);
    }

    public static string GetNombre(string id) {
        
        if (string.IsNullOrEmpty(id))
            return "";
        string nombre = (string)Cache.Get("un_" + id);
        if (string.IsNullOrEmpty(nombre))
        {
            using (CConector conector = new CConector())
                nombre= conector.QueryString("SELECT nombre FROM usuarios WHERE id=" + id);
            Cache.Set("un_" + id, nombre);
        }
        return nombre;
    }

    override protected Usuario ValidateUser(string usuario, string passwd)
    {
        if (passwd.Length > 0 && usuario.Length > 0)
        {
            using (CConector conector = new CConector())
            {
                MySqlDataReader reader = conector.Query("SELECT id,nombre,grupo,estado,descripcion FROM usuarios WHERE login=" + Query.GetValor(usuario) + " AND (contrasena=" + Query.GetValor(passwd) + " OR contrasena=PASSWORD(" + Query.GetValor(passwd) + ")) AND estado IS NULL");
                if (reader != null && reader.Read())
                {
                    string id = reader["id"].ToString();
                    int grupo = Convert.ToInt32(reader["grupo"]);

                    CUsuario pUsuario = new CUsuario(id, reader["nombre"].ToString(), grupo, usuario);
                    pUsuario["cac"] = reader["descripcion"].ToString();

                    CConector.SetCookie("usuario", usuario);
                    Cache.Remove("iiu" + pUsuario.m_szLogin.ToLower());

                    // obtenemos la fecha de ingreso
                    conector.QueryMod("UPDATE usuarios SET acceso=SYSDATE() WHERE id=" + id);
                    reader = conector.Query("SELECT acceso FROM usuarios WHERE id=" + Query.GetValor(id) + " AND (estado IS NULL OR estado!=-1)");
                    if (reader != null && reader.Read())
                        CConector.SetCookie("contrasena", Crypt.Encriptar3DES(passwd, GetKeyPassword((DateTime)reader["acceso"])), DateTime.Now.AddDays(2));

                    if (grupo > 0)
                    {
                        reader = conector.Query("SELECT url,permiso FROM permisoscc WHERE grupo='" + grupo + "'");
                        if (reader != null)
                        {
                            while (reader.Read())
                            {
                                pUsuario.SetPermiso(reader["url"].ToString(), Convert.ToInt32(reader["permiso"]));
                            }
                        }
                        // agregmos los permisos extras
                        pUsuario.AddPermiso("__no__", "Contraseña", "~/contrasena.aspx", 1);
                        /*pUsuario.AddPermiso("__no__", "logo", "~/img/logo.ashx", 1);
                        pUsuario.AddPermiso("__no__", "formato", "~/formatos/formato.ashx", 1);
                        pUsuario.AddPermiso("__no__", "formato", "~/webservices/servicios.asmx", 1);*/
                    }
                    return pUsuario;
                }
            }
        }
        return null;
    }

    override protected Usuario ValidateUser()
    {
        try
        {
            using (CConector conector = new CConector())
            {
                MySqlDataReader reader = conector.Query("SELECT acceso FROM usuarios WHERE login=" + Query.GetValor(CConector.GetCookie("usuario")) + " AND (estado IS NULL OR estado!=-1)");
                if (reader != null && reader.Read())
                {
                    return ValidateUser( CConector.GetCookie("usuario")
                        , Crypt.Desencriptar3DES(CConector.GetCookie("contrasena"), GetKeyPassword((DateTime)reader["acceso"])));
                }
            }            
        }
        catch { }
        return null;
    }
}
