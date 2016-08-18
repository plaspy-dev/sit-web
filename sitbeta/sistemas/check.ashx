<%@ WebHandler Language="C#" Class="check" %>

using System;
using System.Web;
using SDG.Componentes;
using System.IO;
using MySql.Data.MySqlClient;
using Amazon.S3.Model;

public class check : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        string equipo=Utilidades.QueryString(context, "cn");
        if (string.IsNullOrEmpty(equipo)) 
            throw new HttpException(404, "Page not found");

        // registramos el equipo
        if (equipo != "check.zip")
        {
            using (CConector conector = new CConector())
            {
                Query query = new Query("registro_equipo");

                query["nombre"] = equipo;
                query["ingreso"] = "SYSDATE()";
                query["ip"] = context.Request.ServerVariables["REMOTE_ADDR"];

                if (string.IsNullOrEmpty(conector.QueryString("SELECT nombre FROM registro_equipo WHERE nombre={0}", Query.GetValor(equipo))))
                {
                    conector.QueryMod(query.GetInsert());
                } else {
                    conector.QueryMod(query.GetUpdate("nombre={0}", Query.GetValor(equipo)));
                }
            }
        }

        try {
            string archivo = context.Server.MapPath("~/sistemas/check.zip");
            if (!String.IsNullOrEmpty(context.Request.Headers["If-Modified-Since"]))
            {
                GetObjectMetadataResponse responseMetaData = S3Bucket.GetMetaData(S3Bucket.ArchivoSistemas);
                if (responseMetaData != null && context.Request.Headers["If-Modified-Since"] == responseMetaData.LastModified.ToUniversalTime().ToString("r"))
                {
                    context.Response.StatusCode = 304;
                    context.Response.StatusDescription = "Not Modified";
                    return;
                }
            }

            using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = S3Bucket.ArchivoSistemas }))
            {
                context.Response.ContentType = "application/zip"; // buscamos el logo jpg
                context.Response.AddHeader("Last-Modified", response.LastModified.ToUniversalTime().ToString("r"));
                context.Response.AddHeader("Content-Disposition", "attachment;filename=" + S3Bucket.NombreArchivoSistemas);
                context.Response.Flush();
                response.ResponseStream.CopyTo(context.Response.OutputStream);
                context.Response.End();
            }
        } catch {
            System.Threading.Thread.Sleep(3000);
            throw new HttpException(404, "No se encontro el archivo");
        }
        
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}