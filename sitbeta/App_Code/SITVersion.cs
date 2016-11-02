using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;

/// <summary>
/// Descripción breve de Version
/// </summary>
public class SITVersion
{
    public const string Number = "1.6";
    // public const int VERSION_FILES = 15;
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

    /*public static string CssPath(string file)
    {
        return VirtualPathUtility.ToAbsolute(string.Format("~/css{0}/{1}", VERSION_FILES, file));
    }

    public static string JSPath(string file)
    {
        return VirtualPathUtility.ToAbsolute(string.Format("~/js{0}/{1}", VERSION_FILES, file));
    }*/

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
