<%@ WebHandler Language="C#" Class="checkbus" %>

using System;
using System.Web;
using System.Collections;
using System.Collections.Generic;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public class checkbus : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        
        context.Server.ScriptTimeout= Configuracion.CONSULTA_TIMEOUT*1000;
        context.Response.ContentType = "text/plain";
        using (CConector conector = new CConector()) {

            conector.StartTransaction();
            DateTime now = DateTime.Now;
            
            Query query = new Query("webservices_bus");
            
            /*query["transmision"] = Query.GetMySQLDateFormat(now, true);
            if (conector.QueryMod(query.GetUpdate()) == -1)
            {
                context.Response.Write(conector.LastError);
            }
            query = new Query("webservices_bus");*/
            
            query += "id";

            MySqlDataReader reader = conector.Query(query.GetSelect("transmision IS NULL OR (resultado IS NULL AND nextTry<SYSDATE())"));
            // reader = conector.Query(query.GetSelect("id=5223"));

            if (reader != null) {
                List<string> ids= new List<string>();
                while (reader.Read())
                    ids.Add(reader["id"].ToString());
                foreach(string id in ids) {
                    context.Response.Write("Actualizando " + id + ": ");
                    object resultado= ESB.ConsumeMessage(conector, id);
                    context.Response.Write(resultado);
                    context.Response.Write(Environment.NewLine);
                }
            }
            conector.Commit();
        }
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}