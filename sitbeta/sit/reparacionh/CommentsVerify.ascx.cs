using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class sit_reparacionh_CommentsVerify : System.Web.UI.UserControl
{
    public static Random random = new Random();
    public string Comments {
        get {
            return LC.Text;
        }
        set {
            LC.Text = value;
            P.Visible = LC.Text.Length>0;
            List<Miscelaneos> list = new List<Miscelaneos>();
            if (P.Visible)
            {
                string text = LC.Text.Length > 254 ? LC.Text.Substring(0, 254) : LC.Text;
                using (CConector conector = new CConector())
                {
                    MySqlDataReader reader = conector.Query("SELECT observaciones FROM observaciones WHERE count={0} ORDER BY RAND() LIMIT 4;", text.Length, text);
                    if (reader.Read())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Miscelaneos("1", reader["observaciones"].ToString()));
                        }
                    }
                }
                list.Insert(random.Next(list.Count), new Miscelaneos("0", text));
            }
            P.Visible = list.Count > 1;
            cv_RC.DataSource = list;
            cv_RC.DataBind();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            if (!Page.ClientScript.IsClientScriptIncludeRegistered("commentsverify"))
            {
                Page.ClientScript.RegisterClientScriptInclude("commentsverify", ResolveUrl("~/sit/reparacionh/commentsverify.js"));
            }
        }
    }
}