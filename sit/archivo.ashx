<%@ WebHandler Language="C#" Class="archivo" %>

using System;
using System.Net;
using System.Web;
using System.Text;
using System.IO;
using System.Web.SessionState;
using SDG.Componentes;
using SDG.Web;

public class archivo : IHttpHandlerEx, IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if(string.IsNullOrEmpty(Utilidades.QueryString(context,"f")))
            throw new HttpException(404, "Page not found");
        try
        {
            string url = System.Configuration.ConfigurationManager.AppSettings["Digitalizacion.SIT"].Replace("archivos.php", "archivoweb.php");
            url += "?f=" + Utilidades.QueryString(context, "f");
            
            WebClient client = new WebClient();

            context.Response.ContentType = "application/octet-stream";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + Utilidades.QueryString(context, "f"));

            context.Response.BinaryWrite(client.DownloadData(url));
        } catch {
            throw new HttpException(404, "Page not found");
        }
    }
    
    public string AppRelativeVirtualPath { get; set; }
    public bool IsReusable {
        get {
            return false;
        }
    }

}