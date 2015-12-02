using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Data.Common;
using System.Collections;
using SDG.Web.UI.WebControls;
using System.Globalization;

public partial class callcenter_contacto : System.Web.UI.Page
{
    class Repuestos {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string NombreCompleto {
            get {
                string completo = Nombre;
                if (!string.IsNullOrEmpty(Descripcion))
                    completo += " - " + Descripcion.Split(';')[0];
                return completo;
            }
        }
        public Decimal Precio { get; set; }
        
        public Repuestos(string nombre, decimal precio) {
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
        UCDomicilio.BAceptarClicked += new EventHandler(BAceptarDomicilio_Click);
        UCPQR.BAceptarClicked += new EventHandler(BAceptarPQR_Click);

        UCDomicilio.BCancelarClicked += new EventHandler(BCancelarDomicilio_Click);
        UCPQR.BCancelarClicked += new EventHandler(BCancelarDomicilio_Click);
        
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)Usuario.GetInstance();
            usuario.CheckURLCallCenter();

            GSeguimiento.Columns[1].Visible= usuario.CanDelete();
            BAgregar.Enabled = usuario.CanInsert();

            Panel2.Visible = false;
            LMensaje.Text = Request["m"];
            BuscarODS(Request.QueryString["ods"]);
            DEstado.Focus();
        }
    }

    public void BuscarODS(string ods) {

        TODS.Text = ods;
        if (string.IsNullOrEmpty(ods))
            return;

        Validate("ods");
        if (!IsValid)
            return;
        
        bool devuelto = true;
        string codigo = "";
        string estadointermedio = "";
        string marcaId = "";
        string modeloId = "";
        string pendientes="";
        string pendientesPrecios = "";
        string entrega = "";
        bool bTieneDomicilio = false;
        Usuario usuario = Usuario.GetInstance();

        using (CConector conector = new CConector())
        {
            TablasH parser = new TablasH();

            MySqlDataReader reader = conector.Query(parser.ParseQuery("SELECT ods.numero,ods.observacionUsuario,shared.nombre AS ciudad,CONCAT(IF(ods.datos&1, 'Fuera de garantía', IF(ods.datos&2, 'En periodo de garantía', '')), IF((ods.datos&1 || ods.datos&2) AND  ods.datos&8, ',', ''), IF(ods.datos&8, 'DOA', '')) AS condicion_ingreso FROM ods LEFT JOIN shared ON (shared.id=ods.ciudad) WHERE ods.numero=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LCiudad.Text = reader["ciudad"].ToString();
                Conector.SelectInComboText(UCDomicilio._DCiudad, reader["ciudad"].ToString());
                LCondicionIngreso.Text = reader["condicion_ingreso"].ToString();
                LObservacionesReparacion.Text = reader["observacionUsuario"].ToString();

                Panel2.Visible = true;
            } else {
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
            HI.NavigateUrl += "?ods=" + TODS.Text;
            HR.NavigateUrl += "?ods=" + TODS.Text;
            HE.NavigateUrl += "?ods=" + TODS.Text;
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

            Query movimiento= new Query("movimiento");

            movimiento["cacactual"] = "IF(movimiento.envio IS NOT NULL AND movimiento.llegada IS NULL,cacactual.nombre,'')";
            movimiento["envio"] = "movimiento.envio";
            movimiento["llegada"] = "movimiento.llegada";

            reader = conector.Query(parser.ParseQuery(movimiento.GetSelect("movimiento.id=" + Query.GetValor(TODS.Text), "LEFT JOIN shared AS cacactual ON (cacactual.id=movimiento.ciudad)"), TODS.Text));
            if (reader != null && reader.Read()) {
                LCACActual.Text = reader["cacactual"].ToString();
                if(reader["envio"].ToString().Length!=0)
                    devuelto= reader["llegada"].ToString().Length!=0;
            }

            Query descripcion = new Query("descripcion");

            descripcion["problema"] = "GetProblemas(descripcion.problema)";
            descripcion["estado"] = "shared.nombre";
            descripcion["repuestos"] = "shared.parametro1";
            descripcion["pendiente"] = "descripcion.pendiente";
            descripcion["estadof"] = "estadof.nombre";
            // descripcion["argumentos"] = "SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1)";
            descripcion["NIMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadof.nombre='Cambio de Servicio' OR estadof.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
            descripcion["NModelo"] = "modelon.nombre";
            descripcion += "observacionesUsuario";
            descripcion["estadotmp"] = "CAST(IFNULL(SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1),estado) AS CHAR)";
            descripcion+= "precios";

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
                SEstado.SelectParameters["estado"].DefaultValue = reader["estadotmp"].ToString();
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
            ArrayList sintomas = new ArrayList();
            ArrayList reparaciones = new ArrayList();

            Query qPartes = new Query("partes");
            List<Repuestos> repuestos = new List<Repuestos>();

            qPartes["partesautorizado"] = "CAST(partes.autorizado AS UNSIGNED)";
            qPartes["partesvalor"] = "partes.precio";
            qPartes["partesdsintoma"] = "sintoma.descripcion";
            qPartes["partesdreparacion"] = "reparacion.descripcion";

            /*qPartes["partessintoma"] = "sintoma.nombre";
            qPartes["partesreparacion"] = "reparacion.nombre";
            qPartes["partesitem"] = "items.nombre";*/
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
                        /*string nombre = "";
                        if (reader["partesdparte"].ToString().Length > 25)
                            nombre = reader["partesdparte"].ToString().Substring(0, 25) + "...";
                        else nombre = reader["partesdparte"].ToString();*/
                        repuestos.Add(new Repuestos(reader["partesdparte"].ToString(), valorrepuesto));
                        /*if (LRepuestos.Text.Length > 0)
                        {
                            LRepuestos.Text += "<br/>";
                            LValorRepuestos.Text += "<br/>";
                        }
                        if(reader["partesdparte"].ToString().Length>25)
                            LRepuestos.Text += reader["partesdparte"].ToString().Substring(0, 25) + "...";
                        else LRepuestos.Text += reader["partesdparte"].ToString();
                        LValorRepuestos.Text+= string.Format("{0:C0}", valorrepuesto);*/
                    }
                }
            }

            if (!string.IsNullOrEmpty(pendientes))
            {
                string[] repuestosPendientes = pendientes.Split(',');
                string[] precios = pendientesPrecios.Split(',');

                for (int i = 0; i < repuestosPendientes.Length; i++) {
                    Repuestos repuestoPendiente;
                    try {
                        repuestoPendiente = new Repuestos(repuestosPendientes[i], Convert.ToDecimal(precios[i], CultureInfo.InvariantCulture));
                    } catch {
                        repuestoPendiente = new Repuestos(repuestosPendientes[i], Repuesto.Get(repuestosPendientes[i]).Valor);
                    }
                    repuestos.Add(repuestoPendiente);
                    totalcompleto += repuestoPendiente.Precio;
                }

                // repuestos pendientes
                /*reader = conector.Query(string.Format("SELECT descripcion AS nombre,valor"
                            + " FROM items "
                            + " WHERE (costo IS NULL OR costo!=1) "
                            + " AND nReservado={0}"
                            + " AND (szReservado={1} OR szReservado LIKE CONCAT('%,',{1},',%') OR szReservado LIKE CONCAT({1},',%') OR szReservado LIKE CONCAT('%,',{1}))  "
                            + " AND (nombre={2} OR {2} LIKE CONCAT('%,',nombre,',%') OR {2} LIKE CONCAT(nombre,',%') OR {2} LIKE CONCAT('%,',nombre))  "
                            + " ORDER BY nombre;", marcaId, modeloId, Query.GetValor(pendientes)));
                if (reader != null) {
                    while (reader.Read()) {
                        valorrepuesto = 0;
                        try { valorrepuesto=Convert.ToDecimal(reader["valor"]); } catch { }
                        repuestos.Add(new Repuestos(reader["nombre"].ToString(), valorrepuesto));
                        totalcompleto += valorrepuesto;
                    }
                }*/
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
                UCPQR._TTitular.Text = UCDomicilio._TNombreContacto.Text = LNombre.Text = reader["nombre"].ToString();
                UCPQR._TEmail.Text = LEMail.Text = reader["email"].ToString();
                UCPQR._TTelefonoPQR.Text = UCDomicilio._TTelefono.Text = LTelefono.Text = reader["telefono"].ToString();
                UCDomicilio._TDireccion.Text = LDireccion.Text = reader["direccion"].ToString();
            }

            Query domicilio= new Query("seguimiento_telefonico");

            domicilio+="seguimiento_domicilio.contato";
            domicilio+="seguimiento_domicilio.direccion";
            domicilio+="seguimiento_domicilio.barrio";
            domicilio+="seguimiento_domicilio.ciudad";
            domicilio+="seguimiento_domicilio.telefono";
            domicilio+="seguimiento_domicilio.observaciones";
            domicilio["status"]= "status.nombre";

            reader = conector.Query(domicilio.GetSelect("seguimiento_telefonico.ods=" + Query.GetValor(TODS.Text)
                                                            + " AND seguimiento_domicilio.seguimiento IS NOT NULL"
                                                            + " ORDER BY seguimiento_domicilio.fecha DESC"
                                                            + " LIMIT 1"
                , @"LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
                    LEFT JOIN shared AS status ON (status.id=seguimiento_domicilio.status)"));
            if (reader != null && reader.Read())
            {
                SEstado.SelectParameters["domicilio"].DefaultValue = "1";
                ViewState["rdomicilio"] = reader["status"].ToString();
                bTieneDomicilio = true;

                UCDomicilio._TNombreContacto.Text= reader["contato"].ToString();
                UCDomicilio._TDireccion.Text = reader["direccion"].ToString();
                UCDomicilio._TBarrio.Text = reader["barrio"].ToString();
                UCDomicilio._DCiudad.SelectedValue = reader["ciudad"].ToString();
                UCDomicilio._TTelefono.Text = reader["telefono"].ToString();
                UCDomicilio._TObservaciones.Text = reader["observaciones"].ToString();
            }
            // reservamos la ODS
            Query query = new Query("seguimiento_telefonico_en_proceso");

            query += "agente";
            query += "fecha";
            query += "estado";

            bool reservar = true;
            bool existe = false;

            reader = conector.Query(query.GetSelect("ods=" + Query.GetValor(TODS.Text)));
            if (reader != null && reader.Read())
            {
                existe = true;
                if (reader["agente"].ToString() != Usuario.GetInstance().GetID())
                {
                    reservar = false;
                    PAlerta.Visible = true;
                    if (reader["estado"] == DBNull.Value)
                    {
                        PAlertaInside.CssClass = "ui-state-error ui-corner-all";
                        LAlerta.Text = string.Format("Usuario en proceso de contacto desde {0} por {1}", reader["fecha"].ToString(), CUsuario.GetNombre(reader["agente"].ToString()));
                    }
                    else
                    {
                        PAlertaInside.CssClass = "ui-state-highlight ui-corner-all";
                        LAlerta.Text = string.Format("Usuario contactado el '{0}' por {1}", reader["fecha"].ToString(), CUsuario.GetNombre(reader["agente"].ToString()));
                    }
                }
            }
            if (reservar)
            {
                ViewState["reservada"] = true;
                query["agente"] = usuario.GetID();
                query["fecha"] = "SYSDATE()";
                query["estado"] = "";

                if (existe)
                {
                    conector.Query(query.GetUpdate("ods=" + Query.GetValor(TODS.Text)));
                }
                else
                {
                    query["ods"] = TODS.Text;
                    conector.Query(query.GetInsert());
                }
                if (!usuario.CanAdmin() && usuario.CanInsert() && string.IsNullOrEmpty((string)Cache["forceurl_" + usuario.GetID()]))
                    Cache["forceurl_" + usuario.GetID()] = "~/callcenter/contacto.aspx?ods=" + TODS.Text;
            }
            ((ing)Master).SetModificacion(TODS.Text);
        }
        ViewState["reservada"] = true;
        // ViewState["ods"] =TODS.Text;

        // bloqueamos las ODS que no esten en el estado solicitado por el Call Center
        string estados = usuario["estados"];
        if (string.IsNullOrEmpty(estados))
            estados = Configuracion.GetEstados();
        if (!estados.Split(',').Contains(SEstado.SelectParameters["estado"].DefaultValue))
        {
            Cache.Remove("forceurl_" + usuario.GetID());
            BAgregar.Enabled = usuario.CanAdmin();
            PAlerta.Visible = true;
            PAlertaInside.CssClass = "ui-state-error ui-corner-all";
            LAlerta.Text = "ODS sin estado final o intermedio editable.";
        }

        // es un estado final y no ha sido devuelto.
        Shared estado = Shared.Get(SEstado.SelectParameters["estado"].DefaultValue);
        if (estado.nReservado == (int)Shared.Tipos.EstadoFinal && !devuelto) {

            Cache.Remove("forceurl_" + usuario.GetID());
            BAgregar.Enabled = usuario.CanAdmin();
            PAlerta.Visible = true;
            PAlertaInside.CssClass = "ui-state-error ui-corner-all";
            LAlerta.Text = "ODS no disponible.";
        }

        // el telefono ya fue entregado
        if (!string.IsNullOrEmpty(entrega)) {

            Cache.Remove("forceurl_" + usuario.GetID());
            BAgregar.Enabled = usuario.CanAdmin();
            PAlerta.Visible = true;
            PAlertaInside.CssClass = "ui-state-error ui-corner-all";
            LAlerta.Text = "ODS entregada el <b>" + entrega + "</b>.";
        }

        if (bTieneDomicilio && string.IsNullOrEmpty((string)ViewState["rdomicilio"]))
        { 
            // ya tenia agendado un domicilio y no tiene un status configurado
            Cache.Remove("forceurl_" + usuario.GetID());
            PAlerta.Visible = true;
            PAlertaInside.CssClass = "ui-state-highlight ui-corner-all";
            LAlerta.Text = "ODS sin status. <a target='_blank' href='" + ResolveClientUrl("~/ODS/Envio?ods=" + TODS.Text) + "'>Editar</a>";
            SEstado.SelectParameters["requiere_status"].DefaultValue = "1";
        }

        ViewState["ods"] =
        SSeguimiento.SelectParameters["ods"].DefaultValue =
        SSeguimiento.DeleteParameters["ods"].DefaultValue = TODS.Text;

        Shared.FillDropDown(DEstado, Shared.Tipos.ResultadoContacto, SEstado.SelectParameters["estado"].DefaultValue, SEstado.SelectParameters["domicilio"].DefaultValue, SEstado.SelectParameters["requiere_status"].DefaultValue);
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        Validate("ods");
        if (!IsValid)
            return;
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected string AgregarDomicilio(CConector conector) {
        
        Query query = new Query("seguimiento_telefonico");

        query["contactado"] = TContactada.Text.ToUpper();
        query["observaciones"] = TObservaciones.Text.ToUpper();
        query["estado"] = DEstado.SelectedValue.Split(';')[0];

        string id = "";

        if (GSeguimiento.SelectedIndex == -1)
        {
            query["ods"] = ViewState["ods"].ToString();
            query["fecha"] = "SYSDATE()";
            query["contactadopor"] = Usuario.GetInstance().GetID();

            int res=conector.QueryMod(query.GetInsert(), true);
            if ( res== -1)
            {
                LMensaje.Text = conector.LastError;
                return null;
            }
            id = res.ToString();

            // actualizamos al ultimo que ahora es este.
            query = new Query("seguimiento_telefonico");
            query["ultimo"] = "1";

            if (conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor(ViewState["ods"].ToString())
                                            + " AND ultimo IS NULL AND id!=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return null;
            }
        }
        else
        {
            id = GSeguimiento.DataKeys[GSeguimiento.SelectedIndex].Values["id"].ToString();
            if (conector.QueryMod(query.GetUpdate("id=" + id)) == -1)
            {
                LMensaje.Text = conector.LastError;
                return null;
            }

            // eliminamos las opciones adicionales al seguimiento
            if (conector.QueryMod("DELETE FROM seguimiento_domicilio WHERE seguimiento=" + id) == -1) {

                LMensaje.Text = conector.LastError;
                return null;
            }

            if (conector.QueryMod("DELETE FROM seguimiento_pqr WHERE seguimiento=" + id) == -1)
            {
                LMensaje.Text = conector.LastError;
                return null;
            }
        }
        if (conector.InsertModificacionWeb(ViewState["ods"].ToString()) == -1)
        {
            LMensaje.Text = conector.LastError;
            return null;
        }
        
        if (ViewState["reservada"] != null)
        {
            query = new Query("seguimiento_telefonico_en_proceso");
            query["estado"] = "1";
            query["agente"] = Usuario.GetInstance().GetID();
            if (conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor(ViewState["ods"].ToString()))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return null;
            }
        }
        return id;
    }

    protected void BAgregar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        Shared item = Shared.Get(DEstado.SelectedValue == "" ? "0" : DEstado.SelectedValue.Split(';')[0]);
        if(item.parametro1!=null)
            RContactada.Enabled = (item.parametro1.Value & 64) == 64; // es requerida la persona obligatoria
        Validate();

        if (!IsValid)
            return;

        if ((item.parametro1.Value & 2) == 2) { // es un domicilio

            // validamos que no se realicen mas de dos domicilios.
            if (!Usuario.GetInstance().CanAdmin())
            {
                if (GSeguimiento.SelectedIndex == -1)
                {
                    string resultadoantiguoDom = (string)ViewState["rdomicilio"];
                    if (resultadoantiguoDom == null)
                        resultadoantiguoDom = "";
                    int total = 0;
                    for (int i = 0; i < GSeguimiento.Rows.Count; i++)
                    {
                        TableCell cell = GSeguimiento.GetGridCell("Respuesta", i);
                        if (HttpUtility.HtmlDecode(cell.Text) == item.Nombre)
                            total++;
                    }
                    if (total > 1 && resultadoantiguoDom.IndexOf("CENTRO DE PRUEBA SIT") == -1) // el ultimo agendamiento fue atribuible a CENTRO DE PRUEBA SIT
                    {
                        LMensaje.Text = "Se ha alcanzado el número máximo de agendamientos.";
                        return;
                    }
                }
            }

            BAgregar.Enabled = false;
            UCDomicilio.Show(GSeguimiento.SelectedIndex == -1 ? "" : GSeguimiento.SelectedDataKey.Value.ToString(), ViewState["ods"].ToString());
            return;
        } else if ((item.parametro1.Value & 4) == 4)
        { // es una queja
            BAgregar.Enabled = false;
            UCPQR.Show(GSeguimiento.SelectedIndex == -1 ? "" : GSeguimiento.SelectedDataKey.Value.ToString(), ViewState["ods"].ToString());
            return;
        }
        if (sender == BVer) // esta viendo los elementos 
            return;
        // la version estandar
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            if(string.IsNullOrEmpty(AgregarDomicilio(conector)))
                return;
            conector.Commit();
            Cache.Remove("forceurl_" + Usuario.GetInstance().GetID());
            ((ing)Master).SetResultado("Seguimiento agregado ODS " + TODS.Text, "~/callcenter/pendientes.aspx");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.ToString());
    }

    protected void GSeguimiento_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared.FillDropDown(DEstado, Shared.Tipos.ResultadoContacto, SEstado.SelectParameters["estado"].DefaultValue, SEstado.SelectParameters["domicilio"].DefaultValue, SEstado.SelectParameters["requiere_status"].DefaultValue);
        string idEstado = GSeguimiento.DataKeys[GSeguimiento.SelectedIndex].Values["respuestaId"].ToString();
        Utilidades.SelectInDropDown(DEstado, idEstado, Shared.Get(idEstado).Nombre);
        TContactada.Text = HttpUtility.HtmlDecode(GSeguimiento.SelectedRow.Cells[GSeguimiento.GetGridColumnIndex("Persona contactada")].Text).Trim();
        TObservaciones.Text = HttpUtility.HtmlDecode(GSeguimiento.SelectedRow.Cells[GSeguimiento.GetGridColumnIndex("Observaciones")].Text).Trim();

        BAgregar.Enabled = Usuario.GetInstance().CanUpdate();

        if ((Shared.Get(DEstado.SelectedValue.Split(';')[0]).parametro1 & 2) == 2)
        {
            BVer.Visible = true;
            BVer.Text = "Domicilio";
        } else if ((Shared.Get(DEstado.SelectedValue.Split(';')[0]).parametro1 & 4) == 4)
        {
            BVer.Visible = true;
            BVer.Text = "Escalamiento";
        } else {
            BVer.Visible = false;
        }
    }

    protected void BAceptarPQR_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        // la version estandar
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            string id = AgregarDomicilio(conector);
            if (string.IsNullOrEmpty(id))
                return;

            if (!UCPQR.GuardarPQR(conector, id))
            {
                UCPQR.Hide();
                LMensaje.Text = conector.LastError;
                BAgregar.Enabled = GSeguimiento.SelectedIndex == -1 ? CUsuario.GetInstance().CanInsert() : CUsuario.GetInstance().CanUpdate();
                return;
            }

            conector.Commit();
            Cache.Remove("forceurl_" + Usuario.GetInstance().GetID());
            ((ing)Master).SetResultado("Seguimiento agregado ODS " + TODS.Text, "~/callcenter/pendientes.aspx");
        }
    }

    protected void BCancelarDomicilio_Click(object sender, EventArgs e)
    {
        BAgregar.Enabled = GSeguimiento.SelectedIndex == -1 ? CUsuario.GetInstance().CanInsert() : CUsuario.GetInstance().CanUpdate();
    }

    protected void BAceptarDomicilio_Click(object sender, EventArgs e) {
        
        if (!IsValid)
            return;
        // la version estandar
        using (CConector conector = new CConector())
        {
            // validamos que no tenga un domicilio agendado el mismo dia
            if (!Usuario.GetInstance().CanAdmin())
            {
                string query = string.Format(@"SELECT seguimiento_telefonico.id 
                                                FROM seguimiento_telefonico 
                                                LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id) 
                                                WHERE 
                                                seguimiento_telefonico.ods={0}
                                                AND DATE(seguimiento_domicilio.fecha)={1}", Query.GetValor(ViewState["ods"].ToString()), Query.GetValor(Query.GetMySQLDateFormat(UCDomicilio._TFecha.Text)));
                if(GSeguimiento.SelectedIndex != -1) 
                    query+=" AND seguimiento_telefonico.id!=" + GSeguimiento.DataKeys[GSeguimiento.SelectedIndex].Values["id"].ToString();
            
                if (!string.IsNullOrEmpty(conector.QueryString(query)))
                {
                    LMensaje.Text = "Ya existe un domicilio agendado con la fecha " + UCDomicilio._TFecha.Text.Split(' ')[0];
                    UCDomicilio.Hide();
                    BAgregar.Enabled = GSeguimiento.SelectedIndex == -1 ? CUsuario.GetInstance().CanInsert() : CUsuario.GetInstance().CanUpdate();
                    return;
                }
            }
            conector.StartTransaction();
            string id = AgregarDomicilio(conector);
            if (string.IsNullOrEmpty(id))
                return;

            if (!UCDomicilio.GuardarDomicilio(conector, id))
            {
                UCDomicilio.Hide();
                LMensaje.Text = conector.LastError;
                BAgregar.Enabled = GSeguimiento.SelectedIndex == -1 ? CUsuario.GetInstance().CanInsert() : CUsuario.GetInstance().CanUpdate();
                return;
            }
            conector.Commit();
            Cache.Remove("forceurl_" + Usuario.GetInstance().GetID());
            ((ing)Master).SetResultado("Seguimiento agregado ODS " + TODS.Text, "~/callcenter/pendientes.aspx");
        }
    }

    protected void SSeguimiento_Deleting(object sender, SqlDataSourceCommandEventArgs e)
    {
        e.Command.Parameters["ods"].Value = ViewState["ods"].ToString();
        /*foreach (DbParameter P in e.Command.Parameters)
        {
            LMensaje.Text += P.ParameterName + "->";
            LMensaje.Text += P.DbType.ToString() + "->";
            LMensaje.Text += P.Value.ToString() + "<br />";
        }*/
    }
}
