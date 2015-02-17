using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using SDG.SIT;
using System.Text.RegularExpressions;

[Serializable]
public class UsuarioEquipo
{
    public string Usuario { get; set;}
    public string autId { get; set;}
    public string Browser { get; set;}
    public string IP { get; set; }
    public DateTime Fecha { get; set; }
    public string OS { get; set;}
    public string userAgent { get; set;}
    public string OSVersion { get; set; }
    public string BrowserVersion { get; set; }
    public string BrowserFull { get { return (Browser + " " + BrowserVersion).Trim(); } }
    public string OSFull { get { return (OS + " " + OSVersion).Trim(); } }

	public UsuarioEquipo(string useragent)
	{
        // firefox
        // Mozilla/5.0 (Windows NT 6.2; WOW64; rv:25.0) Gecko/20100101 Firefox/25.0
        // IE
        // Mozilla/5.0 (compatible; MSIE 10.0; Windows NT 6.2; WOW64; Trident/6.0)
        // chrome
        // Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/32.0.1700.76 Safari/537.36
        // IE 11
        // Mozilla/5.0 (Windows NT 6.3; WOW64; Trident/7.0; rv:11.0) like Gecko

        userAgent = useragent;

        string browser = "";
        string browser_version = "";
        bool movil = userAgent.IndexOf("Mobi") != -1;

        if (userAgent.Contains("Firefox"))
        {
            browser = "Firefox";
        }
        else if (userAgent.Contains("Seamonkey"))
        {
            browser = "Seamonkey";
        }
        else if (userAgent.Contains("Chrome"))
        {
            browser = "Chrome";
        }
        else if (userAgent.Contains("Chromium"))
        {
            browser = "Chromiun";
        }
        else if (userAgent.Contains("Safari"))
        {
            browser = "Safari";
        }
        else if (userAgent.Contains("Opera"))
        {
            browser = "Opera";
        }
        else if (userAgent.Contains("MSIE"))
        {
            browser = "MSIE";
        } else if(useragent.Contains("Trident")) {
            browser="rv";
        } else
        {
            browser = "Desconocido";
        }
        browser_version = GetVersion(userAgent, browser);
        if (browser == "MSIE" || browser=="rv")
            browser = "Internet Explorer";

        string clientOsName = "";
        string clientOsVersion = "";
        if (userAgent.Contains("Windows 98"))
            clientOsName = "Windows 98";
        else if (userAgent.Contains("Windows NT 5.0"))
            clientOsName = "Windows 2000";
        else if (userAgent.Contains("Windows NT 5.1"))
            clientOsName = "Windows XP";
        else if (userAgent.Contains("Windows NT 6.0"))
            clientOsName = "Windows Vista";
        else if (userAgent.Contains("Windows NT 6.1"))
            clientOsName = "Windows 7";
        else if (userAgent.Contains("Windows NT 6.2"))
            clientOsName = "Windows 8";
        else if (userAgent.Contains("Windows NT 6.3"))
            clientOsName = "Windows 8.1";
        else if (userAgent.Contains("Windows"))
        {
            clientOsName = "Windows";
        }
        else if (userAgent.Contains("Android"))
        {
            clientOsName = "Android";
        }
        else if (userAgent.Contains("Linux"))
        {
            clientOsName = "Linux";
        }
        else if (userAgent.Contains("iPhone"))
        {
            clientOsName = "iPhone";
        }
        else if (userAgent.Contains("iPad"))
        {
            clientOsName = "iPad";
        }
        else if (userAgent.Contains("iPod"))
        {
            clientOsName = "iPod";
        }
        else if (userAgent.Contains("Macintosh"))
        {
            clientOsName = "Macintosh";
        }
        else if (userAgent.Contains("BlackBerry"))
        {
            clientOsName = "BlackBerry";
        }
        else
        {
            clientOsName = "Desconocido";
        }
        clientOsVersion = GetVersion(userAgent, clientOsName);

        Browser = browser;
        BrowserVersion = browser_version;
        OS = clientOsName;
        OSVersion= clientOsVersion;
	}

    public static bool IsFirefox(string UserAgent) {
        UsuarioEquipo info = new UsuarioEquipo(UserAgent);
        return info.Browser == "Firefox";
    }

    public static bool IsIE8orLower(string UserAgent) {

        UsuarioEquipo info = new UsuarioEquipo(UserAgent);
        try
        {
            return info.Browser == "Internet Explorer" && Convert.ToDouble(info.BrowserVersion, CultureInfo.InvariantCulture) < 9;
        } catch { }
        return false;
    }

    public static bool IsMobileVersion(string UserAgent) {

        Regex regex= new Regex("phone|iphone|itouch|ipod|symbian|android|htc_|htc-|palmos|blackberry|opera mini|iemobile|windows ce|nokia|fennec|hiptop|kindle|mot |mot-|webos\\/|samsung|sonyericsson|^sie-|nintendo", RegexOptions.IgnoreCase);
        return regex.IsMatch(UserAgent);
    }

    public static List<UsuarioEquipo> GetEquipos(string usuario) {

        List<UsuarioEquipo> equipos = (List<UsuarioEquipo>)Cache.Get("usuario_equipo_" + usuario);
        if (equipos == null) {
            equipos= new List<UsuarioEquipo>();
            using (CConector conector = new CConector())
            {
                Query query = new Query("usuario_equipo");

                query += "usuario";
                query += "autId";
                query += "userAgent";
                query += "fecha";
                query += "ip";

                MySqlDataReader reader= conector.Query(query.GetSelect("usuario=" + usuario));
                if (reader != null) {
                    while (reader.Read()) {

                        UsuarioEquipo info = new UsuarioEquipo(reader["userAgent"].ToString());
                        info.Usuario= reader["usuario"].ToString();
                        info.autId = reader["autId"].ToString();
                        info.IP = reader["ip"].ToString();
                        info.Fecha = (DateTime)reader["fecha"];
                        equipos.Add(info);
                    }
                }
            }
            Cache.Set("usuario_equipo_" + usuario, equipos);
        }
        return equipos;
    }

    public static bool Remove(string usuario, string autId)
    {
        bool retorno=true;
        using (CConector conector = new CConector()) {

            if (conector.QueryMod(string.Format("DELETE FROM usuario_equipo WHERE usuario={0} AND autId={1}", Query.GetValor(usuario), Query.GetValor(autId))) == -1)
                retorno = false;
        }
        Remove(usuario);
        return retorno;
    }

    public static void Remove(string usuario) {

        Cache.Remove("usuario_equipo_" + usuario);
    }

    public static bool EquipoRegistrado(string usuario) {

        UsuarioEquipo info = new UsuarioEquipo(HttpContext.Current.Request.ServerVariables["HTTP_USER_AGENT"]);
        info.autId = Conector.GetCookie("autId" + usuario);
        List<UsuarioEquipo> equipos= GetEquipos(usuario);
        if (equipos.Count == 0)
            return true;
        // es igual a cero
        return equipos.Where(x => x.autId == info.autId && x.Browser == info.Browser && x.OS == info.OS).ToList().Count>0;
    }

    public static string GetVersion(string userAgent, string osName)
    {
        try
        {
            return userAgent.Split(new[] { osName }, StringSplitOptions.None)[1].Split(new[] { ';', ')' })[0].Trim(':', '/').Trim();
        }
        catch { }
        return "";
    }

    public static bool UpdateUsuario(string usuario, bool nuevo_equipo)
    {
        UsuarioEquipo info= new UsuarioEquipo(HttpContext.Current.Request.ServerVariables["HTTP_USER_AGENT"]);
        string autId = Conector.GetCookie("autId" + usuario);
        if(string.IsNullOrEmpty(autId)) // puede que el equipo ya se encuentre registrado.
            autId = Crypt.GetMD5(info.userAgent + DateTime.Now.ToString());

        List<UsuarioEquipo> equipos = GetEquipos(usuario);
        if (equipos.Count == 0) // por defecto el equipo es nuevo.
            nuevo_equipo = true;
        // es igual a cero
        equipos= equipos.Where(x => x.autId == autId && x.Browser == info.Browser && x.OS == info.OS).ToList();

        using (CConector conector = new CConector())
        {
            Query query = new Query("usuario_equipo");

            query["userAgent"] = info.userAgent;
            query["ip"] = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            query["fecha"] = "SYSDATE()";

            if (equipos.Count > 0)
            {
                conector.QueryMod(query.GetUpdate("usuario=" + Query.GetValor(usuario) + " AND autId=" + Query.GetValor(autId)));
                Remove(usuario);

                return true;
            } else if (nuevo_equipo) {
                query["usuario"]=usuario;
                query["autId"]= autId;

                conector.QueryMod(query.GetInsert());
                Remove(usuario);

                Conector.SetCookie("autId" + usuario, autId);
                return true;
            }
        }
        return false;
    }
}
