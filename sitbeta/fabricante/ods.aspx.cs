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

public partial class fabricante_ods : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        P2.Visible = false;
        LMensaje.Text = Request["mensaje"];
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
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
            // LComentariosUsuario.Text = "";
            LAccionReparacion.Text = "";

            MySqlDataReader reader = conector.Query(parser.ParseQuery("SELECT ods.numero,shared.nombre AS ciudad,CASE WHEN ods.datos&16 THEN 'Para validación DOA' WHEN ods.datos&8 THEN 'Para validación DOA' WHEN ods.datos&2 THEN 'Para validación de garantía' WHEN ods.datos&1 THEN 'Fuera de garantía' END AS condicion_ingreso,ods.observaciones FROM ods LEFT JOIN shared ON (shared.id=ods.ciudad) WHERE ods.numero=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {

                LODS.Text = reader["numero"].ToString();
                LCiudad.Text = reader["ciudad"].ToString();
                LCondicionIngreso.Text = reader["condicion_ingreso"].ToString();
                // LComentariosUsuario.Text = reader["observaciones"].ToString();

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

            reader = conector.Query(parser.ParseQuery("SELECT modelo.nombre AS modelo,marca.id AS marcaId,marca.nombre AS marca,telefono.esn AS imei,telefono.numero AS MIN,telefono.compra FROM telefono LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1) WHERE telefono.id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                if (!usuario.CanAccessMark(reader["marcaId"].ToString()))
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
            }

            reader = conector.Query(parser.ParseQuery("SELECT ingreso,reparacion,salidafinal,entrega,elaboracion FROM fechas WHERE id=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LIngreso.Text = reader["ingreso"].ToString();
                LReparacion.Text = reader["reparacion"].ToString();
                LEntrega.Text = reader["salidafinal"].ToString();
                // LDevolucion.Text = reader["entrega"].ToString();
                entrega = reader["entrega"].ToString();
                LRevision.Text = revision = Query.GetFromMySQLDate(reader["elaboracion"]);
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
            descripcion["argumentos"] = "SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1)";
            descripcion["NIMEI"] = "LEFT(TRIM(LEADING 'ESN:' FROM TRIM(LEADING 'IMEI:' FROM IF( estadof.nombre='Cambio de Servicio' OR estadof.nombre='Facturado', SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1), ''))),15)";
            descripcion["NModelo"] = "modelon.nombre";
            // descripcion += "observacionesUsuario";
            descripcion += "doa";

            reader = conector.Query(parser.ParseQuery(descripcion.GetSelect("descripcion.id=" + Query.GetValor(TODS.Text), "LEFT JOIN shared ON (shared.id=descripcion.estado) LEFT JOIN shared AS estadof ON (estadof.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) LEFT JOIN shared AS modelon ON (modelon.id=descripcion.nuevo_modelo) "), TODS.Text));
            if (reader != null && reader.Read())
            {
                LFallas.Text = reader["problema"].ToString();
                estadointermedio = reader["estado"].ToString();
                if (reader["repuestos"].ToString() == "1")
                    estadointermedio += " : " + reader["pendiente"].ToString();
                LEstadoFinal.Text = reader["estadof"].ToString();
                if (reader["estadof"].ToString() != reader["argumentos"].ToString())
                    LEstadoFinal.Text += " - " + reader["argumentos"].ToString();
                LNIMEI.Text = reader["NIMEI"].ToString();
                LNModelo.Text = reader["NModelo"].ToString();
                // LComentariosUsuario.Text = reader["observacionesUsuario"].ToString();
                
                PDOA.Visible = reader["doa"] != DBNull.Value;
                if (reader["doa"] != DBNull.Value) 
                    LDOA.Text = reader["doa"].ToString()=="1" ? "Si" : "No";
                if (LEstadoFinal.Text.Length > 0)
                    estadointermedio = LEstadoFinal.Text;
            }

            LSintomas.Text = "";

            int partes = 0;
            Decimal totalfactura = 0;
            string szSintomas = "";
            string szReparacion = "";
            List<string> sintomas = new List<string>();
            List<string> reparaciones = new List<string>();

            Query qPartes = new Query("partes");

            qPartes["partesautorizado"] = "CAST(partes.autorizado AS UNSIGNED)";
            qPartes["partesvalor"] = "partes.precio";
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
                if (string.IsNullOrEmpty(reparaciones[i]))
                    continue;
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

            // LTotal.Text = string.Format("{0:C0}", totalfactura);
            LSintomas.Text = szSintomas;
            LAccionReparacion.Text = szReparacion;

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

            reader = conector.Query(parser.ParseQuery("SELECT nombre,email,telefono,direccion FROM clienteods WHERE ods=" + Query.GetValor(TODS.Text), TODS.Text));
            if (reader != null && reader.Read())
            {
                LNombre.Text = reader["nombre"].ToString();
                LEMail.Text = reader["email"].ToString();
                LTelefono.Text = reader["telefono"].ToString();
                LDireccion.Text = reader["direccion"].ToString();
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
                if (entrega == "")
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
                // cargamos las fotos
                if (TODS.Text.Length < 5)
                {
                    DFotos.DataSource = null;
                    DFotos.DataBind();
                }

                List<Miscelaneos> fotos = new List<Miscelaneos>();
                List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosReparacion + "/" + TODS.Text);
                foreach (string file in archivos)
                {
                    string szFile = Path.GetFileName(file);
                    fotos.Add(new Miscelaneos(szFile, "~/ODS/ArchivoAWS/" + szFile));
                }
                DFotos.DataSource = fotos;
                DFotos.DataBind();
            }
        }
    }
}
