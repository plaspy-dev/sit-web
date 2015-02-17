<%@ WebHandler Language="C#" Class="foto" %>

using System;
using System.Web;
using System.Web.SessionState;
using System.IO;
using System.Configuration;
using System.Globalization;
using SDG.Componentes;

public class foto : IHttpHandler,IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        if (string.IsNullOrEmpty(Utilidades.QueryString(context, "id")) || string.IsNullOrEmpty(Utilidades.QueryString(context, "tipo")) || Usuario.GetInstance(false)==null)
            throw new HttpException(404, "Page not found");
        string id = Utilidades.QueryString(context, "id");
        
        string file = "";
        if (Utilidades.QueryString(context, "tipo").ToLower()=="ods")
            file = Path.Combine(ConfigurationManager.AppSettings["Path:Fotos"], id);
        else file = Path.Combine(ConfigurationManager.AppSettings["Path:Fotos"], Utilidades.QueryString(context, "tipo").ToLower(), id);
        if (!File.Exists(file))
            throw new HttpException(404, "Page not found");
        if (!String.IsNullOrEmpty(context.Request.Headers["If-Modified-Since"]))
        {
            if (context.Request.Headers["If-Modified-Since"]==File.GetLastWriteTime(file).ToUniversalTime().ToString("r"))
            {
                context.Response.StatusCode = 304;
                context.Response.StatusDescription = "Not Modified";
                return;
            }
        }
        
        context.Response.ContentType = "image/jpeg"; // buscamos el logo jpg
        
        context.Response.AddHeader("Last-Modified", File.GetLastWriteTime(file).ToUniversalTime().ToString("r"));
        context.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(Path.GetFileName(file)));
        context.Response.Flush();
        context.Response.WriteFile(file);
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}