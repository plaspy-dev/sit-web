using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Collections;
using System.IO;
using SDG.EBUS.Samsung;

public partial class fabricante_ods : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        P2.Visible = false;
        LMensaje.Text = Request["mensaje"];
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            PObservacionesUsuario.Visible = usuario.CanInsert();
            RF.Visible = usuario.CanPrint();
            if (!string.IsNullOrEmpty(Utilidades.QueryString(this, "ods")))
            {
                TODS.Text = Utilidades.QueryString(this, "ods");
                Buscar_Click(null, null);
            }
            TODS.Focus();
        }
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        Validate();
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if (!IsValid)
            return;
        string estado = "";
        string entrega = "";
        string codigo = "";
        string revision = "";
        string estadointermedio = "";
        string entregadopor = "";

        using (CConector conector = new CConector())
        {
            TablasH parser = new TablasH();

            LODS.Text = "";
            LCondicionIngreso.Text = "";
            LCiudad.Text = "";
            LModelo.Text = "";
            LMarca.Text = "";
            LIMEI.Text = "";
            LMIN.Text = "";
            LIngreso.Text = "";
            LReparacion.Text = "";
            LEntrega.Text = "";
            LRevision.Text = "";
            LCAC.Text = "";
            LFallas.Text = "";
            LEstadoFinal.Text = "";
            LNIMEI.Text = "";
            LNModelo.Text = "";
            LEnvio.Text = "";
            LLlegada.Text = "";
            LGuiaE.Text = "";
            LDestino.Text = "";
            LRecepcion.Text = "";
            LDevolucion.Text = "";
            LGuiaD.Text = "";
            LRetorno.Text = "";
            LEstado.Text = "";
            LNombre.Text = "";
            LEMail.Text = "";
            LTelefono.Text = "";
            LDireccion.Text = "";
            LFCompra.Text = "";
            LEntregadoA.Text = "";
            // LComentariosUsuario.Text = "";
            LAccionReparacion.Text = "";
            LFallaT.Text = "";
            PFallaT.Visible = false;

            MySqlDataReader reader = conector.Query(parser.ParseQuery("SELECT ods.numero,CASE WHEN ods.datos&16 THEN 'Para validación DOA' WHEN ods.datos&8 THEN 'Para validación DOA' WHEN ods.datos&2 THEN 'Para validación de garantía' WHEN ods.datos&1 THEN 'Fuera de garantía' END AS condicion_ingreso,ods.observacionUsuario FROM ods WHERE ods.numero=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {

                LODS.Text = reader["numero"].ToString();
                LCondicionIngreso.Text = reader["condicion_ingreso"].ToString();
                LObservacionesUsuario.Text = reader["observacionUsuario"].ToString();

                P2.Visible = true;
            }
            else
            {
                if (reader == null)
                {
                    LMensaje.Text = conector.LastError;
                }
                else
                {
                    LMensaje.Text = "No se encontro la orden de servicio numero '" + TODS.Text + "'";
                    TODS.Focus();
                }
                return;
            }

            Shared cac = null;
            string marcaId = "";

            Query query = new Query("telefono");

            query["modelo"] = "modelo.nombre";
            query["marcaId"] = "marca.id";
            query["marca"] = "marca.nombre";
            query["imei"] = "telefono.esn";
            query["MIN"] = "telefono.numero";
            query["compra"] = "telefono.compra";
            query += "prestamo_motivo";
            query += "prestamo_imei";
            query += "prestamo_modelo";

            reader = conector.Query(parser.ParseQuery(query.GetSelect("telefono.id = " + Query.GetValor(TODS.Text), "LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)"), TODS.Text));
            if (reader != null && reader.Read())
            {
                marcaId = reader["marcaId"].ToString();
                if (!usuario.CanAccessMark(marcaId))
                {
                    LODS.Text = "";
                    LCiudad.Text = "";
                    P2.Visible = false;
                    LMensaje.Text = "Acceso denegado";
                    TODS.Focus();
                    return;
                }
                LModelo.Text = reader["modelo"].ToString();
                LMarca.Text = reader["marca"].ToString();
                LIMEI.Text = reader["imei"].ToString().Substring(5);
                LMIN.Text = reader["MIN"].ToString();
                LFCompra.Text = Query.GetFromMySQLDate(reader["compra"]);

                LMotivoPrestamo.Text= Shared.Get(reader["prestamo_motivo"].ToString()).Nombre;
                LIMEIPrestamo.Text= reader["prestamo_imei"].ToString();
                LModeloPretamo.Text= Shared.Get(reader["prestamo_modelo"].ToString()).Nombre;
            }

            query = new Query("fechas");

            query += "ingreso";
            query["reparacion"]= "reparacionv";
            query += "salidafinal";
            query += "entrega";
            query += "elaboracion";

            reader = conector.Query(parser.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
            if (reader != null && reader.Read())
            {
                LIngreso.Text = reader["ingreso"].ToString();
                LReparacion.Text = reader["reparacion"].ToString();
                LEntrega.Text = reader["salidafinal"].ToString();
                // LDevolucion.Text = reader["entrega"].ToString();
                entrega = reader["entrega"].ToString();
                LRevision.Text = revision = Query.GetFromMySQLDate(reader["elaboracion"]);
            }
            
            reader = conector.Query(parser.ParseQuery("SELECT empleados.sucursal,empleados.entregadopor FROM empleados WHERE empleados.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                cac= Shared.Get(reader["sucursal"].ToString());
                LCAC.Text = cac.Nombre;
                LCiudad.Text = cac.Descripcion;
                codigo = cac.szReservado;
                entregadopor = reader["entregadopor"].ToString();
                if (!string.IsNullOrEmpty(entregadopor)) {
                    string nombreusuario = CUsuario.GetNombre(entregadopor);
                    switch (nombreusuario.ToLower()) {
                        case "zona franca":
                        case "domicilio":
                        case "caducado":
                            LEntregadoA.Text = nombreusuario;
                            break;
                    }
                }
            }

            Query descripcion = new Query("descripcion");

            descripcion["problema"] = "GetProblemas(descripcion.problema)";
            descripcion["estado"] = "shared.nombre";
            descripcion["repuestos"] = "shared.parametro1";
            descripcion["pendiente"] = "descripcion.pendiente";
            descripcion["estadof"] = "estadof.nombre";
            descripcion["argumentos"] = "SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1)";
            descripcion["NIMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadof.nombre='Cambio de Servicio' OR estadof.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
            descripcion["NModelo"] = "modelon.nombre";
            // descripcion += "observacionesUsuario";
            descripcion += "doa";
            descripcion += "doa_obs";

            reader = conector.Query(parser.ParseQuery(descripcion.GetSelect("descripcion.id=" + Query.GetValor(TODS.Text), "LEFT JOIN shared ON (shared.id=descripcion.estado) LEFT JOIN shared AS estadof ON (estadof.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) LEFT JOIN shared AS modelon ON (modelon.id=descripcion.nuevo_modelo) "), TODS.Text));
            if (reader != null && reader.Read())
            {
                LFallas.Text = reader["problema"].ToString();
                estadointermedio = reader["estado"].ToString();
                if (reader["repuestos"].ToString() == "1")
                    estadointermedio += " : " + reader["pendiente"].ToString();
                LEstadoFinal.Text = reader["estadof"].ToString();
                if (reader["estadof"].ToString() != reader["argumentos"].ToString() && string.IsNullOrEmpty(reader["argumentos"].ToString()))
                    LEstadoFinal.Text += " - " + reader["argumentos"].ToString();
                LNIMEI.Text = reader["NIMEI"].ToString();
                LNModelo.Text = reader["NModelo"].ToString();
                // LComentariosUsuario.Text = reader["observacionesUsuario"].ToString();
                
                PDOA.Visible = reader["doa"] != DBNull.Value;
                if (reader["doa"] != DBNull.Value)
                {
                    LDOA.Text = reader["doa"].ToString() == "1" ? "Si" : "No";
                    LDOAD.Text = reader["doa_obs"].ToString();
                }
                if (LEstadoFinal.Text.Length > 0 && LReparacion.Text.Length>0)
                    estadointermedio = LEstadoFinal.Text;
            }

            LSintomas.Text = "";

            int partes = 0;
            Decimal totalfactura = 0;
            string szSintomas = "";
            string szReparacion = "";
            string szFallaT = "";
            List<string> sintomas = new List<string>();
            List<string> reparaciones = new List<string>();
            List<string> fallas = new List<string>();

            Query qPartes = new Query("partes");

            qPartes["partesautorizado"] = "CAST(partes.autorizado AS UNSIGNED)";
            qPartes["partesvalor"] = "partes.precio";
            qPartes["partesdsintoma"] = "sintoma.descripcion";
            qPartes["partesdreparacion"] = "reparacion.descripcion";
            qPartes["falla"] = "falla.descripcion";

            /*qPartes["partessintoma"] = "sintoma.nombre";
            qPartes["partesreparacion"] = "reparacion.nombre";
            qPartes["partesitem"] = "items.nombre";
            qPartes["partesdparte"] = "items.descripcion";*/

            reader = conector.Query(qPartes.GetSelect("partes.ods=" + Query.GetValor(TODS.Text)
                , "LEFT JOIN shared AS sintoma ON (sintoma.id=partes.csintoma)"
                + " LEFT JOIN shared AS falla ON (falla.id=partes.cfalla)"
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

                    string valor = reader["falla"].ToString();
                    if (!string.IsNullOrEmpty(valor) && !fallas.Contains(valor))
                        fallas.Add(valor);

                    valor = reader["partesdsintoma"].ToString();
                    if (!string.IsNullOrEmpty(valor) && !sintomas.Contains(valor))
                        sintomas.Add(valor);

                    valor = reader["partesdreparacion"].ToString().Split('?')[0];
                    if (!string.IsNullOrEmpty(valor) && !reparaciones.Contains(valor))
                        reparaciones.Add(valor);
                    partes++;
                }
            }

            szSintomas= string.Join(", ", sintomas);
            szReparacion = string.Join(", ", reparaciones);
            szFallaT = string.Join(", ", fallas);
            
            if (szSintomas.Length != 0)
                szSintomas = "Al momento de la revisi&oacute;n se evidencia " + szSintomas + ".";
            if (szReparacion.Length != 0)
                szReparacion = "Se realiz&oacute; " + szReparacion + ".";

            // LTotal.Text = string.Format("{0:C0}", totalfactura);
            LSintomas.Text = szSintomas;
            LAccionReparacion.Text = szReparacion;
            LFallaT.Text = szFallaT;
            PFallaT.Visible = LFallaT.Text.Length > 0;

            /*reader = conector.Query(parser.ParseQuery("SELECT shared.nombre AS sintoma,shared.descripcion AS descripcion FROM partes LEFT JOIN shared ON (shared.id=partes.csintoma) WHERE partes.ods=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null)
            {
                while (reader.Read()) {
                    if (LSintomas.Text.Length > 0)
                        LSintomas.Text += "<br/>";
                    LSintomas.Text += reader["sintoma"].ToString() + " - " +reader["descripcion"].ToString();
                }
            }*/

            reader = conector.Query(parser.ParseQuery("SELECT envio,llegada,enviof,guia,guiaf,llegadaf,destino.nombre AS destino,retorno.nombre AS retorno FROM movimiento LEFT JOIN shared AS destino ON (destino.id=movimiento.ciudad) LEFT JOIN shared AS retorno ON (retorno.id=movimiento.ciudadf) WHERE movimiento.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LEnvio.Text = Query.GetFromMySQLDate(reader["envio"]);
                LLlegada.Text = Query.GetFromMySQLDate(reader["enviof"]);
                LGuiaE.Text = reader["guia"].ToString();
                LDestino.Text = reader["destino"].ToString();

                LRecepcion.Text = Query.GetFromMySQLDate(reader["llegada"]);
                LDevolucion.Text = Query.GetFromMySQLDate(reader["llegadaf"]);
                LGuiaD.Text = reader["guiaf"].ToString();
                LRetorno.Text = reader["retorno"].ToString();
            }

            // no tiene envio
            PEnvio.Visible = LEnvio.Text.Length != 0 || LDevolucion.Text.Length != 0 ||
                LLlegada.Text.Length != 0 || LRecepcion.Text.Length != 0 ||
                LGuiaE.Text.Length != 0 || LGuiaD.Text.Length != 0;

            reader = conector.Query(parser.ParseQuery("SELECT nombre,email,telefono,direccion,tipo FROM clienteods WHERE ods=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LNombre.Text = reader["nombre"].ToString();
                LEMail.Text = reader["email"].ToString();
                LTelefono.Text = reader["telefono"].ToString();
                LDireccion.Text = reader["direccion"].ToString();

                if (LEntregadoA.Text.Length == 0)
                {
                    if ((string.IsNullOrEmpty(cac.szReservado) && LLlegada.Text.Length > 0)
                        || (!string.IsNullOrEmpty(cac.szReservado)) && LEntrega.Text.Length > 0)
                    {
                        LEntregadoA.Text = reader["tipo"].ToString() == "21530" ? "Distribuidor" : "Cliente";
                    }
                }
            }

            if (usuario["archivo"] == "1")
            {
                List<Miscelaneos> digializacion = new List<Miscelaneos>();
                query = new Query("digitalizacion");

                query["archivo"] = "GROUP_CONCAT(archivo)";

                string archivos = conector.QueryString(query.GetSelect("ods=" + Query.GetValor(TODS.Text)));
                if (!string.IsNullOrEmpty(archivos))
                {
                    foreach (string file in archivos.Split(','))
                    {
                        digializacion.Add(new Miscelaneos(file, "~/ODS/Archivo/" + HttpUtility.UrlEncode(file)));
                    }
                }
                DD.DataSource = digializacion;
                DD.DataBind();
                PD.Visible = true;
            }

            if (string.IsNullOrEmpty(LReparacion.Text)) {
                // LEnvio.Text = "";
                LEstadoFinal.Text = "";
                LAccionReparacion.Text = "";
                LRetorno.Text = "";
                LGuiaD.Text = "";
                LRetorno.Text = "";
                LRecepcion.Text = "";
                LDevolucion.Text = "";
                if (string.IsNullOrEmpty(estadointermedio))
                    LRevision.Text = revision= "";
            }

            if (LEntrega.Text.Length != 0)
            { // este telefono ya fue entregado

                if (entregadopor == "15491") // el telefono esta archivado
                {
                    estado = "Archivado el " + LEntrega.Text;
                    LEntrega.Text = "";
                }
                else
                {
                    estado = "Teléfono entregado el " + LEntrega.Text;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(entrega))
                {
                    estado = "En revisión";
                }
                else
                {
                    estado = "Procesado, revisado el " + entrega;
                }

                if (LEnvio.Text.Length > 0)
                {
                    estado = "En revisión";
                    if (codigo.Length == 0 || LCAC.Text.Substring(0, 3).ToLower() == "cps")
                    { // es una regional o CPS
                        if (LDevolucion.Text.Length != 0)
                        {
                            estado = "Enviado el " + LDevolucion.Text + " con guía No. " + LGuiaD.Text;
                        } else if (LLlegada.Text.Length != 0) { // llego a interno
                            if (revision.Length != 0 && entrega.Length == 0)
                            {
                                estado = estadointermedio;
                            }
                            else
                            {
                                estado = "En revisión";
                            }
                        }
                    }
                    else
                    { // es un CAC
                        if (LRecepcion.Text.Length != 0)
                        {
                            estado = "Procesado, revisado el " + entrega;
                        }
                        else if (LDevolucion.Text.Length != 0)
                        { // se devolvio al CAC
                            estado = "En tránsito (Revisado)";
                        }
                        else if (LLlegada.Text.Length != 0)
                        {
                            if (revision.Length != 0 && entrega.Length == 0)
                            {
                                estado = estadointermedio;
                            }
                            else
                            {
                                estado = "En revisión";
                            }
                        }
                        else
                        { // enviado a
                            estado = "En transito (Revisión)";
                        }
                    }
                }
                else
                { //no ha sido movido
                    if (revision.Length != 0 && entrega.Length == 0)
                    {
                        estado = estadointermedio;
                    }
                    else
                    {
                        estado = "En revisión";
                        if (codigo.Length == 0 || LCAC.Text.Substring(0, 3).ToLower() == "cps")
                        { // es una regional o CPS
                            if (LDevolucion.Text.Length != 0)
                            {
                                estado = "Enviado el " + LDevolucion.Text + " con guía No. " + LGuiaD.Text;
                            }
                            else if (LLlegada.Text.Length != 0)
                            { // llego a interno
                                if (revision.Length != 0 && entrega.Length == 0)
                                {
                                    estado = estadointermedio;
                                }
                                else
                                {
                                    estado = "En revisión";
                                }
                            }
                        }
                    }
                }
            }
            LEstado.Text = estado;
            
            if (usuario.CanPrint())
            {
                RepairPhoto.ReloadRepairPhotos(TODS.Text, RFR, null, LFR);
                RepairPhoto.ReloadIngressPhotos(TODS.Text, RFI, null, LFI);
            }
        }
    }
}
