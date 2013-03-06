using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.IO;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.text.xml;
using iTextSharp.tool.xml;

public partial class nff : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CUsuario.CheckVariables();
            CUsuario usuario = (CUsuario)CUsuario.GetUsuario();
            /*if (!string.IsNullOrEmpty(Request.QueryString["close"]))
                return;*/
            if (string.IsNullOrEmpty(Request.QueryString["ods"]))
            {
                BAceptar.Enabled = false;
                BSubir.Enabled = false;
                return;
            }

            LODS.Text = Request.QueryString["ods"];
            if (UpdateList()) {
                BAceptar.Enabled = usuario.CanUpdate();
                BSubir.Enabled = usuario.CanUpdate();
                GArchivos.Columns[0].Visible = usuario.CanDelete();
                ViewState["existe"] = "1";
                if (usuario.CanPrint())
                    ((vacia)Master).SetPrintFile("nff.html", OnImprimir);
            } else {
                BAceptar.Enabled = usuario.CanInsert();
                BSubir.Enabled = usuario.CanInsert();
                ViewState["existe"] = "";
            }
        }
    }
    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (FArchivo.HasFile)
        {
            Validate("archivo");
            BSubir_Click(sender, e);
        }
        // aqui subimos los archivos
        List<String> archivos = new List<String>();

        foreach (string archivo in System.IO.Directory.GetFiles(Archivo.GetTempPath(Request.QueryString["ods"]), "*.*"))
        {
            archivos.Add(archivo);
        }
        if (GArchivos.Rows.Count< 2)
        {
            LMensaje.Text = "Por favor ingrese mínimo 2 archivos";
            return;
        }

        for (int i = 0; i < archivos.Count; i++)
        {
            NameValueCollection nvc = new NameValueCollection();
            nvc.Add("ods", Request.QueryString["ods"]);

            if (!Archivo.HttpUploadFile(System.Configuration.ConfigurationSettings.AppSettings["UploadPath"].ToString(),archivos[i], "archivo", nvc))
            {
                LMensaje.Text = "No se ha podido subir la foto 1";
                return;
            }
        }

        // los borramos
        for (int i = 0; i < archivos.Count; i++) {
            File.Delete(archivos[i]);
        }

        Response.Redirect("~/nff.aspx?close=true");
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/nff.aspx?close=false");
    }
    protected void BSubir_Click(object sender, EventArgs e)
    {
        if (!IsValid || !FArchivo.HasFile)
            return;
        FArchivo.SaveAs(Archivo.GetTempPath(Request.QueryString["ods"]) + FArchivo.FileName);
        UpdateList();
        BSubir.Enabled = GArchivos.Rows.Count < 4;
    }

    protected void GArchivos_SelectedIndexChanged(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        File.Delete(Archivo.GetTempPath(Request.QueryString["ods"]) + GArchivos.SelectedValue);

        string url = string.Format("{0}?ods={1}&d3l=tru3&f={2}", System.Configuration.ConfigurationSettings.AppSettings["ViewPath"].ToString(), Request.QueryString["ods"], GArchivos.SelectedValue);

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        HttpWebResponse response = (HttpWebResponse)request.GetResponse();

        UpdateList();
        BSubir.Enabled = GArchivos.Rows.Count < 4;
    }

    public bool UpdateList() {
        
        List<Archivo> values = new List<Archivo>();
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();

        foreach (string archivo in System.IO.Directory.GetFiles(Archivo.GetTempPath(Request.QueryString["ods"]), "*.*"))
        {
            FileInfo info = new FileInfo(archivo);
            values.Add(new Archivo(System.IO.Path.GetFileName(archivo), info.Length, Request.QueryString["ods"]));
        }


        string url= string.Format("{0}?ods={1}", System.Configuration.ConfigurationSettings.AppSettings["ViewPath"].ToString(), Request.QueryString["ods"]);

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        HttpWebResponse response = (HttpWebResponse)request.GetResponse();

        Stream stream = response.GetResponseStream();

        Stream s = new MemoryStream();

        byte[] buffer = new byte[1024];
        url = "";
        int byteCount;
        do
        {
            byteCount = stream.Read(buffer, 0, buffer.Length);
            url+= System.Text.Encoding.ASCII.GetString(buffer, 0, byteCount);
        } while (byteCount > 0);

        bool existe = false;
        if(!string.IsNullOrEmpty(url)) {

            string[] archivos = url.Split('/');

            for (int i = 0; i < archivos.Length; i += 2)
            {
                values.Add(new Archivo(System.IO.Path.GetFileName(archivos[i]), Convert.ToDouble(archivos[i + 1]), Request.QueryString["ods"]));
            }
            existe = archivos.Length > 0;
        }

        GArchivos.DataSource = values;
        GArchivos.DataBind();

        return existe; // verificamos que existan en el servidor archivos
    }

    protected void OnImprimir(object sender, EventArgs e)
    {

        PrintEventArgs evento = (PrintEventArgs)e;

        CConector conector = new CConector();
        MySqlDataReader reader = conector.Query("SELECT ingreso FROM fechas WHERE id=" + LODS.Text);
        if (reader != null && reader.Read())
        {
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
        evento.ReplaceVariable("$szDiagnostico$", diagnostico);

        reader = conector.Query("SELECT GetProblemas(descripcion.problema) AS descripcion FROM descripcion WHERE id=" + LODS.Text);
        if (reader != null && reader.Read())
        {
            evento.ReplaceVariable("$szFallaCliente$", reader["descripcion"].ToString());
        }
        reader = conector.Query("SELECT nombre FROM clienteods WHERE ods=" + LODS.Text);
        if (reader != null && reader.Read())
        {
            evento.ReplaceVariable("$szNombre$", reader["nombre"].ToString());
        }

        /*evento.ReplaceVariable("$szImagen1$", Utilidades.GetURLFullPath(this, "~/archivo/foto.ashx?w=260&n=1&ods=" + LODS.Text));
        evento.ReplaceVariable("$szImagen2$", Utilidades.GetURLFullPath(this, "~/archivo/foto.ashx?w=260&n=2&ods=" + LODS.Text));
        */
        UpdateList();

        string archivos = "";
        int i = 0;
        for (i = 0; i < GArchivos.Rows.Count; i++)
        {
            archivos+= string.Format("<a href='{2}archivo/archivo.ashx?f={0}&ods={1}'>{0}</a><br/>", GArchivos.DataKeys[i].Value, LODS.Text, 
                System.Configuration.ConfigurationSettings.AppSettings["appURLPath"]);
        }

        evento.ReplaceVariable("$szSoportes$", archivos);
    }
}
