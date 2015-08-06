using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Drawing;

public partial class motorola_respuesta : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LODS.Text = Request.QueryString["extwonum"];
        if (string.IsNullOrEmpty(LODS.Text)) 
            throw new HttpException(404, "Page not found");
        if (Request.QueryString["result"] == "0") {
            // Creacion exitosa
            string workorder= Request.QueryString["wonum"];
            LRespuesta.Text = "Creación exitosa";
            if (string.IsNullOrEmpty(workorder)) 
                throw new HttpException(404, "Page not found");

            LWorkOrder.Text = workorder;

            Query query = new Query("ods");
            query["motorolaWorkOrder"] = workorder;
            using (CConector conector = new CConector()) {
                if (conector.QueryMod(query.GetUpdate("numero={0}", Query.GetValor(LODS.Text))) == -1)
                {
                    LRespuesta.Text = conector.LastError;
                    return;
                }
            }
            ((ing)Master).SetParametros("?ods=" + LODS.Text);
        } else {  // error
            LRespuesta.ForeColor = Color.Red;
            LRespuesta.Text = Request.QueryString["errormsg"];
            BReintentar.Visible = true;
        }
    }
    protected void BRespuesta_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ODS/Ingreso");
    }
    protected void BReintentar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Motorola/Ingreso?ods=" + LODS.Text);
    }
}