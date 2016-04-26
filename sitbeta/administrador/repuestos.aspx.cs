using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class administrador_repuestos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            
            BAceptar.Enabled = Usuario.GetInstance().CanInsert();
            GRepuestos.Columns[1].Visible = Usuario.GetInstance().CanDelete();

            List<Shared> marcas= Shared.Get(Shared.Tipos.Marcas);
            List<Shared> modelos = Shared.Get(Shared.Tipos.Modelos).Where(x=>x.Id==Request.QueryString["m"]).ToList();
            Shared modelo = null;

            if (modelos.Count > 0) 
                modelo= modelos[0];

            foreach (Shared marca in marcas) {
                
                TreeNode tmarca = new TreeNode(marca.Nombre, marca.Id);
                tmarca.NavigateUrl = Request.Url.AbsolutePath + "?m=" + marca.Id;
                tmarca.PopulateOnDemand = true;
                tmarca.Collapse();

                if (marca.Id == Request.QueryString["m"] || (modelo!=null && modelo.parametro1.ToString()==marca.Id))
                {
                    SModelos.SelectParameters["marca"].DefaultValue =
                    SRepuestoC.SelectParameters["marca"].DefaultValue = marca.Id;
                    ViewState["marca"] = marca.Id;
                    tmarca.Select();
                    tmarca.Expand();
                }
                TrModelos.Nodes.Add(tmarca);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["it"])) {

                string item = Request.QueryString["it"];
                if (SelectItem(item))
                {
                    for (int i = 0; i < GRepuestos.Rows.Count; i++)
                    {
                        if (GRepuestos.DataKeys[i].Values["id"].ToString() == item)
                        {
                            GRepuestos.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            PRepuesto.Visible = TrModelos.SelectedValue.Length != 0;
        }
        if (ViewState["marca"] != null)
        {
            SModelos.SelectParameters["marca"].DefaultValue = ViewState["marca"].ToString();
            SRepuestoC.SelectParameters["marca"].DefaultValue = ViewState["marca"].ToString();
        }
        if (ViewState["modelos"] != null)
            SCodigoCCT.SelectParameters["modelos"].DefaultValue = ViewState["modelos"].ToString();
        if (ViewState["id"] != null)
            SCodigoCCT.SelectParameters["item"].DefaultValue = ViewState["id"].ToString();
    }

    protected void PopulateNode(Object sender, TreeNodeEventArgs e)
    {
        List<Shared> modelos = Shared.Get(Shared.Tipos.Modelos).Where(x => x.parametro1.ToString() == e.Node.Value).ToList();
        foreach (Shared modelo in modelos)
        {
            TreeNode tmodelo = new TreeNode(modelo.Nombre, modelo.Id);
            tmodelo.NavigateUrl = Request.Url.AbsolutePath + "?m=" + modelo.Id;
            if(Request.QueryString["m"]==modelo.Id)
                tmodelo.Select();
            e.Node.ChildNodes.Add(tmodelo);
        }
    }

    public bool SelectItem(string id) {

        using (CConector conector = new CConector())
        {
            Query query = new Query("items");

            query += "id";
            query += "nombre";
            query += "codigo";
            query += "descripcion";
            query += "valor";
            query += "ubicacion";
            query += "szReservado";
            query += "referencia";
            query += "costo";
            query += "grupo";
            query += "omitirinventario";
            query += "idUNOE";

            MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
            if (reader != null && reader.Read())
            {
                ViewState["id"] =
                    SCodigoCCT.SelectParameters["item"].DefaultValue = reader["id"].ToString();
                TNombre.Text = reader["nombre"].ToString();
                TCodigo.Text = reader["codigo"].ToString();
                TDescripcion.Text = reader["descripcion"].ToString();
                TValor.Text = reader["valor"].ToString();
                TUbicacion.Text = reader["ubicacion"].ToString();
                DGrupo.SelectedValue = reader["grupo"].ToString();
                CInventario.Checked = reader["omitirinventario"].ToString() != "1";
                TIdUNOE.Text = reader["idUNOE"].ToString();
                LModelos.SelectedIndex = -1;
                ViewState["modelos"] =
                    SCodigoCCT.SelectParameters["modelos"].DefaultValue =
                    reader["szReservado"].ToString();
                LModelos.DataBind();
                foreach (string modelo in reader["szReservado"].ToString().Split(','))
                {
                    ListItem item = LModelos.Items.FindByValue(modelo);
                    if (item != null)
                        item.Selected = true;
                }
                LRepuestos.SelectedIndex = -1;
                LRepuestos.DataBind();
                foreach (string repuesto in reader["referencia"].ToString().Split(','))
                {

                    ListItem item = LRepuestos.Items.FindByValue(repuesto);
                    if (item != null)
                        item.Selected = true;
                }
                COculto.Checked = reader["costo"].ToString() == "1";
                ((ing)Master).SetModificacion(ViewState["id"].ToString());
                BAceptar.Enabled = Usuario.GetInstance().CanUpdate();
                return true;
            }
            return false;
        }
    }

    protected void GRepuestos_SelectedIndexChanged(object sender, EventArgs e)
    {
        SelectItem(GRepuestos.DataKeys[GRepuestos.SelectedIndex].Value.ToString());
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        string id = (string)ViewState["id"];
        using (CConector conector = new CConector())
        {
            string existe = string.Format("SELECT id FROM items WHERE szReservado!=-1 AND nombre={0}", Query.GetValor(TNombre.Text));
            if (!string.IsNullOrEmpty(id)) 
                existe += " AND id!=" + Query.GetValor(id);
            existe = conector.QueryString(existe);
            if (existe.Length != 0) {
                LMensaje.Text = "El repuesto '" + TNombre.Text + "' ya existe.";
                return;
            }

            if (TCodigo.Text.Length > 0)
            {
                existe = string.Format("SELECT id FROM items WHERE szReservado!=-1 AND codigo={0}", Query.GetValor(TCodigo.Text));
                if (!string.IsNullOrEmpty(id))
                    existe += " AND id!=" + Query.GetValor(id);
                existe = conector.QueryString(existe);
                if (existe.Length != 0)
                {
                    LMensaje.Text = "El repuesto con código '" + TCodigo.Text + "' ya existe.";
                    return;
                }
            }

            conector.StartTransaction();

            Query query = new Query("items");

            query["nombre"]=TNombre.Text;
            query["codigo"]=TCodigo.Text;
            query["descripcion"]=TDescripcion.Text;
            query["valor"] = TValor.Text.Length == 0 ? "0" : TValor.Text.Replace("$", "").Replace(",", "");
            query["ubicacion"]=TUbicacion.Text;
            query["costo"]= COculto.Checked ? "1" : "";
            query["omitirinventario"] = CInventario.Checked ? "" : "1";
            query["grupo"] = DGrupo.SelectedValue;
            query["idUNOE"] = TIdUNOE.Text;
            string modelos="";
            foreach(ListItem item in LModelos.Items) {
                if(item.Selected) {
                    if(modelos.Length>0)
                        modelos+=",";
                    modelos+=item.Value;
                }
            }
            query["szReservado"]=modelos;
            string compatibles="";
            foreach(ListItem item in LRepuestos.Items) {
                if(item.Selected) {
                    if(compatibles.Length>0)
                        compatibles+=",";
                    compatibles+=item.Value;
                }
            }
            query["referencia"] = compatibles;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ViewState["marca"].ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            } else {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(id) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("codigocct");
            
            query["item"] = id;

            if (conector.QueryMod(query.GetDelete("item=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            foreach (GridViewRow row in GCodigoCCT.Rows) {
                TextBox text=(TextBox) row.FindControl("c");
                if (text.Text.Length != 0) {
                    query["modelo"]= GCodigoCCT.DataKeys[row.RowIndex].Value.ToString();
                    query["codigo"]=text.Text;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }

            conector.Commit();
            Repuesto.Remove(id);
            ((ing)Master).SetResultado(TNombre.Text + " Editado.", Request.Url.ToString());
        }
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?m=" + Request.QueryString["m"]);
    }
}
