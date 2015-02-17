<%@ WebHandler Language="C#" Class="check" %>

using System;
using System.Web;
using SDG.Componentes;
using System.IO;
using MySql.Data.MySqlClient;

public class check : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        string equipo=Utilidades.QueryString(context, "cn");
        if (string.IsNullOrEmpty(equipo)) 
            throw new HttpException(404, "Page not found");

        // registramos el equipo
        using (CConector conector = new CConector()) {

            Query query = new Query("registro_equipo");

            query["nombre"] = equipo;
            query["ingreso"] = "SYSDATE()";
            query["ip"] = context.Request.ServerVariables["REMOTE_ADDR"];

            if (string.IsNullOrEmpty(conector.QueryString("SELECT nombre FROM registro_equipo WHERE nombre={0}", Query.GetValor(equipo))))
            {
                conector.QueryMod(query.GetInsert());
            } else {
                conector.QueryMod(query.GetUpdate("nombre={0}", equipo));
            }
        }
        
        
        string archivo = context.Server.MapPath("~/sistemas/check.zip");        
        if (!String.IsNullOrEmpty(context.Request.Headers["If-Modified-Since"]))
        {
            if (context.Request.Headers["If-Modified-Since"] == File.GetLastWriteTime(archivo).ToUniversalTime().ToString("r"))
            {
                context.Response.StatusCode = 304;
                context.Response.StatusDescription = "Not Modified";
                return;
            }
        }

        context.Response.AddHeader("Last-Modified", File.GetLastWriteTime(archivo).ToUniversalTime().ToString("r"));
        context.Response.AddHeader("Content-Disposition", "attachment;filename=check.zip");
        context.Response.ContentType = "application/zip";
        context.Response.Flush();
        context.Response.WriteFile(archivo);
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}