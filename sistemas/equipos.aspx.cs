using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Web.UI.WebControls;
using SDG.Componentes;

public partial class sistemas_equipos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            TNombre.Focus();
        }
    }

    protected void GEquipos_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["nombre"]= TNombre.Text= GEquipos.SelectedDataKey.Values["nombre"].ToString();
        TDescripción.Text= GEquipos.GetGridCellText("Descripción", GEquipos.SelectedIndex);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using (CConector conector = new CConector()) {

            Query query = new Query("registro_equipo");
            string oldName= (string)ViewState["nombre"];

            query["nombre"] = TNombre.Text;
            query["descripcion"] = TDescripción.Text;

            if (string.IsNullOrEmpty(oldName))
            {

                if (conector.QueryMod(query.GetInsert()) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            } else { 
                if(conector.QueryMod(query.GetUpdate("nombre={0}", Query.GetValor(oldName)))==-1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
        }

        ((ing)Master).SetResultado("Equipo " + TNombre.Text + " editado.");
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
}