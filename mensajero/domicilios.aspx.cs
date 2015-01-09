using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class mensajero_domicilios : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        /*if (Membership.GetUser() == null) //check the user weather user is logged in or not
            this.Page.MasterPageFile = "~/General.master";
        else
            this.Page.MasterPageFile = "~/myMaster.master";*/
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {

            Utilidades.SelectInDropDown(DMensajero, Conector.GetCookie("mensajero"));
            DEstado.SelectedValue = "2";
            Title= LN.Text= Request.QueryString["m"];
            PI.Visible = LN.Text.Length > 0;
        }
    }

    protected void BActualizar_Click(object sender, EventArgs e)
    {
        Conector.SetCookie("mensajero", DMensajero.SelectedValue);
    }
}