using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.Componentes;
using System.Web.UI;
using Newtonsoft.Json;

/// <summary>
/// Descripción breve de Version
/// </summary>
public class SITVersion
{
    public enum MessageType
    {
        info,
        success,
        warning,
        error
    }

    public const string Number = "1.643";
    public static string SITFlavor = ConfigurationManager.AppSettings["SIT:Flavor"];
    public static bool NewPrivileges = ConfigurationManager.AppSettings["SIT:UseOldPrivileges"]!="1";
    public static bool DisableUNOE = ConfigurationManager.AppSettings["SIT:DisableUNOE"] == "1";

    public static JsonSerializerSettings JSONFormating = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
    public static bool IsDebug {
        get {
#if DEBUG
            return true;
#else 
            return false;
#endif
        }
    }

    public static string GetURLLocalhost() {
        if (HttpContext.Current.Request.Url.Host == "localhost" && !HttpContext.Current.Request.Url.IsDefaultPort) {
            return "http://localhost:" + HttpContext.Current.Request.Url.Port;
        }
        return "http://localhost";
    }

    public static string ResolveClientUrlFlavor(Page page, string file) {
        return page.ResolveClientUrl(GetFlavorURL(file));
    }

    public static string GetFlavorURL(string file) {

        if (string.IsNullOrEmpty(SITFlavor))
            return file;
        int index = -1;
        if (file.EndsWith("/"))
            index = file.Length - 1;
        else index= file.LastIndexOf(".");
        if (index == -1)
            return file;
        return file.Insert(index, "-" + SITFlavor);
    }

#if DEBUG
    private static DateTime Fecha = DateTime.Now;
    private static int Counter =0;

    public static void TraceTime() {

        TraceTime("");
    }

    public static void TraceTime(string texto) {

        DateTime fecha= DateTime.Now;
        TimeSpan span = fecha-Fecha;
        Fecha = fecha;
        Logs.WriteLog(string.Format("{2}. {3} {1} ms", Fecha, span.TotalMilliseconds, ++Counter, texto));
    }
#endif
}
