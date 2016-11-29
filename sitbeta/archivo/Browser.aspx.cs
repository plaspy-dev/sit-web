using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Amazon.S3.Model;
using Google.Apis.Download;
using Google.Apis.Storage.v1;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Net;
using System.Text.RegularExpressions;

public partial class archivo_Browser : System.Web.UI.Page
{
    public static Regex regexRange = new Regex(@"bytes=(\d*)-(\d*)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public class HeaderPath {
        public string Path { get; set; }
        public string Name { get; set; }
        public HeaderPath() {}
        public HeaderPath(string path, string name) {
            Path = path;
            Name = name;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            string directory= Utilidades.QueryString(this, "dir");
            if (string.IsNullOrEmpty(directory))
                directory = "/";
            else directory= "/" + directory;
            if (!directory.EndsWith("/")) {

                if (!usuario.CanInsert())
                {
                    using (CConector conector = new CConector()) {
                        Query query = new Query("files_priv");

                        query += "expires";
                        bool denied = true;

                        MySqlDataReader reader = conector.Query(query.GetSelect("usuario={0} AND path={1}", null, Query.GetValor(usuario.Id), Query.GetValor(directory)));
                        if (reader != null && reader.Read()) {
                            DateTime fecha = (DateTime)reader["expires"];
                            denied = fecha < DateTime.Now;
                        }
                        if(denied)
                            throw new HttpException(403, "Access denied");
                    }
                }

                try
                {
                    GetObjectMetadataResponse responseMetaData = S3Bucket.GetMetaData(S3Bucket.CarpetaBrowser + directory);

                    if (!String.IsNullOrEmpty(Request.Headers["If-Modified-Since"]))
                    {
                        if (responseMetaData != null && Request.Headers["If-Modified-Since"] == responseMetaData.LastModified.ToUniversalTime().ToString("r"))
                        {
                            Response.StatusCode = 304;
                            Response.StatusDescription = "Not Modified";
                            Response.End();
                            return;
                        }
                    }

                    string etag = responseMetaData.ETag;

                    if (Request.Headers["If-Match"] != null && Request.Headers["If-Match"] != "*" && Request.Headers["If-Match"] != etag)
                    {
                        Response.StatusCode = (int)HttpStatusCode.PreconditionFailed;
                        Response.End();
                        return;
                    }

                    if (Request.Headers["If-None-Match"] == etag)
                    {
                        Response.StatusCode = (int)HttpStatusCode.NotModified;
                        Response.End();
                    }

                    long startIndex = 0;
                    long responseLength = -1;
                    long contentLength = responseMetaData.ContentLength;

                    if (Request.Headers["Range"] != null && (Request.Headers["If-Range"] == null || Request.Headers["IF-Range"] == etag))
                    {
                        Match match = regexRange.Match(Request.Headers["Range"]);
                        startIndex = Convert.ToInt64(match.Groups[1].Value);
                        try
                        {
                            responseLength = Convert.ToInt64(match.Groups[2].Value) + 1;
                        }
                        catch
                        {
                            responseLength = contentLength;
                        }
                        responseLength -= startIndex;
                        Response.StatusCode = (int)HttpStatusCode.PartialContent;
                        Response.Headers["Content-Range"] = "bytes " + startIndex + "-" + (startIndex + responseLength - 1) + "/" + contentLength;

                        Response.Headers["Accept-Ranges"] = "bytes";
                        Response.Headers["Content-Length"] = responseLength.ToString();
                    }

                    Response.Cache.SetCacheability(HttpCacheability.Public); //required for etag output
                    Response.Cache.SetETag(etag); //required for IE9 resumable downloads
                    Response.BufferOutput = false; //don't load entire data into memory (buffer) before sending

                    Server.ScriptTimeout = 60 * 60 * 48; // dos dias
                    using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { ByteRange= new ByteRange(startIndex, contentLength), BucketName = S3Bucket.BucketName, Key = S3Bucket.CarpetaBrowser + directory }))
                    {
                        Response.ContentType = "application/octet-stream"; // buscamos el logo jpg
                        Response.AddHeader("Last-Modified", response.LastModified.ToUniversalTime().ToString("r"));
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlPathEncode(Path.GetFileName(directory)));
                        Response.AddHeader("Content-Length", response.ContentLength.ToString());
                        Response.Buffer = false;
                        Response.BufferOutput = false;
                        Response.Flush();

                        const int BlockSize = 4 * 1024 * 1024;
                        byte[] buffer = new byte[BlockSize];
                        int bytesRead;
                        while ((bytesRead = response.ResponseStream.Read(buffer, 0, BlockSize)) > 0)
                        {
                            Response.OutputStream.Write(buffer, 0, bytesRead);
                            Response.OutputStream.Flush();
                            Response.Flush();
                            if (!Response.IsClientConnected)
                                break;
                        }
                        // response.ResponseStream.CopyTo(Response.OutputStream);
                        Response.End();
                        return;
                    }
                } catch {
                    System.Threading.Thread.Sleep(3000);
                    throw new HttpException(404, "No se encontro el archivo");
                }
            }

            BDelete.Visible = usuario.CanDelete();

            GFiles.Columns[0].Visible= 
            dZUpload.Visible= 
            PF.Visible = 
            PU.Visible =
            BFolder.Visible = usuario.CanInsert();

            BShare.Visible = usuario.CanUpdate();

            ViewState["root"] = directory;
            SFiles.SelectParameters["dir"].DefaultValue = directory;

            string []split= directory.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries );
            List<HeaderPath> rutas = new List<HeaderPath>();
            rutas.Add(new HeaderPath("/", "Inicio"));

            for (int i = 0; i < split.Length; i++) {
                rutas.Add(new HeaderPath(string.Join("/", split, 0, i + 1) + "/", split[i]));
            }
            RPath.DataSource = rutas;
            RPath.DataBind();
        }
    }

    protected string GetHumanFileSize(object value) {
        if (value == null || value==DBNull.Value)
            return null;
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = (int)value;
        int order = 0;
        while (len >= 1024 && order + 1 < sizes.Length)
        {
            order++;
            len = len / 1024;
        }
        return string.Format("{0:0.##} {1}", len, sizes[order]);
    }

    protected string GetFileIcon(object value) {
        string filename = (string)value;
        if (filename.EndsWith("/"))
            return "fa-folder";
        return "fa-file";
    }
    protected void BFolder_Click(object sender, EventArgs e)
    {
        if (TFolder.Text.Length == 0)
            return;

        string root = (string)ViewState["root"];
        Query query = new Query("files");

        string fullpath = root + TFolder.Text + "/";
        query["path"]= fullpath;
        query["creation"] = "SYSDATE()";
        query.AddCampo("sha", "SHA(" + Query.GetValor(fullpath) + ")", false);
        query.AddCampo("md5", "MD5(" + Query.GetValor(fullpath) + ")", false);

        using (CConector conector = new CConector()) {
            if (conector.QueryMod(query.GetInsert(true)) == -1)
            {
                LMessage.Text = conector.LastError;
                return;
            }
        }
        GFiles.DataBind();
        TFolder.Text = "";
    }

    protected void BUpdate_Click(object sender, EventArgs e)
    {
        GFiles.DataBind();
    }

    protected bool DeleteFile(Conector conector, string filepath) {

        try
        {
            Query query = new Query("files");
            DeleteObjectRequest request = null;

            if (filepath.EndsWith("/")) { // es una carpeta

                List<string> content= S3Bucket.ListFiles(S3Bucket.CarpetaBrowser + filepath);
                foreach (string file in content) {
                    string filename = file.Replace(S3Bucket.CarpetaBrowser, "");
                    if (filename == filepath)
                        continue;
                    if (filename.EndsWith("/")) {
                        DeleteFile(conector, filename);
                    }
                    request = new DeleteObjectRequest
                    {
                        BucketName = S3Bucket.BucketName,
                        Key = S3Bucket.CarpetaBrowser + filename
                    };
                    S3Bucket.amazonS3Client.DeleteObject(request);
                    if (conector.QueryMod(query.GetDelete("sha=SHA({0}) AND md5=MD5({0})", Query.GetValor(filename))) == -1)
                    {
                        LMessage.Text = conector.LastError;
                        return false;
                    }
                }
                if (conector.QueryMod(query.GetDelete("path LIKE {0}", Query.GetValor(filepath + "%"))) == -1)
                {
                    LMessage.Text = conector.LastError;
                    return false;
                }
            }
            request = new DeleteObjectRequest
            {
                BucketName = S3Bucket.BucketName,
                Key = S3Bucket.CarpetaBrowser + filepath
            };
            S3Bucket.amazonS3Client.DeleteObject(request);

            if (conector.QueryMod(query.GetDelete("sha=SHA({0}) AND md5=MD5({0})", Query.GetValor(filepath))) == -1)
            {
                LMessage.Text = conector.LastError;
                return false;
            }
        } catch (Exception ex) {
            LMessage.Text = ex.ToString();
            return false;
        }
        return true;
    }

    protected void BDelete_Click(object sender, EventArgs e)
    {
        string root = (string)ViewState["root"];

        using (CConector conector = new CConector())
        {
            for (int i = 0; i < GFiles.Rows.Count; i++)
            {
                CheckBox selected = (CheckBox)GFiles.Rows[i].FindControl("C");
                if (selected.Checked)
                {
                    if (!DeleteFile(conector, GFiles.DataKeys[i].Values["path"].ToString()))
                        return;
                }
            }
        }
        GFiles.DataBind();
    }

    protected void BShare_Click(object sender, EventArgs e)
    {
        PS.Visible = !PS.Visible;
        if (PS.Visible) {
            DGrupos.SelectedValue = "-1";
            TBuscar.Text = "";
            HFiles.Value = "";
            for (int i = 0; i < GFiles.Rows.Count; i++)
            {
                CheckBox selected = (CheckBox)GFiles.Rows[i].FindControl("C");
                if (selected.Checked) {
                    HFiles.Value += "," + GFiles.DataKeys[i].Values["path"].ToString();
                }
            }
        }
    }

    protected bool SetPrivileges(Conector conector, string filepath, Query query, List<string> usuariosAdd, bool recursive = true, bool parents=true) {

        if (recursive && filepath.EndsWith("/")) { // es un directorio

            List<string> listfiles = new List<string>();

            Query files = new Query("files");
            files += "path";

            MySqlDataReader reader = conector.Query(files.GetSelect("path LIKE {0}", null, Query.GetValor(filepath + "_%")));

            if (reader != null) {
                while (reader.Read()) {
                    listfiles.Add(reader["path"].ToString());
                }
            }

            foreach (string file in listfiles) {
                if (!SetPrivileges(conector, file, query, usuariosAdd, false, false))
                    return false;
            }
        }
        
        // Agregamos los nuevos
        query.AddCampo("sha", "SHA(" + Query.GetValor(filepath) + ")", false);
        query.AddCampo("md5", "MD5(" + Query.GetValor(filepath) + ")", false);
        query["path"] = filepath;

        foreach (string idUsuario in usuariosAdd)
        {
            query["usuario"] = idUsuario;
            if (conector.QueryMod(query.GetInsert(true)) == -1)
            {
                LMessage.Text = conector.LastError;
                return false;
            }
        }

        if (parents) {

            string[] split = filepath.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < split.Length-1; i++)
            {
                if (!SetPrivileges(conector, "/" + string.Join("/", split, 0, i + 1) + "/", query, usuariosAdd, false, false))
                    return false;
            }
        }

        return true;
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        List<string> usuariosRemove = new List<string>();
        List<string> usuariosAdd = new List<string>();

        for (int i = 0; i < GU.Rows.Count; i++)
        {
            if (((CheckBox)GU.Rows[i].FindControl("C")).Checked)
                usuariosAdd.Add(GU.DataKeys[i].Values["id"].ToString());
            else usuariosRemove.Add(GU.DataKeys[i].Values["id"].ToString());
        }

        string usuariosRemoveConcated = string.Join(",", usuariosRemove);

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();

            Query query = new Query("files_priv");
            query["expires"] = Query.GetMySQLDateFormat(TExpira.Text, true);

            for (int i = 0; i < GFiles.Rows.Count; i++)
            {

                CheckBox selected = (CheckBox)GFiles.Rows[i].FindControl("C");
                if (selected.Checked)
                {
                    string filepath = GFiles.DataKeys[i].Values["path"].ToString();
                    if (!string.IsNullOrEmpty(usuariosRemoveConcated))
                    {
                        if (conector.QueryMod(query.GetDelete("usuario IN ({0}) AND path LIKE {1}", usuariosRemoveConcated,Query.GetValor(filepath + "%"))) == -1)
                        {
                            LMessage.Text = conector.LastError;
                            return;
                        }
                    }
                    if (!SetPrivileges(conector, filepath, query, usuariosAdd))
                        return;
                }
            }
            conector.Commit();
        }
        PS.Visible = false;
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        PS.Visible = false;
    }
}