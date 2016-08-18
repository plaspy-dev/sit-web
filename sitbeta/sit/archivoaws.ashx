<%@ WebHandler Language="C#" Class="archivoaws" %>

using System;
using System.Net;
using System.Web;
using System.Text;
using System.IO;
using System.Web.SessionState;
using Amazon.S3.Model;
using SDG.Componentes;
using SDG.Web;

public class archivoaws : IHttpHandlerEx, IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        CUsuario usuario = (CUsuario)CUsuario.GetInstance(false);
        if (string.IsNullOrEmpty(Utilidades.QueryString(context, "f")) || usuario==null || usuario.GetPermisosRaiz("~/sit/reparacion.aspx")==0)
            throw new HttpException(404, "Page not found");
        
        string archivo = Utilidades.QueryString(context, "f");
        try
        {
            GetObjectMetadataResponse responseMetaData = S3Bucket.GetMetaData(S3Bucket.CarpetaFotosReparacion + "/" + archivo);
            if (responseMetaData != null && context.Request.Headers["If-Modified-Since"] == responseMetaData.LastModified.ToUniversalTime().ToString("r"))
            {
                context.Response.StatusCode = 304;
                context.Response.StatusDescription = "Not Modified";
                return;
            }

            using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = S3Bucket.CarpetaFotosReparacion + "/" + archivo }))
            {                    
                context.Response.ContentType = "application/octet-stream"; // buscamos el logo jpg
                context.Response.AddHeader("Last-Modified", response.LastModified.ToUniversalTime().ToString("r"));
                context.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlPathEncode(archivo));
                context.Response.Flush();
                response.ResponseStream.CopyTo(context.Response.OutputStream);
            }

            /*string url = System.Configuration.ConfigurationManager.AppSettings["Digitalizacion.SIT"].Replace("archivos.php", "archivoweb.php");
            url += "?f=" + Utilidades.QueryString(context, "f");
            
            WebClient client = new WebClient();

            context.Response.ContentType = "application/octet-stream";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + Utilidades.QueryString(context, "f"));

            context.Response.BinaryWrite(client.DownloadData(url));*/
        } catch {
            System.Threading.Thread.Sleep(3000);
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