using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using SDG.Componentes;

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

            Add("Ciudades", (int)Shared.Tipos.Ciudades, parent);
            Add("Diagnóstico fuera de garantía", (int)Shared.Tipos.DiagnosticoFueraGarantia, parent);
            Add("Días no hábiles", (int)Shared.Tipos.DiasFestivos, parent);
            Add("Domicilio Observaciones", (int)Shared.Tipos.DomicilioObservaciones, parent);
            Add("Domicilio Status", (int)Shared.Tipos.DomicilioStatus, parent);
            Add("Estado Final", (int)Shared.Tipos.EstadoFinal, parent);
            Add("Estados Inspección física", (int)Shared.Tipos.EstadoInspeccionFisica, parent);
            Add("Estados Intermedios", (int)Shared.Tipos.EstadoIntermedio, parent);
            Add("Garantía", (int)Shared.Tipos.Garantia, parent);
            Add("Inconsistencias", (int)Shared.Tipos.Inconsistencias, parent);
            Add("Inspección Física", (int)Shared.Tipos.InspeccionFisica, parent);
            Add("Memoria", (int)Shared.Tipos.Memoria, parent);
            Add("Modelos compatibles", (int)Shared.Tipos.ModeloCompatibles, parent);
            Add("Motivo no prestamo", (int)Shared.Tipos.MotivoNoPrestamo, parent);
            Add("Parámetros cambio de servicio", (int)Shared.Tipos.ParametrosCambioDeServicio, parent);
            Add("Parámetros facturados", (int)Shared.Tipos.ParametrosFacturados, parent);
            Add("Problemas", (int)Shared.Tipos.Problemas, parent);
            Add("Regionales", (int)Shared.Tipos.Regionales, parent);
            Add("Sucursales", (int)Shared.Tipos.Sucursales, parent);
            Add("Tipo de correcciones", (int)Shared.Tipos.TipoCorrecciones, parent);
            Add("Tipo de Repuesto", (int)Shared.Tipos.TipoRepuestos, parent);
            Add("Tipo de SS", (int)Shared.Tipos.TipoSeedStock, parent);
            
            // Add("", , parent);

            if (HTipo.Value.Length == 0)
                Response.Redirect(Request.Url.AbsolutePath + "?tipo=1");

            switch(Convert.ToInt32(HTipo.Value)) {
                case (int)Shared.Tipos.DiasFestivos:
                    Utilidades.GetGridColumn(GResultado, "Nombre").HeaderText=
                    LNombre.Text = "Día";
                    TNombre.CssClass = "fecha";
                    RNombre.Text = "Por favor ingrese una fecha.";
                    break;
                case (int)Shared.Tipos.EstadoFinal:
                    DataControlField modelos= Utilidades.GetGridColumn(GResultado, "Necesita1");
                    Utilidades.GetGridColumn(GResultado, "Parámetro Adicional").Visible=
                    Utilidades.GetGridColumn(GResultado, "Estado Amdocs").Visible= 
                    modelos.Visible =
                    PParametroAdicional.Visible =
                    PAmdocs.Visible= 
                    CNecesita.Visible = true;
                    modelos.HeaderText =
                    CNecesita.Text = "Necesita modelo";
                    DAmdocs.DataSource = AmdocsStatus.GetEstados();
                    DAmdocs.DataBind();
                    break;
                case (int)Shared.Tipos.EstadoIntermedio:
                    DataControlField repuestos = Utilidades.GetGridColumn(GResultado, "Necesita1");
                    Utilidades.GetGridColumn(GResultado, "Estado Amdocs").Visible = 
                    PAmdocs.Visible= 
                    repuestos.Visible =
                    CNecesita.Visible = true;
                    repuestos.HeaderText =
                    CNecesita.Text = "Necesita repuestos";
                    DAmdocs.DataSource = AmdocsStatus.GetEstados();
                    DAmdocs.DataBind();
                    break;
                case (int)Shared.Tipos.Garantia:
                    Utilidades.GetGridColumn(GResultado, "Requiere fecha de compra").Visible=
                        Utilidades.GetGridColumn(GResultado, "Excluyente").Visible = 
                    CNecesita2.Visible= 
                    CNecesita.Visible = true;
                    CNecesita.Text = "Requiere fecha de compra";
                    CNecesita2.Text = "Excluyente";
                    break;
                case (int)Shared.Tipos.ModeloCompatibles:
                    Utilidades.GetGridColumn(GResultado, "Nombre").SortExpression = "";
                    Utilidades.GetGridColumn(GResultado, "Descripción").SortExpression = "";
                    Utilidades.GetGridColumn(GResultado, "Descripción").HeaderText =
                        LDescripcion.Text= "Reemplazo";
                    TNombre.Visible = TDescripcion.Visible = false;
                    DReemplazo.Visible=
                    DModelo.Visible = true;
                    break;
                case (int)Shared.Tipos.Regionales:
                    DataControlField regional = Utilidades.GetGridColumn(GResultado, "Parametro1");
                    regional.Visible=
                    PRegional.Visible = true;
                    regional.HeaderText = "Regional";
                    SCAC.SelectParameters["nReservado"].DefaultValue = ((int)Shared.Tipos.Sucursales).ToString();
                    break;
                case (int)Shared.Tipos.Sucursales:
                    Utilidades.GetGridColumn(GResultado, "Código").Visible =
                        Utilidades.GetGridColumn(GResultado, "Oculto").Visible =
                    DCiudad.Visible=
                    PCodigo.Visible= 
                    CNecesita.Visible = true;
                    CNecesita.Text = "Oculto";
                    TDescripcion.Visible = false;
                    Utilidades.GetGridColumn(GResultado, "Descripción").HeaderText =
                        LDescripcion.Text= "Ciudad";
                    PMotorola.Visible = true;
                    break;
                case (int)Shared.Tipos.DomicilioStatus:
                    Utilidades.GetGridColumn(GResultado, "Necesita1").Visible = 
                    CNecesita.Visible = true;
                    CNecesita.Text = "Cierra el domicilio";
                    Utilidades.GetGridColumn(GResultado, "Necesita1").HeaderText = "Cierra el domicilio";
                    break;
                case (int)Shared.Tipos.DomicilioObservaciones:
                    LRegional.Text = "Status";
                    Utilidades.GetGridColumn(GResultado, "Parametro1").Visible =
                        PRegional.Visible= true;
                    Utilidades.GetGridColumn(GResultado, "Parametro1").HeaderText = "Status";
                    SCAC.SelectParameters["nReservado"].DefaultValue = ((int)Shared.Tipos.DomicilioStatus).ToString();
                    break;

            }
        }
        ParseResultados = HTipo.Value == ((int)Shared.Tipos.ModeloCompatibles).ToString();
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

            if (DModelo.Visible)
                TNombre.Text = DModelo.SelectedValue;
            if (DReemplazo.Visible)
                TDescripcion.Text = DReemplazo.SelectedValue;

            query["nombre"] = TNombre.Text;
            query["descripcion"] = TDescripcion.Text;

            if (CNecesita2.Visible && CNecesita.Visible)
            {
                int total = 0;
                if (CNecesita.Checked)
                    total += 2;
                if (CNecesita2.Checked)
                    total += 1;
                query["szReservado"] = total==0 ? "" : total.ToString();
            } else if (CNecesita.Visible)
            {
                if(Convert.ToInt32(HTipo.Value)==(int)Shared.Tipos.Sucursales)
                    query["extra"] = CNecesita.Checked ? "-1" : "";
                else query["parametro1"] = CNecesita.Checked ? "1" : "";
            }
            // estado final
            if (PParametroAdicional.Visible) 
                query["extra"] = DParametros.SelectedValue;
            if (PRegional.Visible)
                query["parametro1"] = DCAC.SelectedValue;
            if(PCodigo.Visible)
                query["szReservado"]=TCodigo.Text;
            if (DCiudad.Visible)
                query["descripcion"] = DCiudad.SelectedItem.Text;
            if (PMotorola.Visible)
                query["szParametro1"] = TMotorola.Text;
            if (PAmdocs.Visible)
                query["szParametro2"] = DAmdocs.SelectedValue;

            if (HId.Value.Length == 0)
            {
                query["nReservado"] = HTipo.Value;
                szQuery = query.GetInsert();
                mensaje = TNombre.Text + " ingresado";
            }
            else
            {
                szQuery = query.GetUpdate("id='" + HId.Value + "'");
                mensaje = TNombre.Text + " editado";
            }
            int res = conector.QueryMod(szQuery, true);
            if (res == -1)
                return;
            if (HId.Value.Length == 0)
                HId.Value = res.ToString();
            if (conector.InsertModificacionWeb(HId.Value) == -1)
                return;

            Shared.Remove(HId.Value);
            Shared.Remove((Shared.Tipos)Enum.Parse(typeof(Shared.Tipos), HTipo.Value));
            Session["szMensaje"] = mensaje;
            Response.Redirect(Request.Url.AbsolutePath + "?tipo=" + HTipo.Value);
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?tipo=" + HTipo.Value);
    }

    protected void GResultado_SelectedIndexChanged(object sender, EventArgs e)
    {
        HId.Value= GResultado.SelectedDataKey.Value.ToString();
        TNombre.Text = HttpUtility.HtmlDecode(GResultado.SelectedRow.Cells[2].Text).Trim();
        Shared info= Shared.Get(HId.Value);
        if(Utilidades.GetGridColumnIndex(GResultado, "Descripción")!=-1)
            TDescripcion.Text = Utilidades.GetGridCellText(GResultado,"Descripción", GResultado.SelectedIndex);

        switch(Convert.ToInt32(HTipo.Value)) {
            case (int)Shared.Tipos.EstadoIntermedio:
            case (int)Shared.Tipos.EstadoFinal:
                CNecesita.Checked= ((CheckBox) GResultado.SelectedRow.FindControl("CN1")).Checked;
                Conector.SelectInComboText(DParametros, HttpUtility.HtmlDecode(Utilidades.GetGridCell(GResultado, "Parámetro Adicional", GResultado.SelectedIndex).Text).Trim());
                Conector.SelectInComboText(DAmdocs, HttpUtility.HtmlDecode(Utilidades.GetGridCell(GResultado, "Estado Amdocs", GResultado.SelectedIndex).Text).Trim());
                break;
            case (int)Shared.Tipos.Garantia:
                CNecesita.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CR")).Checked;
                CNecesita2.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CE")).Checked;
                break;
            case (int)Shared.Tipos.Regionales:
                Conector.SelectInComboText(DCAC, Utilidades.GetGridCellText(GResultado, "Regional", GResultado.SelectedIndex));
                break;
            case (int)Shared.Tipos.Sucursales:
                TCodigo.Text = Utilidades.GetGridCellText(GResultado, "Código", GResultado.SelectedIndex);
                CNecesita.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CO")).Checked;
                Conector.SelectInComboText(DCiudad, Utilidades.GetGridCellText(GResultado,"Ciudad", GResultado.SelectedIndex));
                TMotorola.Text = info.szParametro1;
                break;
            case (int)Shared.Tipos.ModeloCompatibles:
                Conector.SelectInComboText(DModelo, Utilidades.GetGridCellText(GResultado, "Nombre", GResultado.SelectedIndex));
                Conector.SelectInComboText(DReemplazo, Utilidades.GetGridCellText(GResultado, "Reemplazo", GResultado.SelectedIndex));
                break;
            case (int)Shared.Tipos.DomicilioStatus:
                CNecesita.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CN1")).Checked;
                break;
            case (int)Shared.Tipos.DomicilioObservaciones:
                Conector.SelectInComboText(DCAC, Utilidades.GetGridCellText(GResultado, "Status", GResultado.SelectedIndex));
                break;
        }
        ((ing)Master).SetModificacion(HId.Value);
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
                        TableCell cell = e.Row.Cells[Utilidades.GetGridColumnIndex(GResultado, "Nombre")];
                        cell.Text = Shared.Get(cell.Text).Nombre;
                        cell = e.Row.Cells[Utilidades.GetGridColumnIndex(GResultado, "Reemplazo")];
                        cell.Text = Shared.Get(cell.Text).Nombre;
                        break;
                }
            }
        }
    }
}
