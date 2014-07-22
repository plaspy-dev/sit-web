using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class administrador_configuracion : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CEstado.DataBind();
            string []estados=Configuracion.GetEstados().Split(',');
            for (int i = 0; i < estados.Length; i++) {
                ListItem item= CEstado.Items.FindByValue(estados[i]);
                if (item != null) 
                    item.Selected = true;
            }
        }
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();

            string elementos = "0";

            for (int i = 0; i < CEstado.Items.Count; i++)
            {
                if (CEstado.Items[i].Selected)
                {
                    elementos += "," + CEstado.Items[i].Value;
                }
            }

            Query query = new Query("shared");

            query["nombre"] = elementos;
            query["nReservado"] = "10003";

            // borramos la configuracion actual.
            if (conector.QueryMod(query.GetDelete("nReservado=10003")) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return;
            }

            // agregamos la configuracion nueva
            if (conector.QueryMod(query.GetInsert()) == -1) {
                LMensaje.Text = conector.GetLastError();
                return;
            }

            conector.Commit();
            Configuracion.RemoveEstados();
            LMensaje.Text = "Configuración guardada.";
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
}
