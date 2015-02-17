using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.IO;
using System.IO.Compression;
using System.Configuration;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.S3.Model;
using Ionic.Zip;

public partial class fabricante_almacen : System.Web.UI.Page
{
    public const string Carpeta = "fabricante";
    public static AmazonS3Client amazonS3Client = new AmazonS3Client(ConfigurationManager.AppSettings["AWS:User"], ConfigurationManager.AppSettings["AWS:Password"], RegionEndpoint.USEast1);

    public class Archivo
    {
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public long Tamano { get; set; }
        public string TamanoH { get {

            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = Tamano;
            int order = 0;
            while (len >= 1024 && order + 1 < sizes.Length)
            {
                order++;
                len = len / 1024;
            }
            return String.Format("{0:0.##} {1}", len, sizes[order]);
        } }

        public Archivo(S3Object objeto) {

            Nombre = GetKeyName(objeto.Key);
            Fecha = objeto.LastModified;
            Tamano = objeto.Size;
        }

        public static string GetKeyName(string nombre)
        {
            return nombre.Replace(Carpeta + "/", "");
        }
    };

    

    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout=Configuracion.CONSULTA_TIMEOUT*10;
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)Usuario.GetUsuario();
            PSubir.Visible = usuario.CanInsert();
            GMarcas.Columns[0].Visible = usuario.CanDelete();

            List<Shared> marcas = Shared.Get(Shared.Tipos.Marcas);
            // damos acceso al archivo actual
            if (!string.IsNullOrEmpty(Utilidades.QueryString(this, "archivo")))
            {
                string archivo= Utilidades.QueryString(this, "archivo");
                Shared marca= marcas.Find(x => FirstCharToUpper(archivo).Contains(FirstCharToUpper(x.Nombre)));
                if (marca == null || !usuario.CanAccessMark(marca.Id))
                {
                    System.Threading.Thread.Sleep(3000);
                    throw new HttpException(404, "No se encontro el archivo");   
                }
                try
                {
                    using (GetObjectResponse response = amazonS3Client.GetObject(new GetObjectRequest() { BucketName = ConfigurationManager.AppSettings["AWS:S3Bucket"], Key = Carpeta + "/" + FirstCharToUpper(archivo) }))
                    {
                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlPathEncode(archivo));
                        Response.Flush();
                        response.ResponseStream.CopyTo(Response.OutputStream);
                        Response.End();
                    }
                } catch {
                    System.Threading.Thread.Sleep(3000);
                    throw new HttpException(404, "No se encontro el archivo");
                }
            }

            List<Archivo> usuario_marcas = LoadFiles();
            if (usuario_marcas.Count == 1 && !usuario.CanInsert())
            {
                Response.Redirect("~/Fabricante/Almacen/" + usuario_marcas[0].Nombre);
            }
        }
    }

    public List<Archivo> LoadFiles()
    {
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        List<Archivo> usuario_marcas = new List<Archivo>();
        List<Shared> marcas = Shared.Get(Shared.Tipos.Marcas);

        foreach (Shared marca in marcas)
        {
            if (usuario.CanAccessMark(marca.Id))
            {
                ListObjectsRequest request = new ListObjectsRequest
                {
                    BucketName = ConfigurationManager.AppSettings["AWS:S3Bucket"],
                    Prefix = Carpeta + "/" + FirstCharToUpper(marca.Nombre),
                };
                do
                {
                    ListObjectsResponse response = amazonS3Client.ListObjects(request);
                    // Process response.
                    foreach (S3Object entry in response.S3Objects)
                    {
                        usuario_marcas.Add(new Archivo(entry));
                    }
                    // If response is truncated, set the marker to get the next 
                    // set of keys.
                    if (response.IsTruncated)
                    {
                        request.Marker = response.NextMarker;
                    }
                    else
                    {
                        request = null;
                    }
                } while (request != null);
                /*if (File.Exists(Path.Combine(ConfigurationManager.AppSettings["archivosAlmacen"], marca.Nombre + ".xls"))) 
                    usuario_marcas.Add(marca);*/
            }
        }
        GMarcas.DataSource = usuario_marcas;
        GMarcas.DataBind();
        return usuario_marcas;
    }

    public static string FirstCharToUpper(string input)
    {
        if (String.IsNullOrEmpty(input))
            return "";
        return input.First().ToString().ToUpper() + input.Substring(1).ToLower();
    }

    public void UploadFile(List<Shared> marcas, Stream file, string filename) {

        if (marcas.Find(x => filename.Contains(FirstCharToUpper(x.Nombre))) == null)
        {
            LMensaje.Text = "<br/>" + filename + ": Por favor ingrese un archivo con un nombre de marca valido";
            return;
        }
        try
        {
            TransferUtility fileTransferUtility = new TransferUtility(amazonS3Client);

            fileTransferUtility.Upload(file, ConfigurationManager.AppSettings["AWS:S3Bucket"] + "/" + Carpeta, filename);
            LoadFiles();
            LMensaje.Text += "<br/>Archivo " + filename + ", subido con exito.";
        }
        catch (Exception ex)
        {
            LMensaje.Text = "<br/>Error subiendo el archivo (" + filename + "): " + ex.Message;
        }
    }

    protected void BSubir_Clicked(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LMensaje.Text = "";

        List<Shared> marcas = Shared.Get(Shared.Tipos.Marcas);

        for (int i = 0; i < Request.Files.Count; i++) 
        {
            HttpPostedFile file = Request.Files[i];
            string filename = FirstCharToUpper(Path.GetFileName(file.FileName));
            if (filename.ToLower().EndsWith(".zip")) {
                using (ZipFile zip = ZipFile.Read(file.InputStream)) {
                    foreach (var entry in zip) {
                        using (MemoryStream stream = new MemoryStream())
                        {
                            entry.Extract(stream);
                            UploadFile(marcas, stream, FirstCharToUpper(entry.FileName));
                        }
                    }
                }
                continue;
                /*using (ZipArchive archive = new ZipArchive(file.InputStream)) // la version que tengo de mono no tiene implementado el ZipArchive
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        LMensaje.Text += "," + entry.Name;
                        UploadFile(marcas, entry.Open(), FirstCharToUpper(entry.Name));
                    }
                    continue;
                }*/
            }
            UploadFile(marcas, file.InputStream, filename);
        }
    }
    protected void GMarcas_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        try
        {   
            DeleteObjectRequest request = new DeleteObjectRequest
            {
                BucketName = ConfigurationManager.AppSettings["AWS:S3Bucket"],
                Key = Carpeta + "/"+  e.Keys["Nombre"].ToString()
            };
            amazonS3Client.DeleteObject(request);
            LoadFiles();
            LMensaje.Text = "Archivo " + e.Keys["Nombre"].ToString() + " eliminado con exito";
        } catch (Exception ex) {
            LMensaje.Text = "No se pudo eliminar el archivo: " + ex.Message;
        }
    }
}
