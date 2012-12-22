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

    override public bool CanAccess() {
        return true;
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
                passwd = conector.QueryString("SELECT password FROM user WHERE user=CONCAT('p', LEFT(MD5('" + usuario.ToLower() + "'),15)) AND (password=PASSWORD(" + Query.GetValor(passwd) + ") OR password=" + Query.GetValor(passwd) + ")");
            else passwd = conector.QueryString("SELECT password FROM user WHERE user=LEFT(MD5('" + usuario.ToLower() + "'),15) AND (password=PASSWORD(" + Query.GetValor(passwd) + ") OR password=" + Query.GetValor(passwd) + ")");
            if (string.IsNullOrEmpty(passwd))
                return null;

            conector.QueryMod("USE " + System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString());
            MySqlDataReader reader = conector.Query("SELECT id,nombre,grupo FROM usuarios WHERE login='" + usuario + "' AND estado=1");
            if (reader != null && reader.Read())
            {
                usuario = reader["nombre"].ToString();
                id = reader["id"].ToString();
                grupo = Convert.ToInt32(reader["grupo"].ToString());

                CConector.SetCookie("usuario", login);
                CConector.SetCookie("password", passwd, DateTime.Now.AddDays(5));
                CUsuario pUsuario = new CUsuario(id, usuario, grupo, login);

                // agregamos permisos
                /*if(pUsuario.GetGrupo()==1) {
                    pUsuario.AddPermiso("", "", "~/usuarios.aspx", 1);
                }
                pUsuario.AddPermiso("", "", "~/envio.aspx", 1);
                pUsuario.AddPermiso("", "", "~/aprobacion.aspx", 1);
                pUsuario.AddPermiso("", "","~/contrasena.aspx", 1);
                pUsuario.AddPermiso("", "", "~/informes.aspx", 1);
                pUsuario.AddPermiso("", "", "~/archivo.aspx", 1);

                pUsuario.AddPermiso("", "", "~/upload/upload.ashx", 1);*/

                return pUsuario;
            }
        }
        return null;
    }

    override protected Usuario ValidateUser()
    {
        return ValidateUser(CConector.GetCookie("usuario"), CConector.GetCookie("password"));
    }
}
