using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class informes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        CUsuario usuario=CUsuario.GetUsuario();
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
            THasta.Text = String.Format("{0:yyyy-MM-dd}", tiempo);
            tiempo= tiempo - span;
            TDesde.Text = String.Format("{0:yyyy-MM-dd}", tiempo);
            HDescargar.Visible = false;
            HTxt.Visible = false;
        }
    }

    protected void BRealizar_Click(object sender, EventArgs e)
    {
        DateTime desde= new DateTime(Convert.ToInt32(TDesde.Text.Substring(0, 4)), Convert.ToInt32(TDesde.Text.Substring(5, 2)), Convert.ToInt32(TDesde.Text.Substring(8, 2)));
        DateTime hasta = new DateTime(Convert.ToInt32(THasta.Text.Substring(0, 4)), Convert.ToInt32(THasta.Text.Substring(5, 2)), Convert.ToInt32(THasta.Text.Substring(8, 2)));
        DateTime minimo = new DateTime(2011, 1, 1);

        TimeSpan span= hasta - desde;
        if(span.TotalDays>60) {

            THasta.Focus();
            LResultados.Text = "Por favor ingrese un rango de fechas menor a 60 días";
            LResultados.ForeColor = System.Drawing.Color.Red;
            return;
        }
        if(minimo>desde) {
            TDesde.Focus();
            LResultados.Text = "Por favor ingrese una fecha valida";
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
        query["Estado de la garantia"] = "ods.datos";
        query["Modelo"] = "telefonomodelo.nombre";
        query["Causal de ingreso"] = "GetProblemas(descripcion.problema)";
        query["MIN"] = "telefono.numero";
        query["Revision"] = "fechas.elaboracion";
        query["Fecha autorizacion reparacion"] = "fechas.autorizacion";
        query["Reparacion"] = "fechas.reparacion";
        query["Devolucion"] = "movimiento.llegadaf";
        query["Guia devolucion"] = "movimiento.guiaf";
        query["Entrega"] = "fechas.salidafinal";
        query["IMEI"] = "TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' from telefono.esn))";
        query["nuevo IMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadofinal.nombre='Cambio de Servicio' OR estadofinal.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
        query["CAC"] = "IF(cac.extra IS NULL, IFNULL((SELECT CONCAT(cps.nombre,' - ',cac.nombre) FROM shared AS cps WHERE cps.parametro1=cac.id AND cps.szReservado IS NULL AND cps.nombre=clienteods.email),cac.nombre), cac.nombre)";
        query["Marca"] = "marca.nombre";
        query["Estado final"] = "estadofinal.nombre";
        query["Estado intermedio"] = "EstadoIntermedio.nombre";
        query["Numero documento"] = "clienteods.documento";
        query["ODS reingreso"] = "(SELECT temptel.id FROM telefono AS temptel LEFT JOIN fechas AS tfec ON (tfec.id=temptel.id) WHERE temptel.id!=ods.numero AND temptel.esn=telefono.esn AND tfec.ingreso>ADDDATE(fechas.ingreso, INTERVAL -30 DAY) ORDER BY tfec.ingreso DESC LIMIT 1)";
        query["Fecha reingreso"] = "(SELECT tfec.ingreso FROM telefono AS temptel LEFT JOIN fechas AS tfec ON (tfec.id=temptel.id) WHERE temptel.id!=ods.numero AND temptel.esn=telefono.esn AND tfec.ingreso>ADDDATE(fechas.ingreso, INTERVAL -30 DAY) ORDER BY tfec.ingreso DESC LIMIT 1)";

        string condicion = "";
        CUsuario usuario= CUsuario.GetUsuario();
        if(usuario.GetGrupo()!=1) {
            string []marcas=  usuario.GetMarcas();
            condicion += " AND (";
            for(int i=0;i<marcas.Length; i++) {
                if (i != 0)
                    condicion += " OR ";
                condicion+= " marca.nombre='" + marcas[i] + "'";
            }
            condicion += " )";
        }

        condicion += " ORDER BY fechas.ingreso";
        string szQuery = query.GetSelect("ods.numero IN (SELECT id FROM fechas WHERE ingreso>='" + TDesde.Text + " 00:00:01' AND ingreso<='" + THasta.Text + " 23:59:59' ) AND empleados.sucursal IS NOT NULL" + condicion, "LEFT JOIN empleados ON (empleados.id=ods.numero) " +
                        "LEFT JOIN fechas ON (fechas.id=ods.numero)  " +
                        "LEFT JOIN telefono ON (telefono.id=ods.numero)  " +
                        "LEFT JOIN shared AS telefonomodelo ON (telefonomodelo.id=telefono.modelo)  " +
                        "LEFT JOIN movimiento ON (movimiento.id=ods.numero)  " +
                        "LEFT JOIN descripcion ON (descripcion.id=ods.numero)  " +
                        "LEFT JOIN clienteods ON (clienteods.ods=ods.numero AND clienteods.documento=usuario) " +
                        "LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)  " +
                        "LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)  " +
                        "LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)  " +
                        "LEFT JOIN shared AS estadofinal ON (estadofinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))  " +
                        "LEFT JOIN shared AS EstadoIntermedio ON (EstadoIntermedio.id=descripcion.estado) ");

        if (desde < (new DateTime(2011, 01, 01))) // es anterior a enero.
        {
            TablasH parser = new TablasH();
            szQuery = parser.BuildFullQuery(szQuery);
        }
        tabla.SetQuery(szQuery);

        tabla.FillGrilla(GResultados, false);
        LResultados.Text = "";
        // LResultados.Text = (tabla.GetNumero()-1) + " Resultados";
        HDescargar.Visible = tabla.GetNumero() > 1;
        HTxt.Visible = tabla.GetNumero() > 1;
    }

    protected void GResultados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1)
        {
            int garantia = 0;
            try {
                garantia= Convert.ToInt32(e.Row.Cells[2].Text);
            } catch (System.FormatException ex) {
                garantia = 0;
            }
            e.Row.Cells[2].Text = "";
            if((garantia&1)==1) {
                e.Row.Cells[2].Text += "Fuera de garantía";
            } else if ((garantia & 2) == 2)
            {
                e.Row.Cells[2].Text += "En periodo de garantía";
            }
            if ((garantia & 8) == 8)
            {
                if (e.Row.Cells[2].Text.Length != 0)
                    e.Row.Cells[2].Text += ",";
                e.Row.Cells[2].Text += "DOA";
            }
            e.Row.Cells[6].Text = CConector.GetDateFormat(e.Row.Cells[6].Text);
            e.Row.Cells[9].Text = CConector.GetDateFormat(e.Row.Cells[9].Text);
        }
    }
}
