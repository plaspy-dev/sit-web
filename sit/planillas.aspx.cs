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

public partial class sit_planillas : System.Web.UI.Page
{
    [Flags]
    public enum Enabled { 
        CAMPO_CAC=1,
        CAMPO_FECHAINICIAL=2,
        CAMPO_GUIA=4,
        CAMPO_FECHAFINAL=8,
        CAMPO_DIGITADOR=16,
        CAMPO_CAC_NO_OBLIGATORIO=32,
        CAMPO_MARCA=64,
        CAMPO_REGIONALES=128,
        CAC_OBLIGATORIO=256
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        if (!IsPostBack) {

            TInicio.Text = Query.GetFromMySQLDate(DateTime.Now.AddHours(-8), true);
            TFin.Text = Query.GetFromMySQLDate(DateTime.Now, true);

            DConsulta.DataSource = Usuario.GetInstance().CanAdmin() ? Consulta.GetConsultas().OrderBy(x => x.Nombre).ToList() : Consulta.GetConsultas(Usuario.GetInstance().GetPermisos()).OrderBy(x => x.Nombre).ToList();
            DConsulta.DataBind();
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
            SResultados.SelectCommand = consulta.FinalQuery;
            LMensaje.Text = consulta.FinalQuery;
            SResultados.SelectParameters["usuario"].DefaultValue = Usuario.GetInstance().GetID();
        }
        // los valores de los cacs
        if (ViewState["cacs"] != null)
            ClientScript.RegisterClientScriptBlock(typeof(string), "cacs", ViewState["cacs"].ToString(), true);
    }

    public void ChangeValidators() {

        string[] parametros = DConsulta.SelectedValue.Split(',');
        // parametros[0] // id consulta
        Enabled enabled= (Enabled)Convert.ToInt32(parametros[1]);
        RInicio.Enabled = (enabled & Enabled.CAMPO_FECHAINICIAL) == Enabled.CAMPO_FECHAINICIAL;
        RFin.Enabled = (enabled & Enabled.CAMPO_FECHAFINAL) == Enabled.CAMPO_FECHAFINAL;
        RGuia.Enabled = (enabled & Enabled.CAMPO_GUIA) == Enabled.CAMPO_GUIA;
        RDigitador.Enabled = (enabled & Enabled.CAMPO_DIGITADOR) == Enabled.CAMPO_DIGITADOR;
        RCAC.Enabled = (enabled & Enabled.CAMPO_CAC) == Enabled.CAMPO_CAC;
        RMarca.Enabled = (enabled & Enabled.CAMPO_MARCA) == Enabled.CAMPO_MARCA;
        /*.Enabled = (enabled & Enabled.) == Enabled.;
        .Enabled = (enabled & Enabled.) == Enabled.;*/
    }

    protected void BRealizar_Click(object sender, EventArgs e)
    {
        ChangeValidators();
        Validate();
        if (!IsValid)
            return;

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
                HyperLinkField field = new HyperLinkField();
                field.SortExpression =
                    field.DataTextField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");
                field.HeaderText = consulta.Columnas[i].Titulo;
                field.DataNavigateUrlFormatString = "~/sit/ingreso.aspx?ods={0}";
                field.DataNavigateUrlFields = new string[] { field.DataTextField };
                field.Target = "_blank";
                field.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                GResultados.Columns.Add(field);
            } else { // es otro campo cualquiera
                BoundField bound = new BoundField();
                bound.SortExpression =
                    bound.DataField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");
                bound.HeaderText = consulta.Columnas[i].Titulo;
                if (!string.IsNullOrEmpty(consulta.Columnas[i].CssClass))
                    bound.HeaderStyle.CssClass = consulta.Columnas[i].CssClass;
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
                }
                GResultados.Columns.Add(bound);
            }
        }

        // Logs.WriteLog(consulta.FinalQuery);
        ViewState["consulta"] = consulta.Id;
        SResultados.SelectCommand = consulta.FinalQuery;
        GResultados.Visible = true;
        // GResultados.DataBind();
        if (GridUtils.GetRowsCount(GResultados, LTotal) > 0)
        {
            ((ing)Master).SetPrintFile("planillas.html", true);
        } else {
            ((ing)Master).SetPrintFile("");
        }
    }

    protected string GetAtributo(Consulta consulta, string atributo) {
        try { return consulta.Atributos[atributo].Replace("\\r\\n", "<br/>"); } catch { }
        return "";
    }
    protected void OnImprimir(object sender, EventArgs e)
    {
        LMarca.Text = LMarca.Text + ": ";
        LCAC.Text = LCAC.Text + ": ";
        LGuia.Text = LGuia.Text + ": ";
        LDigitador.Text = LDigitador.Text + ": ";
        PrintEventArgs print = (PrintEventArgs)e;

        string[] parametros = DConsulta.SelectedValue.Split(',');
        List<Consulta> consultas = Consulta.GetConsultas().Where(x => x.Id == parametros[0]).ToList();
        if (consultas.Count == 0)
            return;
        Consulta consulta = consultas[0];
        // parametros[0] // id consulta
        Enabled enabled = (Enabled)Convert.ToInt32(parametros[1]);
        TInicio.Visible = (enabled & Enabled.CAMPO_FECHAINICIAL) == Enabled.CAMPO_FECHAINICIAL;
        TFin.Visible = (enabled & Enabled.CAMPO_FECHAFINAL) == Enabled.CAMPO_FECHAFINAL;
        LGuia.Visible= TGuia.Visible= (enabled & Enabled.CAMPO_GUIA) == Enabled.CAMPO_GUIA;
        LDigitador.Visible= DDigitador.Visible = (enabled & Enabled.CAMPO_DIGITADOR) == Enabled.CAMPO_DIGITADOR;
        LCAC.Visible = DCAC.Visible = (enabled & Enabled.CAMPO_CAC) == Enabled.CAMPO_CAC;
        LMarca.Visible= DMarca.Visible = (enabled & Enabled.CAMPO_MARCA) == Enabled.CAMPO_MARCA;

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
                                .Replace("$szResumen$", GetAtributo(consulta, "final")
                                                        .Replace("%0", tabla.Rows.Count.ToString())
                                                        )
                                ;

        for (int i = 0; i < GResultados.Columns.Count; i++)
        {
            if (print.Contenido.Contains(string.Format("SUM({0})", i)))
            {
                double valor= 0;
                foreach (GridViewRow row in GResultados.Rows) {
                    try
                    {
                        valor += Convert.ToDouble(row.Cells[i].Text);
                    } catch { }
                }
                print.Contenido = print.Contenido.Replace(string.Format("SUM({0})", i), string.Format("{0:N0}",valor));
            }
        }
    }
}
