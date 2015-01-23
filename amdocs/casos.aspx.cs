using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class amdocs_casos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (ConfigurationManager.AppSettings["debug.show"] != "1") {
            throw new HttpException(404, "Page Not found");
        }
        if (!IsPostBack) {
            DNuevoEstado.DataSource= DAntiguoEstado.DataSource = AmdocsStatus.GetEstados();
            DAntiguoEstado.DataBind();
            DNuevoEstado.DataBind();

            DAmdocsCase.DataBind();
            DAmdocsCase_SelectedIndexChanged(sender, e);
        }
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if(!IsValid)
            return;

        using (CConector conector = new CConector(true))
        {
            if (!ESB.UpdateCaseAmdocs(conector, DAmdocsCase.SelectedValue, conector.QueryString("SELECT ods FROM amdocs_case WHERE id={0}", Query.GetValor(DAmdocsCase.SelectedValue)), AmdocsStatus.GetEnumProducto(DNuevoEstado.SelectedValue)))
            {
                LMensaje.Text = conector.LastError;
                return;
            }
        }
        DAntiguoEstado.SelectedValue = DNuevoEstado.SelectedValue;
        DNuevoEstado.SelectedValue = "";
        LMensaje.Text = "Caso " + DAmdocsCase.SelectedItem.Text + " actualizado";
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void DAmdocsCase_SelectedIndexChanged(object sender, EventArgs e)
    {
        using (CConector conector = new CConector(true))
        {
            Query query = new Query("amdocs_case");

            query += "estado";

            DAntiguoEstado.SelectedValue = conector.QueryString(query.GetSelect("id={0}", null, Query.GetValor(DAmdocsCase.SelectedValue)));
            DNuevoEstado.SelectedValue = "";
        }
    }
}