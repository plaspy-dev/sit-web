using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SDG.Web.UI.WebControls;

public partial class claims_cobro : System.Web.UI.Page
{
    class Repuestos
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string NombreCompleto
        {
            get
            {
                string completo = Nombre;
                if (!string.IsNullOrEmpty(Descripcion))
                    completo += " - " + Descripcion.Split(';')[0];
                return completo;
            }
        }
        public Decimal Precio { get; set; }

        public Repuestos(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
            Repuesto info = Repuesto.GetNombre(nombre);
            if (info != null)
            {
                if (Precio == 0)
                {
                    Precio = info.Valor;
                }
                Descripcion = info.Descripcion;
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)Usuario.GetInstance();

            GSeguimiento.Columns[1].Visible = usuario.CanDelete();
            BAceptar.Enabled = usuario.CanInsert();

            Panel2.Visible = false;

            TODS.Text = Request.QueryString["ods"];
            TODS_TextChanged(sender, e);
        }
    }

    protected void TODS_TextChanged(object sender, EventArgs e)
    {
        if (TODS.Text.Length == 0)
            return;
        Buscar_Click(sender, e);
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        bool devuelto = true;
        string codigo = "";
        string estadointermedio = "";
        string marcaId = "";
        string modeloId = "";
        string pendientes = "";
        string pendientesPrecios = "";
        string entrega = "";
        Usuario usuario = Usuario.GetInstance();
        string ods = "";

        using (CConector conector = new CConector())
        {
            TablasH parser = new TablasH();

            MySqlDataReader reader = conector.Query(parser.ParseQuery("SELECT ods.numero,ods.observacionUsuario,shared.nombre AS ciudad,CONCAT(IF(ods.datos&1, 'Fuera de garantía', IF(ods.datos&2, 'En periodo de garantía', '')), IF((ods.datos&1 || ods.datos&2) AND  ods.datos&8, ',', ''), IF(ods.datos&8, 'DOA', '')) AS condicion_ingreso FROM ods LEFT JOIN shared ON (shared.id=ods.ciudad) WHERE ods.numero=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                ViewState["ods"]= ods = reader["numero"].ToString();
                LCiudad.Text = reader["ciudad"].ToString();
                LCondicionIngreso.Text = reader["condicion_ingreso"].ToString();
                LObservacionesReparacion.Text = reader["observacionUsuario"].ToString();

                Panel2.Visible = true;
            }
            else
            {
                if (reader == null)
                {
                    LMensaje.Text = conector.LastError;
                }
                else
                {
                    LMensaje.Text = "No se encontro la orden de servicio numero '" + TODS.Text + "'";
                    TODS.Focus();
                }
                return;
            }
            // esta es una 
            HI.NavigateUrl += "?ods=" + ods;
            HR.NavigateUrl += "?ods=" + ods;
            HE.NavigateUrl += "?ods=" + ods;
            ((ing)Master).SetParametros("?ods=" + ods);

            reader = conector.Query(parser.ParseQuery("SELECT modelo.id AS modeloId,marca.id AS marcaId,modelo.nombre AS modelo,marca.nombre AS marca,telefono.esn AS imei,telefono.numero AS MIN,telefono.compra FROM telefono LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1) WHERE telefono.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LModelo.Text = reader["modelo"].ToString();
                LMarca.Text = reader["marca"].ToString();
                LIMEI.Text = reader["imei"].ToString().Substring(5);
                LMIN.Text = reader["MIN"].ToString();
                LFCompra.Text = Query.GetFromMySQLDate(reader["compra"]);
                marcaId = reader["marcaId"].ToString();
                modeloId = reader["modeloId"].ToString();
            }

            reader = conector.Query(parser.ParseQuery("SELECT ingreso,salidafinal FROM fechas WHERE id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LIngreso.Text = reader["ingreso"].ToString();
                entrega = reader["salidafinal"].ToString();
            }


            reader = conector.Query(parser.ParseQuery("SELECT shared.nombre AS sucursal,shared.szReservado AS codigo FROM empleados LEFT JOIN shared ON (shared.id=empleados.sucursal) WHERE empleados.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LCAC.Text = reader["sucursal"].ToString();
                codigo = reader["codigo"].ToString();
            }

            Query movimiento = new Query("movimiento");

            movimiento["cacactual"] = "IF(movimiento.envio IS NOT NULL AND movimiento.llegada IS NULL,cacactual.nombre,'')";
            movimiento["envio"] = "movimiento.envio";
            movimiento["llegada"] = "movimiento.llegada";

            reader = conector.Query(parser.ParseQuery(movimiento.GetSelect("movimiento.id=" + Query.GetValor(TODS.Text), "LEFT JOIN shared AS cacactual ON (cacactual.id=movimiento.ciudad)"), TODS.Text));
            if (reader != null && reader.Read())
            {
                LCACActual.Text = reader["cacactual"].ToString();
                if (reader["envio"].ToString().Length != 0)
                    devuelto = reader["llegada"].ToString().Length != 0;
            }

            Query descripcion = new Query("descripcion");

            descripcion["problema"] = "GetProblemas(descripcion.problema)";
            descripcion["estado"] = "shared.nombre";
            descripcion["repuestos"] = "shared.parametro1";
            descripcion["pendiente"] = "descripcion.pendiente";
            descripcion["estadof"] = "estadof.nombre";
            descripcion["NIMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadof.nombre='Cambio de Servicio' OR estadof.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
            descripcion["NModelo"] = "modelon.nombre";
            descripcion += "observacionesUsuario";
            descripcion["estadotmp"] = "CAST(IFNULL(SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1),estado) AS CHAR)";
            descripcion += "precios";

            reader = conector.Query(parser.ParseQuery(descripcion.GetSelect("descripcion.id=" + Query.GetValor(TODS.Text), "LEFT JOIN shared ON (shared.id=descripcion.estado) LEFT JOIN shared AS estadof ON (estadof.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) LEFT JOIN shared AS modelon ON (modelon.id=descripcion.nuevo_modelo) "), TODS.Text));
            if (reader != null && reader.Read())
            {
                LFallas.Text = reader["problema"].ToString();
                estadointermedio = reader["estado"].ToString();
                if (reader["repuestos"].ToString() == "1")
                    estadointermedio += " : " + reader["pendiente"].ToString();
                LEstadoFinal.Text = reader["estadof"].ToString();
                LNIMEI.Text = reader["NIMEI"].ToString();
                LNModelo.Text = reader["NModelo"].ToString();
                LComentariosUsuario.Text = reader["observacionesUsuario"].ToString();
                if (LEstadoFinal.Text.Length == 0)
                {
                    pendientes = reader["pendiente"].ToString();
                    pendientesPrecios = reader["precios"].ToString();
                }
            }

            LSintomas.Text = "";

            int partes = 0;
            Decimal totalfactura = 0, totalcompleto = 0;
            string szSintomas = "";
            string szReparacion = "";
            List<string> sintomas = new List<string>();
            List<string> reparaciones = new List<string>();

            Query qPartes = new Query("partes");
            List<Repuestos> repuestos = new List<Repuestos>();

            qPartes["partesautorizado"] = "CAST(partes.autorizado AS UNSIGNED)";
            qPartes["partesvalor"] = "partes.precio";
            qPartes["partesdsintoma"] = "sintoma.descripcion";
            qPartes["partesdreparacion"] = "reparacion.descripcion";
            qPartes["partesdparte"] = "items.descripcion";

            reader = conector.Query(qPartes.GetSelect("partes.ods=" + Query.GetValor(TODS.Text)
                , "LEFT JOIN shared AS sintoma ON (sintoma.id=partes.csintoma)"
                + " LEFT JOIN shared AS reparacion ON (reparacion.id=partes.creparacion)"
                + " LEFT JOIN items ON (items.id=partes.numeroparte)"
                ));
            Decimal valorrepuesto = 0;
            if (reader != null)
            {
                while (reader.Read())
                {
                    valorrepuesto = 0;
                    try
                    {
                        valorrepuesto = Convert.ToDecimal(reader["partesvalor"]);
                        if (string.IsNullOrEmpty(pendientes))
                        {
                            if (reader["partesautorizado"].ToString() == "1")
                                totalfactura += valorrepuesto;
                            totalcompleto += valorrepuesto;
                        }
                    }
                    catch { }
                    bool found = false;
                    for (int i = 0; i < sintomas.Count; i++)
                    {
                        if (sintomas[i].ToString() == reader["partesdsintoma"].ToString())
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        sintomas.Add(reader["partesdsintoma"].ToString());

                    string PartesReparacion = reader["partesdreparacion"].ToString();
                    int pos = PartesReparacion.LastIndexOf("?");
                    if (pos != -1)
                        PartesReparacion = PartesReparacion.Substring(0, pos);
                    found = false;
                    for (int i = 0; i < reparaciones.Count; i++)
                    {
                        if (reparaciones[i].ToString() == PartesReparacion)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        reparaciones.Add(PartesReparacion);
                    }
                    partes++;

                    if (reader["partesdparte"].ToString().Length > 0 && string.IsNullOrEmpty(pendientes))
                    {
                        repuestos.Add(new Repuestos(reader["partesdparte"].ToString(), valorrepuesto));
                    }
                }
            }

            if (!string.IsNullOrEmpty(pendientes))
            {
                string[] repuestosPendientes = pendientes.Split(',');
                string[] precios = pendientesPrecios.Split(',');

                for (int i = 0; i < repuestosPendientes.Length; i++)
                {
                    Repuestos repuestoPendiente;
                    try
                    {
                        repuestoPendiente = new Repuestos(repuestosPendientes[i], Convert.ToDecimal(precios[i], CultureInfo.InvariantCulture));
                    }
                    catch
                    {
                        repuestoPendiente = new Repuestos(repuestosPendientes[i], Repuesto.Get(repuestosPendientes[i]).Valor);
                    }
                    repuestos.Add(repuestoPendiente);
                    totalcompleto += repuestoPendiente.Precio;
                }
            }

            RRepuestos.DataSource = repuestos;
            RRepuestos.DataBind();

            for (int i = 0; i < sintomas.Count; i++)
            {
                if (i > 0)
                {
                    if (i == sintomas.Count - 1)
                        szSintomas += " y ";
                    else szSintomas += ", ";
                }
                szSintomas += sintomas[i];
            }
            for (int i = 0; i < reparaciones.Count; i++)
            {
                if (i > 0)
                {
                    if (i == reparaciones.Count - 1)
                        szReparacion += " y ";
                    else szReparacion += ", ";
                }
                szReparacion += reparaciones[i];
            }

            if (szSintomas.Length != 0)
                szSintomas = "Al momento de la revisi&oacute;n se evidencia " + szSintomas + ".";
            if (szReparacion.Length != 0)
                szReparacion = "Se realiz&oacute; " + szReparacion + ".";

            // LTotal.Text = string.Format("{0:C0}", totalfactura);
            LTotal.Text = totalfactura == totalcompleto ? string.Format("{0:C0}", totalfactura) : string.Format("{0:C0} ({1:C0})", totalfactura, totalcompleto);
            LSintomas.Text = szSintomas;
            LReparacion.Text = szReparacion;

            reader = conector.Query(parser.ParseQuery("SELECT nombre,email,telefono,direccion FROM clienteods WHERE ods=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LNombre.Text = reader["nombre"].ToString();
                LEMail.Text = reader["email"].ToString();
                LTelefono.Text = reader["telefono"].ToString();
                LDireccion.Text = reader["direccion"].ToString();
            }

            ((ing)Master).SetModificacion(TODS.Text);
        }

        ViewState["ods"] =
        SSeguimiento.SelectParameters["ods"].DefaultValue = TODS.Text;
    }

    protected void GSeguimiento_SelectedIndexChanged(object sender, EventArgs e)
    {
        string id= GSeguimiento.DataKeys[GSeguimiento.SelectedIndex].Values["id"].ToString();
        ViewState["id"] = id;
        TObservaciones.Text = GSeguimiento.GetGridCellText("Observaciones",GSeguimiento.SelectedIndex);
        CConector.SelectInComboText(DEstado, GSeguimiento.GetGridCellText("Resultado", GSeguimiento.SelectedIndex));
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        Query query = new Query("claim_cobro");

        string id = (string)ViewState["id"];
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();

            query["resultado"] = DEstado.SelectedValue;
            query["observaciones"] = TObservaciones.Text;

            if (string.IsNullOrEmpty(id))
            {

                query["ods"] = ViewState["ods"];
                query["fecha"] = "SYSDATE()";

                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {

                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb((string)ViewState["ods"]) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }
            conector.Commit();
            if (string.IsNullOrEmpty((string)ViewState["id"]))
            {
                ((ing)Master).SetResultado("Se ha editado la ODS " + TODS.Text);
                return;
            }
            GSeguimiento.DataBind();
            BCancelar_Click(sender, e);
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty((string)ViewState["id"]))
        {
            Response.Redirect("~/Claims/Resultado");
            return;
        }
        ViewState.Remove("id");
        DEstado.SelectedIndex = 0;
        TObservaciones.Text = "";
        GSeguimiento.SelectedIndex = -1;
    }
}