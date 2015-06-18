<%@ WebHandler Language="C#" Class="foto" %>

using System;
using System.Web;
using System.Web.SessionState;
using System.IO;
using System.Configuration;
using System.Globalization;
using SDG.Componentes;
using Amazon.S3.Model;

public class foto : IHttpHandler,IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        if (string.IsNullOrEmpty(Utilidades.QueryString(context, "id")) || string.IsNullOrEmpty(Utilidades.QueryString(context, "tipo")) || Usuario.GetInstance(false)==null)
            throw new HttpException(404, "Page not found");
        string id = Utilidades.QueryString(context, "id");

        string carpeta = S3Bucket.CarpetaFotosReparacion;
        if(Utilidades.QueryString(context, "tipo").ToLower() != "ods") 
            carpeta= Utilidades.QueryString(context, "tipo");

        try
        {
            if (!String.IsNullOrEmpty(context.Request.Headers["If-Modified-Since"]))
            {
                GetObjectMetadataResponse responseMetaData= S3Bucket.GetMetaData( carpeta + "/" + id);
                if (responseMetaData!=null && context.Request.Headers["If-Modified-Since"] == responseMetaData.LastModified.ToUniversalTime().ToString("r"))
                {
                    context.Response.StatusCode = 304;
                    context.Response.StatusDescription = "Not Modified";
                    return;
                }
            }

            using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = carpeta + "/" + id }))
            {                    
                context.Response.ContentType = "image/jpeg"; // buscamos el logo jpg
                context.Response.AddHeader("Last-Modified", response.LastModified.ToUniversalTime().ToString("r"));
                context.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlPathEncode(id));
                context.Response.Flush();
                response.ResponseStream.CopyTo(context.Response.OutputStream);
                context.Response.End();
            }
        } catch {
            System.Threading.Thread.Sleep(3000);
            throw new HttpException(404, "No se encontro el archivo");
        }
        
        /*string file = "";
        if (Utilidades.QueryString(context, "tipo").ToLower()=="ods")
            file = Path.Combine(ConfigurationManager.AppSettings["Path:Fotos"], id);
        else file = Path.Combine(ConfigurationManager.AppSettings["Path:Fotos"], Utilidades.QueryString(context, "tipo").ToLower(), id);
        if (!File.Exists(file))
            throw new HttpException(404, "Page not found");
        
        context.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(Path.GetFileName(file)));
        context.Response.Flush();
        context.Response.WriteFile(file);*/
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}