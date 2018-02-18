using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using SDG.Componentes;
using SDG.SIT;

/// <summary>
/// Summary description for Laboratorio
/// </summary>
[Serializable]
public class Laboratorio
{
    [Serializable]
    public class Items {

        public int Index { get; set; }
        public string ODS { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Grupo { get; set; }
        public string ItemUNOE { get; set; }
    }

    public string Almacen { get; set; }
    public string Destino { get; set; }
    public string Observaciones { get; set; }
    public string Documento { get; set; }
    public List<Items> List { get; set; }

    public Laboratorio()
    {
    }

    public static void SaveDocument(Laboratorio document) {

        Cache.Set("lab_" + document.Documento, document);
    }

    public static Laboratorio GetDocument(string documentnumber) {

        return Cache.Get("lab_" + documentnumber) as Laboratorio;
    }

    public static void PrintDocument(Page Page, CUsuario usuario, string tipodocumento, Laboratorio lab) {

        PrintEventArgs evento = new PrintEventArgs();
        string archivo = "~/laboratorio/entrada.html";
        if (!archivo.StartsWith("~/"))
            archivo = Path.Combine(Path.GetDirectoryName(Page.Server.MapPath(Page.AppRelativeVirtualPath)), archivo);
        else archivo = Page.Server.MapPath(archivo);
        using (StreamReader reader = new StreamReader(archivo))
        {
            evento.Contenido = reader.ReadToEnd();
            reader.Close();
        }

        bool trclosed = true;
        string resumen = "<table class='tgrid'><tr><th colspan='2'>Resumen</th></tr><tr><th class=w100>Grupo</th><th>Cantidad</th></tr>";
        foreach (var info in lab.List.GroupBy(x => x.Grupo).Select(x => new { Item = x.Key, Count = x.Count() }))
        {
            if(trclosed)
                resumen += "<tr>";
            resumen += string.Format("<td>{0}</td>", HttpUtility.HtmlEncode(info.Item));
            resumen += string.Format("<td class=r>{0}</td>", HttpUtility.HtmlEncode(info.Count));
            if(!trclosed)
                resumen += "</tr>";
            trclosed = !trclosed;
        }
        if(!trclosed)
            resumen += "</tr>";

        resumen += "<tr>";
        resumen += "<td><b>Total</b></td>";
        resumen += string.Format("<td class=r><b>{0}</b></td>", HttpUtility.HtmlEncode(lab.List.Count));
        resumen += "</tr>";
        resumen += "</table>";

        trclosed = true;
        string table = "<table class='tgrid'><tr><th colspan='4'>Detallado</th></tr><tr><th>I</th><th>ODS</th><th>Modelo</th><th class=w100>Grupo</th></tr>";
        foreach (Laboratorio.Items info in lab.List)
        {
            if(trclosed)
                table += "<tr>";
            table += string.Format("<td class=r>{0}</td>", HttpUtility.HtmlEncode(info.Index));
            table += string.Format("<td class=r>{0}</td>", HttpUtility.HtmlEncode(info.ODS));
            table += string.Format("<td>{0}</td>", HttpUtility.HtmlEncode(info.Modelo));
            table += string.Format("<td>{0}</td>", HttpUtility.HtmlEncode(info.Grupo));
            if(!trclosed)
                table += "</tr>";
            trclosed = !trclosed;
        }
        table += "</table>";

        evento.Contenido = evento.Contenido.Replace("../css/", Page.ResolveClientUrl("~/css/"))
                        .Replace("../js/", Page.ResolveClientUrl("~/js/"))
                        .Replace("$TipoDocumento$", tipodocumento)
                        .Replace("$Date$", Query.GetFromMySQLDate(DateTime.Now))
                        .Replace("$Usuario$", usuario.Nombre)
                        .Replace("$GLista$", table)
                        .Replace("$GResumen$", resumen)
                        ;
#if DEBUG
#else
        evento.Contenido = evento.Contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () { if (window.print) { window.print(); setTimeout(function () { window.close(); }, 1); } }</script></body>");
#endif
        Page.Response.ContentType = "text/html"; // buscamos el logo jpg
        RenderPage.Render(Page.Response, lab, evento.Contenido);
    }
}