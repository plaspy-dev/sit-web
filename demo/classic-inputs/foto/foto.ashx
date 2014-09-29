<%@ WebHandler Language="C#" Class="foto" %>

using System;
using System.Web;
using System.IO;
using System.Configuration;
using System.Globalization;

public class foto : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        if (string.IsNullOrEmpty(context.Request.QueryString["ods"]))
            throw new HttpException(404, "Page not found");

        string file = Path.Combine(ConfigurationManager.AppSettings["Path:Fotos"], context.Request.QueryString["ods"] + ".jpg");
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