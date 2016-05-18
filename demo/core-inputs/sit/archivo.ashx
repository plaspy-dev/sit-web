<%@ WebHandler Language="C#" Class="archivo" %>

using System;
using System.Net;
using System.Web;
using System.Text;
using System.IO;
using System.Web.SessionState;
using Google.Apis.Storage.v1;
using Google.Apis.Download;
using SDG.Componentes;
using SDG.Web;

public class archivo : IHttpHandlerEx, IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if(string.IsNullOrEmpty(Utilidades.QueryString(context,"f")))
            throw new HttpException(404, "Page not found");
        try
        {
            ObjectsResource.GetRequest request = new ObjectsResource.GetRequest(GoogleBucket.storageService, GoogleBucket.BucketName, GoogleBucket.PrefixDigitalizacion + Utilidades.QueryString(context, "f"));
            Google.Apis.Storage.v1.Data.Object obj = request.Execute();

            if (!String.IsNullOrEmpty(context.Request.Headers["If-Modified-Since"]))
            {
                if (obj != null && context.Request.Headers["If-Modified-Since"] == obj.Updated.Value.ToUniversalTime().ToString("r"))
                {
                    context.Response.StatusCode = 304;
                    context.Response.StatusDescription = "Not Modified";
                    return;
                }
            }

            MediaDownloader downloader = new MediaDownloader(GoogleBucket.storageService);
            downloader.ChunkSize = 256 * 1024; // 256 Kb

            context.Response.ContentType = "application/octet-stream"; // buscamos el logo jpg
            context.Response.AddHeader("Last-Modified", obj.Updated.Value.ToUniversalTime().ToString("r"));
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlPathEncode(Path.GetFileName(obj.Name)));
            context.Response.Flush();
            downloader.Download(obj.MediaLink, context.Response.OutputStream);
            
            /*string url = System.Configuration.ConfigurationManager.AppSettings["Digitalizacion.SIT"].Replace("archivos.php", "archivoweb.php");
            url += "?f=" + Utilidades.QueryString(context, "f");
            
            WebClient client = new WebClient();

            context.Response.ContentType = "application/octet-stream";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + Utilidades.QueryString(context, "f"));

            context.Response.BinaryWrite(client.DownloadData(url));*/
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