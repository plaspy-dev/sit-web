using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class informes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        if (!usuario.CanAccess("Informes"))
        {
            usuario.Redirect();
            return;
        }

        if(!IsPostBack) {

            CTablaSQL tabla = new CTablaSQL("ods");
            tabla.RebuilTable();

            DateTime tiempo = DateTime.Now;
            TimeSpan span = new TimeSpan(30, 0, 0, 0);
            THasta.Text = tiempo.ToShortDateString();
            tiempo= tiempo - span;
            TDesde.Text = tiempo.ToShortDateString();
#if DEBUG
            TDesde.Text= DateTime.Now.ToShortDateString();
#endif
            HDescargar.Visible = false;
            HTxt.Visible = false;

            SMarca.SelectParameters["marcas"].DefaultValue = usuario.GetConcatMarcas();
            SMarca.SelectParameters["grupo"].DefaultValue = usuario.GetGrupo().ToString();
        }
    }

    protected void BRealizar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        DateTime desde= Convert.ToDateTime(TDesde.Text);
        DateTime hasta = Convert.ToDateTime(THasta.Text);

        TimeSpan span= hasta - desde;
        if(span.TotalDays>60) {

            THasta.Focus();
            LResultados.Text = "Por favor ingrese un rango de fechas menor a 60 días";
            LResultados.ForeColor = System.Drawing.Color.Red;
            return;
        }
        
        LResultados.ForeColor = System.Drawing.Color.Black;
        LResultados.Text= "No se encontraron resultados";

        CTablaSQL tabla = new CTablaSQL("ods");
        tabla.RebuilTable();
        tabla.SetID("ODS");
        Query query= tabla.GetQuery();

        query["ODS"] = "ods.numero";
        query["Fecha Ingreso"] = "fechas.ingreso";
        query["Estado de la garantia"] = "CONCAT(IF(ods.datos&1, 'Fuera de garantía', IF(ods.datos&2, 'En periodo de garantía', '')), IF((ods.datos&1 || ods.datos&2) AND  ods.datos&8, ',', ''), IF(ods.datos&8, 'DOA', ''))";
        query["Modelo"] = "telefonomodelo.nombre";
        query["Causal de ingreso"] = "(SELECT GROUP_CONCAT(shared.nombre) FROM shared WHERE shared.nReservado=12 AND shared.szReservado!=-1 AND shared.szReservado&descripcion.problema)";
        query["MIN"] = "telefono.numero";
        query["Fecha de revision"] = "fechas.elaboracion";
        query["Fecha autorizacion reparacion"] = "fechas.autorizacion";
        query["Fecha reparacion"] = "fechas.reparacion";
        query["Fecha devolucion"] = "movimiento.llegadaf";
        query["Guia devolucion"] = "movimiento.guiaf";
        query["Entrega"] = "fechas.salidafinal";
        query["IMEI"] = "TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' from telefono.esn))";
        query["nuevo IMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadofinal.nombre='Cambio de Servicio' OR estadofinal.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
        query["CAC"] = "IF(cac.extra IS NULL, IFNULL((SELECT CONCAT(cps.nombre,' - ',cac.nombre) FROM shared AS cps WHERE cps.parametro1=cac.id AND cps.szReservado IS NULL AND cps.nombre=clienteods.email),cac.nombre), cac.nombre)";
        query["Marca"] = "marca.nombre";
        query["Estado final"] = "estadofinal.nombre";
        query["Motivo"] = "motivo.nombre";
        query["Estado intermedio"] = "IF(estadofinal.nombre IS NULL,EstadoIntermedio.nombre, NULL)";
        query["Numero documento"] = "clienteods.documento";
        query["ODS reingreso"] = "(SELECT temptel.id FROM telefono AS temptel LEFT JOIN fechas AS tfec ON (tfec.id=temptel.id) WHERE temptel.id!=ods.numero AND temptel.esn=telefono.esn AND tfec.ingreso>ADDDATE(fechas.ingreso, INTERVAL -30 DAY) ORDER BY tfec.ingreso DESC LIMIT 1)";
        query["Fecha reingreso"] = "(SELECT tfec.ingreso FROM telefono AS temptel LEFT JOIN fechas AS tfec ON (tfec.id=temptel.id) WHERE temptel.id!=ods.numero AND temptel.esn=telefono.esn AND tfec.ingreso>ADDDATE(fechas.ingreso, INTERVAL -30 DAY) ORDER BY tfec.ingreso DESC LIMIT 1)";
        query["Nombres y apellidos del cliente"] = "clienteods.nombre";
        query["MIN"] = "telefono.numero";
        query["E-Mail"] = "clienteods.email";
        query["Telefono de contacto"] = "clienteods.telefono";
        query["Fecha de envio"] = "movimiento.envio";
        query["Destino de envio"] = "ciudad.nombre";
        query["Modelo de salida"] = "modelon.nombre";

        string condicion = "";
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        if (DMarca.SelectedValue == "0")
        {
            if (usuario.GetGrupo() != 1)
            {
                condicion += " AND modelo.parametro1 IN (";
                for (int i = 1; i < DMarca.Items.Count; i++) { 
                    if (i != 1)
                        condicion += ",";
                    condicion += DMarca.Items[i].Value;
                }
                condicion += " )";
            }
        } else { 
            condicion+=string.Format(" AND modelo.parametro1={0}", DMarca.SelectedValue);
        }
        if(DCAC.SelectedValue!="0")
            condicion += string.Format(" AND empleados.sucursal={0}", DCAC.SelectedValue);

        condicion += " ORDER BY fechas.ingreso";
        string szQuery = query.GetSelect("ods.numero IN (SELECT id FROM fechas WHERE ingreso>='" + CConector.GetMySQLDateFormat(TDesde.Text) + " 00:00:01' AND ingreso<='" + CConector.GetMySQLDateFormat(THasta.Text) + " 23:59:59' ) AND empleados.sucursal IS NOT NULL" + condicion, "LEFT JOIN empleados ON (empleados.id=ods.numero) " +
                        "LEFT JOIN fechas ON (fechas.id=ods.numero)  " +
                        "LEFT JOIN telefono ON (telefono.id=ods.numero)  " +
                        "LEFT JOIN shared AS telefonomodelo ON (telefonomodelo.id=telefono.modelo)  " +
                        "LEFT JOIN movimiento ON (movimiento.id=ods.numero)  " +
                        "LEFT JOIN descripcion ON (descripcion.id=ods.numero)  " +
                        "LEFT JOIN clienteods ON (clienteods.ods=ods.numero AND clienteods.documento=ods.usuario) " +
                        "LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)  " +
                        "LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)  " +
                        "LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)  " +
                        "LEFT JOIN shared AS estadofinal ON (estadofinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))  " +
                        "LEFT JOIN shared AS EstadoIntermedio ON (EstadoIntermedio.id=descripcion.estado) " +
                        "LEFT JOIN shared AS ciudad ON (ciudad.id=movimiento.ciudad) " +
                        "LEFT JOIN shared AS modelon ON (modelon.id=descripcion.nuevo_modelo) " +
                        "LEFT JOIN shared AS motivo ON (motivo.id=descripcion.parametroefinal) "
                        );

        CConector conector= tabla.GetConector();
        TablasH parser = new TablasH(conector);

        MySqlDataReader reader= conector.Query("SELECT ingreso FROM fechas WHERE id=" + parser.m_naLimites[0].ToString());
        if(reader!=null && reader.Read()) {

            DateTime limite = (DateTime)reader[0];
            if (desde < limite) // esta mezclado
            {
                if (hasta < limite)
                // ambas fechas estan en el historico
                    szQuery = parser.ParseQuery(szQuery, 1);
                else 
                    szQuery = parser.BuildFullQuery(szQuery);
            }
        }
        tabla.SetQuery(szQuery);

        tabla.FillGrilla(GResultados, false);
        // LResultados.Text = "";
        LResultados.Text = (tabla.GetNumero()-1) + " Resultados";
        HDescargar.Visible = tabla.GetNumero() > 1;
        HTxt.Visible = tabla.GetNumero() > 1;
        GResultados.EmptyDataText = "No se encontraron resultados";
    }
}
