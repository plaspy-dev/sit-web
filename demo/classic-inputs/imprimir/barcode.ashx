<%@ WebHandler Language="C#" Class="barcode" %>

using System;
using System.Web;
using iTextSharp.text.pdf;

public class barcode : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        if (string.IsNullOrEmpty(context.Request.QueryString["n"]))
            throw new HttpException(500, "Error Interno");
        string prodCode = context.Request.QueryString["n"];
        context.Response.ContentType = "image/gif";
        if (prodCode.Length > 0)
        {
            Barcode128 code128 = new Barcode128();
            code128.CodeType = Barcode.CODE128;
            code128.ChecksumText = true;
            code128.GenerateChecksum = true;
            code128.StartStopText = true;
            code128.Code = prodCode;
            code128.BarHeight = 10;
            System.Drawing.Bitmap bm = new System.Drawing.Bitmap(code128.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White));
            bm.Save(context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif);
        }         
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}