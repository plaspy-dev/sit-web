using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public class CUsuario : Usuario
{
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

    private static string m_szKey = System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY");
    protected string[] m_saMarcas;

    public CUsuario()
    {
    }

    public CUsuario(string id, string nombre, int grupo, string login, string marcas)
        : base(id, nombre, grupo, login)
    {
        if (marcas.Length > 0)
            m_saMarcas = marcas.Split(',');
        else m_saMarcas = null;
    }

    public string[] GetMarcas() {

        return m_saMarcas;
    }

    public string GetConcatMarcas() {
        string marcas = "";
        for (int i = 0; i < m_saMarcas.Length; i++)
            marcas += m_saMarcas[i];
        return marcas;
    }

    public bool CanAccess(string marca) {

        if (m_nGrupo == 1)
            return true;
        if(m_saMarcas!=null) {
            for( int i=0; i<m_saMarcas.Length; i++) {
                if (m_saMarcas[i] == marca)
                    return true;
            }
        }
        return false;
    }

    public override int GetPermisos(string url)
    {
        // es administrador
        if (m_nGrupo == 1)
            return 63;
        if(m_nGrupo==3) {
            if (url == HttpContext.Current.Request.ApplicationPath + "/almacen.aspx" 
                || url == HttpContext.Current.Request.ApplicationPath + "/imei.aspx")
                return 0;
        }
        if (url == HttpContext.Current.Request.ApplicationPath + "/usuarios.aspx")
        {
            return 0;
        }
        if (url == HttpContext.Current.Request.ApplicationPath + "/informes.aspx" && !CanAccess("Informes"))
        {
            return 0;
        }
        return 1;
    }

    override protected Usuario ValidateUser(string usuario, string passwd)
    {
        if (passwd.Length > 0 && usuario.Length > 0)
        {
            CConector conector = new CConector();
            int grupo = 0;
            string id = "";
            string marcas = "";
            string login = usuario;
            MySqlDataReader reader = conector.Query("SELECT id,nombre,contrasena,grupo,marcas FROM usuariosweb WHERE usuario='" + usuario + "' AND (estado IS NULL OR estado!=-1)");
            if (reader != null)
            {
                while (reader.Read())
                {
                    if (reader["contrasena"].ToString() == passwd)
                    {
                        usuario = reader["nombre"].ToString();
                        id = reader["id"].ToString();
                        grupo = Convert.ToInt32(reader["grupo"].ToString());
                        marcas = reader["marcas"].ToString();


                        CConector.SetCookie("USITf", login);
                        CConector.SetCookie("pUSITf", Crypt.Encriptar3DES(passwd, System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY")), DateTime.Now.AddDays(1));

                        CUsuario pUsuario = new CUsuario(id, usuario, grupo, login, marcas);
                        conector.QueryMod("UPDATE usuariosweb SET ingreso=SYSDATE() WHERE id=" + id);
                        return pUsuario;
                    }
                }
            }
        }
        return null;
    }

    override protected Usuario ValidateUser()
    {
        try
        {
            return ValidateUser(
                    CConector.GetCookie("USITf")
                    , Crypt.Desencriptar3DES(CConector.GetCookie("pUSITf"), System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY")));
        } catch {}
        return null;
    }
}
