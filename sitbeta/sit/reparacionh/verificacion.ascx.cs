using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class sit_reparacionh_verificacion : System.Web.UI.UserControl
{
    public string VerificacionesObligatorias {
        get { return GetValues(CCheckM); }
        set { SetValues(CCheckM, value); }
    }
    public string VerificacionesOpcionales {
        get { return GetValues(CCheckO); }
        set { SetValues(CCheckO, value); }
    }

    public bool InternalVisible
    {
        get { return PCheck.Visible; }
        set { PCheck.Visible = value; }
    }

    public static string GetValues(CheckBoxList checklist) {
        List<string> values = new List<string>();
        for (int i = 0; i < checklist.Items.Count; i++)
        {
            if (checklist.Items[i].Selected)
                values.Add(checklist.Items[i].Value);
        }
        return string.Join(",", values);
    }

    public static void SetValues(CheckBoxList checklist, string value) {
        if (string.IsNullOrEmpty(value))
            return;
        checklist.DataBind();
        List<string> values= value.Split(',').ToList();
        for (int i = 0; i < checklist.Items.Count; i++)
        {
            checklist.Items[i].Selected = values.Contains(checklist.Items[i].Value);
        }
    }

    public bool IsValid()
    {
        if (!InternalVisible)
            return true;
        for (int i = 0; i < CCheckM.Items.Count; i++)
            if (!CCheckM.Items[i].Selected)
                return false;

        /*for (int i = 0; i < CCheckO.Items.Count; i++)
            if (!CCheckO.Items[i].Selected)
                return true;

        return false;*/

        return true;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("verificacion"))
        {
            Page.ClientScript.RegisterClientScriptInclude("verificacion", ResolveUrl("~/sit/reparacionh/verificacion1.js"));
            Page.ClientScript.RegisterClientScriptBlock(typeof(string), "verificacion", "$inicio(function() { CheckBoxList.init('#" + CCheckM.ClientID + "');CheckBoxList.init('#" + CCheckO.ClientID + "'); });", true);
        }

        if (!IsPostBack)
        {
        }
    }
}