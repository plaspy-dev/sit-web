using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Data;
using Newtonsoft.Json;
using System.Drawing;

public partial class almacen_ods : System.Web.UI.Page
{
    public CConectorMS conectorms = new CConectorMS();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            BAceptar.Enabled = usuario.CanInsert();
            GRepuestos.Columns[3].Visible = usuario.CanDelete();
            TODS.Focus();

            if (string.IsNullOrEmpty(Request.QueryString["ods"]))
                return;

            TODS.Text = Request.QueryString["ods"];
            string tipoSalida = "RG";
            SRepuestos.SelectParameters["cacuser"].DefaultValue = usuario.CanAdmin() ? "0" : usuario.GetCaCPrincipal();

            using (CConector conector = new CConector()) {

                string cacId = null;
                string tecnicoCAC = null;
                Query query = new Query("ods");
                
                query += "datos";
                query += "samsungTicket";

                MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read()) {
                    if ((Convert.ToInt32(reader["datos"]) & 1) == 1) // Fuera de garantia.
                        tipoSalida = "RV";
                    LTicket.Text = reader["samsungTicket"].ToString();
                    LTicketN.Visible = LTicket.Text.Length > 0;
                }

                query = new Query("telefono");

                query += "modelo";

                reader= conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    Shared modelo = Shared.Get(reader["modelo"].ToString());
                    Shared marca = Shared.Get(modelo.parametro1.ToString());
                    LTelefono.Text = marca.Nombre + " - " + modelo.Nombre;
                } else {
                    LODS.Text = "No se encontro la ODS " + TODS.Text;
                    return;
                }
                query = new Query("empleados");

                query += "tecnico";
                query += "sucursal";

                reader= conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read()) {
                    LTecnico.Text = CUsuario.GetNombre(reader["tecnico"].ToString());
                    cacId = reader["sucursal"].ToString();
                    tecnicoCAC = CUsuario.GetIdCACsUsuario(reader["tecnico"].ToString());
                }

                query = new Query("fechas");

                query += "reparacion";
                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    ViewState["reparacion"] = reader["reparacion"].ToString();
                }

                query = new Query("descripcion");

                query += "PropiedadesEx";
                query += "estado";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read()) {
                    Shared estado = null;
                    string[] estadof = reader["PropiedadesEx"].ToString().Split('?');
                    if (estadof.Length > 0 && estadof[0].Length > 0) {
                        estado = Shared.Get(estadof[0]);
                        ViewState["estadof"] = 1;
                        if(estado.Id== "689" || estado.Id== "690" || estado.Id=="4940" || estado.Id== "5422") // Solucionado en Garantia,Cambio de Servicio,Facturado,No Reproduce Falla
                            tipoSalida = "RG";
                        else tipoSalida = "RV";
                        // BAceptar.Enabled = usuario.CanAdmin();
                    } else {
                        estado = Shared.Get(reader["estado"].ToString());
                        if (estado.Id == "4296") // presupuesto
                            tipoSalida = "RV";
                    }
                    if(estado!=null && !string.IsNullOrEmpty(estado.Id))
                        LEstado.Text = estado.Nombre;
                }

                if (conector.QueryString("SELECT 1 FROM estado_ods WHERE estado_ods.ods={0} AND estado_ods.estado=4296", Query.GetValor(TODS.Text)) == "1") { // alguna vez ha sido un presupuesto
                    tipoSalida = "RV";
                }

                ViewState["TipoSalida"] = tipoSalida;
                PD.Visible = true;

                LODS.Text = EstadoODS.GetCurrentCaC(conector, TODS.Text, ref cacId);
                ViewState["CurrentCAC"] = cacId;
                LODS.ForeColor = Color.Black;
                LODS.Style["position"] = "absolute";
                LODS.Style["margin-top"] = "-0.8em";

                if (BAceptar.Enabled && !usuario.CanUpdate()) {
                    BAceptar.Enabled = (usuario.GetCaCPrincipal() == cacId || usuario["cac"].Split(',').Contains(cacId));
                    if (BAceptar.Enabled) { // Verificamos que el tecnico pertenesca al CAC.
                        BAceptar.Enabled = !string.IsNullOrEmpty(tecnicoCAC) && tecnicoCAC.Split(',').Contains(cacId);
                        if (!BAceptar.Enabled)
                            LODS.Text = "Técnico no pertenece al CAC";
                    }
                }

                ((ing)Master).SetParametros("?ods=" + TODS.Text);
                ((ing)Master).SetModificacion(TODS.Text);
                ViewState["ods"] = TODS.Text;
                TCheck.Focus();
            }
        }
    }

    protected int GetDisponibleItem(object repuestoId)
    {
        return UnoE.GetCantidad(conectorms, (string)ViewState["CurrentCAC"], repuestoId.ToString());
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected static void AddEntrada(Dictionary<string, List<RepuestoUNOE>> entradas, Shared cacentragadopor, string unoetransaccion, string solicitudid, string idRepuestoUNOE, SolicitudUNOE.TipoEntrada entrada) {

        if (!string.IsNullOrEmpty(cacentragadopor.szParametro4) && !string.IsNullOrEmpty(idRepuestoUNOE) && !string.IsNullOrEmpty(unoetransaccion))
        {
            string key = string.Format("{0}_{1}", cacentragadopor.Id, (int)entrada);
            if (!entradas.ContainsKey(key))
                entradas[key] = new List<RepuestoUNOE>();
            entradas[key].Add(new RepuestoUNOE(solicitudid, idRepuestoUNOE));
        }
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            string ods = (string)ViewState["ods"];
            List<string> entregadopor = new List<string>();
            List<RepuestoUNOE> salidas = new List<RepuestoUNOE>();
            Dictionary<string, List<RepuestoUNOE>> entradas = new Dictionary<string, List<RepuestoUNOE>>();
            Shared cacusuario = Shared.Get(usuario.GetCaCPrincipal());

            for (int i = 0; i < GRepuestos.Rows.Count; i++)
            {
                Query query = new Query("solicitud_items");

                string id = GRepuestos.DataKeys[i].Values["id"].ToString();
                string repuestoId = GRepuestos.DataKeys[i].Values["repuesto"].ToString();
                // string key = GRepuestos.DataKeys[i].Values["r"].ToString();

                CheckBox check = (CheckBox)GRepuestos.Rows[i].FindControl("C");
                CheckBox checkLegalizacion = (CheckBox)GRepuestos.Rows[i].FindControl("L");
                DropDownList drop = (DropDownList)GRepuestos.Rows[i].FindControl("D");

                bool update = false;
                bool copy = false;
                Repuesto repuesto= Repuesto.Get(repuestoId);

                entregadopor.Add(GRepuestos.DataKeys[i].Values["entregadopor"].ToString());
                Shared cacentragadopor = Shared.Get(CUsuario.GetIdCACPrincipalUsuario(GRepuestos.DataKeys[i].Values["entregadopor"].ToString()));
                string unoetransaccion = (string)GRepuestos.DataKeys[i].Values["unoe"].ToString();
                /*query["genkey"]= key;
                if (!string.IsNullOrEmpty(conector.QueryString("SELECT 1 FROM solicitud_items WHERE id={0} AND genkey={1}", Query.GetValor(id), Query.GetValor(key)))) // ya existe
                    continue;*/

                if (check.Checked && string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["entrega"].ToString())) // fue entregado
                {
                    query["entregadopor"] = usuario.Id;
                    query["almacen"] = usuario.GetCaCPrincipal();
                    query["entrega"] = "SYSDATE()";
                    update = true;

                    // verificamos que el CAC tenga almacenes en UNOE
                    if (!string.IsNullOrEmpty(cacusuario.szParametro4) && !string.IsNullOrEmpty(repuesto.IdUnoE))
                        salidas.Add(new RepuestoUNOE(id, repuesto.IdUnoE));

                } else if (!check.Checked && !string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["entrega"].ToString())) { // fue devuelto
                    query["entregadopor"] = "";
                    query["entrega"] = "";
                    query["almacen"] = "";
                    update = true;

                    AddEntrada(entradas, cacentragadopor, unoetransaccion, id, repuesto.IdUnoE, SolicitudUNOE.TipoEntrada.Ninguna);
                }
                if (drop.SelectedValue != GRepuestos.DataKeys[i].Values["motivodevolucion"].ToString()) { // fue devuelto
                    query["motivodevolucion"] = drop.SelectedValue;
                    query["devuelto"] = string.IsNullOrEmpty(drop.SelectedValue) ? "" : "SYSDATE()";
                    query["removido"] = "SYSDATE()";
                    Shared motivo= Shared.Get(drop.SelectedValue);
                    copy= motivo.parametro1 == 1;
                    update = true;

                    if (!string.IsNullOrEmpty(cacentragadopor.szParametro4) && !string.IsNullOrEmpty(repuesto.IdUnoE))
                    {
                        AddEntrada(entradas, cacentragadopor, unoetransaccion, id, repuesto.IdUnoE, motivo.parametro1 == 1 ? SolicitudUNOE.TipoEntrada.NoConforme : SolicitudUNOE.TipoEntrada.Ninguna);
                    }
                }
                if (checkLegalizacion.Checked && string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["legalizado"].ToString())) {
                    query["legalizado"] = "SYSDATE()";
                    update = true;
                    AddEntrada(entradas, string.IsNullOrEmpty(cacentragadopor.Id) ? cacusuario : cacentragadopor, "1", id, repuesto.IdUnoE, SolicitudUNOE.TipoEntrada.Legalizacion); // siempre se intenta hacer la legalizacion
                } else if (!checkLegalizacion.Checked && !string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["legalizado"].ToString())) {
                    query["legalizado"] = "";
                    update = true;
                }

                if (update)
                {
                    if (conector.QueryMod(query.GetUpdate("id={0}", Query.GetValor(id))) == -1) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                if (copy && string.IsNullOrEmpty((string)ViewState["reparacion"])) { // copiamos otra vez el repuesto y hacemos la solicitud en caso que el telefono no haya sido reparado.

                    query = new Query("solicitud_items");

                    query["ods"] = ods;
                    query["repuesto"] = repuestoId;
                    query["removido"] = "0000-00-00 00:00:00";
                    query["fecha"] = "SYSDATE()";
                    query["solicitante"] = GRepuestos.DataKeys[i].Values["solicitante"];
                    // query["genkey"] = key;

                    if (conector.QueryMod(query.GetInsert()) == -1) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }

            if (!SITVersion.DisableUNOE)
            {
                if (salidas.Count > 0 && !string.IsNullOrEmpty(UNOEUtils.Usuario))
                    ESB.InsertWebService(conector, ods
                        , JsonConvert.SerializeObject(new SolicitudUNOE(usuario.GetCaCPrincipal(), (string)ViewState["TipoSalida"] == "RG" ? SolicitudUNOE.TipoDocumento.RG : SolicitudUNOE.TipoDocumento.RV, salidas), SITVersion.JSONFormating)
                        , ESB.NombreWebService.UNOESalida);

                if (entradas.Count > 0 && !string.IsNullOrEmpty(UNOEUtils.Usuario))
                {
                    foreach (var entrada in entradas)
                    {
                        string[] key = entrada.Key.Split('_');
                        string almacenid = key[0];
                        SolicitudUNOE.TipoEntrada tipoentrada = (SolicitudUNOE.TipoEntrada)Convert.ToInt32(key[1]);
                        ESB.InsertWebService(conector, ods, JsonConvert.SerializeObject(new SolicitudUNOE(almacenid, tipoentrada,entrada.Value), SITVersion.JSONFormating), ESB.NombreWebService.UNOEEntrada);
                    }
                }
            }

            if (conector.InsertModificacionWeb(ods) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();
            foreach (string ent in entregadopor) 
                CUsuario.CleanDevolucion(ent);
            ((ing)Master).SetParametros("?ods=" + TODS.Text);
            ((ing)Master).SetResultado("ODS " + TODS.Text + " editada.");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void GRepuestos_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow) {
            if (GRepuestos.DataKeys[e.Row.RowIndex].Values["removido"].ToString() != "0000-00-00 00:00:00") {
                e.Row.CssClass += " deleted";
            }
            if (GRepuestos.DataKeys[e.Row.RowIndex].Values["solicitud_devolucion"].ToString() != "" 
                && GRepuestos.DataKeys[e.Row.RowIndex].Values["motivodevolucion"].ToString()=="") {
                e.Row.CssClass += " devolucion";
            }
        }
    }

    protected void GRepuestos_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        using (CConector conector = new CConector()) {
            Query query = new Query("solicitud_items");

            if (conector.QueryMod(query.GetDelete("id={0}", Query.GetValor(e.Keys["id"]))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }
            GRepuestos.DataBind();
        }
    }
}