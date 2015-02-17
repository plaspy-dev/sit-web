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
    public CConector()
        : base(ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ConnectionString)
    {
    }

    /*public CConector(bool amdocs) : base(amdocs ?
        ConfigurationManager.ConnectionStrings["AmdocsConnect"].ConnectionString
        : ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ConnectionString) { 
    }*/
}
