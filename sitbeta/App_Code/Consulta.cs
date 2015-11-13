using System;
using System.Xml;
using System.Text;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using System.Text.RegularExpressions;

[Serializable]
public class Consulta
{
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
            Currency,
            NoHtmlEncode=8
        };
        public string Titulo { get; set; }
        public string Valor { get; set; }
        public Tipos Tipo { get; set;}
        public string CssClass { get; set; }
        public bool Visible { get; set; }
        public bool DisplayOnPrint { get; set; }
        public Columna() {
            Visible = true;
        }
    }

    [Serializable]
    public class Variable {

        public string Nombre { get; set; }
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

    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Query { get; set; }
    public string FinalQuery { get; set; }
    public string IdEnabled { get { return Id + "," + Enabled; } }
    public int Usuario { get; set; }
    public int Enabled { get; set; }
    public string Ruta { get; set; }
    public Dictionary<string, string> Atributos { get; set; }
    public List<Columna> Columnas { get; set; }

	public Consulta(string ruta, int id)
	{
        Id = id.ToString();
        Ruta = ruta;
        Atributos = new Dictionary<string, string>();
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
        FinalQuery = Query;
        foreach (string join in joins) {
            if (string.IsNullOrEmpty(join))
                continue;
            if (!FinalQuery.Contains(join))
                FinalQuery= FinalQuery.Replace("WHERE", " " + join + " WHERE");
        }
        FinalQuery = 
            FinalQuery.Replace("ods.*", variables.Length == 0 ? "" : variables.Remove(0, 1));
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

    public bool CheckPermisos(int permisos) {
        try
        {
            int permiso=Convert.ToInt32(Atributos["permisos"]);
            return (permiso&permisos)==permiso;
        } catch { }
        return true;
    }

    public static List<Consulta> GetConsultas(int permisos)
    {
        List<Consulta> consultas = GetConsultas().Where(x=> x.CheckPermisos(permisos)).ToList();
        return consultas;
    }

    public static List<Consulta> GetConsultas() {

        List<Consulta> consultas = (List<Consulta>)HttpRuntime.Cache.Get("consultas");
        if (consultas == null)
        {
            consultas = new List<Consulta>();
            int pos = 0;
            foreach (string ruta in Directory.GetFiles(HttpContext.Current.Server.MapPath("~/consultas/planillas/"), "*.xml"))
            {
                consultas.Add(new Consulta(ruta, pos));
                pos++;
            }
            HttpRuntime.Cache.Insert("planillas", consultas, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return consultas;
    }

    public static List<Consulta> GetClaims() {

        List<Consulta> consultas = (List<Consulta>)HttpRuntime.Cache.Get("claims");
        if (consultas == null)
        {
            consultas = new List<Consulta>();
            int pos = 0;
            foreach (string ruta in Directory.GetFiles(HttpContext.Current.Server.MapPath("~/consultas/claims/"), "*.xml"))
            {
                consultas.Add(new Consulta(ruta, pos));
                pos++;
            }
            HttpRuntime.Cache.Insert("claims", consultas, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return consultas;
    }

    public static List<Consulta> GetFabricante() {

        List<Consulta> consultas = (List<Consulta>)HttpRuntime.Cache.Get("fabricante");
        if (consultas == null)
        {
            consultas = new List<Consulta>();
            int pos = 0;
            foreach (string ruta in Directory.GetFiles(HttpContext.Current.Server.MapPath("~/consultas/fabricante/"), "*.xml"))
            {
                consultas.Add(new Consulta(ruta, pos));
                pos++;
            }
            HttpRuntime.Cache.Insert("fabricante", consultas, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return consultas;
    }
}
