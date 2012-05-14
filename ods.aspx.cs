using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class ods : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Panel2.Visible = false;
        LMensaje.Text = Request["mensaje"];
        if(!IsPostBack) {
            if(Request.QueryString["ods"]!=null && Request.QueryString["ods"].Length!=0) {
                TODS.Text= Request.QueryString["ods"];
                Buscar_Click(null, null);
            }
        }
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        string estado="";
        string entrega = "";
        string codigo = "";
        string revision="";
        string estadointermedio = "";

        TablasH parser = new TablasH();

        CConector conector = new CConector();
        MySqlDataReader reader = conector.Query(parser.ParseQuery("SELECT ods.numero,shared.nombre AS ciudad FROM ods LEFT JOIN shared ON (shared.id=ods.ciudad) WHERE ods.numero=" + Query.GetValor(TODS.Text), TODS.Text));
        if(reader!=null && reader.Read()) {

            LODS.Text= reader["numero"].ToString();
            LCiudad.Text = reader["ciudad"].ToString();
            Panel2.Visible = true;
        } else {
            if(reader==null) {
                LMensaje.Text= conector.GetLastError();
            } else {
                LMensaje.Text = "No se encontro la orden de servicio numero '" + TODS.Text + "'";
                TODS.Focus();
            }
            return;
        }

        reader = conector.Query(parser.ParseQuery("SELECT modelo.nombre AS modelo,marca.nombre AS marca,telefono.esn AS imei FROM telefono LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1) WHERE telefono.id=" + Query.GetValor(TODS.Text), TODS.Text));
        if (reader != null && reader.Read())
        {
            CUsuario usuario = CUsuario.GetUsuario();
            if(!usuario.CanAccess(reader["marca"].ToString())) {

                LODS.Text = "";
                LCiudad.Text = "";
                Panel2.Visible = false;
                LMensaje.Text = "Acceso denegado";
                TODS.Focus();
                return;
            }
            LModelo.Text = reader["modelo"].ToString();
            LMarca.Text = reader["marca"].ToString();
            LIMEI.Text = reader["imei"].ToString().Substring(5);
        }

        reader = conector.Query(parser.ParseQuery("SELECT ingreso,reparacion,salidafinal,entrega,elaboracion FROM fechas WHERE id=" + Query.GetValor(TODS.Text), TODS.Text));
        if (reader != null && reader.Read())
        {
            LIngreso.Text = reader["ingreso"].ToString();
            LReparacion.Text = reader["reparacion"].ToString();
            LEntrega.Text = reader["salidafinal"].ToString();
            LDevolucion.Text = reader["entrega"].ToString();
            entrega = reader["entrega"].ToString();
            revision= reader["elaboracion"].ToString();
        }

        reader = conector.Query(parser.ParseQuery("SELECT shared.nombre AS sucursal,shared.szReservado AS codigo FROM empleados LEFT JOIN shared ON (shared.id=empleados.sucursal) WHERE empleados.id=" + Query.GetValor(TODS.Text), TODS.Text));
        if (reader != null && reader.Read())
        {
            LCAC.Text = reader["sucursal"].ToString();
            codigo = reader["codigo"].ToString();
        }

        reader = conector.Query(parser.ParseQuery("SELECT GetProblemas(descripcion.problema) AS problema,shared.descripcion AS estado,shared.parametro1 AS repuestos,descripcion.pendiente AS pendiente,estadof.nombre AS estadof,SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1) AS argumentos FROM descripcion LEFT JOIN shared ON (shared.id=descripcion.estado) LEFT JOIN shared AS estadof ON (estadof.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) WHERE descripcion.id=" + Query.GetValor(TODS.Text), TODS.Text));
        if (reader != null && reader.Read())
        {
            LFallas.Text = reader["problema"].ToString();
            estadointermedio = reader["estado"].ToString();
	    if(reader["repuestos"].ToString()=="1")
		 estadointermedio+= " : " + reader["pendiente"].ToString();
            LEstadoFinal.Text = reader["estadof"].ToString();
            if (reader["estadof"].ToString() != reader["argumentos"].ToString())
                LEstadoFinal.Text += "<br/>" + reader["argumentos"].ToString();
        }

        LSintomas.Text = "";
        reader = conector.Query(parser.ParseQuery("SELECT shared.nombre AS sintoma,shared.descripcion AS descripcion FROM partes LEFT JOIN shared ON (shared.id=partes.csintoma) WHERE partes.ods=" + Query.GetValor(TODS.Text), TODS.Text));
        if (reader != null)
        {
            while (reader.Read()) {
                if (LSintomas.Text.Length > 0)
                    LSintomas.Text += "<br/>";
                LSintomas.Text += reader["sintoma"].ToString() + " - " +reader["descripcion"].ToString();
            }
        }

        reader = conector.Query(parser.ParseQuery("SELECT envio,llegada,enviof,guia,guiaf,ciudad FROM movimiento WHERE id=" + Query.GetValor(TODS.Text), TODS.Text));
        if (reader != null && reader.Read())
        {
            LEnvio.Text = CConector.GetDateFormat(reader["envio"].ToString());
            LLlegada.Text = CConector.GetDateFormat(reader["enviof"].ToString());
            LGuiaE.Text = reader["guia"].ToString();
            
            LRecepcion.Text = CConector.GetDateFormat(reader["llegada"].ToString());
            LGuiaD.Text = reader["guiaf"].ToString();
        }


        if (LEntrega.Text.Length != 0)
        { // este telefono ya fue entregado

            estado = "Teléfono entregado el " + LEntrega.Text;
        } else {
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
    }
}

