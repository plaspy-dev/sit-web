<%@ WebHandler Language="C#" Class="foto" %>

using System;
using System.Web;
using SDG.Componentes;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;

public class foto : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        if (!string.IsNullOrEmpty(context.Request.QueryString["ods"]) && !string.IsNullOrEmpty(context.Request.QueryString["n"]))
        {
            string ods = context.Request.QueryString["ods"];
            string n = context.Request.QueryString["n"];
            string url= string.Format("{0}?ods={1}&n={2}", System.Configuration.ConfigurationSettings.AppSettings["ViewPath"].ToString(), ods, n);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            Stream stream = response.GetResponseStream();

            if (!string.IsNullOrEmpty(context.Request.QueryString["h"]) || !string.IsNullOrEmpty(context.Request.QueryString["w"])) // lo tengo que redimensionar
            {
                Stream s = new MemoryStream();

                byte[] buffer = new byte[1024];
                int byteCount;
                do
                {
                    byteCount = stream.Read(buffer, 0, buffer.Length);
                    s.Write(buffer, 0, byteCount);
                } while (byteCount > 0);

                System.Drawing.Image img = System.Drawing.Image.FromStream(s);

                Size tamano = new Size();
                tamano.Height = 0;
                tamano.Width = 0;
                if (!string.IsNullOrEmpty(context.Request.QueryString["h"]))
                {
                    tamano.Height = Convert.ToInt32(context.Request.QueryString["h"]);
                }
                if (!string.IsNullOrEmpty(context.Request.QueryString["w"]))
                {
                    tamano.Width = Convert.ToInt32(context.Request.QueryString["w"]);
                }
                if (tamano.Height == 0)
                {
                    tamano.Height = tamano.Width * img.Size.Height / img.Size.Width;
                }
                else if (tamano.Width == 0)
                {
                    tamano.Width = tamano.Height * img.Size.Width / img.Size.Height;
                }
                img = new System.Drawing.Bitmap(img, tamano);
                
                context.Response.Clear();
                context.Response.AddHeader("Content-Disposition", "attachment;filename=foto.jpg");
                context.Response.ContentType = "image/jpeg";
                img.Save(context.Response.OutputStream, ImageFormat.Jpeg);
                img.Dispose();
                
            } else {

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
            }

            return;
            
            /*Query query = new Query("registro_fotografico_proyecto");

            query += "id";
            query += "nombre";
            query += "tipo";

            Archivos archivo = new Archivos(query.GetSelect("id='" + id + "'")
                , "SELECT archivo FROM registro_fotografico_proyecto WHERE id='" + id + "'");

            Stream s = new MemoryStream(archivo.Contenido);
            System.Drawing.Image img = System.Drawing.Image.FromStream(s);

            if (!string.IsNullOrEmpty(context.Request.QueryString["h"]) || !string.IsNullOrEmpty(context.Request.QueryString["w"]))
            {
                Size tamano = new Size();
                tamano.Height = 0;
                tamano.Width = 0;
                if (!string.IsNullOrEmpty(context.Request.QueryString["h"]))
                {
                    tamano.Height = Convert.ToInt32(context.Request.QueryString["h"]);
                }
                if (!string.IsNullOrEmpty(context.Request.QueryString["w"]))
                {
                    tamano.Width = Convert.ToInt32(context.Request.QueryString["w"]);
                }
                if (tamano.Height == 0)
                {
                    tamano.Height = tamano.Width * img.Size.Height / img.Size.Width;
                }
                else if (tamano.Width == 0)
                {
                    tamano.Width = tamano.Height * img.Size.Width / img.Size.Height;
                }
                img = new System.Drawing.Bitmap(img, tamano);
            }

            context.Response.Clear();
            context.Response.AddHeader("Content-Disposition", "attachment;filename=" + archivo.Nombre);
            context.Response.ContentType = "image/jpeg";
            img.Save(context.Response.OutputStream, ImageFormat.Jpeg);
            img.Dispose();*/
        }
        throw new HttpException(404, "Archivo no encontrado");
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}