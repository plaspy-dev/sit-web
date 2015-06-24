<%@ WebHandler Language="C#" Class="uploadHandler" %>

using System;
using System.Web;
using System.Xml;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class uploadHandler : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        
        if (context.Request.Files.Count == 0) 
            throw new HttpException(404, "Page not found");

        context.Response.ContentType = "application/json";
        string dirFullPath = "c:\\temp\\sit\\";

        string Message = "";
        int error = 0; // este es en caso de un error pasarlo a uno

        foreach (string s in context.Request.Files)
        {
            HttpPostedFile file = context.Request.Files[s];
            if (!string.IsNullOrEmpty(file.FileName))
            {
                Regex regex= new Regex("^\\d{8}.*$", RegexOptions.IgnoreCase);
                if (!regex.IsMatch(file.FileName)) {
                    error = 1;
                    Message = "Por favor ingrese un archivo que comience por el nombre de la ODS";
                    break;
                }
                file.SaveAs(Path.Combine(dirFullPath, file.FileName));
                try
                {
                    file.InputStream.Seek(0, SeekOrigin.Begin);
                    Google.Apis.Storage.v1.Data.Object fileobj = new Google.Apis.Storage.v1.Data.Object() { Name = GoogleBucket.PrefixDigitalizacion + file.FileName };
                    GoogleBucket.storageService.Objects.Insert(fileobj, GoogleBucket.BucketName, file.InputStream, file.ContentType).Upload();
                } catch (Exception ex) {
                    error = 2;
                    Message = ex.ToString();
                }
            }
        }
        context.Response.Write("{\"Error\": " + error + ", \"Message\": \"" + Message + "\"}");
    }
    
    public bool IsReusable {
        get {
            return false;
        }
    }
}