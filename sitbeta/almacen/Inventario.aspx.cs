using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using Newtonsoft.Json;

public partial class almacen_Inventario : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        SCAC.SelectCommand = SCAC.SelectCommand.Replace("@cacs", usuario["cac"]);
        if (usuario.CanUpdate())
            SCAC.SelectParameters["all"].DefaultValue = "1";

        if (IsPostBack) {
            if ((string)ViewState["cac"] != DCAC.SelectedValue)
                UpdateBodegas();
        }
        string cacUNOE = GetCACS();
        SResultados.SelectCommand = SResultados.SelectCommand
            .Replace("@cacq", DCAC.SelectedValue == "0" ? "0" : "-1")
            .Replace("@cac", cacUNOE)
            ;
        SSeriales.SelectCommand = SSeriales.SelectCommand
            .Replace("@cacq", DCAC.SelectedValue == "0" ? "0" : "-1")
            .Replace("@cac", cacUNOE)
            ;

        if (!IsPostBack) {
            if (!usuario.CanUpdate())
                DCAC.Items.RemoveAt(0); // Eliminamos a todos de la lista
            BActualizar_Click(sender, e);
        }
    }

    public string GetCACS() {

        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            DCAC.DataBind();
            Utilidades.SelectInDropDown(DCAC, usuario.GetCaCPrincipal());
            UpdateBodegas();
        }

        ViewState["cac"]= DCAC.SelectedValue;
        if (DCAC.SelectedValue == "0")
            return "'0'";


        List<BodegaUNOE> bodegas = new List<BodegaUNOE>();
        if (DCAC.SelectedValue == "-1")
        {
            foreach (Shared info in Shared.Get(Shared.Tipos.BodegasTelefonosZonaFranca))
            {
                bodegas.Add(new BodegaUNOE() { Id = info.Extra, Nombre = info.Nombre });
            }
        }
        else
        {
            Shared cac = Shared.Get(DCAC.SelectedValue);
            bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(cac.szParametro4);
        }


        if (bodegas == null || bodegas.Count == 0)
            return "'-1'";
        if (DBodega.SelectedValue == "")
            return string.Join(",", bodegas.Select(n => "'" + n.Id + "'").ToList());
        else return "'" + DBodega.SelectedValue + "'";
    }

    protected void BActualizar_Click(object sender, EventArgs e)
    {
        GResultados.SelectedIndex = -1;
        GResultados.DataBind();
        BOcultar.Visible= 
        GSeriales.Visible = false;
        ((ing)Master).SetPrintFilePost(GResultados.Rows.Count>0 ? "~/almacen/inventario.html" : null);
    }

    protected string GetItemName(object itemid, object tipo) {

        string nombre;
        switch (((string)tipo).Trim())
        {
            case "INVRLOTE":
            case "INVR1435": // repuesto
                nombre = Repuesto.GetUNOE((string)itemid).Nombre;
                return string.IsNullOrEmpty(nombre) ? (string)itemid : nombre;
            case "INVS1435": // telefono
                nombre = Shared.GetModeloUNOE((string)itemid).Nombre;
                return string.IsNullOrEmpty(nombre) ? (string)itemid : nombre;
        }
        return itemid.ToString();
    }

    protected string GetItemDescription(object itemid, object tipo)
    {
        string nombre;
        switch (((string)tipo).Trim())
        {
            case "INVRLOTE":
            case "INVR1435": // repuesto
                nombre = Repuesto.GetUNOE((string)itemid).Descripcion;
                return string.IsNullOrEmpty(nombre) ? null : nombre.Split(';')[0];
            case "INVS1435": // telefono
                nombre = Shared.GetModeloUNOE((string)itemid).Descripcion;
                return string.IsNullOrEmpty(nombre) ? null : nombre.Split(';')[0];
        }
        return tipo.ToString();
    }

    protected string GetItemType(object tipo)
    {
        ListItem item= DTipo.Items.FindByValue(((string)tipo).Trim());
        return item==null ? null : item.Text;
    }

    protected void UpdateBodegas() {
        DBodega.Items.Clear();
        DBodega.Items.Add(new ListItem("(Todas)", ""));

        List<BodegaUNOE> bodegas = new List<BodegaUNOE>();
        if (DCAC.SelectedValue == "-1") {

            foreach (Shared info in Shared.Get(Shared.Tipos.BodegasTelefonosZonaFranca)) {
                bodegas.Add(new BodegaUNOE() { Id = info.Extra, Nombre= info.Nombre });
            }
        } else {
            Shared cac = Shared.Get(DCAC.SelectedValue);

            if (string.IsNullOrEmpty(cac.szParametro4))
                return;

            bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(cac.szParametro4);
        }
        if (bodegas == null || bodegas.Count == 0)
            return;

        foreach (BodegaUNOE bodega in bodegas)
        {
            DBodega.Items.Add(new ListItem(bodega.Nombre, bodega.Id));
        }
    }

    protected void DCAC_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        SDG.Componentes.PrintEventArgs print = (SDG.Componentes.PrintEventArgs)e;
        GResultados.AllowPaging = false;
        GResultados.DataBind();
        GResultados.DataSourceID = "";
    }


    protected void GResultados_SelectedIndexChanged(object sender, EventArgs e)
    {
        GSeriales.Visible =
        BOcultar.Visible = true;
    }

    protected void BOcultar_Click(object sender, EventArgs e)
    {
        GResultados.SelectedIndex = -1;
        GSeriales.Visible=
        BOcultar.Visible = false;
    }
}