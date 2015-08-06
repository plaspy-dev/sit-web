using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class sit_correcciones_tipo : System.Web.UI.UserControl
{
    public string InsertCorrecciones(CConector conector, string ods, string digitador, string corrector, string seccion) {

        if (!Visible)
            return null;

        Query correccion= new Query("correccion");

		correccion["ods"]=ods;
		correccion["fecha"]="SYSDATE()";
		correccion["digitador"]=digitador;
		correccion["corrector"]=corrector;
		correccion["seccion"]=seccion;

		for(int i=0; i<CCorrecciones.Items.Count; i++) {
            if (CCorrecciones.Items[i].Selected)
            {
                correccion["tipo"] = CCorrecciones.Items[i].Value;
                if (conector.QueryMod(correccion.GetInsert()) == -1)
                    return conector.LastError;
            }
		}
        return null;
    }

    public bool IsValid() {
        if (!Visible)
            return true;
        for (int i = 0; i < CCorrecciones.Items.Count; i++)
            if (CCorrecciones.Items[i].Selected)
                return true;
        return false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Visible)
        {
            if (!Page.ClientScript.IsClientScriptIncludeRegistered("correcciones"))
            {
                Page.ClientScript.RegisterClientScriptInclude("correcciones", ResolveUrl("~/sit/correccion/tipo.js"));
                Page.ClientScript.RegisterClientScriptBlock(typeof(string), "correccion", "$(function() { CheckBoxList.init('#" + CCorrecciones.ClientID + "'); });", true);
            }
        }
    }
}
