using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;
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

    public static int ReloadPhotos(string ods, DataList datalist)
    {
        if (ods.Length < 5)
        {
            datalist.DataSource = null;
            datalist.DataBind();
            return 0;
        }

        List<Miscelaneos> fotos = new List<Miscelaneos>();
        List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosReparacion + "/" + ods);
        foreach (string file in archivos)
        {
            string szFile = Path.GetFileName(file);
            fotos.Add(new Miscelaneos(szFile, "~/ODS/ArchivoAWS/" + szFile));
        }
        datalist.DataSource = fotos;
        datalist.DataBind();
        return fotos.Count;
    }
}