<%@ WebHandler Language="C#" Class="archivo" %>

using System;
using System.Net;
using System.Web;
using System.Text;
using System.IO;
using System.Web.SessionState;
using SDG.Componentes;

public class archivo : IHttpHandler,IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if(string.IsNullOrEmpty(context.Request.QueryString["f"]))
            throw new HttpException(404, "Page not found");
        try
        {
            string url = System.Configuration.ConfigurationSettings.AppSettings["GetArchivos.archivos"].Replace("archivos.php", "archivoweb.php");
            url += "?f=" + context.Request.QueryString["f"];
            
            WebClient client = new WebClient();

            context.Response.ContentType = "application/octet-stream";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlEncode(context.Request.QueryString["f"]));

            context.Response.BinaryWrite(client.DownloadData(url));
        } catch {
            throw new HttpException(404, "Page not found");
        }
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}