using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using SDG.Componentes;
using SDG.Web.UI.WebControls;
using System.Dynamic;

public partial class administrador_Default : System.Web.UI.Page
{
    protected TreeNode Add(string titulo, int tipo, TreeNode parent)
    {
        TreeNode hijo = new TreeNode(titulo);
        hijo.NavigateUrl = Request.Url.AbsolutePath + "?tipo=" + tipo.ToString();
        hijo.Selected = tipo.ToString() == Request.QueryString["tipo"];
        parent.ChildNodes.Add(hijo);
        if (hijo.Selected)
        {
            HTipo.Value = tipo.ToString();
            LTipo.Text = titulo;
            parent.Expand();
        }
        return hijo;
    }

    protected TreeNode Add(string titulo)
    {
        TreeNode parent= new TreeNode(titulo);
        parent.Collapse();
        parent.SelectAction = TreeNodeSelectAction.Expand;
        TTipo.Nodes.Add(parent);
        return parent;
    }

    private bool ParseResultados = false;

    protected void FillModelos() {

        LModelos.Items.Clear();
        List<Shared> listamodelos = Shared.Get(Shared.Tipos.Modelos).OrderBy(x => Shared.Get(x.parametro1.ToString()).Nombre).ThenBy(x => x.Nombre).ToList();
        foreach (Shared info in listamodelos)
        {
            ListItem item = new ListItem(info.Nombre, info.Id);
            item.Attributes["OptionGroup"] = Shared.Get(info.parametro1.ToString()).Nombre;
            LModelos.Items.Add(item);
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        TNombre.Focus();
        if (!IsPostBack)
        {
            if (Request.QueryString["tipo"] == null)
            {
                Response.Redirect(Request.Url.AbsolutePath + "?tipo=1");
                return;
            }

            CUsuario usuario = (CUsuario) Usuario.GetUsuario();

            BAceptar.Enabled= usuario.CanInsert();
            GResultado.Columns[1].Visible = usuario.CanDelete();
            GResultado.Columns[0].Visible = usuario.CanUpdate();
            
            TreeNode parent = Add("SIT");

            Add("Almacén devolucion UNOE", (int)Shared.Tipos.BodegaDevolucionUNOE, parent);
            Add("Almacén teléfonos Zona Franca", (int)Shared.Tipos.BodegasTelefonosZonaFranca, parent);
            Add("Ciudades", (int)Shared.Tipos.Ciudades, parent);
            Add("Código problema Motorola", (int)Shared.Tipos.MotorolaCodigoProblema, parent);
            Add("Código de falla Alcatel", (int)Shared.Tipos.AlcatelCodigoFalla, parent);
            Add("Condición Ingreso", (int)Shared.Tipos.CondicionIngreso, parent);
            Add("Diagnóstico fuera de garantía", (int)Shared.Tipos.DiagnosticoFueraGarantia, parent);
            Add("Días no hábiles", (int)Shared.Tipos.DiasFestivos, parent);
            Add("Dimensiones Servientrega", (int)Shared.Tipos.TamanoServientrega, parent);
            Add("Dirección", (int)Shared.Tipos.PartesDireccion, parent);
            Add("Domicilio Observaciones", (int)Shared.Tipos.DomicilioObservaciones, parent);
            Add("Domicilio Status", (int)Shared.Tipos.DomicilioStatus, parent);
            // Add("Estado barra", (int)Shared.Tipos.EstadoBarra, parent);
            Add("Estado Final", (int)Shared.Tipos.EstadoFinal, parent);
            Add("Estados Inspección física", (int)Shared.Tipos.EstadoInspeccionFisica, parent);
            Add("Estados Intermedios", (int)Shared.Tipos.EstadoIntermedio, parent);
            Add("Estados Samsung", (int)Shared.Tipos.SamsungStatus, parent);
            Add("Grupo teléfonos", (int)Shared.Tipos.GrupoTelefono, parent);
            Add("Grupo repuestos", (int)Shared.Tipos.GrupoRepuesto, parent);
            Add("Guía estado", (int)Shared.Tipos.EstadoGuia, parent);
            Add("Guía proceso", (int)Shared.Tipos.ProcesoGuia, parent);
            Add("Huawei BomCode", (int)Shared.Tipos.HuaweiBomCode, parent);
            Add("IMEI restringidos", (int)Shared.Tipos.IMEIMensaje, parent);
            Add("Inconsistencias", (int)Shared.Tipos.Inconsistencias, parent);
            Add("Inspección Física", (int)Shared.Tipos.InspeccionFisica, parent);
            Add("Memoria", (int)Shared.Tipos.Memoria, parent);
            Add("Modelos compatibles", (int)Shared.Tipos.ModeloCompatibles, parent);
            Add("Motivo devolución repuestos", (int)Shared.Tipos.MotivoDevolucionRepuestos, parent);
            Add("Motivo estado intemedio", (int)Shared.Tipos.MotivoEstadoIntemedio, parent);
            Add("Motivo extensión garantía", (int)Shared.Tipos.MotivoGarantia, parent);
            Add("Motivo no prestamo", (int)Shared.Tipos.MotivoNoPrestamo, parent);
            Add("Motivo prestamo consultor", (int)Shared.Tipos.ConsultorPrestamo, parent);
            Add("Parámetros cambio de servicio", (int)Shared.Tipos.ParametrosCambioDeServicio, parent);
            Add("Parámetros facturados", (int)Shared.Tipos.ParametrosFacturados, parent);
            Add("Parámetros fuera de garantía", (int)Shared.Tipos.ParametrosFueraDeGarantia, parent);
            Add("Problemas", (int)Shared.Tipos.Problemas, parent);
            Add("Regionales", (int)Shared.Tipos.Regionales, parent);
            Add("Resultado calidad", (int)Shared.Tipos.ResultadoCalidad, parent);
            Add("Resultado cobro", (int)Shared.Tipos.ResultadoCobro, parent);
            Add("Resultado reclamación", (int)Shared.Tipos.ResultadoReclamacion, parent);
            Add("Solicitud reingreso", (int)Shared.Tipos.SolicitudReingreso, parent);
            Add("Sucursales", (int)Shared.Tipos.Sucursales, parent);
            Add("Tipo de correcciones", (int)Shared.Tipos.TipoCorrecciones, parent);
            Add("Tipo de clientes", (int)Shared.Tipos.TipoCliente, parent);
            Add("Tipo de Repuesto", (int)Shared.Tipos.TipoRepuestos, parent);
            Add("Tipo de servicio", (int)Shared.Tipos.TipoServicio, parent);
            Add("Tipo de SS", (int)Shared.Tipos.TipoSeedStock, parent);
            Add("Verificación obligatoria", (int)Shared.Tipos.VerificacionObligatoria, parent);
            Add("Verificación opcional", (int)Shared.Tipos.VerificacionOpcional, parent);

            if (HTipo.Value.Length == 0)
                Response.Redirect(Request.Url.AbsolutePath + "?tipo=1");

            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
                SelectItem(Request.QueryString["id"]);

            switch(Convert.ToInt32(HTipo.Value)) {
                case (int)Shared.Tipos.HuaweiBomCode:
                    DataControlField asginacion = GResultado.GetGridColumn("Código");
                    asginacion.HeaderText = "Asignación";
                    asginacion.Visible = true;
                    PszReservado.Visible = true;
                    LszReservado.Text = "Asignación";
                    break;
                case (int)Shared.Tipos.ResultadoReclamacion:
                    DataControlField comentarios1 = GResultado.GetGridColumn("Necesita1");
                    comentarios1.Visible = true;
                    CNecesita.Visible = true;
                    comentarios1.HeaderText = "Comentarios";
                    CNecesita.Text = "Requiere comentarios";

                    comentarios1 = GResultado.GetGridColumn("Necesita2");
                    comentarios1.HeaderText =
                    CNecesita2.Text = "Cierra el caso";
                    comentarios1.Visible =
                    CNecesita2.Visible = true;
                    break;
                case (int)Shared.Tipos.ResultadoCalidad:
                    DataControlField comentarios = GResultado.GetGridColumn("Necesita1");
                    comentarios.Visible =
                    CNecesita.Visible = true;
                    comentarios.HeaderText = "Comentarios";
                    CNecesita.Text = "Requiere comentarios";

                    comentarios = GResultado.GetGridColumn("Necesita2");
                    comentarios.HeaderText =
                    CNecesita2.Text = "Exitoso";
                    comentarios.Visible =
                    CNecesita2.Visible = true;
                    break;
                case (int)Shared.Tipos.InspeccionFisica:
                    CNecesita.Visible = true;
                    DataControlField pdv = GResultado.GetGridColumn("Necesita1");
                    pdv.Visible = true;
                    pdv.HeaderText= 
                    CNecesita.Text = "PDV";
                    break;
                case (int)Shared.Tipos.EstadoInspeccionFisica:
                    PParametro2.Visible = true;
                    DataControlField codigo = GResultado.GetGridColumn("Fotos Requeridas");
                    codigo.Visible = true;
                    break;
                case (int)Shared.Tipos.MotivoDevolucionRepuestos:
                    DataControlField necesita = GResultado.GetGridColumn("Necesita1");
                    necesita.Visible =
                    CNecesita.Visible = true;
                    necesita.HeaderText = "Cambio";
                    CNecesita.Text = "Entrega un nuevo repuesto";
                    break;
                case (int)Shared.Tipos.Ciudades:
                    PszReservado.Visible = true;
                    LszReservado.Text = "Código Samsung";
                    GResultado.GetGridColumn("Código").Visible = true;
                    DataControlField transporteaereo = GResultado.GetGridColumn("Necesita1");

                    transporteaereo.Visible =
                    CNecesita.Visible = true;
                    transporteaereo.HeaderText= 
                    CNecesita.Text = "Transporte aéreo";
                    break;
                case (int)Shared.Tipos.ParametrosFacturados:
                case (int)Shared.Tipos.ParametrosCambioDeServicio:
                    PszReservado.Visible = true;
                    LszReservado.Text = "Código Sony";
                    GResultado.GetGridColumn("Código").Visible = true;
                    break;
                case (int)Shared.Tipos.Problemas:
                    PProblemasFabricante.Visible = true;
                    GResultado.GetGridColumn("Código Motorola").Visible = true;
                    GResultado.GetGridColumn("Código Huawei").Visible = true;
                    GResultado.GetGridColumn("Estado Amdocs").Visible = true;
                    GResultado.GetGridColumn("Estado Amdocs").HeaderText = "Código Sony";
                    break;
                case (int)Shared.Tipos.DiasFestivos:
                    GResultado.GetGridColumn("Nombre").HeaderText =
                    LNombre.Text = "Día";
                    TNombre.CssClass = "fecha";
                    RNombre.Text = "Por favor ingrese una fecha.";
                    break;
                case (int)Shared.Tipos.EstadoFinal:
                    DataControlField modelos = GResultado.GetGridColumn("Necesita1");
                    DataControlField verificacion = GResultado.GetGridColumn("Necesita2");
                    DataControlField barra = GResultado.GetGridColumn("Necesita3");
                    GResultado.GetGridColumn("Parámetro Adicional").Visible =
                    GResultado.GetGridColumn("Estado Amdocs").Visible =
                    // GResultado.GetGridColumn("Estado Samsung").Visible= 
                    // PEstadoSamsung.Visible = 
                    barra.Visible = 
                    modelos.Visible =
                    PParametroAdicional.Visible =
                    PEstados.Visible= 
                    CNecesita.Visible = true;
                    modelos.HeaderText =
                    CNecesita.Text = "Requiere modelo";
                    verificacion.Visible=
                    CNecesita3.Visible=
                    CNecesita2.Visible = true;
                    verificacion.HeaderText = 
                    CNecesita2.Text = "Requiere verificación";
                    barra.HeaderText =
                        CNecesita3.Text = "Barra";
                    PCIngreso.Visible = true;
                    DAmdocs.DataSource = AmdocsStatus.GetEstados();
                    DAmdocs.DataBind();
                    break;
                case (int)Shared.Tipos.EstadoIntermedio:
                    DataControlField repuestos = GResultado.GetGridColumn("Necesita1");
                    DataControlField motivo = GResultado.GetGridColumn("Necesita2");
                    GResultado.GetGridColumn("Estado Amdocs").Visible =
                    GResultado.GetGridColumn("Estado Samsung").Visible =

                    PModelos.Visible=
                    PEstadoSamsung.Visible =
                    PEstados.Visible= 
                    motivo.Visible= 
                    repuestos.Visible =
                    CNecesita2.Visible= 
                    CNecesita.Visible = true;

                    FillModelos();

                    repuestos.HeaderText =
                    CNecesita.Text = "Requiere repuestos";
                    motivo.HeaderText= 
                    CNecesita2.Text = "Requiere motivo";
                    DAmdocs.DataSource = AmdocsStatus.GetEstados();
                    DAmdocs.DataBind();
                    PCIngreso.Visible = true;
                    break;
                case (int)Shared.Tipos.CondicionIngreso:
                    GResultado.GetGridColumn("Requiere fecha de compra").Visible =
                        GResultado.GetGridColumn("Excluyente").Visible = 
                    CNecesita2.Visible= 
                    CNecesita.Visible = true;
                    CNecesita.Text = "Requiere fecha de compra";
                    CNecesita2.Text = "Excluyente";
                    break;
                case (int)Shared.Tipos.ModeloCompatibles:
                    GResultado.GetGridColumn("Nombre").SortExpression = "";
                    GResultado.GetGridColumn("Descripción").SortExpression = "";
                    GResultado.GetGridColumn("Descripción").HeaderText =
                        LDescripcion.Text= "Reemplazo";
                    TNombre.Visible = TDescripcion.Visible = false;
                    DReemplazo.Visible=
                    DModelo.Visible = true;
                    break;
                case (int)Shared.Tipos.Regionales:
                    DataControlField regional = GResultado.GetGridColumn("Parametro1");
                    regional.Visible=
                    PRegional.Visible = true;
                    regional.HeaderText = "Regional";
                    SCAC.SelectParameters["nReservado"].DefaultValue = ((int)Shared.Tipos.Sucursales).ToString();
                    break;
                case (int)Shared.Tipos.Sucursales:
                    DataControlField columna= GResultado.GetGridColumn("Parametro1");
                    columna.Visible = true;
                    columna.HeaderText = "CAC Origen";

                    GResultado.GetGridColumn("Código").Visible =
                        GResultado.GetGridColumn("Oculto").Visible =
                    DCiudad.Visible =
                    PszReservado.Visible =
                    CNecesita.Visible = true;
                    LszReservado.Text = "Código";
                    CNecesita.Text = "Oculto";
                    TDescripcion.Visible = false;
                    GResultado.GetGridColumn("Descripción").HeaderText =
                        LDescripcion.Text= "Ciudad";
                    PCAV.Visible = true;
                    break;
                case (int)Shared.Tipos.TipoServicio:
                    GResultado.GetGridColumn("Necesita1").Visible =
                    CNecesita.Visible = true;
                    CNecesita.Text = "Barra";
                    GResultado.GetGridColumn("Necesita1").HeaderText = "Barra";
                    break;
                case (int)Shared.Tipos.DomicilioStatus:
                    GResultado.GetGridColumn("Necesita1").Visible = 
                    CNecesita.Visible = true;
                    CNecesita.Text = "Cierra el domicilio";
                    GResultado.GetGridColumn("Necesita1").HeaderText = "Cierra el domicilio";
                    break;
                case (int)Shared.Tipos.DomicilioObservaciones:
                    LRegional.Text = "Status";
                    GResultado.GetGridColumn("Parametro1").Visible =
                        PRegional.Visible= true;
                    GResultado.GetGridColumn("Parametro1").HeaderText = "Status";
                    SCAC.SelectParameters["nReservado"].DefaultValue = ((int)Shared.Tipos.DomicilioStatus).ToString();
                    break;
                case (int)Shared.Tipos.SamsungStatus:
                    LszReservado.Text = "Código Order Status";
                    PszReservado.Visible = true;
                    GResultado.GetGridColumn("Código").Visible = true;
                    break;
                case (int)Shared.Tipos.BodegaDevolucionUNOE:
                    PExtra.Visible = true;
                    PszReservado.Visible = true;
                    LExtra.Text = "Legalización";
                    LszReservado.Text = "No conforme";
                    var column= GResultado.GetGridColumn("Código Motorola");
                    column.Visible = true;
                    column.HeaderText = "Legalización";
                    column = GResultado.GetGridColumn("Código");
                    column.Visible = true;
                    column.HeaderText = "No conforme";
                    break;
                case (int)Shared.Tipos.BodegasTelefonosZonaFranca:
                    PExtra.Visible = true;
                    LExtra.Text = "Bodega UNOE";
                    var column1 = GResultado.GetGridColumn("Código Motorola");
                    column1.Visible = true;
                    column1.HeaderText = "Bodega UNOE";
                    break;
                case (int)Shared.Tipos.GrupoTelefono:
                    PExtra.Visible = true;
                    LExtra.Text = "Id grupo UNOE";
                    var column2 = GResultado.GetGridColumn("Código Motorola");
                    column2.Visible = true;
                    column2.HeaderText = "Id grupo UNOE";
                    break;
                case (int)Shared.Tipos.TamanoServientrega:
                    PExtra.Visible = true;
                    LExtra.Text = "Tamaño (LargoxAnchoxAlto)";
                    var column3 = GResultado.GetGridColumn("Código Motorola");
                    column3.Visible = true;
                    column3.HeaderText = "Tamaño";

                    PszReservado.Visible = true;
                    LszReservado.Text = "Peso (Kg)";
                    column3 = GResultado.GetGridColumn("Código");
                    column3.Visible = true;
                    column3.HeaderText = "Peso";
                    break;
            }
        }
        ParseResultados = HTipo.Value == ((int)Shared.Tipos.ModeloCompatibles).ToString();
        ((ing)Master).SaveFile(GResultado);
        ((ing)Master)._ExcelClicked += ExcelClicked;
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        Query query = new Query("shared");
        using (CConector conector = new CConector())
        {
            string szQuery;
            string mensaje;
            string id = (string)ViewState["id"];

            if (DModelo.Visible)
                TNombre.Text = DModelo.SelectedValue;
            if (DReemplazo.Visible)
                TDescripcion.Text = DReemplazo.SelectedValue;

            query["nombre"] = TNombre.Text;
            query["descripcion"] = TDescripcion.Text;

            if (CNecesita2.Visible && CNecesita.Visible)
            {
                int total = 0;
                if (Convert.ToInt32(HTipo.Value) == (int)Shared.Tipos.EstadoIntermedio 
                    || Convert.ToInt32(HTipo.Value) == (int)Shared.Tipos.EstadoFinal
                    || Convert.ToInt32(HTipo.Value) == (int)Shared.Tipos.ResultadoCalidad
                    || Convert.ToInt32(HTipo.Value) == (int)Shared.Tipos.ResultadoReclamacion
                    ) {
                    if (CNecesita.Checked)
                        total += 1;
                    if (CNecesita2.Checked)
                        total += 2;
                    if (CNecesita3.Checked)
                        total +=4;
                    query["parametro1"] = total == 0 ? "" : total.ToString();
                } else {
                    if (CNecesita.Checked)
                        total += 2;
                    if (CNecesita2.Checked)
                        total += 1;
                    query["szReservado"] = total == 0 ? "" : total.ToString();
                }
            } else if (CNecesita.Visible) {
                if(Convert.ToInt32(HTipo.Value)==(int)Shared.Tipos.Sucursales)
                    query["extra"] = CNecesita.Checked ? "-1" : "";
                else query["parametro1"] = CNecesita.Checked ? "1" : "";
            }
            // estado final
            if (PParametroAdicional.Visible) 
                query["extra"] = DParametros.SelectedValue;
            if (PRegional.Visible)
                query["parametro1"] = DCAC.SelectedValue;
            if(PszReservado.Visible)
                query["szReservado"]=TszReservado.Text;
            if (PExtra.Visible)
                query["extra"] = TExtra.Text;
            if (DCiudad.Visible)
                query["descripcion"] = DCiudad.SelectedItem.Text;
            if (PCAV.Visible)
            {
                query["szParametro1"] = TMotorola.Text;
                query["szParametro2"] = TIdAmdocs.Text;
                query["szParametro3"] = TPasswordMotorola.Text;
                query["szParametro4"] = TCACUNOE.Text;
                query["parametro1"] = DCACOrigen.SelectedValue;
                Shared.CAC cac = new Shared.CAC();
                cac.Direccion = TDireccion.Text.Length==0 ? null : TDireccion.Text;
                cac.Telefono = TTelefono.Text.Length==0 ? null : TTelefono.Text;
                query["jobject"] = cac.Direccion != null || cac.Telefono != null ? Shared.SerializeJSON(cac) : null;
            }
            if (PProblemasFabricante.Visible)
            {
                query["extra"] = TProblemaMotorola.Text;
                query["szParametro1"] = TCodigoHuawei.Text;
                query["szParametro2"] = TCodigoSony.Text;
            }
            if (PParametro2.Visible)
                query["parametro2"] = TParametro2.Text;
            if (PEstados.Visible)
            {
                query["szParametro2"] = DAmdocs.SelectedValue;
                query["szParametro3"] = TESony.Text;
                query["szParametro4"] = TEMotorola.Text;
                query["szParametro5"] = TTransactionCode.Text;
            }
            if (PEstadoSamsung.Visible)
                query["parametro2"] = DESamgung.SelectedValue;
            if (PModelos.Visible)
            {
                bool todos = true;
                string final = "0";
                foreach (ListItem item in LModelos.Items) {
                    if (item.Selected)
                    {
                        final += "," + item.Value;
                    } else {
                        todos = false;
                    }
                }
                query["szReservado"] = todos ? "" : final;
            }
            if (PCIngreso.Visible) {

                int parametros = 0;
                for (int i = 0; i < CCI.Items.Count; i++)
                {
                    if (CCI.Items[i].Selected)
                    {
                        parametros += Convert.ToInt32(CCI.Items[i].Value);
                    }
                }
                query["parametro3"] = parametros==0 ? "" : parametros.ToString();
            }
            if (string.IsNullOrEmpty(id))
            {
                if (Convert.ToInt32(HTipo.Value) == (int)Shared.Tipos.EstadoInspeccionFisica) {
                    query["parametro1"] = conector.QueryString("SELECT MAX(parametro1)+1 FROM shared WHERE nReservado=9");
                }

                query["nReservado"] = HTipo.Value;
                szQuery = query.GetInsert();
                mensaje = TNombre.Text + " ingresado";
            }
            else
            {
                szQuery = query.GetUpdate("id='" + id + "'");
                mensaje = TNombre.Text + " editado";
            }
            int res = conector.QueryMod(szQuery, true);
            if (res == -1)
                return;
            if (string.IsNullOrEmpty(id))
                id = res.ToString();
            if (conector.InsertModificacionWeb(id) == -1)
                return;

            Shared.Remove(id);
            Shared.Remove((Shared.Tipos)Enum.Parse(typeof(Shared.Tipos), HTipo.Value));
            switch (Convert.ToInt32(HTipo.Value)) {
                case (int)Shared.Tipos.EstadoIntermedio:
                    Shared.Remove(Shared.Tipos.EstadoFinal);
                    break;
                case (int)Shared.Tipos.EstadoFinal:
                    Shared.Remove(Shared.Tipos.EstadoIntermedio);
                    break;
            }
            Session["szMensaje"] = mensaje;
            Response.Redirect(Request.Url.AbsolutePath + "?tipo=" + HTipo.Value);
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?tipo=" + HTipo.Value);
    }

    protected void SelectItem(string id) {

        Shared info = Shared.Get(id);
        int tipo= Convert.ToInt32(HTipo.Value);
        if (tipo != info.nReservado) // no son del mismo tipo
            return;

        ViewState["id"] = id;

        TNombre.Text = info.Nombre;
        TDescripcion.Text = info.Descripcion;

        switch (tipo)
        {
            case (int)Shared.Tipos.InspeccionFisica:
                CNecesita.Checked = info.parametro1 == 1;
                break;
            case (int)Shared.Tipos.ResultadoCalidad:
            case (int)Shared.Tipos.ResultadoReclamacion:
                if (info.parametro1 != null)
                {
                    CNecesita.Checked = (info.parametro1 & 1) == 1;
                    CNecesita2.Checked = (info.parametro1 & 2) == 2;
                }
                break;
            case (int)Shared.Tipos.EstadoInspeccionFisica:
                TParametro2.Text = info.parametro2 == null ? "" : info.parametro2.ToString();
                break;
            case (int)Shared.Tipos.Ciudades:
                TszReservado.Text = info.szReservado;
                CNecesita.Checked = info.parametro1 == 1;
                break;
            case (int)Shared.Tipos.ParametrosFacturados:
            case (int)Shared.Tipos.ParametrosCambioDeServicio:
                TszReservado.Text = info.szReservado;
                break;
            case (int)Shared.Tipos.Problemas:
                TProblemaMotorola.Text = info.Extra;
                TCodigoHuawei.Text = info.szParametro1;
                TCodigoSony.Text = info.szParametro2;
                break;
            case (int)Shared.Tipos.MotivoDevolucionRepuestos:
                CNecesita.Checked = info.parametro1 == 1;
                break;
            case (int)Shared.Tipos.EstadoIntermedio:
            case (int)Shared.Tipos.EstadoFinal:
                Utilidades.SelectInDropDown(DParametros, info.Extra);
                Utilidades.SelectInDropDown(DAmdocs, info.szParametro2);
                TESony.Text = info.szParametro3;
                TEMotorola.Text = info.szParametro4;
                TTransactionCode.Text = info.szParametro5;
                if (PEstadoSamsung.Visible)
                    Utilidades.SelectInDropDown(DESamgung, info.parametro2);
                CNecesita.Checked = info.parametro1 != null && (info.parametro1.Value & 1) == 1;
                CNecesita2.Checked = info.parametro1 != null && (info.parametro1.Value & 2) == 2;
                CNecesita3.Checked = info.parametro1 != null && (info.parametro1.Value & 4) == 4;
                if (PModelos.Visible)
                {
                    FillModelos();
                    bool todos = string.IsNullOrEmpty(info.szReservado);
                    if (info.szReservado == null)
                        info.szReservado = "";
                    string[] valores = info.szReservado.Split(',');
                    foreach (ListItem item in LModelos.Items)
                        item.Selected = todos || valores.Contains(item.Value);
                }
                if (PCIngreso.Visible)
                {
                    int datos = info.parametro3 ?? 0;
                    for (int i = 0; i < CCI.Items.Count; i++)
                    {
                        int temp = Convert.ToInt32(CCI.Items[i].Value);
                        CCI.Items[i].Selected = (temp & datos) == temp;
                    }
                }
                break;
            case (int)Shared.Tipos.CondicionIngreso:
                int condicioningreso = 0;
                int.TryParse(info.szReservado, out condicioningreso);
                CNecesita2.Checked = (condicioningreso&1)==1;
                CNecesita.Checked = (condicioningreso & 2) == 2;
                break;
            case (int)Shared.Tipos.Regionales:
                Utilidades.SelectInDropDown(DCAC, info.parametro1);
                break;
            case (int)Shared.Tipos.Sucursales:
                TszReservado.Text = info.szReservado;
                CNecesita.Checked = info.Extra == "-1";
                Conector.SelectInComboText(DCiudad, info.Descripcion);
                TMotorola.Text = info.szParametro1;
                TIdAmdocs.Text = info.szParametro2;
                TPasswordMotorola.Text = info.szParametro3;
                TCACUNOE.Text = info.szParametro4;
                Shared.CAC cac = info.Desserialize<Shared.CAC>();
                TDireccion.Text = cac == null ? "" : cac.Direccion;
                TTelefono.Text = cac == null ? "" : cac.Telefono;
                Utilidades.SelectInDropDown(DCACOrigen, info.parametro1);
                break;
            case (int)Shared.Tipos.ModeloCompatibles:
                Conector.SelectInComboText(DModelo, info.Nombre);
                Conector.SelectInComboText(DReemplazo, info.Descripcion);
                break;
            case (int)Shared.Tipos.DomicilioStatus:
                CNecesita.Checked = info.parametro1 == 1;
                break;
            case (int)Shared.Tipos.DomicilioObservaciones:
                Utilidades.SelectInDropDown(DCAC, info.parametro1);
                break;
            case (int)Shared.Tipos.SamsungStatus:
                TszReservado.Text = info.szReservado;
                break;
            case (int)Shared.Tipos.BodegaDevolucionUNOE:
                TszReservado.Text = info.szReservado;
                TExtra.Text = info.Extra;
                break;
            case (int)Shared.Tipos.GrupoTelefono:
                TExtra.Text = info.Extra;
                break;
            case (int)Shared.Tipos.TamanoServientrega:
                TExtra.Text = info.Extra;
                TszReservado.Text = info.szReservado;
                break;
        }
        ((ing)Master).SetModificacion(id);
    }

    protected void GResultado_SelectedIndexChanged(object sender, EventArgs e)
    {
        SelectItem(GResultado.SelectedDataKey.Value.ToString());
    }

    protected void GResultado_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (ParseResultados)
        {
            if (e.Row.RowIndex != -1)
            {
                switch (Convert.ToInt32(HTipo.Value))
                {
                    case (int)Shared.Tipos.ModeloCompatibles:
                        TableCell cell = e.Row.Cells[GResultado.GetGridColumnIndex("Nombre")];
                        cell.Text = Shared.Get(cell.Text).Nombre;
                        cell = e.Row.Cells[GResultado.GetGridColumnIndex("Reemplazo")];
                        cell.Text = Shared.Get(cell.Text).Nombre;
                        break;
                }
            }
        }
    }

    protected int TryToInt(object value) {

        try { return Convert.ToInt32(value); } catch { }
        return 0;
    }

    public void ExcelClicked(object sender, EventArgs e)
    {
        GResultado.Columns[0].Visible =
        GResultado.Columns[1].Visible = false;
    }
}
