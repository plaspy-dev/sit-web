<%@ WebHandler Language="C#" Class="archivo" %>

using System;
using System.Web;
using System.Net;
using System.IO;

public class archivo : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        if (string.IsNullOrEmpty(context.Request.QueryString["f"]) || string.IsNullOrEmpty(context.Request.QueryString["ods"]))
        {
            throw new HttpException(404, "Page not found");
        }
        string szArchivo = Archivo.GetTempPath(context.Request.QueryString["ods"]) + context.Request.QueryString["f"];
        context.Response.Clear();
        context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + context.Request.QueryString["f"] + "\"");
        context.Response.ContentType = "application/octet-stream";
        try
        {
            context.Response.WriteFile(szArchivo);
        }
        catch 
        {
            string ods = context.Request.QueryString["ods"];
            string file = context.Request.QueryString["f"];
            string url = string.Format("{0}?ods={1}&f={2}", System.Configuration.ConfigurationSettings.AppSettings["ViewPath"].ToString(), ods, file);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            Stream stream = response.GetResponseStream();

            context.Response.Clear();
            for (int i = 0; i < response.Headers.Count; i++)
            {
                if (response.Headers.GetKey(i) == "Content-Disposition")
                {
                    context.Response.AddHeader("Content-Disposition", response.Headers.GetValues(i)[0]);
                }
            }
            context.Response.ContentType = response.ContentType;

            byte[] buffer = new byte[1024];
            int byteCount;
            do
            {
                byteCount = stream.Read(buffer, 0, buffer.Length);
                if (byteCount == 1024)
                {
                    context.Response.BinaryWrite(buffer);
                }
                else if (byteCount > 0)
                {
                    byte[] temp = new byte[byteCount];
                    Array.Copy(buffer, temp, byteCount);
                    context.Response.BinaryWrite(temp);
                }
            } while (byteCount > 0);
            
            // throw new HttpException(404, "Page not found");
        }
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}