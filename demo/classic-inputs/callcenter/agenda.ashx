<%@ WebHandler Language="C#" Class="agenda" %>

using System;
using System.Web.SessionState;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public class agenda : IHttpHandler, IRequiresSessionState {

    [Serializable]
    public class Evento {
        public string id {get;set;}
        public string title{get;set;}
        public bool allDay { get { return false; } }
        public DateTime start { get; set; }
        public DateTime end { get; set; }
        /*public string backgroundColor { get { return "#FF0000";  } }
        public string color { get { return "#00FF00"; } }
        public string textColor { get { return "#0000FF"; } }
        public string borderColor { get { return "#0000FF"; } }
        public string className { get; set; }*/
    }
    
    public void ProcessRequest (HttpContext context) {
        
        if (string.IsNullOrEmpty(context.Request.QueryString["start"]) 
            || string.IsNullOrEmpty(context.Request.QueryString["end"])
            || string.IsNullOrEmpty(context.Request.QueryString["m"])
            || string.IsNullOrEmpty(context.Request.QueryString["c"]))
            throw new HttpException(404, "Page not found");

        // cambiar por un try usuario
        // Usuario.GetInstance();

        DateTime desde,hasta;
        try
        {
            desde = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(Convert.ToInt32(context.Request.QueryString["start"]));
            hasta = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(Convert.ToInt32(context.Request.QueryString["end"]));
        } catch {
            throw new HttpException(404, "Page not found");
        }
        
        List<Evento> eventos = new List<Evento>();

        using (CConector conector = new CConector())
        {
            Query query = new Query("seguimiento_domicilio");

            query += "seguimiento";
            query+="contato";
            query+="direccion";
            query+="barrio";
            query+="ciudad";
            query+="telefono";
            query+="fecha";
            query+="mensajero";

            MySqlDataReader reader= conector.Query(query.GetSelect(
                string.Format("fecha BETWEEN {0} AND {1}"
                    + " AND ({2}=0 OR seguimiento_domicilio.mensajero={2})"
                    + " AND ({3}=0 OR seguimiento_domicilio.ciudad={3})"
                    , Query.GetValor(Conector.GetMySQLDateFormat(desde, true))
                    , Query.GetValor(Conector.GetMySQLDateFormat(hasta, true))
                    , context.Request.QueryString["m"]
                    , context.Request.QueryString["c"]
                )));
            if (reader != null)
            {
                while (reader.Read())
                {
                    Evento info = new Evento();
                    info.id = reader["seguimiento"].ToString();
                    info.title =  reader["contato"].ToString() + " : " + reader["direccion"].ToString();
                    info.start = (DateTime)reader["fecha"];
                    info.end = info.start.AddHours(2);
                    // reader["mensajero"];
                    eventos.Add(info);
                }
            }
        }

        context.Response.ContentType = "text/plain";
        context.Response.Write(JsonConvert.SerializeObject(eventos));
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}