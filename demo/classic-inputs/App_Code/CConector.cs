using System;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SDG.Web.UI.WebControls;

public class CConector : Conector
{

	public static string GetMySQLDateFormat(DateTime fecha)
	{
		return GetMySQLDateFormat(fecha, horas: false);
	}

	public static string GetMySQLDateFormat(DateTime fecha, bool horas)
	{
		string text = fecha.ToString("yyyy-MM-dd");
		if (horas)
		{
			text += fecha.ToString(" HH:mm:ss");
		}
		return text;
	}

	public static string GetMySQLDateFormat(string text)
	{
		return GetMySQLDateFormat(text, horas: false);
	}

	public static string GetMySQLDateFormat(string text, bool horas)
	{
		try
		{
			return GetMySQLDateFormat(Convert.ToDateTime(text), horas);
		}
		catch
		{
		}
		return "";
	}


    public CConector()
        : base(ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ConnectionString)
    {
    }

    public CConector(bool amdocs) : base(amdocs ?
        ConfigurationManager.ConnectionStrings["AmdocsConnect"].ConnectionString
        : ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ConnectionString) { 
    }
}
