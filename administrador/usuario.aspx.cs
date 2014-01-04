using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Configuration;

public partial class administrador_usuario : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TNombres.Focus();
        if(!IsPostBack) {
            CUsuario usuario = (CUsuario) Usuario.GetUsuario();

            BAceptar.Enabled = usuario.CanInsert();
            GUsuarios.Columns[1].Visible = usuario.CanDelete();
            GUsuarios.Columns[0].Visible = usuario.CanUpdate();
        }
    }
    protected void GUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        RContrasena.Enabled = false;
        HId.Value = GUsuarios.SelectedDataKey.Value.ToString();
        CConector.SelectInComboText(DGrupos, HttpUtility.HtmlDecode(GUsuarios.SelectedRow.Cells[4].Text).Trim());
        TNombres.Text = HttpUtility.HtmlDecode(GUsuarios.SelectedRow.Cells[2].Text).Trim();
        TUsuario.Text = HttpUtility.HtmlDecode(GUsuarios.SelectedRow.Cells[3].Text).Trim();

        ((ing)Master).SetModificacion(HId.Value);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        Query query = new Query("usuariocc");
        using (CConector conector = new CConector())
        {
            string szQuery;
            string mensaje;
            conector.StartTransaction();

            query["nombre"] = TNombres.Text;
            query["usuario"] = TUsuario.Text;
            query["grupo"] = DGrupos.SelectedValue;

            if (TContrasena.Text.Length > 0)
                query.AddCampo("contrasena", "PASSWORD(" + Query.GetValor(TContrasena.Text) + ")", false);

            if (HId.Value.Length == 0)
            {
                szQuery = query.GetInsert();
                mensaje = TNombres.Text + " ingresado";
            }
            else
            {
                szQuery = query.GetUpdate("id='" + HId.Value + "'");
                mensaje = TNombres.Text + " editado";
            }
            int res = conector.QueryMod(szQuery, true);
            if (res == -1)
                return;
            if (HId.Value.Length == 0)
                HId.Value = res.ToString();
            if (conector.InsertModificacionWeb(HId.Value) == -1)
                return;
            CUsuario.RemoveNombre(HId.Value);
            /*if (conector.QueryMod("DELETE FROM alertas_usuario WHERE usuario=" + HId.Value) == -1)
                return;

            query = new Query("alertas_usuario");
            query["usuario"] = HId.Value;

            for (int i = 0; i < GAlertas.Rows.Count; i++)
            {
                CheckBox check = (CheckBox)GAlertas.Rows[i].FindControl("CAlerta");
                if (check.Checked)
                {
                    if (GAlertas.DataKeys[i].Values["alerta"].ToString().Length == 0)
                    { // el grupo originalmente no tenia esto
                        query["alerta"] = GAlertas.DataKeys[i].Values["id"].ToString();
                        query["estado"] = "1";
                        if (conector.QueryMod(query.GetInsert()) == -1)
                            return;
                    }
                }
                else if (GAlertas.DataKeys[i].Values["alerta"].ToString().Length > 0)
                { // el grupo originalmente lo tiene
                    query["alerta"] = GAlertas.DataKeys[i].Values["id"].ToString();
                    query["estado"] = "-1";
                    if (conector.QueryMod(query.GetInsert()) == -1)
                        return;
                }
            }*/

            conector.Commit();
            Session["alertas"] = null;
            ((ing)Master).SetResultado(mensaje);
        }
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
    
    protected void GUsuarios_RowDeleted(object sender, GridViewDeletedEventArgs e)
    {
    }
}
