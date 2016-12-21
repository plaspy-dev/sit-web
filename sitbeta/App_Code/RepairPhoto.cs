using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;
using Amazon.S3.Model;
using SDG.Componentes;

/// <summary>
/// Summary description for RepairPhoto
/// </summary>
public class RepairPhoto
{
    public RepairPhoto() {}
    public static int GetPosition(string archivo)
    {
        Regex regex = new Regex("\\d+-(\\d+)\\.(jpg|zip)", RegexOptions.IgnoreCase);
        Match match = regex.Match(archivo);
        int posicion = 0;
        if (match.Success)
        {
            posicion = Convert.ToInt32(match.Groups[1].Value) - 1;
        }
        return posicion;
    }

    public static string GetPhotoName(string ods, int numero, string extension)
    {
        if (numero == 0)
            return ods + extension;
        return ods + "-" + (numero + 1) + extension;
    }

    public static bool IsImage(object filename)
    {
        switch (Path.GetExtension(filename.ToString()).ToLower())
        {
            case ".jpg":
            case ".jpeg":
                return true;
        }
        return false;
    }

    public static int ReloadRepairPhotos(string ods, Repeater repeater, PlaceHolder holder, Label total)
    {
        if (string.IsNullOrEmpty(ods))
        {
            repeater.DataSource = null;
            repeater.DataBind();
            return 0;
        }

        List<Miscelaneos> fotos = new List<Miscelaneos>();
        List<S3Object> archivos = S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosReparacion + "/" + ods + ".");
        archivos.AddRange(S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosReparacion + "/" + ods + "-"));
        foreach (S3Object file in archivos)
        {
            string szFile = Path.GetFileName(file.Key);
            fotos.Add(new Miscelaneos(szFile, "~/ODS/ArchivoAWS/" + szFile + "?e=" + file.ETag.Replace("\"", "")));
        }
        repeater.DataSource = fotos;
        repeater.DataBind();
        if(holder!=null)
            holder.Visible = fotos.Count > 0;
        if (fotos.Count == 0)
            total.Text = "";
        else total.Text = string.Format("({0} Archivo{1})", fotos.Count, fotos.Count == 1 ? "" : "s");
        return fotos.Count;
    }

    public static int ReloadIngressPhotos(string ods, Repeater repeater, PlaceHolder holder, Label total) {

        if (string.IsNullOrEmpty(ods))
        {
            repeater.DataSource = null;
            repeater.DataBind();
            return 0;
        }

        List<Miscelaneos> fotos = new List<Miscelaneos>();
        List<S3Object> archivos = S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosIngreso + "/" + ods + ".");
        archivos.AddRange(S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosIngreso + "/" + ods + "-"));
        foreach (S3Object file in archivos)
        {
            string szFile = Path.GetFileName(file.Key);
            fotos.Add(new Miscelaneos(szFile, "~/ODS/ArchivoAWS/Ingreso/" + szFile + "?e=" + file.ETag.Replace("\"", "")));
        }
        repeater.DataSource = fotos;
        repeater.DataBind();

        if(holder!=null)
            holder.Visible = fotos.Count > 0;
        if (fotos.Count == 0)
            total.Text = "";
        else total.Text = string.Format("({0} Foto{1})", fotos.Count, fotos.Count == 1 ? "" : "s");
        return fotos.Count;
    }
}