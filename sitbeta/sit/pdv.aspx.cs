using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

public partial class sit_pdv : System.Web.UI.Page
{
    [Serializable]
    public class Telefono
    {
        public int Id { get; set; }
        public string TelefonoId { get; set; }
        public string IMEI { get; set; }
        public string MIN { get; set; }
        public string Falla { get; set; }
        public List<string> Accesorios { get; set; }
        public List<string> Problema { get; set; }

        public string ProblemaNames
        {
            get
            {
                return string.Join(",", Problema.Select(x => Shared.Get(x).Nombre));
            }
        }
        public string AccesoriosNames
        {
            get
            {
                return string.Join(",", Accesorios.Select(x => Shared.Get(x).Nombre));
            }
        }
        public string Modelo
        {
            get
            {
                return Shared.Get(TelefonoId).Nombre;
            }
        }

        public Telefono()
        {
            Accesorios = new List<string>();
            Problema = new List<string>();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            TFecha.Text = Query.GetFromMySQLDate(DateTime.Now);

            SCAC.SelectCommand = SCAC.SelectCommand.Replace("@cacs", usuario["cac"]);
            if (usuario.CanUpdate() || usuario.GetCaCPrincipal() == Shared.CAC_ABIERTO)
            {
                SCAC.SelectParameters["all"].DefaultValue = "1";
                SUsers.SelectParameters["all"].DefaultValue = "1";
            }
            Shared.FillDropDown(DCAC, Shared.Tipos.Sucursales, "regionales", (usuario.CanUpdate() || usuario.GetCaCPrincipal() == Shared.CAC_ABIERTO).ToString(), usuario["cac"]);
            SUsers.SelectParameters["currentUser"].DefaultValue = usuario.Id;

            Utilidades.SelectInDropDown(DCAC, usuario.GetCaCPrincipal());
            Shared.FillCheckList(CP, Shared.Tipos.Problemas, "id");
            Shared.FillCheckList(CI, Shared.Tipos.InspeccionFisica);

            TMin.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("celular").szReservado);
            RMIN.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("celular").szReservado);
            GTelefonos.DataBind();

            BAceptar.Enabled = usuario.CanInsert();

            string id = Request.QueryString["i"];
            if (!string.IsNullOrEmpty(id))
            {
                using (CConector conector = new CConector())
                {
                    Query query = new Query("envio");

                    query += "id";
                    query += "fecha";
                    query += "pdv";
                    query += "guia";
                    query += "llegada";
                    query += "user";

                    MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(id)));
                    if (reader != null && reader.Read())
                    {
                        PDTN.Visible = Request.QueryString["dtn"] == "1";
                        id = reader["id"].ToString();
                        ViewState["id"] = id;
                        ((ing)Master).SetModificacion(id);
                        ((ing)Master).SetPrintFile("envioalaboratorio.html");
                        ((ing)Master).SetSaveFile(false);

                        BAceptar.Enabled = usuario.CanUpdate();
                        if (!BAceptar.Enabled && TFecha.Text == Query.GetFromMySQLDate(DateTime.Now))
                        {
                            LMensaje.Text = "Envío del día realizado";
                        }
                        TFecha.Text = Query.GetFromMySQLDate(reader["fecha"]);
                        Utilidades.SelectInDropDown(DCAC, reader["pdv"]);
                        DUsuario.DataBind();
                        DUsuario.SelectedValue = usuario.Id;
                        PUser.Visible = DUsuario.Items.Count > 1;
                        Utilidades.SelectInDropDown(DUsuario, reader["user"]);
                        HGuia.Text = reader["guia"].ToString();
                        LLlegada.Text = Query.GetFromMySQLDate(reader["llegada"]);
                        if (HGuia.Text.Length > 0)
                            HGuia.NavigateUrl = "~/guia/" + reader["guia"].ToString() + ".pdf";

                        query = new Query("envio_telefono");
                        query += "modelo";
                        query += "min";
                        query += "imei";
                        query += "falla";
                        query += "problema";
                        query += "accesorios";

                        reader = conector.Query(query.GetSelect("envio=" + Query.GetValor(id)));
                        if (reader != null)
                        {
                            List<Telefono> telefonos = new List<Telefono>();
                            while (reader.Read())
                            {

                                Telefono telefono = new Telefono();
                                telefonos.Add(telefono);

                                telefono.TelefonoId = reader["modelo"].ToString();
                                telefono.MIN = reader["min"].ToString();
                                telefono.IMEI = reader["imei"].ToString();
                                telefono.Falla = reader["falla"].ToString();
                                telefono.Problema = reader["problema"].ToString().Split(',').ToList();
                                telefono.Accesorios = reader["accesorios"].ToString().Split(',').ToList();
                            }
                            UpdateTelefonos(telefonos);
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty((string)ViewState["id"]))
            {
                DCAC_SelectedIndexChanged(sender, e);
            }
        }
    }

    protected void BCancelarA_Click(object sender, EventArgs e)
    {
        UCModelo.IdModelo = "";
        LMarca.Text = "";
        TMin.Text = "";
        TImei.Text = "";
        TFalla.Text = "";
        GTelefonos.SelectedIndex = -1;
        for (int i = 0; i < CI.Items.Count; i++)
        {
            CI.Items[i].Selected = false;
        }
        for (int i = 0; i < CP.Items.Count; i++)
        {
            CP.Items[i].Selected = false;
        }

        if (sender != null)
            ScriptManager.RegisterClientScriptBlock(UGEI, UGEI.GetType(), "usgec", "$('#" + PGE.ClientID + "').modal('hide');", true);
    }

    protected void UpdateEnvio() {

        using (CConector conector = new CConector())
        {
            Query query = new Query("envio");

            query += "id";

            MySqlDataReader reader = conector.Query(query.GetSelect("fecha={0} AND pdv={1} AND (user={2} OR user IS NULL)", null, Query.GetValor(Query.GetMySQLDateFormat(TFecha.Text)), Query.GetValor(DCAC.SelectedValue), Query.GetValor(DUsuario.SelectedValue)));
            if (reader != null && reader.Read())
            {
                Response.Redirect(Request.Url.AbsolutePath + "?i=" + reader["id"]);
            }
        }
    }

    protected void DCAC_SelectedIndexChanged(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        DUsuario.DataBind();
        DUsuario.SelectedValue = usuario.Id;
        PUser.Visible = DUsuario.Items.Count > 1;
        UpdateEnvio();
    }

    protected void DUsuario_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateEnvio();
    }

    protected void TFecha_TextChanged(object sender, EventArgs e)
    {
        UpdateEnvio();
    }

    protected void BAgregar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        List<Telefono> telefonos = ViewState["telefono"] as List<Telefono> ?? new List<Telefono>();

        Telefono telefono = null;
        if (GTelefonos.SelectedIndex != -1)
            telefono = telefonos.Find(x => x.Id == (int)GTelefonos.SelectedDataKey.Value);
        if (telefono == null)
        {
            telefono = new Telefono();
            telefonos.Add(telefono);
        }

        telefono.TelefonoId = UCModelo.IdModelo;
        telefono.IMEI = TImei.Text;
        telefono.MIN = TMin.Text;
        telefono.Falla = TFalla.Text.ToUpper();

        telefono.Accesorios.Clear();
        for (int i = 0; i < CI.Items.Count; i++)
        {
            if (CI.Items[i].Selected)
                telefono.Accesorios.Add(CI.Items[i].Value);
        }
        telefono.Problema.Clear();
        for (int i = 0; i < CP.Items.Count; i++)
        {
            if (CP.Items[i].Selected)
                telefono.Problema.Add(CP.Items[i].Value);
        }

        UpdateTelefonos(telefonos);

        BCancelarA_Click(sender, e);
    }

    public void UpdateTelefonos(List<Telefono> telefonos)
    {
        int index = 0;
        telefonos.ForEach(x => x.Id = index++);

        GTelefonos.DataSource = telefonos;
        GTelefonos.DataBind();
        ViewState["telefono"] = telefonos;

        JsonConvert.SerializeObject(telefonos, SITVersion.JSONFormating);
    }

    protected void UCModelo_TextChanged(object sender, EventArgs e)
    {
        if (UCModelo.IdModelo == "")
        {
            LMarca.Text = "";
            return;
        }

        Shared modelo = Shared.Get(UCModelo.IdModelo);
        Shared marca = Shared.Get(modelo.parametro1.ToString());

        string[] parametros = marca.Descripcion.Split('?');

        RIMEI.ValidationExpression = "^" + parametros[0] + "$";
        LMarca.Text = marca.Nombre;

        // almacenamos la mascara temporalmente
        JavaScriptUtil.RegisterScriptBlock(UVIMEI, "imei", "function maskIMEI() {" + JavaScriptUtil.GetJavaScriptInputMask(TImei, parametros[0], false) + "};");
    }

    public void OnValidate_IMEI(object sender, ServerValidateEventArgs args)
    {
        string imei = Shared.ExtractIMEI(args.Value);
        args.IsValid = string.IsNullOrEmpty(imei) || Shared.LuhnChk(imei);
    }

    public void OnValidate_Problemas(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = false;
        for (int i = 0; i < CP.Items.Count; i++)
        {
            if (CP.Items[i].Selected)
            {
                args.IsValid = true;
                break;
            }
        }
    }

    protected void BNew_Click(object sender, EventArgs e)
    {
        PGE.Visible = true;
        if (sender == BNew)
            BCancelarA_Click(null, null);
        ScriptManager.RegisterClientScriptBlock(UGE, UGE.GetType(), "usge", "$('#" + PGE.ClientID + "').modal();", true);
    }

    protected void GTelefonos_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<Telefono> telefonos = ViewState["telefono"] as List<Telefono> ?? new List<Telefono>();
        Telefono telefono = null;
        telefono = telefonos.Find(x => x.Id == (int)GTelefonos.SelectedDataKey.Value);

        UCModelo.IdModelo = telefono.TelefonoId;
        TImei.Text = telefono.IMEI;
        TMin.Text = telefono.MIN;
        TFalla.Text = telefono.Falla;

        for (int i = 0; i < CI.Items.Count; i++)
        {
            CI.Items[i].Selected = telefono.Accesorios.Contains(CI.Items[i].Value);
        }
        for (int i = 0; i < CP.Items.Count; i++)
        {
            CP.Items[i].Selected = telefono.Problema.Contains(CP.Items[i].Value);
        }
        UCModelo_TextChanged(sender, e);
        BNew_Click(sender, e);
    }

    protected void GTelefonos_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        List<Telefono> telefonos = ViewState["telefono"] as List<Telefono> ?? new List<Telefono>();
        telefonos.RemoveAll(x => x.Id == (int)e.Keys["Id"]);
        UpdateTelefonos(telefonos);
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        if (GTelefonos.Rows.Count == 0)
        {
            LMensaje.Text = "Por favor ingrese por lo menos 1 teléfono";
            return;
        }

        using (CConector conector = new CConector())
        {
            string id = ViewState["id"] as string;
            Query query = new Query("envio");
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            if (string.IsNullOrEmpty(HGuia.Text))
            {
                try
                {
                    string texto = GTelefonos.Rows.Count + " Teléfonos";
                    string guia = GenerarServientrega.GenerateGuia(conector, Shared.Get(DCAC.SelectedValue), Shared.Get(Shared.CAC_INTERNO), texto, texto, Shared.Get(Shared.Tipos.TamanoServientrega)[0], DUsuario.SelectedItem.Text);
                    if (string.IsNullOrEmpty(guia))
                    {
                        LMensaje.Text = "No se pudo generar guía";
                        return;
                    }
                    HGuia.Text = guia;
                    HGuia.NavigateUrl = "~/guia/" + guia + ".pdf";
                }
                catch (Exception ex)
                {
                    LMensaje.Text = ex.Message;
                    return;
                }
            }

            conector.StartTransaction();

            query["fecha"] = Query.GetMySQLDateFormat(TFecha.Text);
            query["pdv"] = DCAC.SelectedValue;
            query["guia"] = HGuia.Text;
            query["user"] = DUsuario.SelectedValue;
                
            if (string.IsNullOrEmpty(id))
            {
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            if (conector.InsertModificacionWeb(id) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("envio_telefono");
            query["envio"] = id;
            if (conector.QueryMod(query.GetDelete("envio=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }
            List<Telefono> telefonos = ViewState["telefono"] as List<Telefono> ?? new List<Telefono>();
            foreach (Telefono telefono in telefonos)
            {
                query["i"] = telefono.Id;
                query["modelo"] = telefono.TelefonoId;
                query["min"] = telefono.MIN;
                query["imei"] = telefono.IMEI;
                query["falla"] = telefono.Falla;
                query["problema"] = string.Join(",", telefono.Problema);
                query["accesorios"] = string.Join(",", telefono.Accesorios);

                if (conector.QueryMod(query.GetInsert()) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            conector.Commit();
            ((ing)Master).SetResultado("Envío editado", Request.Url.AbsolutePath + "?i=" + id + "&dtn=1");
        }
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
        print.Contenido.Replace("$szTotalEquipos$", GTelefonos.Rows.Count.ToString())
            .Replace("$szNombreDistribuidor$", CUsuario.GetInstance().Nombre)
            .Replace("$szFechaActual$", DateTime.Now.ToString())
            ;

        GTelefonos.Columns[0].Visible = false;
        GTelefonos.Columns[1].Visible = false;
        Utilidades.GetGridColumn(GTelefonos, "Falla Reportada").Visible = true;
    }

}