using System;
using System.Xml;
using System.Text;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using System.ComponentModel;

[Serializable]
public class Consulta
{
    public enum Tipo {
        Planilla=1,
        Claim,
        Fabricante
    }

    [Serializable]
    public class Columna {
        [Flags]
        public enum Tipos
        {
            Texto,
            Entero,
            Real,
            FechaHora,
            Hora,
            Fecha,
            Dinero,
            NoHtmlEncode=8
        };

        [Flags]
        public enum Enabled
        {
            CAMPO_CAC = 1,
            CAMPO_FECHAINICIAL = 2,
            CAMPO_GUIA = 4,
            CAMPO_FECHAFINAL = 8,
            CAMPO_DIGITADOR = 16,
            CAMPO_CAC_NO_OBLIGATORIO = 32,
            CAMPO_MARCA = 64,
            CAMPO_REGIONALES = 128,
            CAC_OBLIGATORIO = 256,
            CAMPO_CONDICION_INGRESO = 512,
            CAMPO_ESTADO_FINAL = 1024
        }

        public string Titulo { get; set; }
        public string Valor { get; set; }
        [DefaultValue(Tipos.Texto)]
        public Tipos Tipo { get; set;}
        [DefaultValue("")]
        public string CssClass { get; set; }
        [DefaultValue(true)]
        public bool Visible { get; set; }
        [DefaultValue(false)]
        public bool DisplayOnPrint { get; set; }
        public Columna() {
            Visible = true;
        }
    }

    [Serializable]
    public class Variable {

        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Metodo { get; set; }
        public string Argumento { get; set; }
        public string ParentJoin { get; set; }
        public string Join { get; set; }

        public Variable(string nombre,string parentjoin, XmlNodeList nodos) {
            Nombre = nombre;
            ParentJoin = parentjoin;
            foreach (XmlNode child in nodos) {
                switch(child.Name.ToLower()) {
                    case "metodo":
                        Metodo = child.InnerText;
                        break;
                    case "argumento":
                        Argumento = child.InnerText;
                        break;
                    case "join":
                        if(child.InnerText!="false")
                            Join = child.InnerText;
                        break;
                    case "#text":
                        Descripcion = child.InnerText.Trim();
                        break;
                }
            }
        }

        public static List<Variable> Get() {

            List<Variable> variables = (List<Variable>)HttpRuntime.Cache.Get("variables");
            if (variables == null)
            {
                variables = new List<Variable>();
                XmlDocument xDoc = new XmlDocument();
                xDoc.Load(HttpContext.Current.Server.MapPath("~/variables2.xml"));

                foreach (XmlNode child in xDoc.ChildNodes)
                {
                    if (child.Name == "variables2")
                    {
                        foreach (XmlNode tablas in child.ChildNodes)
                        {
                            string sintaxis = "";
                            foreach (XmlNode vars in tablas.ChildNodes)
                            {
                                switch (vars.Name.ToLower())
                                {
                                    case "titulo":
                                        break;
                                    case "sintaxis":
                                        sintaxis = vars.InnerText;
                                        break;
                                    default:
                                        Variable info = new Variable("$" + tablas.Name + "." + vars.Name, sintaxis, vars.ChildNodes);
                                        variables.Add(info);
                                        break;
                                }
                            }
                        }
                    }
                }
                HttpRuntime.Cache.Insert("variables", variables, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
            }
            return variables;
        }
    }

    private string _FinalQuery=null;

    [XmlIgnore]
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Query { get; set; }
    [XmlIgnore]
    public string FinalQuery { get {
            if (_FinalQuery == null)
                ParseQuery();
            return _FinalQuery;
        } }
    public string IdEnabled { get { return Id + "," + Enabled; } }
    [DefaultValue(0)]
    public int Usuario { get; set; }
    [DefaultValue(0)]
    public int Enabled { get; set; }
    public string Usuarios { get; set; }
    public string Grupos { get; set; }
    [XmlIgnore]
    public string Ruta { get; set; }
    public SerializableDictionary<string, string> Atributos { get; set; }
    public List<Columna> Columnas { get; set; }

    public Consulta() {
        Atributos = new SerializableDictionary<string, string>();
        Columnas = new List<Columna>();
    }

    [System.Obsolete("Ahora las consultas estan en la base de datos, los datos estan serializados no es necesario este constructor", false)]
    public Consulta(string ruta, int id)
	{
        Id = id.ToString();
        Ruta = ruta;
        Atributos = new SerializableDictionary<string, string>();
        Columnas = new List<Columna>();

        XmlDocument xDoc = new XmlDocument();
        xDoc.Load(ruta);

        foreach (XmlNode child in xDoc.ChildNodes)
        {
            if (child.Name == "consulta")
            {
                foreach (XmlNode variables in child.ChildNodes)
                {
                    switch (variables.Name.ToLower()) { 
                        case "nombre":
                            Nombre = variables.InnerText;
                            break;
                        case "usuario":
                            Usuario = Convert.ToInt32(variables.InnerText);
                            break;
                        case "enable":
                            Enabled = Convert.ToInt32(variables.InnerText);
                            break;
                        case "query":
                            Query = variables.InnerText;
                            break;
                        case "columna":
                            LoadColumna(variables.ChildNodes);
                            break;
                        case "usuarios":
                            Usuarios = variables.InnerText.Trim();
                            break;
                        case "grupos":
                            Grupos = variables.InnerText.Trim();
                            break;
                        default:
                            Atributos[variables.Name.ToLower()] = variables.InnerText;
                            break;
                    }
                }
                break;
            }
        }
        ParseQuery();
	}

    protected string ParseField(List<Variable> variables, ref List<string> joins, string campo) {

        int pos=campo.IndexOf('$');
        if (pos==-1) // no es una variable
            return SDG.Componentes.Query.GetValor(campo);
        foreach (Variable var in variables)
        {
            if (campo.Contains(var.Nombre))
            {
                string indice = "";
                string cuenta=(joins.Count+1).ToString();
                pos= campo.IndexOf(var.Nombre + "[");
                if(pos!=-1) { // es una variable con variables
                    int final= campo.IndexOf("]", pos);
                    if (final != -1)
                    {
                        indice = campo.Substring(pos + var.Nombre.Length+1, final - pos - var.Nombre.Length-1);
                        string corchetes = campo.Substring(pos + var.Nombre.Length, final - pos - var.Nombre.Length + 1);
                        campo = campo.Replace(var.Nombre + corchetes, var.Metodo.Replace("%0", indice).Replace("%%d", cuenta));
                    }
                } else campo = campo.Replace(var.Nombre, var.Metodo.Replace("%0", "0").Replace("%%d", cuenta));

                if (!joins.Contains(var.ParentJoin.Replace("%%d", cuenta)))
                    joins.Add(var.ParentJoin.Replace("%%d", cuenta));
                if (var.Join != null && !joins.Contains(var.Join.Replace("%%d", cuenta).Replace("%0", indice)))
                    joins.Add(var.Join.Replace("%%d", cuenta).Replace("%0", indice));
                if (!campo.Contains('$'))
                    break;
            }
        }
        return campo;
    }

    protected void ParseQuery() {
        
        Regex regQuery = new Regex("[^a-zA-Z0-9]");

        List<Variable> variable= Variable.Get();
        List<string> joins = new List<string>();
        string variables = "";
        foreach (Columna columna in Columnas) {
            variables += "," + ParseField(variable, ref joins,columna.Valor)
                        + " AS " + 
                        SDG.Componentes.Query.GetValor(regQuery.Replace(columna.Titulo.Normalize(NormalizationForm.FormD), ""));
        }
        _FinalQuery = Query;
        foreach (string join in joins) {
            if (string.IsNullOrEmpty(join))
                continue;
            if (!_FinalQuery.Contains(join))
                _FinalQuery = _FinalQuery.Replace("WHERE", " " + join + " WHERE");
        }
        _FinalQuery =
            _FinalQuery.Replace("ods.*", variables.Length == 0 ? "" : variables.Remove(0, 1));
    }

    public Columna LoadColumna(XmlNodeList atributos) {
        Columna columna = new Columna();
        foreach (XmlNode nodo in atributos) {
            switch (nodo.Name.ToLower()) {
                case "titulo":
                    columna.Titulo = nodo.InnerText.Trim();
                    break;
                case "valor":
                    columna.Valor = nodo.InnerText.Trim();
                    break;
                case "cssclass":
                    columna.CssClass = nodo.InnerText.Trim();
                    break;
                case "tipo":
                    try
                    {
                        columna.Tipo = (Columna.Tipos)Convert.ToInt32(nodo.InnerText);
                    }
                    catch { }
                    break;
                case "visible":
                    columna.Visible = nodo.InnerText=="true";
                    break;
                case "displayonprint":
                    columna.DisplayOnPrint = nodo.InnerText == "true";
                    break;
            }
        }
        if (string.IsNullOrEmpty(columna.Titulo)) 
            return null;
        Columnas.Add(columna);
        return columna;
    }

    public bool CheckPermisos(CUsuario usuario) {
        // int permisos
        bool canAccess = true;
        try
        {
            if (!string.IsNullOrEmpty(Usuarios)) {
                canAccess = Usuarios.Split(',').Contains(usuario.Id.ToString());
            }
            if(!canAccess && !string.IsNullOrEmpty(Grupos)) {
                canAccess= Grupos.Split(',').Contains(usuario.Grupo.ToString());
            }
            if (!canAccess) {
                int permiso = Convert.ToInt32(Atributos["permisos"]);
                canAccess= (permiso & usuario.GetPermisos()) == permiso;
            }
        } catch { }
        return canAccess;
    }

    public static List<Consulta> GetConsultas(CUsuario usuario)
    {
        // , int permisos
        List<Consulta> consultas = GetConsultas().Where(x=> x.CheckPermisos(usuario)).ToList();
        return consultas;
    }

    [System.Obsolete("Ahora las consultas estan en la base de datos", false)]
    public static List<Consulta> GetOldConsultas(Tipo tipo) {

        List<Consulta> consultas = new List<Consulta>();
        string path = "planillas";
        if (tipo == Tipo.Claim)
            path = "claims";
        else if (tipo == Tipo.Fabricante)
            path = "fabricante";
        int pos = 0;
        foreach (string ruta in Directory.GetFiles(HttpContext.Current.Server.MapPath("~/consultas/" + path + "/"), "*.xml"))
        {
            consultas.Add(new Consulta(ruta, pos));
            pos++;
        }
        return consultas;
    }

    public static List<Consulta> GetConsultas() {

        List<Consulta> consultas = (List<Consulta>)HttpRuntime.Cache.Get("consultas");
        if (consultas == null)
        {
            List<Shared> sharedConsultas = Shared.Get(Shared.Tipos.Consultas);
            sharedConsultas= sharedConsultas.Where(x => x.parametro1 == (int)Tipo.Planilla).ToList();
            consultas = new List<Consulta>();
            foreach (Shared info in sharedConsultas) {
                Consulta consulta = Serializar.DesSerializeXML<Consulta>(info.Descripcion, false, false);
                consulta.Id = info.Id;
                consultas.Add(consulta);
            }
            HttpRuntime.Cache.Insert("planillas", consultas, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return consultas;
    }

    public static List<Consulta> GetClaims() {

        List<Consulta> consultas = (List<Consulta>)HttpRuntime.Cache.Get("claims");
        if (consultas == null)
        {
            List<Shared> sharedConsultas = Shared.Get(Shared.Tipos.Consultas);
            sharedConsultas = sharedConsultas.Where(x => x.parametro1 == (int)Tipo.Claim).ToList();
            consultas = new List<Consulta>();
            foreach (Shared info in sharedConsultas)
            {
                Consulta consulta = Serializar.DesSerializeXML<Consulta>(info.Descripcion, false, false);
                consulta.Id = info.Id;
                consultas.Add(consulta);
            }
            HttpRuntime.Cache.Insert("claims", consultas, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return consultas;
    }

    public static List<Consulta> GetFabricante() {

        List<Consulta> consultas = (List<Consulta>)HttpRuntime.Cache.Get("fabricante");
        if (consultas == null)
        {
            List<Shared> sharedConsultas = Shared.Get(Shared.Tipos.Consultas);
            sharedConsultas = sharedConsultas.Where(x => x.parametro1 == (int)Tipo.Fabricante).ToList();
            consultas = new List<Consulta>();
            foreach (Shared info in sharedConsultas)
            {
                Consulta consulta = Serializar.DesSerializeXML<Consulta>(info.Descripcion, false, false);
                consulta.Id = info.Id;
                consultas.Add(consulta);
            }
            HttpRuntime.Cache.Insert("fabricante", consultas, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return consultas;
    }

    public static void CleanConsultas() {

        Shared.Remove(Shared.Tipos.Consultas);
        HttpRuntime.Cache.Remove("variables");
        HttpRuntime.Cache.Remove("planillas");
        HttpRuntime.Cache.Remove("claims");
        HttpRuntime.Cache.Remove("fabricante");
    }
}
