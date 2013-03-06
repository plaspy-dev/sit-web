using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.IO;
using System.Text;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class ffg : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {

            CUsuario.CheckVariables();
            CUsuario usuario=(CUsuario) CUsuario.GetUsuario();
            /*if (!string.IsNullOrEmpty(Request.QueryString["close"]))
                return;*/
            if (string.IsNullOrEmpty(Request.QueryString["ods"]))
            {
                BAceptar.Enabled = false;
                return;
            }
            LODS.Text = Request.QueryString["ods"];
            CConector conector = new CConector();
            Query query = new Query("descripcion");

            query += "comentarios_fg";
            query+="diagnostico_fg";

            MySqlDataReader reader= conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])));
            if(reader!=null  && reader.Read()) {
                TComentarios.Text = reader["comentarios_fg"].ToString();
                if(reader["diagnostico_fg"].ToString()=="") { // es nuevo
                    ViewState["diagnostico"] =  "0";
                    BAceptar.Enabled = usuario.CanInsert();
                } else {
                    ViewState["diagnostico"] =  "1";
                    BAceptar.Enabled = usuario.CanUpdate();
                    FFoto1.Visible = usuario.CanUpdate();
                    FFoto2.Visible = usuario.CanUpdate();
                    RFFoto1.Enabled = false;
                    RFFoto2.Enabled = false;
                    if(usuario.CanPrint()) 
                        ((vacia)Master).SetPrintFile("ffg.html", OnImprimir);
                }
            } else {

                BAceptar.Enabled = false;
                return;
            }
            IFoto1.ImageUrl = "~/archivo/foto.ashx?w=260&n=1&ods=" + Request.QueryString["ods"];
            IFoto2.ImageUrl = "~/archivo/foto.ashx?w=260&n=2&ods=" + Request.QueryString["ods"];
            IFoto1.PostBackUrl = "~/archivo/foto.ashx?n=1&ods=" + Request.QueryString["ods"];
            IFoto2.PostBackUrl = "~/archivo/foto.ashx?n=2&ods=" + Request.QueryString["ods"];
        }
    }
    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        int valor = 0;

        for (int i = 0; i < DDiagnostico.Items.Count; i++)
        {

            CheckBox check = (CheckBox)DDiagnostico.Items[i].FindControl("CD");
            if (check.Checked)
            {
                valor += Convert.ToInt32(DDiagnostico.DataKeys[i]);
            }
        }
        if (valor == 0)
        {
            LMensaje.Text = "Por favor seleccione por lo menos un diagnóstico";
            return;
        }

        if (ViewState["diagnostico"].ToString() == "0" && !FFoto1.HasFile)
        {
            LMensaje.Text = "Por favor seleccione dos archivos";
            return;
        }
        if (ViewState["diagnostico"].ToString()=="0" && !FFoto2.HasFile)
        {
            LMensaje.Text = "Por favor seleccione dos archivos";
            return;
        }

        // subimos los archivos
        NameValueCollection nvc = new NameValueCollection();
        nvc.Add("ods", Request.QueryString["ods"]);
        nvc.Add("n", "1");
        if (!Archivo.HttpUploadFile(System.Configuration.ConfigurationSettings.AppSettings["UploadPath"].ToString(),
             FFoto1, "archivo", nvc))
        {
            LMensaje.Text = "No se ha podido subir la foto 1";
            return;
        }
        nvc["n"]="2";
        if (!Archivo.HttpUploadFile(System.Configuration.ConfigurationSettings.AppSettings["UploadPath"].ToString(),
             FFoto2, "archivo", nvc)) 
        {
            LMensaje.Text = "No se ha podido subir la foto 2";
            return;
        }

        // guardamos la ods
        Query query = new Query("descripcion");
        CConector conector = new CConector();

        query["comentarios_fg"] = TComentarios.Text;
        query["diagnostico_fg"] = valor.ToString();

        if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(Request.QueryString["ods"]))) == -1)
        {
            LMensaje.Text = conector.GetLastError();
            return;
        }
        
        Response.Redirect("~/ffg.aspx?close=true");
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ffg.aspx?close=false");
    }

    protected void OnImprimir(object sender, EventArgs e) {

        PrintEventArgs evento = (PrintEventArgs)e;

        CConector conector = new CConector();
        MySqlDataReader reader= conector.Query("SELECT ingreso FROM fechas WHERE id=" + LODS.Text);
        if(reader!=null && reader.Read()) {
            evento.ReplaceVariable("$szFecha$", reader["ingreso"].ToString());
        }
        reader = conector.Query("SELECT telefono.esn,marca.nombre AS marca,modelo.nombre AS modelo FROM telefono"
            + " LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)"
            + " LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)"
            + " WHERE telefono.id=" + LODS.Text);
        if (reader != null && reader.Read())
        {
            evento.ReplaceVariable("$szMarca$", reader["marca"].ToString());
            evento.ReplaceVariable("$szModelo$", reader["modelo"].ToString());
            evento.ReplaceVariable("$szIMEI$", reader["esn"].ToString());
        }

        string diagnostico = "";
        reader = conector.Query("SELECT GROUP_CONCAT(shared.descripcion) AS descripcion FROM partes LEFT JOIN shared ON (shared.id=partes.csintoma) WHERE partes.ods=" + LODS.Text);
        if (reader != null && reader.Read())
        {
            diagnostico += reader["descripcion"];
        }
        reader = conector.Query("SELECT observacionFinal FROM ods WHERE numero=" + LODS.Text);
        if (reader != null && reader.Read())
        {
            diagnostico += "<br/>" + reader["observacionFinal"].ToString();
        }
        evento.ReplaceVariable("$szComentario1$", diagnostico);

        evento.ReplaceVariable("$szImagen1$", Utilidades.GetURLFullPath(this, "~/archivo/foto.ashx?w=260&n=1&ods=" + LODS.Text));
        evento.ReplaceVariable("$szImagen2$", Utilidades.GetURLFullPath(this, "~/archivo/foto.ashx?w=260&n=2&ods=" + LODS.Text));

        reader = conector.Query("SELECT comentarios_fg FROM descripcion WHERE id=" + LODS.Text);
        if (reader != null && reader.Read())
        {
            evento.ReplaceVariable("$szComentario2$", reader["comentarios_fg"].ToString());
        }

        DDiagnostico.DataBind();

        diagnostico="";
        int i = 0;
        for (i = 0; i < DDiagnostico.Items.Count; i++ ) {

            if(i%2==0)
                diagnostico += "<tr>";

            CheckBox check=(CheckBox) DDiagnostico.Items[i].FindControl("CD");

            diagnostico += "<td align='center'><b>";
            diagnostico += check.Checked ? "X" : "&nbsp;&nbsp;&nbsp;";
            diagnostico += "</b></td>";
            diagnostico += "<td>";
            diagnostico += check.Text;
            diagnostico += "</td>";
            
            if (i % 2 == 1)
                diagnostico += "</tr>";
        }
        if (i % 2 == 1)
            diagnostico += "<td></td><td></td></tr>";

        evento.ReplaceVariable("$szDiagnostico$", diagnostico);
    }
}
