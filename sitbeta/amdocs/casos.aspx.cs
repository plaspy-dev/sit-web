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
        }
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if(!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            if (!ESB.UpdateCaseAmdocs(conector, TCaso.Text, conector.QueryString("SELECT ods FROM amdocs_case WHERE id={0}", Query.GetValor(TCaso.Text)), AmdocsStatus.GetEnumEstado(DNuevoEstado.SelectedValue)))
            {
                LMensaje.Text = conector.LastError;
                return;
            }
        }
        DAntiguoEstado.SelectedValue = DNuevoEstado.SelectedValue;
        DNuevoEstado.SelectedValue = "";
        LMensaje.Text = "Caso " + TCaso.Text + " actualizado";
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void TCaso_TextChanged(object sender, EventArgs e)
    {
        BBuscar_Click(sender, e);
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "No se encontro el caso " + TCaso.Text;
        BAceptar.Enabled = false;
        using (CConector conector = new CConector())
        {
            Query query = new Query("amdocs_case");

            query += "estado";
            query["nombre"]= "CONCAT(nombre, ' ',apellido)";
            query += "creacion";
            query += "flexible_attributes";
            query += "additional_attributes";

            MySqlDataReader reader= conector.Query(query.GetSelect("id={0}", null, Query.GetValor(TCaso.Text)));
            if (reader != null && reader.Read()) {
                BAceptar.Enabled = true;
                LMensaje.Text = "";
                DAntiguoEstado.SelectedValue = reader["estado"].ToString();
                LFecha.Text = reader["creacion"].ToString();
                LCliente.Text = reader["nombre"].ToString();

                List<FlexibleAttributeVO> FlexibleAttributes = Serializar.DesSerializeXML<List<FlexibleAttributeVO>>(reader["flexible_attributes"].ToString(), true);
                List<AdditionalAttributeVO> AdditionalAttributes = Serializar.DesSerializeXML<List<AdditionalAttributeVO>>(reader["additional_attributes"].ToString(), true);

                LFlexibles.Text = "";
                foreach (FlexibleAttributeVO info in FlexibleAttributes)
                    LFlexibles.Text += "<br/>" + info.FlexAttrName + ": " + info.FlexAttriValue;
                LAdicionales.Text = "";
                foreach (AdditionalAttributeVO info in AdditionalAttributes)
                    LAdicionales.Text += "<br/>" + info.AttrName + ": " + info.AttriValue;
            }
            DNuevoEstado.SelectedValue = "";
        }
    }
}