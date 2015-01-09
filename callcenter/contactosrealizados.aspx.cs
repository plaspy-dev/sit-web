using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class callcenter_contactosrealizados : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        if (!IsPostBack) {
            TDesde.Text = THasta.Text = DateTime.Now.ToShortDateString();
            TDesde.Text += " 00:00";
            THasta.Text += " 23:59";
            if (((ing)Master).RestoreState()) {
                BBuscar_Click(sender, e);
            }
        }
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (!IsValid)
                return;
        } catch { }

        PGrafica.Visible=
        GResultados.Visible = true;

        string estados = "";
        LEstados.Text = "['Estado'";
        if (DResultado.SelectedValue == "0")
        {
            foreach (ListItem item in DResultado.Items) { 
                if(item.Value=="0")
                    continue;
                LEstados.Text += ",'" + item.Text + "'";
            }
        }
        else
        {
            estados= " AND shared.id=" + DResultado.SelectedValue;
            LEstados.Text += ",'" + DResultado.SelectedItem.Text + "'";
        }
        LEstados.Text += ",'Llamadas']";


        string condicion = "WHERE "
                                    + " seguimiento_telefonico.fecha BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')"
                                    + " AND (@resultado=0 OR @resultado=seguimiento_telefonico.estado)"
                                    + " AND (@usuario=0 OR @usuario=seguimiento_telefonico.contactadopor)"
                                    + " AND (@mensajero=0 OR @mensajero=seguimiento_domicilio.mensajero)"
                                    + " AND (@ciudad=0 OR @ciudad=ods.ciudad)"
                                    + " AND (@cac=0 OR @cac=empleados.sucursal)";
        condicion= condicion.Replace("@cac", DCAC.SelectedValue)
            .Replace("@resultado", DResultado.SelectedValue)
            .Replace("@desde", Query.GetValor(TDesde.Text))
            .Replace("@hasta", Query.GetValor(THasta.Text))
            .Replace("@usuario", DUsuario.SelectedValue)
            .Replace("@mensajero", DMensajero.SelectedValue)
            .Replace("@ciudad", DCiudad.SelectedValue);

        string query= "SELECT usuario.nombre,COUNT(t.id) AS total"
        + " FROM shared "
        +" LEFT JOIN ("
        + " 	SELECT seguimiento_telefonico.contactadopor AS id,contactadopor.nombre"
                                +" FROM seguimiento_telefonico"
                                +" LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)"
                                + " LEFT JOIN usuarios AS contactadopor ON (contactadopor.id=seguimiento_telefonico.contactadopor)"
                                +" LEFT JOIN empleados ON (empleados.id=seguimiento_telefonico.ods)"
                                +" LEFT JOIN ods ON (ods.numero=seguimiento_telefonico.ods)"
                                +" LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)"
                                + condicion
                     	        +" GROUP BY contactadopor.id"
        +" ) AS usuario ON (true)"
        +" LEFT JOIN ("
        + " 	SELECT seguimiento_telefonico.contactadopor AS usuario,seguimiento_telefonico.estado, seguimiento_telefonico.id"
                                +" FROM seguimiento_telefonico"
                                +" LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)"
                                + " LEFT JOIN usuarios AS contactadopor ON (contactadopor.id=seguimiento_telefonico.contactadopor)"
                                +" LEFT JOIN empleados ON (empleados.id=seguimiento_telefonico.ods)"
                                +" LEFT JOIN ods ON (ods.numero=seguimiento_telefonico.ods)"
                                +" LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)"
                                + condicion
        +" ) AS t ON (t.usuario=usuario.id AND t.estado=shared.id)"
        +" WHERE "
        +" shared.nReservado=10001 "
        +" AND shared.szReservado IS NULL"
        + estados
        +" GROUP BY shared.id,usuario.id"
        +" ORDER BY usuario.nombre,shared.nombre";
        
        // LEstados.Text = query;

        string usuarioactual = "";
        using (CConector conector = new CConector()) {
            
            MySqlDataReader reader= conector.Query(query);
            if (reader != null)
            {
                int total = 0;
                while (reader.Read())
                {
                    if (usuarioactual != reader["nombre"].ToString()) {
                        if (usuarioactual.Length != 0)
                        {
                            LEstados.Text += "," + total.ToString() + "]";
                            total = 0;
                        }
                        usuarioactual = reader["nombre"].ToString();
                        LEstados.Text += ",['" + usuarioactual + "'";
                    }
                    total+=Convert.ToInt32(reader["total"]);
                    LEstados.Text += "," + reader["total"].ToString();
                }
                if (LEstados.Text.Length > 0)
                {
                    LEstados.Text += "," + total.ToString() + "]";
                }
            }
        }
        ((ing)Master).SetPrintFile(GridUtils.GetRowsCount(GResultados, LTotal) == 0 ? null : "contactosrealizados.html", true);
    }
    protected void GResultados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName) { 
            case "domicilio":
                UCDomicilio.Show(e.CommandArgument.ToString());
                break;
            case "pqr":
                UCPQR.Show(e.CommandArgument.ToString());
                break;
        }
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
    }
}
