using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class eliminar : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack) {
            LMensaje.Text = Request.QueryString["m"];
            TODS.Focus();
        }
    }
    protected void BEliminar_Click(object sender, EventArgs e)
    {
        CConector conector = new CConector();
        LMensaje.Text = "";
        PODS.Visible = false;
        MySqlDataReader reader= conector.Query("SELECT telefono.id,clienteods.nombre,telefono.esn,modelo.nombre AS modelo,cac.nombre AS cac"
                + " FROM telefono"
                + " LEFT JOIN clienteods ON (clienteods.ods=telefono.id)"
                + " LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)"
                + " LEFT JOIN empleados ON (empleados.id=telefono.id)"
                + " LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)"
                + " WHERE telefono.id=" + Query.GetValor(TODS.Text));
        if(reader!=null && reader.Read()) {

            HNumero.Text = reader["id"].ToString();
            HNumero.NavigateUrl = reader["id"].ToString();
            LUsuario.Text = reader["nombre"].ToString();
            LModelo.Text = reader["modelo"].ToString();
            LCAC.Text = reader["cac"].ToString();
            LIMEI.Text = reader["esn"].ToString();
            
            PODS.Visible = true;
            return;
        }
        LMensaje.Text = "No existe la Orden de servicio " + Query.GetValor(TODS.Text);
    }
    protected void BConfirmar_Click(object sender, EventArgs e)
    {
        CConector conector = new CConector();
        conector.StartTransaction();

        if (conector.QueryMod("DELETE FROM ods WHERE numero=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM telefono WHERE id=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM empleados WHERE id=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM descripcion WHERE id=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM movimiento WHERE id=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM fechas WHERE id=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM clienteods WHERE ods=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM movimientos WHERE ods=" + HNumero.Text) == -1)
            return;
        if (conector.QueryMod("DELETE FROM partes WHERE ods=" + HNumero.Text) == -1)
            return;

        conector.Commit();
        Response.Redirect(Request.Url.AbsolutePath + "?m=Orden de servicio " + Query.GetValor(HNumero.Text) + " eliminada");
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
}
