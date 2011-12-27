using System;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public class CConector : Conector
{
    public CConector()
        : base(ReadConnectionString())
    {

    }

    private static string ReadConnectionString()
    {
        ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["MySQLConnectionString"];
        if (settings == null || String.IsNullOrEmpty(settings.ConnectionString))
            throw new InvalidOperationException("Set MySQLConnectionString in the local Web.config.");
        return settings.ConnectionString;
    }
}
