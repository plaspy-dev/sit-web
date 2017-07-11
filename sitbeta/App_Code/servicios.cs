using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using System.Text.RegularExpressions;

/// <summary>
/// Descripción breve de servicios
/// </summary>
[WebService(Namespace = "https://service.example.invalid/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
[System.Web.Script.Services.ScriptService]
public class servicios : System.Web.Services.WebService
{

    public class JSon
    {
        public String item { set; get; }
        public String value { set; get; }
        public JSon()
        {
        }
        public JSon(String id, String nombre)
        {
            item = nombre;
            value = id;
        }
    }

    public servicios()
    {

        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    public List<JSon> GetClientes(String q) {

        List<JSon> lista = new List<JSon>();
        using (CConector conector = new CConector())
        {
            string query = "SELECT documento,CONCAT(documento, ' - ', cliente.nombre) AS nombre,cac.nombre AS cac FROM cliente LEFT JOIN shared AS cac ON (cac.id=cliente.cac) WHERE 1 ";
            string[] split = q.Trim().Split(new Char[] { ' ', '\0' });

            for (int i = 0; i < split.Length; i++)
            {
                if (split[i].Length > 0)
                { // verificamos que no este vacio
                    query += String.Format(" AND (documento LIKE '{0}%' OR cliente.nombre LIKE '%{0}%' )", split[i]);
                }
            }
            query += " ORDER BY nombre LIMIT 20;";
            MySqlDataReader reader = conector.Query(query);
            if (reader != null)
            {
                while (reader.Read())
                {
                    string nombre= reader["nombre"].ToString();
                    if (!string.IsNullOrEmpty(reader["cac"].ToString()))
                        nombre += " - " + reader["cac"].ToString();
                    lista.Add(new JSon(reader["documento"].ToString(), nombre));
                }
                reader.Close();
            }
        }
        return lista;
    }

    [WebMethod]
    public List<JSon> GetTecnicos(String q) {

        List<JSon> lista = new List<JSon>();
        using (CConector conector = new CConector())
        {
            string g = string.Format(" AND grupo IN ({0},{1},{2},{3}) ", (int)CUsuario.Grupos.Tecnicos, (int)CUsuario.Grupos.TecnicoCAV, (int)CUsuario.Grupos.Digitadores, (int)CUsuario.Grupos.AsistenteOperativo);
            string query = "SELECT id,CONCAT(RIGHT(documento,4),' - ',nombre) AS nombre FROM usuarios WHERE estado IS NULL " + g;
            string[] split = q.Trim().Split(new Char[] { ' ', '\0' });

            for (int i = 0; i < split.Length; i++)
            {
                if (split[i].Length > 0)
                { // verificamos que no este vacio
                    query += String.Format(" AND nombre LIKE '%{0}%' ", split[i]);
                }
            }
            query += " ORDER BY nombre LIMIT 20;";
            MySqlDataReader reader = conector.Query(query);
            if (reader != null)
            {
                while (reader.Read())
                {
                    lista.Add(new JSon(reader["id"].ToString(), reader["nombre"].ToString()));
                }
                reader.Close();
            }
        }
        return lista;
    }

    [WebMethod]
    public List<JSon> GetUsuarios(String q, string g)
    {
        List<JSon> lista = new List<JSon>();
        using (CConector conector = new CConector())
        {
            if (!string.IsNullOrEmpty(g)) // filtro por grupo
                g = string.Format(" AND grupo={0}", Query.GetValor(g));
            else g = "";
            string query = "SELECT id,CONCAT(login, ' - ', nombre) AS nombre FROM usuarios WHERE estado IS NULL " + g;
            string[] split = q.Trim().Split(new Char[] { ' ', '\0' });

            for (int i = 0; i < split.Length; i++)
            {
                if (split[i].Length > 0)
                { // verificamos que no este vacio
                    query += String.Format(" AND nombre LIKE '%{0}%' ", split[i]);
                }
            }
            query += " ORDER BY nombre LIMIT 20;";
            MySqlDataReader reader = conector.Query(query);
            if (reader != null)
            {
                while (reader.Read())
                {
                    lista.Add(new JSon(reader["id"].ToString(), reader["nombre"].ToString()));
                }
                reader.Close();
            }
        }
        return lista;
    }

    [WebMethod]
    public List<JSon> GetRepuestos(string m, String q)
    {
        List<JSon> lista = new List<JSon>();
        using (CConector conector = new CConector())
        {
            string query = string.Format("SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre FROM items WHERE szReservado!=-1 AND (nReservado={0} OR FIND_IN_SET('{0}',szReservado)!=0) ", m);
            string[] split = q.Trim().Split(new Char[] { ' ', '\0' });

            for (int i = 0; i < split.Length; i++)
            {
                if (split[i].Length > 0)
                { // verificamos que no este vacio
                    query += String.Format(" AND (nombre LIKE '%{0}%' OR descripcion LIKE '%{0}%' OR codigo LIKE '%{0}%') ", split[i]);
                }
            }
            query += " ORDER BY nombre LIMIT 20;";
            MySqlDataReader reader = conector.Query(query);
            if (reader != null)
            {
                while (reader.Read())
                {
                    lista.Add(new JSon(reader["id"].ToString(), reader["nombre"].ToString()));
                }
                reader.Close();
            }
        }
        return lista;
    }

    [WebMethod]
    public List<JSon> GetParametros(string q, int t)
    {
        string[] palabras = q.Trim().Split(' ');
        string pattern = "";
        foreach (string palabra in palabras)
        {

            pattern += string.Format("(?=.*{0}.*)", palabra);
        }

        Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase);
        List<JSon> lista = new List<JSon>();
        List<Shared> resultado = Shared.Get((Shared.Tipos)t).Where(x => (rgx.Match(x.Nombre).Success || rgx.Match(x.Descripcion).Success) && x.szReservado != "-2").OrderBy(x => x.Nombre).ToList();
        foreach (Shared info in resultado)
        {
            lista.Add(new JSon(info.Id, info.Nombre + " - " + info.Descripcion));
        }
        return lista;
    }

    [WebMethod]
    public List<JSon> GetModelos(string q)
    {
        return GetParametros(q, (int)Shared.Tipos.Modelos);
        /*string[] palabras = q.Trim().Split(' ');
        string pattern= "";
        foreach (string palabra in palabras) { 

            pattern+=string.Format("(?=.*{0}.*)", palabra);
        }

        Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase);
        List<JSon> lista = new List<JSon>();
        List<Shared> resultado = Shared.Get(Shared.Tipos.Modelos).Where(x => (rgx.Match(x.Nombre).Success || rgx.Match(x.Descripcion).Success) && x.szReservado!="-2").OrderBy(x => x.Nombre).ToList();
        foreach (Shared info in resultado)
        {
            lista.Add(new JSon(info.Id, info.Nombre + " - " + info.Descripcion));
        }
        return lista;*/
    }
}

