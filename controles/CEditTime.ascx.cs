using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.ComponentModel;

public partial class CEditTime : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("calendario.js"))
            Page.ClientScript.RegisterClientScriptInclude("calendario.js", "calendario/calendar.js");
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("calendario-es.js"))
            Page.ClientScript.RegisterClientScriptInclude("calendario-es.js", "calendario/lang/calendar-es.js");
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("calendario-setup.js"))
            Page.ClientScript.RegisterClientScriptInclude("calendario-setup.js", "calendario/calendar-setup.js");
        if (!Page.ClientScript.IsClientScriptBlockRegistered("calendario.css"))
            Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), "calendario.css", "<link rel='stylesheet' type='text/css' href='calendario/skins/aqua/theme.css'>\n");

        TextBox1.Style["text-align"] = TextAlign.Right.ToString();
        Literal1.Text = "<script type='text/javascript'>\n" +
                "Calendar.setup({\n" +
                "    inputField     :    '" + TextBox1.ClientID + "',\n" +
                "    ifFormat       :    '%Y-%m-%d',\n" +
                "    button         :    '" + Button2.ClientID + "'\n" +
                "});\n" +
            "</script>";
    }

    [Bindable(true), Category("Appearance"), DefaultValue("Text")]
    public string Text
    {
        get { return TextBox1.Text; }
        set { TextBox1.Text = value; }
    }
    [Bindable(true), Category("Appearance"), DefaultValue("")]
    public string CssClass
    {
        get { return (string)TextBox1.CssClass; }
        set { TextBox1.CssClass = value; }
    }
    [Bindable(true), Category("Validator"), DefaultValue(false)]
    public bool IsRequired
    {
        get { return RequiredFieldValidator1.Enabled; }
        set { RequiredFieldValidator1.Enabled = value; }
    }
    public bool Enabled
    {
        get { return TextBox1.Enabled; }
        set { 
            TextBox1.Enabled = value;
            Button2.Enabled = value;
        }
    }
}
