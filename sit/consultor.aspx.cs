using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class sit_consultor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            Shared.FillDropDown(DCAC, Shared.Tipos.Sucursales);
            Utilidades.SelectInDropDown(DCAC, usuario.GetCaCPrincipal());
            DCAC.Enabled = usuario.CanUpdate();
            BAceptar.Enabled = usuario.CanInsert();
            TDocumento.Focus();

            if (!string.IsNullOrEmpty(Request.QueryString["idCaso"])) {

                Query query = new Query("consultor");

                query += "id";
                query += "cav";
                query += "tipo";
                query += "documento";
                query += "nombres";
                query += "apellidos";
                query += "min";
                query += "direccion";
                query += "telefono";
                query += "movil";
                query += "email";
                query += "falla";
                query += "creacion";
                query += "usuario";
                query += "ods";

                using (CConector conector = new CConector())
                {
                    MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(Request.QueryString["idCaso"])));
                    if (reader != null && reader.Read())
                    {
                        ViewState["id"] = reader["id"].ToString();
                        BAceptar.Enabled = usuario.CanUpdate();
                        PM.Visible = true;

                        DCAC.SelectedValue= reader["cav"].ToString();
                        TDocumento.Text= reader["documento"].ToString();
                        RTipo.SelectedValue= reader["tipo"].ToString();
                        TNombres.Text= reader["nombres"].ToString();
                        TApellidos.Text= reader["apellidos"].ToString();
                        TMIN.Text= reader["min"].ToString();
                        TDireccion.Text= reader["direccion"].ToString();
                        TTelefono.Text= reader["telefono"].ToString();
                        TMovil.Text= reader["movil"].ToString();
                        TCorreo.Text= reader["email"].ToString();
                        TFalla.Text= reader["falla"].ToString();
                        LCreacion.Text= reader["creacion"].ToString();
                        LUsuario.Text = CUsuario.GetNombre(reader["usuario"].ToString());
                        LODS.Text = reader["ods"].ToString();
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
            Query query = new Query("consultor");

            query["cav"] = DCAC.SelectedValue;
            query["documento"] = TDocumento.Text;
            query["tipo"] = RTipo.SelectedValue;
            query["nombres"] = TNombres.Text;
            query["apellidos"] = TApellidos.Text;
            query["min"] = TMIN.Text;
            query["direccion"] = TDireccion.Text;
            query["telefono"] = TTelefono.Text;
            query["movil"] = TMovil.Text;
            query["email"] = TCorreo.Text;
            query["falla"] = TFalla.Text;

            if (string.IsNullOrEmpty(id))
            {
                query["creacion"] = "SYSDATE()";
                query["usuario"] = Usuario.GetInstance().Id;
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            } else { 
                if(conector.QueryMod(query.GetUpdate("id={0}", Query.GetValor(id)))==-1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            ((ing)Master).SetResultado("Se ha editado el caso " + id);
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
}