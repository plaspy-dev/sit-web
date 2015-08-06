using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.Text.RegularExpressions;
using System.Text;
using SDG.Web.UI.WebControls;

public partial class sit_claims : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT*2;
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        if (!IsPostBack) {
            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            TCorte.Text = DateTime.Now.AddDays(-7).ToShortDateString();
            BNuevo.Enabled = usuario.CanInsert();
            ((ing)Master).SetPrintFilePost("claims.html");
            ScriptManager.RegisterClientScriptBlock(PTotal, typeof(string), "print", "$(function() { $('.m_save,.m_print').hide(); });", true);

            DMarca.DataSource = Consulta.GetClaims();
            DMarca.DataBind();

            if (!string.IsNullOrEmpty(Request.QueryString["m"])) {

                foreach (ListItem item in DMarca.Items) {
                    if (item.Text == Request.QueryString["m"]) {
                        item.Selected = true;
                        DMarca_SelectedIndexChanged(sender, e);
                        break;
                    }
                }
                if (!string.IsNullOrEmpty(Request.QueryString["c"]))
                {
                    GClaims.DataBind();
                    int columna = GClaims.GetGridColumnIndex("Claim");
                    foreach (GridViewRow item in GClaims.Rows) {
                        if (item.Cells[columna].Text == Request.QueryString["c"]) {
                            GClaims.SelectedIndex= item.RowIndex;
                            GClaims_SelectedIndexChanged(sender, e);
                            if (Request.QueryString["v"] == "1")
                                BVer_Click(sender, e);
                            break;
                        }
                    }
                }
            }
        }
        if (ViewState["consulta"] != null)
        {
            List<Consulta> consultas = Consulta.GetClaims().Where(x => x.Id == ViewState["consulta"].ToString()).ToList();
            if (consultas.Count == 0)
                return;
            Consulta consulta = consultas[0];
            SResultados.SelectCommand = consulta.FinalQuery;
            if (ViewState["nuevo"] == null)
            {
                SResultados.SelectCommand += " claim=CONCAT(TRIM(@marca),'?',@claim)";
            } else {
                SResultados.SelectCommand += GetCondiciones(consulta);
            }
        }
    }

    protected void DMarca_SelectedIndexChanged(object sender, EventArgs e)
    {
        GResultados.Visible = 
        BVer.Visible = false;
        TNuevo.Visible = 
        GClaims.Visible = true;
        GClaims.SelectedIndex = -1;
        LTotal.Text = "";
        if (IsPostBack || string.IsNullOrEmpty(Request.QueryString["v"]))
            ScriptManager.RegisterClientScriptBlock(PTotal, typeof(string), "printe", "$(function() { $('.m_save,.m_print').hide(); });", true);
    }

    protected void GClaims_SelectedIndexChanged(object sender, EventArgs e)
    {
        BVer.Visible = true;
        GResultados.Visible = false;
        LTotal.Text = "";
        if (IsPostBack || string.IsNullOrEmpty(Request.QueryString["v"]))
            ScriptManager.RegisterClientScriptBlock(PTotal, typeof(string), "printe", "$(function() { $('.m_save,.m_print').hide(); });", true);
    }

    protected void BVer_Click(object sender, EventArgs e)
    {
        List<Consulta> consultas = Consulta.GetClaims().Where(x => x.Nombre == DMarca.SelectedItem.Text).ToList();
        if (consultas.Count == 0)
        {
            LMensaje.Text = "No se encontre consulta asociada a esta marca";
            return;
        }
        Consulta consulta = consultas[0];

        Title = consulta.Nombre;

        GResultados.Columns.Clear();

        for (int i = 0; i < consulta.Columnas.Count; i++)
        {
            Regex reg = new Regex("[^a-zA-Z0-9]");
            if (consulta.Columnas[i].Valor == "$ods.numero") // es el numero de la ODS
            {
                HyperLinkField field = new HyperLinkField();
                field.SortExpression =
                    field.DataTextField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");    
                field.HeaderText = consulta.Columnas[i].Titulo;
                field.DataNavigateUrlFormatString = "~/ODS/Ingreso?ods={0}";
                field.DataNavigateUrlFields = new string[] { field.DataTextField };
                field.Target = "_blank";
                field.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                GResultados.Columns.Add(field);
            }
            else
            { // es otro campo cualquiera
                BoundField bound = new BoundField();
                bound.SortExpression =
                    bound.DataField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");    
                bound.HeaderText = consulta.Columnas[i].Titulo;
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

        ViewState["consulta"] = consulta.Id;
        ViewState["nuevo"] = null;
        SResultados.SelectCommand = consulta.FinalQuery;

        if (sender == BNuevo)
        {
            ViewState["nuevo"] = 1;
            SResultados.SelectCommand += GetCondiciones(consulta);
        } else {
            SResultados.SelectCommand += " claim=CONCAT(TRIM(@marca),'?',@claim)";
            SResultados.SelectCommand = new TablasH().BuildFullQuery(SResultados.SelectCommand);
        }

        GResultados.Visible = true;

        if (GridUtils.GetRowsCount(GResultados, LTotal) > 0)
        {
            ScriptManager.RegisterClientScriptBlock(PTotal, typeof(string), "printe", "$(function() { $('.m_save,.m_print').show(); });", true);
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(PTotal, typeof(string), "printe", "$(function() { $('.m_save,.m_print').hide(); });", true);
        }
    }

    public static string GetCondiciones(Consulta consulta) {
        string condiciones = "";

        condiciones += " fechas.reparacion IS NOT NULL ";
        condiciones += " AND ods.claim IS NULL AND DATE(fechas.reparacion)<=STR_TO_DATE(@corte,'%d/%m/%Y') ";

        string estados = "";
        List<Shared> shared = Shared.Get(Shared.Tipos.EstadoFinal);
        foreach (string estadofinal in consulta.Atributos["estadofinal"].Split(','))
        {
            List<Shared> info = shared.Where(x => x.Nombre == estadofinal).ToList();
            if (info.Count != 0)
            {
                if (estados.Length > 0)
                    estados += ",";
                estados += info[0].Id;
            }
        }

        if (estados.Length > 0)
            condiciones += string.Format(" AND SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN ({0}) ", estados);

        shared = Shared.Get(Shared.Tipos.Marcas);
        string condicionmarcas = "0";
        foreach (string marca in consulta.Atributos["marcas"].Split(','))
        {
            List<Shared> info = shared.Where(x => x.Nombre == marca).ToList();
            if (info.Count != 0)
                condicionmarcas += "," + info[0].Id;
            // condiciones += string.Format(" AND (telefono.modelo={0} OR shared.parametro1={0}) ", info[0].Id);
        }
        if(condicionmarcas.Length>0)
            condiciones += string.Format(" AND shared.parametro1 IN ({0}) ", condicionmarcas);
        return condiciones;
    }

    protected void BNuevo_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (TNombre.Text.Length != 0) {

            using (CConector conector = new CConector()) {

                string claim= conector.QueryString("SELECT numero FROM ods WHERE claim=CONCAT({0},'?',{1}) LIMIT 1", Query.GetValor(DMarca.SelectedItem.Text.Trim())
                    , Query.GetValor(TNombre.Text.Trim()));
                if(string.IsNullOrEmpty(claim)) {
                    claim= conector.QueryString("SELECT numero FROM ods1 WHERE claim=CONCAT({0},'?',{1}) LIMIT 1", Query.GetValor(DMarca.SelectedItem.Text.Trim())
                    , Query.GetValor(TNombre.Text.Trim()));
                }
                if(!string.IsNullOrEmpty(claim)) {
                    LMensaje.Text="El claim " + TNombre.Text + " Ya existe, por favor intente con otro nombre.";
                    return;
                }

                List<Consulta> consultas = Consulta.GetClaims().Where(x => x.Nombre == DMarca.SelectedItem.Text).ToList();
                if (consultas.Count == 0)
                {
                    LMensaje.Text = "No se encontre consulta asociada a esta marca";
                    return;
                }
                Consulta consulta = consultas[0];
                conector.StartTransaction();

                string query = string.Format("UPDATE ods " 
                    + " LEFT JOIN telefono ON (telefono.id=ods.numero)"
                    + " LEFT JOIN fechas ON (fechas.id=ods.numero)"
                    + " LEFT JOIN shared ON (shared.id=telefono.modelo)"
                    + " LEFT JOIN descripcion ON (descripcion.id=ods.numero)"
                    + " SET ods.claim=CONCAT({0},'?',{1}) " 
                    + " WHERE {2}"
                    , Query.GetValor(DMarca.SelectedItem.Text.Trim())
                    , Query.GetValor(TNombre.Text.Trim())
                    , GetCondiciones(consulta).Replace("@corte",Query.GetValor(TCorte.Text)));

                if (conector.QueryMod(query) == -1) {
                    GResultados.Visible = false;
                    LMensaje.Text = conector.LastError;
                    return;
                }
                // aqui actualizamos el claim actual

                Query queryt = new Query("claims");
                queryt["nombre"] = TNombre.Text.Trim();
                queryt["marca"] = DMarca.SelectedItem.Text.Trim();
                queryt["fecha"] = "SYSDATE()";
                queryt["usuario"] = CUsuario.GetInstance().Id;
                queryt.AddCampo("cantidad", string.Format("(SELECT COUNT(*) FROM ods WHERE claim=CONCAT({0},'?',{1}))", Query.GetValor(DMarca.SelectedItem.Text.Trim()), Query.GetValor(TNombre.Text.Trim())), false);

                if (conector.QueryMod(queryt.GetInsert(true)) == -1) {
                    GResultados.Visible = false;
                    LMensaje.Text = conector.LastError;
                    return;
                }

                conector.Commit();
                ((ing)Master).SetResultado("Claim " + TNombre.Text + " creado con exito.", Request.Url.AbsolutePath + "?c=" + TNombre.Text + "&m=" + DMarca.SelectedValue + "&v=1");
                return;
            }
        }
        BVer.Visible = false;
        BVer_Click(sender, e);
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
    }
}
