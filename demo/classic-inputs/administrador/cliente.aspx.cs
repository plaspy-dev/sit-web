using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class administrador_cliente : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            
            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            BAceptar.Enabled= usuario.CanInsert();

            RTelefono.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("telefono").szReservado);
            RDocumento.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("documento").szReservado);

            if (!string.IsNullOrEmpty(Request.QueryString["cdoc"])) { 

                using(CConector conector= new CConector()) {
                    Query query = new Query("cliente");

                    query+="documento";
                    query+="nombre";
                    query+="telefono";
                    query+="direccion";
                    query+="email";
                    query+="cac";
                    query += "tipo";

                    MySqlDataReader reader = conector.Query(query.GetSelect("documento=" + Query.GetValor(Request.QueryString["cdoc"])));
                    if (reader != null && reader.Read()) {
                        
                        ViewState["id"]= TDocumento.Text = reader["documento"].ToString();
                        ((ing)Master).SetModificacion(TDocumento.Text);
                        TNombre.Text = reader["nombre"].ToString();
                        TTelefono.Text = reader["telefono"].ToString();
                        TDireccion.Text = reader["direccion"].ToString();
                        TEmail.Text = reader["email"].ToString();
                        Utilidades.SelectInDropDown(DTipo, reader["tipo"], Shared.Get(reader["tipo"].ToString()).Nombre);
                        Utilidades.SelectInDropDown(DCAC, reader["cac"], Shared.Get(reader["cac"].ToString()).Nombre);
                        BAceptar.Enabled = usuario.CanUpdate();
                        BEliminar.Visible = usuario.CanDelete();
                    }
                }
            }
        }
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            string id = (string)ViewState["id"];
            Query query = new Query("cliente");

            query["documento"] = TDocumento.Text;
            query["nombre"] = TNombre.Text;
            query["telefono"] = TTelefono.Text;
            query["direccion"] = TDireccion.Text;
            query["email"] = TEmail.Text;
            query["cac"] = DCAC.SelectedValue;
            query["tipo"] = DTipo.SelectedValue;

            conector.StartTransaction();
            if (string.IsNullOrEmpty(id))
            {
                if (conector.QueryMod(query.GetInsert()) == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("documento=" + Query.GetValor(ViewState["id"].ToString()))) == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(TDocumento.Text) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }
            conector.Commit();
            Cliente.RemoveCliente((string)ViewState["id"]);
            Cliente.RemoveCliente(TDocumento.Text);
            ((ing)Master).SetResultado(TNombre.Text + " Editado");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void BEliminar_Click(object sender, EventArgs e)
    {
        using (CConector conector = new CConector())
        {
            if (conector.QueryMod("DELETE FROM cliente WHERE documento=" + Query.GetValor(ViewState["id"].ToString())) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }
        }
        ((ing)Master).SetResultado(TNombre.Text + " Eliminado");
    }

    protected void GCliente_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?cdoc=" + GCliente.SelectedDataKey.Value.ToString());
    }
}
