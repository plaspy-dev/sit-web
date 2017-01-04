<%@ WebHandler Language="C#" Class="barcode" %>

using System;
using System.Web;
using iTextSharp.text.pdf;
using System.Drawing;
using SDG.Componentes;

public class barcode : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        if (string.IsNullOrEmpty(Utilidades.QueryString(context, "n")))
            throw new HttpException(404, "Page not found");

        if (!String.IsNullOrEmpty(context.Request.Headers["If-Modified-Since"]))
        {
            context.Response.StatusCode = 304;
            context.Response.StatusDescription = "Not Modified";
            return;
        }
        
        string prodCode = Utilidades.QueryString(context, "n");
        context.Response.ContentType = "image/gif";
        context.Response.AddHeader("Last-Modified", DateTime.UtcNow.ToString("r"));
        
        if (prodCode.Length > 0)
        {
            Barcode128 code128 = new Barcode128();
            code128.CodeType = Barcode.CODE128;
            code128.ChecksumText = true;
            code128.GenerateChecksum = true;
            code128.StartStopText = true;
            code128.Code = prodCode;
            code128.BarHeight = 10;
            
            using (Bitmap bm = new Bitmap(code128.CreateDrawingImage(Color.Black, Color.White)))
                bm.Save(context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif);
        }         
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}