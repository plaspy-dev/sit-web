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

public partial class controles_CEditNumerico : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TextBox1.Style["text-align"] = TextAlign.Right.ToString();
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
}
