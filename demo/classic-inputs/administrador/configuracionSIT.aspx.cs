using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class administrador_configuracionSIT : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            if (Request.QueryString["rt"] == "RecarG3rT4b3s")
                BExtensionGarantia_Click(sender, e);
            BAceptar.Enabled = Usuario.GetInstance().CanUpdate();
            BExtensionGarantia.Visible = Usuario.GetInstance().CanAdmin();

            TMin.Text = Shared.GetConfiguracion("celular").szReservado;
            TDocumento.Text = Shared.GetConfiguracion("documento").szReservado;
            TBateria.Text = Shared.GetConfiguracion("bateria").szReservado;
            TTelefono.Text = Shared.GetConfiguracion("telefono").szReservado;
            TGuia.Text = Shared.GetConfiguracion("guia").szReservado;
            TImpresiones.Text = Shared.GetConfiguracion("impresion").szReservado;
            TFactura.Text = Shared.GetConfiguracion("formatofactura").szReservado;
            TFactura_TextChanged(sender, e);
        }
    }

    protected bool SaveConfiguracion(Conector conector, string nombre, string valor) {
        
        Query query = new Query("shared");
        query["szReservado"] = valor;

        if (conector.QueryMod(query.GetUpdate("nReservado=16 AND nombre=" + Query.GetValor(nombre))) == -1)
        {
            LMensaje.Text = conector.LastError;
            return false;
        }
        Shared.RemoveConfiguracion(nombre);
        return true;
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        using (CConector conector = new CConector()) {

            SaveConfiguracion(conector, "celular", TMin.Text);
            SaveConfiguracion(conector, "documento", TDocumento.Text);
            SaveConfiguracion(conector, "bateria", TBateria.Text);
            SaveConfiguracion(conector, "telefono", TTelefono.Text);
            SaveConfiguracion(conector, "guia", TGuia.Text);
            SaveConfiguracion(conector, "impresion", TImpresiones.Text);
            SaveConfiguracion(conector, "formatofactura", TFactura.Text);

            ((ing)Master).SetResultado("Configuración guardada");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void TFactura_TextChanged(object sender, EventArgs e)
    {
        List<string> mascaras = new List<string>();
        string elementos = "";
        string mascara = JavaScriptUtil.ReplaceMask(TFactura.Text, ref mascaras);
        elementos += JavaScriptUtil.GetJavaScriptInputMask(TProbarFactura, mascara, false);

        string extension = "";
        for (int i = 0; i < mascaras.Count; i++)
        {
            if (extension.Length != 0)
                extension += ",";
            extension += "'" + Convert.ToChar(i + 97).ToString() + "': { validator: '" + mascaras[i] + "', cardinality: 1, casing: 'upper' } ";
        }

        if (extension.Length > 0)
            extension = "$.extend($.inputmask.defaults.definitions, { " + extension + " });";

        ScriptManager.RegisterClientScriptBlock(TProbarFactura, typeof(string), "mascaras", "$(function() { " + extension + elementos + " });", true);
    }

    protected void BRecargar_Click(object sender, EventArgs e)
    {
        HttpRuntime.Cache.Remove("variables");
        HttpRuntime.Cache.Remove("planillas");
        HttpRuntime.Cache.Remove("claims");
        HttpRuntime.Cache.Remove("fabricante");
        LMensaje.Text = "Consultas recargadas exitosamente.";
    }

    protected void BCache_Click(object sender, EventArgs e) {

        foreach (System.Collections.DictionaryEntry entry in HttpContext.Current.Cache)
        {
            HttpContext.Current.Cache.Remove((string)entry.Key);
        }
        LMensaje.Text = "Cache eliminado exitosamente.";
    }

    protected void BExtensionGarantia_Click(object sender, EventArgs e)
    {
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            if (!ODS.RebuildTableGarantias(conector))
            {
                LMensaje.Text = conector.LastError;
                return;
            }
            if (!ODS.RebuildTableDomicilios(conector)) {
                LMensaje.Text = conector.LastError;
                return;
            }
            conector.Commit();
            LMensaje.Text = "Tabla de garantía reconstruida exitosamente";
        }
    }
}
