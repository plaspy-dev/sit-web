using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.SIT;

/// <summary>
/// Descripción breve de Configuracion
/// </summary>
public class Configuracion
{
    public static readonly int CONSULTA_TIMEOUT = string.IsNullOrEmpty(ConfigurationManager.AppSettings["Consulta.TimeOut"]) ? 420 : Convert.ToInt32(ConfigurationManager.AppSettings["Consulta.TimeOut"]); // 7 minutos
    public static readonly bool DEBUG = ConfigurationManager.AppSettings["debug.show"] == "1";

	public Configuracion()
	{
	}

    public static string GetEstados() {

        string estados= (string)Cache.Get("configuracion:estados");
        if (string.IsNullOrEmpty(estados)) {
            using (CConector conector = new CConector())
                estados = conector.QueryString("SELECT nombre FROM shared WHERE nReservado=10003");
            if (string.IsNullOrEmpty(estados))
                estados = "0";
            Cache.Set("configuracion:estados", estados);
        }
        return estados;
    }

    public static void RemoveEstados() {
        Cache.Remove("configuracion:estados");
    }
}
