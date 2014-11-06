using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;

/// <summary>
/// Descripción breve de Configuracion
/// </summary>
public class Configuracion
{
    public static int CONSULTA_TIMEOUT { get { try { if(!string.IsNullOrEmpty(ConfigurationSettings.AppSettings["Consulta.TimeOut"])) return Convert.ToInt32(ConfigurationSettings.AppSettings["Consulta.TimeOut"]); } catch { } return 300; } }// 5 minutos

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
