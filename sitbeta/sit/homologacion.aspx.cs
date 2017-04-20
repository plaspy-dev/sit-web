using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

public partial class sit_homologacion : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            TIMEI.Focus();
    }

    protected void BDescargar_Click(object sender, EventArgs e)
    {
        LMessage.Text = "";
        if (TIMEI.Text.Length != 15)
        {
            LMessage.Text = "Por favor ingrese un IMEI valido";
            TIMEI.Focus();
            return;
        }

        try
        {
            byte[] bytes = Homologacion.GetCertificate(TIMEI.Text, UCModelo.IdModelo);

            Response.Clear();

            Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(TIMEI.Text) + ".pdf");
            Response.ContentType = "application/pdf";
            Response.ContentEncoding = Encoding.GetEncoding("utf-8");

            using (MemoryStream ms = new MemoryStream(bytes))
                ms.WriteTo(Response.OutputStream);
            Response.End();
        } catch (Exception ex) {
            LMessage.Text= HttpUtility.HtmlEncode(ex.Message);
        }
    }
}