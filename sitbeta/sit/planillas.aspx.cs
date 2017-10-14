using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.Text.RegularExpressions;
using System.Text;
using System.Data;
using System.IO.Compression;
using Amazon.S3.Model;
using Google.Apis.Storage.v1;
using Google.Apis.Storage.v1.Data;
using Google.Apis.Download;
using MySql.Data.MySqlClient;
using SDG.Web.UI.WebControls;
using System.Diagnostics;
using System.Net;
using SDG.EBUS.Samsung;
using System.Drawing.Printing;

public partial class sit_planillas : System.Web.UI.Page
{
    public const string PrefixFolder = "archivo";
    public static Regex regexGuia = new Regex("^[0-9]+$", RegexOptions.Compiled);

    protected void Page_Load(object sender, EventArgs e)
    {
#if DEBUG
        LMensaje.Visible=true;
#endif
        // SDG.Componentes.Crypt.DesencriptarDES("V6f43WS8t0dEMxf2JfJ/H2jjP095dJlANugb/lNrAH5GvspPFPIIKPQZmvO36ySVHTU6bMZ98z/I7Xb2BNYabWaIeGzJ9CyadfmiH/KEANxDWU5Ddo9kQ9sQNk32JOKjrL42w50i1CjKVuusc1Ymh9efyWlpIlcxvmsBlYXxm6qDxri0UdvYwwtEAYg3/OKrMjWZ4EO/nMQ=", System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY_2"))
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        CUsuario usuario = (CUsuario)Usuario.GetInstance();

        SResultados.SelectParameters["usuario"].DefaultValue = usuario.GetID();
        SResultados.SelectParameters["cacprincipal"].DefaultValue = usuario.GetCaCPrincipal();

        if (!IsPostBack) {

            TInicio.Text = Query.GetFromMySQLDate(DateTime.Now.AddHours(-8), true);
            TFin.Text = Query.GetFromMySQLDate(DateTime.Now, true);

            DConsulta.DataSource = Usuario.GetInstance().CanAdmin() ? Consulta.GetConsultas().OrderBy(x => x.Nombre).ToList() : Consulta.GetConsultas((CUsuario)Usuario.GetInstance()).OrderBy(x => x.Nombre).ToList();
            DConsulta.DataBind();

            LBCIngreso.DataBind();
            foreach (ListItem item in LBCIngreso.Items)
                item.Selected = true;
            LBEstadoFinal.DataBind();
            foreach (ListItem item in LBEstadoFinal.Items)
                item.Selected = true;

            Utilidades.SelectInDropDown(DConsulta, Conector.GetCookie("planilla"));
            ChangeValidators();
            ViewState["consulta"] = DConsulta.SelectedValue.Split(',')[0];

            if (((ing)Master).RestoreState())
                BRealizar_Click(sender, e);

            // creamos el listado de los cacs
            string valores = "var cacs=new Array();";
            if (DCAC.Items.Count < 2)
                DCAC.DataBind();
            for (int i = 0; i < DCAC.Items.Count; i++)
            {
                if (DCAC.Items[i].Value.Length > 0)
                {
                    Shared info = Shared.Get(DCAC.Items[i].Value);
                    if (!string.IsNullOrEmpty(info.szReservado))
                        valores += string.Format("cacs[{0}]='{1}';", info.Id, info.szReservado);
                }
            }
            ViewState["cacs"] = valores;
        }
        if (ViewState["consulta"] != null) {
            List<Consulta> consultas = Consulta.GetConsultas().Where(x => x.Id == ViewState["consulta"].ToString()).ToList();
            if (consultas.Count == 0)
                return;
            Consulta consulta = consultas[0];

            string cingreso = "";
            string estadofinal = "";
            bool todos = true;
            foreach (ListItem item in LBCIngreso.Items)
            {
                if (item.Selected)
                {
                    if (!string.IsNullOrEmpty(cingreso))
                        cingreso += ",";
                    cingreso += item.Value;
                } else todos = false;
            }
            if (todos)
                cingreso = "0";
            todos = true;
            foreach (ListItem item in LBEstadoFinal.Items)
            {
                if (item.Selected)
                {
                    if (!string.IsNullOrEmpty(estadofinal))
                        estadofinal += ",";
                    estadofinal += item.Value;
                } else todos = false;
            }
            if (todos)
                estadofinal = "0";
            
            SResultados.SelectCommand = consulta.FinalQuery.Replace("@estadofinal", estadofinal).Replace("@cingreso", cingreso);
            LMensaje.Text = consulta.FinalQuery;
        }
        // los valores de los cacs
        if (ViewState["cacs"] != null)
            ClientScript.RegisterClientScriptBlock(typeof(string), "cacs", ViewState["cacs"].ToString(), true);
    }

    public void ChangeValidators() {

        string[] parametros = DConsulta.SelectedValue.Split(',');
        if (parametros.Length < 2)
            return;
        // parametros[0] // id consulta
        Consulta.Columna.Enabled enabled= (Consulta.Columna.Enabled)Convert.ToInt32(parametros[1]);
        RInicio.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_FECHAINICIAL) == Consulta.Columna.Enabled.CAMPO_FECHAINICIAL;
        RFin.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_FECHAFINAL) == Consulta.Columna.Enabled.CAMPO_FECHAFINAL;
        RGuia.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_GUIA) == Consulta.Columna.Enabled.CAMPO_GUIA;
        RDigitador.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_DIGITADOR) == Consulta.Columna.Enabled.CAMPO_DIGITADOR;
        RCAC.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_CAC) == Consulta.Columna.Enabled.CAMPO_CAC;
        RMarca.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_MARCA) == Consulta.Columna.Enabled.CAMPO_MARCA;
        REstadoFinal.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_ESTADO_FINAL) == Consulta.Columna.Enabled.CAMPO_ESTADO_FINAL;
        RCIngreso.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_CONDICION_INGRESO) == Consulta.Columna.Enabled.CAMPO_CONDICION_INGRESO;
        /*.Enabled = (enabled & Enabled.) == Enabled.;
        .Enabled = (enabled & Enabled.) == Enabled.;*/
    }

    protected void BRealizar_Click(object sender, EventArgs e)
    {
        BDFotos.Visible = 
        BHuawei.Visible = false;
        bool ods=false;
        ChangeValidators();
        Validate();

        if (!IsValid)
            return;

        CUsuario usuario = (CUsuario)CUsuario.GetInstance();

        if (!usuario.CanAdmin())
        {
            try
            {
                DateTime desde = Convert.ToDateTime(TInicio.Text);
                DateTime hasta = Convert.ToDateTime(TFin.Text);
                if ((hasta - desde).TotalDays > 30)
                {
                    LMensaje.Text = "Por favor seleccione un rango de fechas menor a 30 días";
                    return;
                }
            } catch { }
        }

        if (!RDigitador.Enabled)
            Utilidades.SelectInDropDown(DDigitador, Usuario.GetInstance().GetID(), Usuario.GetInstance().GetNombre());
        string[] parametros = DConsulta.SelectedValue.Split(',');
        List<Consulta> consultas=  Consulta.GetConsultas().Where(x => x.Id== parametros[0]).ToList();
        if(consultas.Count==0)
            return;
        Consulta consulta= consultas[0];
        Conector.SetCookie("planilla", DConsulta.SelectedValue);

        Title = consulta.Nombre;

        LMensaje.Text= consultas[0].FinalQuery;

        GResultados.Columns.Clear();

        for (int i = 0; i < consulta.Columnas.Count; i++) {

            Regex reg = new Regex("[^a-zA-Z0-9]");
            if (consulta.Columnas[i].Valor == "$ods.numero") // es el numero de la ODS
            {
                ods = true;
                HyperLinkField field = new HyperLinkField();
                field.SortExpression =
                    field.DataTextField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");
                field.HeaderText = consulta.Columnas[i].Titulo;
                field.DataNavigateUrlFormatString = "~/ODS/Ingreso?ods={0}";
                field.DataNavigateUrlFields = new string[] { field.DataTextField };
                field.Target = "_blank";
                field.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                field.Visible = consulta.Columnas[i].Visible;
                GResultados.Columns.Add(field);
            } else { // es otro campo cualquiera
                BoundField bound = new BoundField();
                bound.SortExpression =
                    bound.DataField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");
                bound.HeaderText = consulta.Columnas[i].Titulo;
                if (!string.IsNullOrEmpty(consulta.Columnas[i].CssClass))
                    bound.ItemStyle.CssClass= bound.HeaderStyle.CssClass = consulta.Columnas[i].CssClass;
                switch (consulta.Columnas[i].Tipo)
                {
                    case Consulta.Columna.Tipos.Fecha:
                        bound.DataFormatString = "{0:d}";
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.FechaHora:
                        bound.ItemStyle.Wrap = false;
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.Entero:
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.Real:
                        bound.DataFormatString = "{0:#,#}";
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.Dinero:
                        bound.DataFormatString = "{0:C0}";
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                }
                if ((consulta.Columnas[i].Tipo & Consulta.Columna.Tipos.NoHtmlEncode) == Consulta.Columna.Tipos.NoHtmlEncode) 
                    bound.HtmlEncode = false;
                bound.Visible = consulta.Columnas[i].Visible;
                GResultados.Columns.Add(bound);
            }
        }

        string cingreso = "";
        string estadofinal = "";
        bool todos = true;
        foreach (ListItem item in LBCIngreso.Items)
        {
            if (item.Selected)
            {
                if (!string.IsNullOrEmpty(cingreso))
                    cingreso += ",";
                cingreso += item.Value;
            } else todos = false;
        }
        if (todos)
            cingreso = "0";
        todos = true;
        foreach (ListItem item in LBEstadoFinal.Items)
        {
            if (item.Selected)
            {
                if (!string.IsNullOrEmpty(estadofinal))
                    estadofinal += ",";
                estadofinal += item.Value;
            }
            else todos = false;
        }
        if (todos)
            estadofinal = "0";

        // Logs.WriteLog(consulta.FinalQuery);
        ViewState["consulta"] = consulta.Id;
        LMensaje.Text = 
        SResultados.SelectCommand = consulta.FinalQuery.Replace("@estadofinal", estadofinal).Replace("@cingreso", cingreso);
        GResultados.Visible = true;

        string prequery = consulta.Atributos.ContainsKey("preQuery") ? consulta.Atributos["preQuery"] : null;
        if (!string.IsNullOrEmpty(prequery))
        {
            prequery = prequery.Replace("@desde", Query.GetValor(TInicio.Text))
                .Replace("@hasta", Query.GetValor(TFin.Text))
                .Replace("@cac", DCAC.SelectedValue)
                .Replace("@marca", DMarca.SelectedValue)
                .Replace("@digitador", DDigitador.SelectedValue)
                .Replace("@guia", TGuia.Text)
                .Replace("@usuario", Usuario.GetInstance().Id)

                .Replace("@estadofinal", estadofinal)
                .Replace("@cingreso", cingreso);

            using (CConector conector = new CConector()) {
                if (conector.QueryMod(prequery) == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
        }
        // GResultados.DataBind();
        if (GridUtils.GetRowsCount(GResultados, LTotal) > 0)
        {
            ((ing)Master).SetPrintFile("planillas.html", true);
            BHuawei.Visible =
            BDFotos.Visible = ods && Usuario.GetInstance().CanAdmin();
        } else {
            ((ing)Master).SetPrintFile("");
        }
    }

    protected string GetAtributo(Consulta consulta, string atributo) {
        try { return consulta.Atributos[atributo.ToLower()].Replace("\\r\\n", "<br/>"); } catch { }
        return "";
    }

    public string RenderLiteral(GridView gridView, SqlDataSource sql, int repeatColumnas) {

        StringBuilder resultado = new StringBuilder();

        DataView resultados = (DataView)sql.Select(DataSourceSelectArguments.Empty);
        DataTable tabla = resultados.Table;

        if (tabla.Rows.Count == 0)
            return gridView.EmptyDataText;

        resultado.AppendFormat("<table id='{0}' class='tgrid'>", gridView.ID);
        resultado.Append("<tr class='gh'>");
        for (int j = 0; j < repeatColumnas; j++)
        {
            for (int i = 0; i < gridView.Columns.Count; i++)
            {
                if (!gridView.Columns[i].Visible)
                    continue;
                resultado.AppendFormat("<th class='h{0}'><b>{1}</b></th>", i, gridView.Columns[i].HeaderText);
            }
        }
        resultado.Append("</tr>");
        bool alternativo = true;
        int total = (tabla.Rows.Count/repeatColumnas)+1;

        for (int k = 0; k < total; k++)
        {
            int renderized = 0;
            for (int i = k; i < tabla.Rows.Count; i += total)
            {
                DataRow row = tabla.Rows[i];
                if (renderized == 0) 
                {
                    alternativo = !alternativo;
                    resultado.Append(alternativo ? "<tr class='ga'>" : "<tr class='gr'>");
                }
                for (int j = 0; j < gridView.Columns.Count; j++)
                {
                    if (gridView.Columns[j].Visible)
                        resultado.Append(GridUtils.GetGridRowCellHTML(gridView.Columns[j], row, j, true));
                }
                if (renderized == repeatColumnas-1)
                {
                    resultado.Append("</tr>");
                    break;
                }
                renderized++;
            }
        }
        resultado.Append("</table>");

        return resultado.ToString();
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        LMarca.Text = LMarca.Text + ": ";
        LCAC.Text = LCAC.Text + ": ";
        LGuia.Text = LGuia.Text + ": ";
        LDigitador.Text = LDigitador.Text + ": ";
        SDG.Componentes.PrintEventArgs print = (SDG.Componentes.PrintEventArgs)e;

        string[] parametros = DConsulta.SelectedValue.Split(',');
        List<Consulta> consultas = Consulta.GetConsultas().Where(x => x.Id == parametros[0]).ToList();
        if (consultas.Count == 0)
            return;
        Consulta consulta = consultas[0];
        if (GetAtributo(consulta, "repeatColumns") != "" && print.Type!=SDG.Componentes.PrintEventArgs.PrintType.XML) {
            LResultados.Visible = true;
            LResultados.Text = RenderLiteral(GResultados, SResultados, Convert.ToInt32(GetAtributo(consulta, "repeatColumns")));
            GResultados.Visible = false;
        }
        // parametros[0] // id consulta
        Consulta.Columna.Enabled enabled = (Consulta.Columna.Enabled)Convert.ToInt32(parametros[1]);
        TInicio.Visible = (enabled & Consulta.Columna.Enabled.CAMPO_FECHAINICIAL) == Consulta.Columna.Enabled.CAMPO_FECHAINICIAL;
        TFin.Visible = (enabled & Consulta.Columna.Enabled.CAMPO_FECHAFINAL) == Consulta.Columna.Enabled.CAMPO_FECHAFINAL;
        LGuia.Visible= TGuia.Visible= (enabled & Consulta.Columna.Enabled.CAMPO_GUIA) == Consulta.Columna.Enabled.CAMPO_GUIA;
        LDigitador.Visible= DDigitador.Visible = (enabled & Consulta.Columna.Enabled.CAMPO_DIGITADOR) == Consulta.Columna.Enabled.CAMPO_DIGITADOR;
        LCAC.Visible = DCAC.Visible = (enabled & Consulta.Columna.Enabled.CAMPO_CAC) == Consulta.Columna.Enabled.CAMPO_CAC;
        LMarca.Visible = DMarca.Visible = (enabled & Consulta.Columna.Enabled.CAMPO_MARCA) == Consulta.Columna.Enabled.CAMPO_MARCA;
        LEstadoF.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_ESTADO_FINAL) == Consulta.Columna.Enabled.CAMPO_ESTADO_FINAL;
        LCIngreso.Enabled = (enabled & Consulta.Columna.Enabled.CAMPO_CONDICION_INGRESO) == Consulta.Columna.Enabled.CAMPO_CONDICION_INGRESO;

        string titulo = GetAtributo(consulta, "tituloex");
        if (string.IsNullOrEmpty(titulo))
            titulo = Title;

        DataView resultados = (DataView)SResultados.Select(DataSourceSelectArguments.Empty);
        DataTable tabla = resultados.Table;

        print.Contenido = print.Contenido
                                .Replace("$szEncabezado$", GetAtributo(consulta, "encabezado"))
                                .Replace("$szPie$", GetAtributo(consulta, "pie"))
                                .Replace("$szTitulo$", titulo)
                                .Replace("$szFechaInicio$", TInicio.Text.Split(' ')[0])
                                .Replace("$szFechaFin$", TFin.Text.Split(' ')[0])
                                .Replace("$szHtmlHeader$", GetAtributo(consulta, "htmlheader"))
                                .Replace("$szVersion$", GetAtributo(consulta, "version"))
                                .Replace("$szFechaFormato$", GetAtributo(consulta, "fecha"))
                                .Replace("$szCodigo$", GetAtributo(consulta, "codigo"))
                                .Replace("$szFechaActual$", DateTime.Now.ToString())
                                .Replace("$szResumen$", GetAtributo(consulta, "final"))
                                .Replace("$szConsolidado$", GetAtributo(consulta, "consolidado"))
                                .Replace("%0", tabla.Rows.Count.ToString())
                                ;
        for (int i = 0; i < GResultados.Columns.Count; i++)
            GResultados.Columns[i].Visible = true;
        for (int i = 0; i < GResultados.Columns.Count; i++)
        {
            if (print.Contenido.Contains(string.Format("SUM({0})", i)))
            {
                decimal valor= 0;
                GResultados.AllowPaging = false;
                foreach (GridViewRow row in GResultados.Rows) {
                    try
                    {
                        valor+= Utilidades.ParseCurrency(row.Cells[i].Text);
                        // valor += Convert.ToDouble(row.Cells[i].Text);
                    } catch { }
                }
                print.Contenido = print.Contenido.Replace(string.Format("SUM({0})", i), string.Format("{0:N0}",valor));
            }
        }
        foreach (Consulta.Columna columna in consulta.Columnas.Where(x => x.Visible==false && x.DisplayOnPrint == false))
        {
            DataControlField info = GResultados.GetGridColumn(columna.Titulo);
            if (info != null)
                info.Visible = false;
        }
    }


    protected void WriteGuia(Dictionary<string, string> PDFFiles, ZipArchive zipArchive, Conector conector, string ods, string guia, bool envio) {

        if (!string.IsNullOrEmpty(guia))
        {
            string tarName = PrefixFolder + "/" + ods + "/" + guia + ".jpg";
            bool esGuia = false;
            if (regexGuia.IsMatch(guia))
            {
                Servientrega.InformacionGuiaMov info = Guia.GetGuia(conector, guia);
                if (info != null && info.BytesImagen != null)
                {
                    esGuia = true;
                    ZipArchiveEntry zipEntry = zipArchive.CreateEntry(tarName);
                    using (Stream zipStream = zipEntry.Open()) {
                        zipStream.Write(info.BytesImagen, 0, info.BytesImagen.Length);
                        zipStream.Close();
                    }
                    if (!Response.IsClientConnected)
                        return;
                    Response.Flush();
                }
            }
            if (!esGuia)
            {
                WritePDFGuia(PDFFiles, zipArchive, ods, guia, envio);
            }
        }
    }

    public void WritePDFODS(ZipArchive zipArchive, string ods) {

        try {
            string url = SITVersion.GetURLLocalhost() + ResolveUrl("~/ODS/Imprimir/") + ods + "?pdf=1&uId=" + Usuario.GetInstance().Id;

            HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);

            httpWebRequest.ContentType = "application/x-www-form-urlencoded";
            httpWebRequest.Method = "GET";
            //get response 
            WebResponse webResponse = httpWebRequest.GetResponse();
            //get result and release source 
            using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
            {
                Stopwatch stopWatch = new Stopwatch();
                stopWatch.Start();
                Byte[] bufferPDF = PDFConverter.ConvertToPDF(myStreamReader.ReadToEnd());
                stopWatch.Stop();
                Logs.DefaultLogger.DebugFormat("PDFODSGenerated {0}ms", stopWatch.ElapsedMilliseconds);

                string tarName = PrefixFolder + "/" + ods + "/ODS.pdf";

                ZipArchiveEntry zipEntry = zipArchive.CreateEntry(tarName);
                using (Stream zipStream = zipEntry.Open()) {
                    zipStream.Write(bufferPDF, 0, bufferPDF.Length);
                }
                if (!Response.IsClientConnected)
                    return;
                Response.Flush();
            }
        } catch (Exception ex) {
            Logs.DefaultLogger.DebugFormat("PDFODS: {0}", ex.ToString());
        }
    }

    public void WritePDFGuia(Dictionary<string, string> PDFFiles, ZipArchive zipArchive, string ods, string guia, bool envio) {

        try {
            string url = SITVersion.GetURLLocalhost() + ResolveUrl("~/ODS/Imprimir/Guia/") + guia + "?pdf=1&uId=" + Usuario.GetInstance().Id + "&fm=" + SamsungUtils.IdMarcaSamsung;
            if (!envio)
                url += "&devolucion=1";

            string pdfFile = null;
            byte[] BytesPDF = null;
            try { pdfFile = PDFFiles[guia]; } catch { }
            if (string.IsNullOrEmpty(pdfFile))
            {
                HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);

                httpWebRequest.ContentType = "application/x-www-form-urlencoded";
                httpWebRequest.Method = "GET";
                //get response 
                WebResponse webResponse = httpWebRequest.GetResponse();
                //get result and release source 
                using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
                {
                    pdfFile = Path.GetTempPath() + Guid.NewGuid().ToString() + ".pdf";
                    BytesPDF = PDFConverter.ConvertToPDF(myStreamReader.ReadToEnd(), "A5");
                    File.WriteAllBytes(pdfFile, BytesPDF);
                }
                PDFFiles[guia] = pdfFile;
            } else {
                BytesPDF = File.ReadAllBytes(pdfFile);
            }

            string tarName = PrefixFolder + "/" + ods + "/" + guia + ".pdf";
            ZipArchiveEntry zipEntry = zipArchive.CreateEntry(tarName);
            using (Stream zipStream = zipEntry.Open()) {
                zipStream.Write(BytesPDF, 0, BytesPDF.Length);
            }
            if (!Response.IsClientConnected)
                return;
            Response.Flush();
        } catch (Exception ex) {
            Logs.DefaultLogger.DebugFormat("PDFGUia: {0}", ex.ToString());
        }
    }

    protected void BDFotos_Click(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT*1000;
        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();

        int nOds = -1;
        for (int i = 0; i < GResultados.Columns.Count; i++) {
            if (GResultados.Columns[i] is HyperLinkField)
            {
                nOds = i;
                break;
            }
        }
        if (nOds == -1)
        {
            LMensaje.Text = "No se encontro la columna con el número de ODS";
            return;
        }

        DataView resultados = (DataView)SResultados.Select(DataSourceSelectArguments.Empty);
        if (resultados.Table.Rows.Count == 0) {
            LMensaje.Text = "No se encontro ninguna ODS en la consulta";
            return;
        }

        Logs.DefaultLogger.DebugFormat("Select {0}ms", stopWatch.ElapsedMilliseconds);
        stopWatch.Restart();

        Response.Clear();
        Response.ContentType = "application/zip";
        Response.AddHeader("Last-Modified", DateTime.Now.ToUniversalTime().ToString("r"));
        Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlPathEncode("archivo.zip"));
        Response.Flush();

        Query query = new Query("movimiento");

        query += "guia";
        query += "guiaf";

        Dictionary<string, string> PDFFiles = new Dictionary<string, string>();

        try
        {
            using (CConector conector = new CConector())
            using (var outputStream = new PositionWrapperStream(Response.OutputStream))
            using (var zipArchive = new ZipArchive(outputStream, ZipArchiveMode.Create))
            {
                foreach (DataRow row in resultados.Table.Rows)
                {
                    string ods = row[nOds].ToString();

                    // ODS
                    WritePDFODS(zipArchive, ods);

                    Logs.DefaultLogger.DebugFormat("WritePDFODS {0}ms {1}", stopWatch.ElapsedMilliseconds, ods);
                    stopWatch.Restart();

                    // Guia
                    MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(ods)));
                    if (reader != null && reader.Read())
                    {
                        string guiaf = reader["guiaf"].ToString();
                        WriteGuia(PDFFiles, zipArchive, conector, ods, reader["guia"].ToString(), true);

                        Logs.DefaultLogger.DebugFormat("Guia {0}ms", stopWatch.ElapsedMilliseconds);
                        stopWatch.Restart();

                        WriteGuia(PDFFiles, zipArchive, conector, ods, guiaf, false);

                        Logs.DefaultLogger.DebugFormat("Guiaf {0}ms", stopWatch.ElapsedMilliseconds);
                        stopWatch.Restart();
                    }

                    // Fotos
                    List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosIngreso + "/" + ods);

                    Logs.DefaultLogger.DebugFormat("GetPhotos Ingreso {0}ms", stopWatch.ElapsedMilliseconds);
                    stopWatch.Restart();

                    foreach (string filepath in archivos)
                    {
                        string filename = Path.GetFileName(filepath);
                        string tarName = PrefixFolder + "/" + ods + "/ingreso/" + filename;

                        // Create a tar entry named as appropriate. You can set the name to anything,
                        // but avoid names starting with drive or UNC.

                        ZipArchiveEntry zipEntry = zipArchive.CreateEntry(tarName);
                        using (Stream zipStream = zipEntry.Open()) 
                        using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = S3Bucket.CarpetaFotosIngreso + "/" + filename }))
                        {
                            response.ResponseStream.CopyTo(zipStream);
                            if (!Response.IsClientConnected)
                                return;
                            Response.Flush();

                            Logs.DefaultLogger.DebugFormat("WritePhoto Ingreso {0}ms", stopWatch.ElapsedMilliseconds);
                            stopWatch.Restart();
                        }
                    }

                    // Fotos
                    archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosReparacion + "/" + ods);

                    Logs.DefaultLogger.DebugFormat("GetPhotos {0}ms", stopWatch.ElapsedMilliseconds);
                    stopWatch.Restart();

                    foreach (string filepath in archivos)
                    {
                        string filename = Path.GetFileName(filepath);
                        string tarName = PrefixFolder + "/" + ods + "/reparacion/" + filename;

                        // Create a tar entry named as appropriate. You can set the name to anything,
                        // but avoid names starting with drive or UNC.

                        ZipArchiveEntry zipEntry = zipArchive.CreateEntry(tarName);
                        using (Stream zipStream = zipEntry.Open())
                        using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = S3Bucket.CarpetaFotosReparacion + "/" + filename }))
                        {
                            response.ResponseStream.CopyTo(zipStream);
                            if (!Response.IsClientConnected)
                                return;
                            Response.Flush();

                            Logs.DefaultLogger.DebugFormat("WritePhoto {0}ms", stopWatch.ElapsedMilliseconds);
                            stopWatch.Restart();
                        }
                    }

                    // agregamos la digitalizacion
                    try
                    {
                        ObjectsResource.ListRequest list = new ObjectsResource.ListRequest(GoogleBucket.storageService, GoogleBucket.BucketName);
                        list.Prefix = GoogleBucket.PrefixDigitalizacion + ods;

                        Objects files = list.Execute();

                        Logs.DefaultLogger.DebugFormat("ListGoogleFiles {0}ms", stopWatch.ElapsedMilliseconds);
                        stopWatch.Restart();

                        if (files.Items != null && files.Items.Count > 0)
                        {
                            foreach (Google.Apis.Storage.v1.Data.Object obj in files.Items)
                            {
                                string filename = Path.GetFileName(obj.Name);
                                string tarName = PrefixFolder + "/" + ods + "/" + filename;

                                ZipArchiveEntry zipEntry = zipArchive.CreateEntry(tarName);
                                using (Stream zipStream = zipEntry.Open()) {
                                    MediaDownloader downloader = new MediaDownloader(GoogleBucket.storageService);
                                    downloader.ChunkSize = 256 * 1024; // 256 Kb
                                    downloader.Download(obj.MediaLink, zipStream);
                                }

                                if (!Response.IsClientConnected)
                                    return;
                                Response.Flush();

                                Logs.DefaultLogger.DebugFormat("WritedGoogleFile {0}ms", stopWatch.ElapsedMilliseconds);
                                stopWatch.Restart();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logs.Write(DateTime.Now + " Exception Google: " + ex.ToString());
                    }
                }
            }
        } catch (Exception ex) {
            Logs.DefaultLogger.DebugFormat("Exception {0}", ex.Message);
            throw ex;
        } finally {
            foreach (var file in PDFFiles) {
                File.Delete(file.Value);
            }
            Logs.DefaultLogger.DebugFormat("DeletedTemporaryFiles {0}ms", stopWatch.ElapsedMilliseconds);
            stopWatch.Restart();
            Response.End();
        }
    }

    protected void BHuawei_Click(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT * 1000;

        int nOds = -1;
        for (int i = 0; i < GResultados.Columns.Count; i++)
        {
            if (GResultados.Columns[i] is HyperLinkField)
            {
                nOds = i;
                break;
            }
        }
        if (nOds == -1)
        {
            LMensaje.Text = "No se encontro la columna con el número de ODS";
            return;
        }

        DataView resultados = (DataView)SResultados.Select(DataSourceSelectArguments.Empty);
        if (resultados.Table.Rows.Count == 0) {
            LMensaje.Text = "No se encontro ninguna ODS en la consulta";
            return;
        }
        List<string> odss = resultados.Table.AsEnumerable().Select(x => x[nOds].ToString()).Distinct().ToList();
        ViewState["odss"] = odss;
        GODS.DataSource = odss.Select(x=>new { ODS= x });
        GODS.DataBind();
        PM.Visible = false;
        PP.Visible = true;

        ScriptManager.RegisterStartupScript(US, typeof(String), "ns", "$(function() { $('#BNS').click(); });", true);
    }

    protected void BNS_Click(object sender, EventArgs e)
    {
        int? index = ViewState["currentIndex"] as int?;
        if (index == null)
            index = 0;
        if (index < GODS.Rows.Count)
        {
            List<string> odss = ViewState["odss"] as List<string>;
            if (odss==null)
                return;
            string ods = odss[index.Value];
            using (CConector conector = new CConector())
            {
                if (!ESB.InsertWebService(conector, ods, null, ESB.NombreWebService.HuaweiUpdate))
                {
                    LPercentaje.Text = conector.LastError;
                    return;
                }
            }
            index++;
            LPercentaje.Text= (index* 100 / GODS.Rows.Count).ToString() + "%";
            ViewState["currentIndex"] = index.Value;
            ScriptManager.RegisterStartupScript(US, typeof(String), "ns", "$('#p" + ods + " .fa').removeClass('fa-spinner fa-pulse').addClass('fa-check fa-green'); if($('#TT').val()) setTimeout(function() { $('#BNS').click();}, parseInt($('#TT').val())*1000);", true);
        }
    }

    protected void BC_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ODS/Planillas");
    }
}
