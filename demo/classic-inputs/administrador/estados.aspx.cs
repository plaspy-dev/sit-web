using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class administrador_estados : System.Web.UI.Page
{
    [Flags]
    public enum FlagsEstado {
        CerrarLlamada=              0x001,
        GeneraDomicilio=            0x002,
        GeneraPQR=                  0x004,
        RequierePersonaContacto=    0x040,
        RequiereDomicilio=          0x080,
        NoRequiereStatus=           0x100,
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        TNombre.Focus();
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)Usuario.GetUsuario();

            BAceptar.Enabled = usuario.CanInsert();
            GResultado.Columns[1].Visible = usuario.CanDelete();
            GResultado.Columns[0].Visible = usuario.CanUpdate();
        }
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

            query["nombre"] = TNombre.Text;
            query["descripcion"] = TDescripcion.Text;
            FlagsEstado parametro1= CCerrarLlamada.Checked? FlagsEstado.CerrarLlamada : 0;
            parametro1 |= (FlagsEstado)Convert.ToInt32(RAccion.SelectedValue);
            parametro1 |= CPersonaContactada.Checked ? FlagsEstado.RequierePersonaContacto : 0;
            parametro1 |= CDomicilio.Checked ? FlagsEstado.RequiereDomicilio : 0;
            parametro1 |= CStatus.Checked ? FlagsEstado.NoRequiereStatus : 0;
            query["parametro1"] = ((int)parametro1).ToString();
            query["extra"] = DEstado.SelectedValue;

            if (HId.Value.Length == 0)
            {
                query["nReservado"] = "10001";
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
            Shared.Remove(Shared.Tipos.ResultadoContacto);
            Session["szMensaje"] = mensaje;
            Response.Redirect(Request.Url.AbsolutePath);
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void GResultado_SelectedIndexChanged(object sender, EventArgs e)
    {
        HId.Value = GResultado.SelectedDataKey.Value.ToString();
        TNombre.Text = HttpUtility.HtmlDecode(GResultado.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GResultado, "Nombre")].Text).Trim();
        TDescripcion.Text = HttpUtility.HtmlDecode(GResultado.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GResultado, "Descripción")].Text).Trim();
        Conector.SelectInComboText(DEstado, HttpUtility.HtmlDecode(GResultado.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GResultado, "Estado")].Text).Trim());
        CCerrarLlamada.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CCierra")).Checked;
        CPersonaContactada.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CContacto")).Checked;
        CDomicilio.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CDom")).Checked;
        CStatus.Checked = ((CheckBox)GResultado.SelectedRow.FindControl("CRS")).Checked;

        switch (GResultado.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GResultado, "Acción")].Text) {
            case "Genera PQR":
                RAccion.SelectedValue = "4";
                break;
            case "Genera domicilio":
                RAccion.SelectedValue = "2";
                break;
            default:
                RAccion.SelectedValue = "0";
                break;
        }

        ((ing)Master).SetModificacion(HId.Value);
    }

    protected void GResultado_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1) {
            try
            {
                int res = Convert.ToInt32(e.Row.Cells[Utilidades.GetGridColumnIndex(GResultado, "Acción")].Text);
                if((res & 2) == 2)
                    e.Row.Cells[Utilidades.GetGridColumnIndex(GResultado, "Acción")].Text = "Genera domicilio";
                else if ((res & 4) == 4)
                    e.Row.Cells[Utilidades.GetGridColumnIndex(GResultado, "Acción")].Text = "Genera PQR";
                else e.Row.Cells[Utilidades.GetGridColumnIndex(GResultado, "Acción")].Text = "(Ninguna)";
            } catch { }
        }
    }
}
