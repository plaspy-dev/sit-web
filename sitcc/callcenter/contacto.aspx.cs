using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Data.Common;
using System.Collections;

public partial class callcenter_contacto : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Panel2.Visible = false;
            LMensaje.Text = Request["m"];
            if (!string.IsNullOrEmpty(Request.QueryString["ods"]))
            {
                TODS.Text = Request.QueryString["ods"];
                Buscar_Click(null, null);
            }
            DEstado.Focus();
        }
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        string entrega = "";
        string codigo = "";
        string estadointermedio = "";
        string entregadopor = "";

        using (CConector conector = new CConector())
        {
            TablasH parser = new TablasH(conector);

            LCondicionIngreso.Text = "";
            LCiudad.Text = "";
            LModelo.Text = "";
            LMarca.Text = "";
            LIMEI.Text = "";
            LMIN.Text = "";
            LIngreso.Text = "";
            LCAC.Text = "";
            LFallas.Text = "";
            LEstadoFinal.Text = "";
            LNIMEI.Text = "";
            LNModelo.Text = "";
            LNombre.Text = "";
            LEMail.Text = "";
            LTelefono.Text = "";
            LDireccion.Text = "";
            LFCompra.Text = "";
            LTotal.Text = "";
            LSintomas.Text = "";
            LReparacion.Text = "";
            LObservacionesReparacion.Text = "";
            LComentariosUsuario.Text = "";

            MySqlDataReader reader = conector.Query(parser.ParseQuery("SELECT ods.numero,ods.observacionUsuario,shared.nombre AS ciudad,CONCAT(IF(ods.datos&1, 'Fuera de garantía', IF(ods.datos&2, 'En periodo de garantía', '')), IF((ods.datos&1 || ods.datos&2) AND  ods.datos&8, ',', ''), IF(ods.datos&8, 'DOA', '')) AS condicion_ingreso FROM ods LEFT JOIN shared ON (shared.id=ods.ciudad) WHERE ods.numero=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LCiudad.Text = reader["ciudad"].ToString();
                Conector.SelectInComboText(DCiudad, reader["ciudad"].ToString());
                LCondicionIngreso.Text = reader["condicion_ingreso"].ToString();
                LObservacionesReparacion.Text = reader["observacionUsuario"].ToString();

                Panel2.Visible = true;
            }
            else
            {
                if (reader == null)
                {
                    LMensaje.Text = conector.GetLastError();
                }
                else
                {
                    LMensaje.Text = "No se encontro la orden de servicio numero '" + TODS.Text + "'";
                    TODS.Focus();
                }
                return;
            }
            // esta es una 

            reader = conector.Query(parser.ParseQuery("SELECT modelo.nombre AS modelo,marca.nombre AS marca,telefono.esn AS imei,telefono.numero AS MIN,telefono.compra FROM telefono LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1) WHERE telefono.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                CUsuario usuario = (CUsuario)Usuario.GetUsuario();
                LModelo.Text = reader["modelo"].ToString();
                LMarca.Text = reader["marca"].ToString();
                LIMEI.Text = reader["imei"].ToString().Substring(5);
                LMIN.Text = reader["MIN"].ToString();
                LFCompra.Text = Conector.GetFromMySQLDate(reader["compra"]);
            }

            reader = conector.Query(parser.ParseQuery("SELECT ingreso,entrega FROM fechas WHERE id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LIngreso.Text = reader["ingreso"].ToString();
                // LDevolucion.Text = reader["entrega"].ToString();
                entrega = reader["entrega"].ToString();
            }


            reader = conector.Query(parser.ParseQuery("SELECT shared.nombre AS sucursal,shared.szReservado AS codigo,empleados.entregadopor FROM empleados LEFT JOIN shared ON (shared.id=empleados.sucursal) WHERE empleados.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LCAC.Text = reader["sucursal"].ToString();
                codigo = reader["codigo"].ToString();
                entregadopor = reader["entregadopor"].ToString();
            }

            Query descripcion = new Query("descripcion");

            descripcion["problema"] = "GetProblemas(descripcion.problema)";
            descripcion["estado"] = "shared.nombre";
            descripcion["repuestos"] = "shared.parametro1";
            descripcion["pendiente"] = "descripcion.pendiente";
            descripcion["estadof"] = "estadof.nombre";
            // descripcion["argumentos"] = "SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1)";
            descripcion["NIMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadof.nombre='Cambio de Servicio' OR estadof.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
            descripcion["NModelo"] = "modelon.nombre";
            descripcion += "observacionesUsuario";

            reader = conector.Query(parser.ParseQuery(descripcion.GetSelect("descripcion.id=" + Query.GetValor(TODS.Text), "LEFT JOIN shared ON (shared.id=descripcion.estado) LEFT JOIN shared AS estadof ON (estadof.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) LEFT JOIN shared AS modelon ON (modelon.id=descripcion.nuevo_modelo) "), TODS.Text));
            if (reader != null && reader.Read())
            {
                LFallas.Text = reader["problema"].ToString();
                estadointermedio = reader["estado"].ToString();
                if (reader["repuestos"].ToString() == "1")
                    estadointermedio += " : " + reader["pendiente"].ToString();
                LEstadoFinal.Text = reader["estadof"].ToString();
                /*if (reader["estadof"].ToString() != reader["argumentos"].ToString())
                    LEstadoFinal.Text += "<br/>" + reader["argumentos"].ToString();*/
                LNIMEI.Text = reader["NIMEI"].ToString();
                LNModelo.Text = reader["NModelo"].ToString();
                LComentariosUsuario.Text = reader["observacionesUsuario"].ToString();
            }

            LSintomas.Text = "";

            int partes = 0;
            Decimal totalfactura = 0;
            string szSintomas = "";
            string szReparacion = "";
            ArrayList sintomas = new ArrayList();
            ArrayList reparaciones = new ArrayList();

            Query qPartes = new Query("partes");

            qPartes["partesautorizado"] = "CAST(partes.autorizado AS UNSIGNED)";
            qPartes["partesvalor"] = "items.valor";
            qPartes["partesdsintoma"] = "sintoma.descripcion";
            qPartes["partesdreparacion"] = "reparacion.descripcion";

            /*qPartes["partessintoma"] = "sintoma.nombre";
            qPartes["partesreparacion"] = "reparacion.nombre";
            qPartes["partesitem"] = "items.nombre";
            qPartes["partesdparte"] = "items.descripcion";*/

            reader = conector.Query(qPartes.GetSelect("partes.ods=" + Query.GetValor(TODS.Text)
                , "LEFT JOIN shared AS sintoma ON (sintoma.id=partes.csintoma)"
                + " LEFT JOIN shared AS reparacion ON (reparacion.id=partes.creparacion)"
                + " LEFT JOIN items ON (items.id=partes.numeroparte)"
                ));

            if (reader != null)
            {
                while (reader.Read())
                {
                    try
                    {
                        if (reader["partesautorizado"].ToString() == "1")
                            totalfactura += Convert.ToDecimal(reader["partesvalor"]);
                    }
                    catch { }
                    bool found = false;
                    for (int i = 0; i < sintomas.Count; i++)
                    {
                        if (sintomas[i].ToString() == reader["partesdsintoma"].ToString())
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        sintomas.Add(reader["partesdsintoma"].ToString());

                    string reparacion = reader["partesdreparacion"].ToString();
                    int pos = reparacion.LastIndexOf("?");
                    if (pos != -1)
                        reparacion = reparacion.Substring(0, pos);
                    found = false;
                    for (int i = 0; i < reparaciones.Count; i++)
                    {
                        if (reparaciones[i].ToString() == reparacion)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        reparaciones.Add(reparacion);
                    }
                    partes++;
                }
            }

            for (int i = 0; i < sintomas.Count; i++)
            {
                if (i > 0)
                {
                    if (i == sintomas.Count - 1)
                        szSintomas += " y ";
                    else szSintomas += ", ";
                }
                szSintomas += sintomas[i];
            }
            for (int i = 0; i < reparaciones.Count; i++)
            {
                if (i > 0)
                {
                    if (i == reparaciones.Count - 1)
                        szReparacion += " y ";
                    else szReparacion += ", ";
                }
                szReparacion += reparaciones[i];
            }

            if (szSintomas.Length != 0)
                szSintomas = "Al momento de la revisi&oacute;n se evidencia " + szSintomas + ".";
            if (szReparacion.Length != 0)
                szReparacion = "Se realiz&oacute; " + szReparacion + ".";

            LTotal.Text = string.Format("{0:C0}", totalfactura);
            LSintomas.Text = szSintomas;
            LReparacion.Text = szReparacion;

            reader = conector.Query(parser.ParseQuery("SELECT nombre,email,telefono,direccion FROM clienteods WHERE ods=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                TTitular.Text= TNombreContacto.Text= LNombre.Text = reader["nombre"].ToString();
                TEmail.Text= LEMail.Text = reader["email"].ToString();
                TTelefonoPQR.Text= TTelefono.Text= LTelefono.Text = reader["telefono"].ToString();
                TDireccion.Text= LDireccion.Text = reader["direccion"].ToString();
            }

            // reservamos la ODS
            Query query = new Query("seguimiento_telefonico_en_proceso");

            query += "agente";
            query += "fecha";
            query += "estado";

            bool reservar = true;
            bool existe = false;

            reader= conector.Query(query.GetSelect("ods=" + Query.GetValor(TODS.Text)));
            if (reader != null && reader.Read())
            {
                existe = true;
                if (reader["agente"].ToString()!=Usuario.GetInstance().GetID())
                {
                    reservar = false;
                    PAlerta.Visible = true;
                    if (reader["estado"] == DBNull.Value)
                    {
                        PAlertaInside.CssClass = "ui-state-error ui-corner-all";
                        LAlerta.Text = string.Format("Usuario en proceso de contacto desde {0} por {1}", reader["fecha"].ToString(), CUsuario.GetNombre(reader["agente"].ToString()));
                    }
                    else
                    {
                        PAlertaInside.CssClass = "ui-state-highlight ui-corner-all";
                        LAlerta.Text = string.Format("Usuario contactado el '{0}' por {1}", reader["fecha"].ToString(), CUsuario.GetNombre(reader["agente"].ToString()));
                    }
                }
            } 
            if(reservar) {
                
                ViewState["reservada"] = true;
                query["agente"] = Usuario.GetInstance().GetID();
                query["fecha"] = "SYSDATE()";
                query["estado"] = "";

                if (existe)
                {
                    conector.Query(query.GetUpdate("ods=" + Query.GetValor(TODS.Text)));
                }
                else
                {
                    query["ods"] = TODS.Text;
                    conector.Query(query.GetInsert());
                }

            }
        }

        // ViewState["ods"] =TODS.Text;

        ViewState["ods"]=
        SSeguimiento.SelectParameters["ods"].DefaultValue = 
        SSeguimiento.DeleteParameters["ods"].DefaultValue = TODS.Text;
    }

    protected string AgregarDomicilio(CConector conector) {
        
        Query query = new Query("seguimiento_telefonico");

        query["contactado"] = TContactada.Text;
        query["observaciones"] = TObservaciones.Text;
        query["estado"] = DEstado.SelectedValue;

        string id = "";

        if (GSeguimiento.SelectedIndex == -1)
        {
            query["ods"] = ViewState["ods"].ToString();
            query["fecha"] = "SYSDATE()";
            query["contactadopor"] = Usuario.GetInstance().GetID();

            int res=conector.QueryMod(query.GetInsert(), true);
            if ( res== -1)
            {
                LMensaje.Text = conector.GetLastError();
                return null;
            }
            id = res.ToString();

            // actualizamos al ultimo que ahora es este.
            query = new Query("seguimiento_telefonico");
            query["ultimo"] = "1";

            if (conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor(ViewState["ods"].ToString())
                                            + " AND ultimo IS NULL AND id!=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return null;
            }
        }
        else
        {
            id = GSeguimiento.SelectedDataKey.Value.ToString();
            if (conector.QueryMod(query.GetUpdate("id=" + id)) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return null;
            }

            // eliminamos las opciones adicionales al seguimiento
            if (conector.QueryMod("DELETE FROM seguimiento_domicilio WHERE seguimiento=" + id) == -1) {
                
                LMensaje.Text = conector.GetLastError();
                return null;
            }

            if (conector.QueryMod("DELETE FROM seguimiento_pqr WHERE seguimiento=" + id) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return null;
            }
        }
        if (conector.InsertModificacionWeb(ViewState["ods"].ToString()) == -1)
        {
            LMensaje.Text = conector.GetLastError();
            return null;
        }
        
        if (ViewState["reservada"] != null)
        {
            query = new Query("seguimiento_telefonico_en_proceso");
            query["estado"] = "1";
            query["agente"] = Usuario.GetInstance().GetID();
            if (conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor(ViewState["ods"].ToString()))) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return null;
            }
        }
        return id;
    }

    protected void BAgregar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        Shared item = Shared.Get(DEstado.SelectedValue);
        if ((item.parametro1.Value & 2) == 2) { // es un domicilio
            PDomicilio.Visible = true;
            return;
        } else if ((item.parametro1.Value & 4) == 4)
        { // es una queja
            PPQR.Visible = true;
            return;
        }
        // la version estandar
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            if(string.IsNullOrEmpty(AgregarDomicilio(conector)))
                return;
            conector.Commit();
            Response.Redirect(Request.Url.ToString() + "&m=Seguimiento agregado");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.ToString());
    }

    protected void GSeguimiento_SelectedIndexChanged(object sender, EventArgs e)
    {
        CConector.SelectInComboText(DEstado, HttpUtility.HtmlDecode(GSeguimiento.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GSeguimiento, "Respuesta")].Text).Trim());
        TContactada.Text = HttpUtility.HtmlDecode(GSeguimiento.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GSeguimiento, "Persona contactada")].Text).Trim();
        TObservaciones.Text = HttpUtility.HtmlDecode(GSeguimiento.SelectedRow.Cells[Utilidades.GetGridColumnIndex(GSeguimiento, "Observaciones")].Text).Trim();

        if((Shared.Get(DEstado.SelectedValue).parametro1&2)==2) {
            
            BVer.Visible = true;
            BVer.Text = "Domicilio";
            Query query = new Query("seguimiento_domicilio");
            using (CConector conector = new CConector()) {

                query+="contato";
                query+="direccion";
                query+="barrio";
                query+="ciudad";
                query+="telefono";
                query+="fecha";
                query+="mensajero";

                MySqlDataReader reader= conector.Query(query.GetSelect("seguimiento=" + GSeguimiento.SelectedDataKey.Value.ToString()));
                if(reader!=null && reader.Read()) {
                    TNombreContacto.Text= reader["contato"].ToString();
                    TDireccion.Text= reader["direccion"].ToString();
                    TBarrio.Text = reader["barrio"].ToString();
                    TTelefono.Text = reader["telefono"].ToString();
                    TFecha.Text = ((DateTime)reader["fecha"]).ToShortDateString() + " " + ((DateTime)reader["fecha"]).ToString("hh:mm");
                    Conector.SelectInDropDown(DCiudad, reader["ciudad"]);
                    Conector.SelectInDropDown(DMensajero, reader["mensajero"]);
                }
            }
        } else if ((Shared.Get(DEstado.SelectedValue).parametro1 & 4) == 4)
        {
            BVer.Visible = true;
            BVer.Text = "PQR";
            Query query = new Query("seguimiento_pqr");
            using (CConector conector = new CConector())
            {

                query += "titular";
                query += "telefono";
                query += "email";
                query += "motivo";

                MySqlDataReader reader = conector.Query(query.GetSelect("seguimiento=" + GSeguimiento.SelectedDataKey.Value.ToString()));
                if (reader != null && reader.Read())
                {
                    TTitular.Text = reader["titular"].ToString();
                    TTelefonoPQR.Text = reader["telefono"].ToString();
                    TEmail.Text = reader["email"].ToString();
                    TMotivo.Text = reader["motivo"].ToString();
                }
            }
        } else {
            BVer.Visible = false;
        }
    }

    protected void BAceptarDomicilio_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        // la version estandar
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            string id = AgregarDomicilio(conector);
            if (string.IsNullOrEmpty(id))
                return;

            Query query = new Query("seguimiento_domicilio");
            
            query["contato"] = TNombreContacto.Text;
            query["direccion"] = TDireccion.Text;
            query["barrio"] = TBarrio.Text;
            query["ciudad"] = DCiudad.SelectedValue;
            query["telefono"] = TTelefono.Text;
            query["fecha"] = Conector.GetMySQLDateFormat(TFecha.Text, true);
            query["mensajero"] = DMensajero.SelectedValue;
            query["seguimiento"] = id;

            if (conector.QueryMod(query.GetInsert()) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return;
            }
            conector.Commit();
            Response.Redirect(Request.Url.ToString() + "&m=Seguimiento agregado");
        }
    }

    protected void BCancelarDomicilio_Click(object sender, EventArgs e)
    {
        PDomicilio.Visible = false;
    }
    protected void BAceptarPQR_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        // la version estandar
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            string id = AgregarDomicilio(conector);
            if (string.IsNullOrEmpty(id))
                return;

            Query query = new Query("seguimiento_pqr");

            query["titular"] = TTitular.Text;
            query["telefono"] = TTelefonoPQR.Text;
            query["email"] = TEmail.Text;
            query["motivo"] = TMotivo.Text;
            query["seguimiento"] = id;

            if (conector.QueryMod(query.GetInsert()) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return;
            }
            conector.Commit();
            Response.Redirect(Request.Url.ToString() + "&m=Seguimiento agregado");
        }
    }
    protected void BCancelarPQR_Click(object sender, EventArgs e)
    {
        PPQR.Visible = false;
    }
    
    protected void SSeguimiento_Deleting(object sender, SqlDataSourceCommandEventArgs e)
    {
        e.Command.Parameters["ods"].Value = ViewState["ods"].ToString();
        /*foreach (DbParameter P in e.Command.Parameters)
        {
            LMensaje.Text += P.ParameterName + "->";
            LMensaje.Text += P.DbType.ToString() + "->";
            LMensaje.Text += P.Value.ToString() + "<br />";
        }*/
    }
}
