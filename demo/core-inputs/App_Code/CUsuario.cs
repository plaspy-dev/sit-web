using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using SDG.SIT;

public class CUsuario : Usuario
{
    [Serializable]
    public class Horario
    {
        public int Dia { get; set; }
        public int nDesde { get; set; }
        public int nHasta { get; set; }
        public string Desde
        {
            get { return nDesde.ToString("00") + ":00"; }
            set
            {
                try { nDesde = Convert.ToInt32(value); } catch { }
            }
        }
        public string Hasta
        {
            get { return nHasta.ToString("00") + ":00"; }
            set
            {
                try { nHasta = Convert.ToInt32(value); } catch { }
            }
        }
        public bool Activo { get; set; }
        public string NombreDia
        {
            get
            {
                return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(CultureInfo.CurrentCulture.DateTimeFormat.DayNames[Dia]);
            }
        }

        public Horario(int dia)
        {
            Dia = dia;
            Activo = true;
            nHasta = 0;
            nDesde = 0;
        }

        public Horario(int dia, string desde, string hasta)
        {

            Dia = dia;
            try { nDesde = Convert.ToInt32(desde); } catch { }
            try { nHasta = Convert.ToInt32(hasta); } catch { }
            Activo = true;
        }
    }

    [Serializable]
    public class Devoluciones {
        public string ODS { get; set; }
        public string IdRepuesto { get; set; }
        public DateTime Solicitud { get; set; }
        public string NombreRepuesto {
            get {
                return Repuesto.Get(IdRepuesto).Nombre;
            }
        }

        public Devoluciones() { }
        public Devoluciones(string ods,string idrepuesto, DateTime solicitud) {
            ODS = ods;
            IdRepuesto = idrepuesto;
            Solicitud = solicitud;
        }
    }

    public const string UsuarioDomicilio = "20167";
    public const string UsuarioFabricante = "16602";
    public const string UsuarioCaducado = "15491";
    public const string UsuarioServientrega = "31471";
    public const int MaxMinutesToReturnBackItem = 60;
    public enum Grupos
    {
        Digitadores = 2,
        Tecnicos = 3,
        TecnicoCAV= 4229,
        BarraClaro=4238
    };

    protected List<Horario> horario = null;
    public DateTime? CuentaExpira { get; set; }
    public DateTime? ContrasenaExpira { get; set; }
    public string Version { get; set; }

    public int CuentaExpiraEn {
        get {
            if (CuentaExpira.HasValue) {
                return (CuentaExpira.Value.AddDays(1) - DateTime.Now).Days;
            }
            return int.MaxValue;
        }
    }
    public int ContrasenaExpiraEn {
        get {
            if (ContrasenaExpira.HasValue) {
                return (ContrasenaExpira.Value - DateTime.Now).Days;
            }
            return int.MaxValue;
        }
    }

    public CUsuario() { }

    public CUsuario(string id, string nombre, int grupo, string login) : base(id, nombre, grupo, login)
    {
    }

    public bool CanAccessMark(string idMarca) {

        if (CanAdmin())
            return true;
        string[] marcas = GetMarcas();
        if (marcas != null)
            return marcas.Contains(idMarca);
        return false;
    }

    public string[] GetMarcas() {
        return string.IsNullOrEmpty(this["marcas"]) ? null : this["marcas"].Split(',');
    }

    public string GetCaCPrincipal() {

        return this["cac"].Split(',')[0];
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

    public static void FillDropDown(DropDownList lista, Grupos grupo, params string[] parametros)
    {
        string key = "usq_" + grupo;
        foreach (string parametro in parametros)
            key += "_" + parametro;

        List<Shared> shared = (List<Shared>)Cache.Get(key);
        if (shared == null)
        {
            shared = new List<Shared>();
            if (string.IsNullOrEmpty(lista.DataSourceID))
                lista.DataSourceID = lista.Attributes["sd"];
            lista.DataBind();
            foreach (ListItem item in lista.Items)
            {
                shared.Add(new Shared(item.Value, item.Text));
            }
            lista.Attributes["sd"] = lista.DataSourceID;
            Cache.Set(key, shared);
            lista.DataSourceID = "";
        }
        else
        {
            if (!string.IsNullOrEmpty(lista.DataSourceID))
            {
                lista.Attributes["sd"] = lista.DataSourceID;
                lista.DataSourceID = "";
            }
            lista.Items.Clear();
            lista.DataSource = shared;
            lista.DataBind();
            lista.DataSource = null;
        }
    }

    public List<Devoluciones> GetDevolucion() {
        List<Devoluciones> lista = (List<Devoluciones>)Cache.Get("ud_" + Id);
        if (lista == null)
        {
            lista= new List<Devoluciones>();

            Query query = new Query("solicitud_items");

            query += "ods";
            query += "repuesto";
            query += "solicitud_devolucion";

            using (CConector conector = new CConector())
            {
                MySqlDataReader reader= conector.Query(query.GetSelect("entregadopor={0} AND entrega IS NOT NULL AND solicitud_devolucion IS NOT NULL AND devuelto IS NULL ORDER BY solicitud_devolucion DESC", null, Query.GetValor(Id)));
                if (reader != null) {
                    while (reader.Read()) {

                        lista.Add(new Devoluciones(
                            reader["ods"].ToString(),
                            reader["repuesto"].ToString(),
                            (DateTime)reader["solicitud_devolucion"]
                            ));
                    }
                }
            }
            
            Cache.Set("ud_" + Id, lista);
        }
        return lista;
    }

    public static void CleanSignature(string idUser) {
        Cache.Remove("uss_" + idUser);
    }

    public static void CleanDevolucion(string idUser) {

        Cache.Remove("ud_" + idUser);
    }

    public static void RemoveNombre(string id) {
        
        Cache.Remove("un_" + id);
        Cache.Remove("uc_" + id);
        UsuarioEquipo.Remove(id);
        string key = "usq_";
        Cache.FlushAll(key);
    }

    public bool HorarioHabil() {

        if (horario == null)
            return true;
        DateTime ahora = DateTime.Now;
        List<Horario> dias = horario.Where(x => x.Dia == (int)ahora.DayOfWeek
            && x.nDesde <= ahora.Hour && x.nHasta >= ahora.Hour).ToList();
        return dias.Count > 0;
    }

    public static string ReplaceFirst(string text, string search, string replace)
    {
      int pos = text.IndexOf(search);
      if (pos < 0)
      {
        return text;
      }
      return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
    }

    public void CheckVersion(Page pagina) {

#if DEBUG
        return;
#endif
        if (Version == "2")
            return;

        // string texto= pagina.Request.Url.ToString();
        string app = pagina.ResolveUrl("~/");

        if (string.IsNullOrEmpty(Version)) {  // verificamos que sea final
            if (app.Contains("beta")) {
                Usuario.EndSession();
                pagina.Response.Redirect(ReplaceFirst(pagina.Request.Url.PathAndQuery,"sitbeta", "sitw"));
            }
        } else if(Version=="1") { // solo beta
            if (!app.Contains("beta")) {
                Usuario.EndSession();
                pagina.Response.Redirect(ReplaceFirst(pagina.Request.Url.PathAndQuery, "sitw", "sitbeta"));
            }
        }
    }

    public bool EquipoRegistrado() {

        if (GetGrupo() == 0 || GetPermisosRaiz("~/App_Code/UsuarioEquipo.cs") > 0)
            return true;
#if DEBUG
        return true;
#endif
        return UsuarioEquipo.EquipoRegistrado(GetID());
    }

    public override bool CanAccess() {
        
        // esta en su horario habil.
        if (Usuario.GetCurrentURL() == "~/inicio.aspx")
            return true;
        if (HorarioHabil() && EquipoRegistrado() && (GetPermisosRaiz("~/App_Code/IE8.cs") > 0 || !UsuarioEquipo.IsIE8orLower(HttpContext.Current.Request.UserAgent)))
            return base.CanAccess();
        if (HttpContext.Current.Request.Url.AbsolutePath.Contains(".asmx"))
            return true;
        return false;
    }

    public static bool HasSignature(string id) {

        if (string.IsNullOrEmpty(id))
            return false;
        bool? signature = (bool?)Cache.Get("uss_" + id);
        if (signature == null) {
            using (CConector conector = new CConector())
                signature = conector.QueryString("SELECT hassignature FROM usuarios WHERE id=" + id)=="1";
            Cache.Set("uss_" + id, signature);
        }
        return signature==null ? false : signature.Value;
    }

    public static string GetIdCACsUsuario(string id)
    {
        if (string.IsNullOrEmpty(id))
            return "";
        string idCAC = (string)Cache.Get("uc_" + id);
        if (string.IsNullOrEmpty(idCAC))
        {
            using (CConector conector = new CConector())
                idCAC = conector.QueryString("SELECT descripcion FROM usuarios WHERE id=" + id);
            Cache.Set("uc_" + id, idCAC);
        }
        return idCAC;
    }

    public static string GetIdCACPrincipalUsuario(string id) {

        string cac = GetIdCACsUsuario(id);
        return cac==null ? cac : cac.Split(',')[0];
    }

    public static string GetCACUsuario(string id)
    {
        string idCAC= GetIdCACPrincipalUsuario(id);
        if (string.IsNullOrEmpty(idCAC))
            return "";
        return Shared.Get(idCAC).Nombre;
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

    public static string GetIdUsuario(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
            return "";
        string id = (string)Cache.Get("un_" + nombre);
        if (string.IsNullOrEmpty(id))
        {
            using (CConector conector = new CConector())
                id = conector.QueryString("SELECT id FROM usuarios WHERE nombre=" + Query.GetValor(nombre) + " AND estado IS NULL");
            Cache.Set("un_" + nombre, id);
        }
        return id;
    }

    override protected Usuario ValidateUser(string usuario, string passwd) {

        bool expirado=false;
        return ValidateUser(usuario, passwd, ref expirado);
    }

    public static CUsuario GetUsuario(string idUser) {

        if (string.IsNullOrEmpty(idUser))
            return null;

        using (CConector conector = new CConector())
        {
            MySqlDataReader reader = conector.Query("SELECT id,nombre,grupo,estado,descripcion,ucambio,expira,nuevo_computador,vigencia,archivo,estados,marcas,version,login FROM usuarios WHERE id=" + Query.GetValor(idUser));
            if (reader != null && reader.Read()) {

                string id = reader["id"].ToString();
                int grupo = Convert.ToInt32(reader["grupo"]);

                CUsuario pUsuario = new CUsuario(id, reader["nombre"].ToString(), grupo, reader["login"].ToString());
                pUsuario["cac"] = reader["descripcion"].ToString();
                pUsuario["estados"] = reader["estados"].ToString();
                pUsuario["archivo"] = reader["archivo"].ToString();
                pUsuario["marcas"] = reader["marcas"].ToString();
                pUsuario.Version = reader["version"].ToString();

                try { pUsuario.CuentaExpira = (DateTime)reader["vigencia"]; } catch { }
                try { if (reader["expira"].ToString() != "0") pUsuario.ContrasenaExpira = ((DateTime)reader["ucambio"]).AddDays(Convert.ToInt32(reader["expira"])); } catch { }

                if (grupo > 0)
                {
                    reader = conector.Query("SELECT url,permiso FROM permisoscc WHERE grupo=" + Query.GetValor(grupo.ToString()));
                    if (reader != null)
                    {
                        while (reader.Read())
                        {
                            pUsuario.SetPermiso(reader["url"].ToString(), Convert.ToInt32(reader["permiso"]));
                        }
                    }
                    // agregmos los permisos extras
                    pUsuario.AddPermiso("__no__", "Contraseña", "~/contrasena.aspx", 1);
                    if (pUsuario["archivo"] == "1")
                        pUsuario.AddPermiso("__no__", "archivo", "~/sit/archivo.ashx", 1);
                    if (pUsuario.GetPermisosRaiz("~/sit/ingreso.aspx") > 0) // agregamos a motorola
                        pUsuario.AddPermiso("__no__", "archivo", "~/motorola/respuesta.aspx", 1);
                }

                Query query = new Query("usuariosh");

                query += "dia";
                query += "entrada";
                query += "salida";

                reader = conector.Query(query.GetSelect("usuario=" + Query.GetValor(pUsuario.GetID())));
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        if (pUsuario.horario == null)
                            pUsuario.horario = new List<Horario>();
                        pUsuario.horario.Add(new Horario(Convert.ToInt32(reader["dia"]), reader["entrada"].ToString(), reader["salida"].ToString()));
                    }
                }
                return pUsuario;
            }
        }
        return null;
    }

    public static Usuario ValidateUser(string usuario, string passwd, ref bool expirado)
    {
        if (passwd.Length > 0 && usuario.Length > 0)
        {
            using (CConector conector = new CConector())
            {
                MySqlDataReader reader = conector.Query("SELECT id,nombre,grupo,estado,descripcion,ucambio,expira,nuevo_computador,vigencia,archivo,estados,marcas,version FROM usuarios WHERE login=" + Query.GetValor(usuario) + " AND (contrasena=" + Query.GetValor(passwd) + " OR contrasena=PASSWORD(" + Query.GetValor(passwd) + ")) AND estado IS NULL");
                if (reader != null && reader.Read())
                {
                    string id = reader["id"].ToString();
                    int grupo = Convert.ToInt32(reader["grupo"]);

                    CUsuario pUsuario = new CUsuario(id, reader["nombre"].ToString(), grupo, usuario);
                    pUsuario["cac"] = reader["descripcion"].ToString();
                    pUsuario["estados"] = reader["estados"].ToString();
                    pUsuario["archivo"] = reader["archivo"].ToString();
                    pUsuario["marcas"] = reader["marcas"].ToString();
                    pUsuario.Version = reader["version"].ToString();

                    try { 
                        pUsuario.CuentaExpira= (DateTime)reader["vigencia"];
                        if (DateTime.Now > pUsuario.CuentaExpira.Value.AddSeconds(86399))
                        {
                            expirado = true;
                            return null;
                        }
                    } catch {}
                    try { if(reader["expira"].ToString()!="0") pUsuario.ContrasenaExpira=((DateTime)reader["ucambio"]).AddDays(Convert.ToInt32(reader["expira"])); } catch {}
                    if (reader["ucambio"] == DBNull.Value || pUsuario.ContrasenaExpiraEn<0) // nunca la ha cambiado o ya expiro
                    {
                        pUsuario.SetForceURL("~/Contrasena?m=1");
                    }

                    CConector.SetCookie("usuario", usuario);
                    Cache.Remove("iiu" + pUsuario.GetLogin().ToLower());

                    // obtenemos la fecha de ingreso
                    UsuarioEquipo.UpdateUsuario(pUsuario.GetID(), reader["nuevo_computador"].ToString()=="1");
                    conector.QueryMod("UPDATE usuarios SET acceso=SYSDATE(),nuevo_computador=NULL WHERE id=" + Query.GetValor(id));
                    reader = conector.Query("SELECT acceso FROM usuarios WHERE id=" + Query.GetValor(id) + " AND (estado IS NULL OR estado!=-1)");
                    if (reader != null && reader.Read())
                    {
                        HttpContext.Current.Response.Cookies["contrasena"].Value = HttpUtility.UrlEncode(Crypt.Encriptar3DES(passwd, GetKeyPassword((DateTime)reader["acceso"])));
                        // CConector.SetCookie("contrasena", Crypt.Encriptar3DES(passwd, GetKeyPassword((DateTime)reader["acceso"])), DateTime.Now.AddDays(2));
                    }

                    if (grupo > 0)
                    {
                        reader = conector.Query("SELECT url,permiso FROM permisoscc WHERE grupo=" + Query.GetValor(grupo.ToString()));
                        if (reader != null)
                        {
                            while (reader.Read())
                            {
                                pUsuario.SetPermiso(reader["url"].ToString(), Convert.ToInt32(reader["permiso"]));
                            }
                        }
                        // agregmos los permisos extras
                        pUsuario.AddPermiso("__no__", "Contraseña", "~/contrasena.aspx", 1);
                        if (pUsuario["archivo"]=="1")
                            pUsuario.AddPermiso("__no__", "archivo", "~/sit/archivo.ashx", 1);
                        if(pUsuario.GetPermisosRaiz("~/sit/ingreso.aspx")>0) // agregamos a motorola
                            pUsuario.AddPermiso("__no__", "archivo", "~/motorola/respuesta.aspx", 1);
                        /*pUsuario.AddPermiso("__no__", "formato", "~/formatos/formato.ashx", 1);
                        pUsuario.AddPermiso("__no__", "formato", "~/webservices/servicios.asmx", 1);*/
                    }

                    Query query = new Query("usuariosh");

                    query += "dia";
                    query += "entrada";
                    query += "salida";

                    reader = conector.Query(query.GetSelect("usuario=" + Query.GetValor(pUsuario.GetID())));
                    if (reader != null)
                    {
                        while (reader.Read())
                        {
                            if (pUsuario.horario == null)
                                pUsuario.horario = new List<Horario>();
                            pUsuario.horario.Add(new Horario(Convert.ToInt32(reader["dia"]), reader["entrada"].ToString(), reader["salida"].ToString()));
                        }
                    }
                    return pUsuario;
                }
            }
        }
        return null;
    }

    override protected Usuario ValidateUser()
    {
/*#if DEBUG
            return ValidateUser( "administrador", "a");
#endif*/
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

    public static new void EndSession() {

        CUsuario usuario = (CUsuario)CUsuario.GetInstance(false);
        if (usuario != null) {

            using (CConector conector = new CConector()) {
                conector.QueryMod(new Query("chat_status").GetDelete("usuario=" + usuario.GetID()));
            }
        }
        Usuario.EndSession();
    }

    public void CheckURLCallCenter() {

        // verificamos que el usuario no pueda ingresar a nada mas que la URL actual
        if (!string.IsNullOrEmpty((string)HttpRuntime.Cache["forceurl_" + Id]))
        {
            CURLs url = new CURLs(HttpRuntime.Cache["forceurl_" + Id].ToString(), "", "");
            if (HttpContext.Current.Request.Url.ToString().ToLower().IndexOf(HttpUtility.UrlDecode(url.FullURL).Replace(" ", "+")) == -1)
            {// es la misma
                HttpContext.Current.Response.Redirect(HttpRuntime.Cache["forceurl_" + Id].ToString());
            }
        }
    }
}
