using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using SDG.EBUS.Motorola;
using MySql.Data.MySqlClient;

public partial class webservices_resultado : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            if (!string.IsNullOrEmpty(Utilidades.QueryString(this, "id"))) {

                Query query = new Query("webservices_bus");

                query += "ods";
                query += "contenido";
                query += "tipo";
                query += "creacion";
                query += "transmision";
                query += "recepcion";
                query += "resultado";
                query += "error";
                query += "nResultado";
                query += "nextTry";
                query += "intentos";
                
                using (CConector conector= new CConector()) {
                    MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Utilidades.QueryString(this,"id")));
                    if (reader != null && reader.Read()) {

                        LODS.Text = reader["ods"].ToString();
                        LContenido.Text = HttpUtility.HtmlEncode(reader["contenido"].ToString()).Replace("\n", "<br/>");
                        ESB.NombreWebService servicio = (ESB.NombreWebService)Convert.ToInt32(reader["tipo"]);
                        LTipo.Text = ESB.GetNombreServicio(servicio);
                        LCreacion.Text = reader["creacion"].ToString();
                        LTransmision.Text = reader["transmision"].ToString();
                        LRecepcion.Text = reader["recepcion"].ToString();
                        LResultado.Text = HttpUtility.HtmlEncode(reader["resultado"].ToString()).Replace("\n", "<br/>");
                        LError.Text = HttpUtility.HtmlEncode(reader["error"].ToString());
                        LResultadoN.Text = reader["nResultado"].ToString();
                        LProximo.Text = reader["nextTry"].ToString();
                        LIntentos.Text = reader["intentos"].ToString();

                        /*switch (servicio) { 
                            case ESB.NombreWebService.MotorolaUpdateCase:
                                RepairData.Value = reader["contenido"].ToString().Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
                                if (LResultado.Text.ToLower().IndexOf("success") == -1 && LResultado.Text.Length>0)
                                {
                                    HVer.Visible = true;
                                    HVer.NavigateUrl = MotorolaUtil.MotorolaRepairURL + "&ResponseKey=" + LResultado.Text.Split(':')[1];
                                }
#if DEBUG
                                PMotorolaUpdate.Visible = true;
#endif
                                break;
                        }*/

                        return;
                    }
                }

            }
            throw new HttpException(404, "Page not found");
        }
    }
}