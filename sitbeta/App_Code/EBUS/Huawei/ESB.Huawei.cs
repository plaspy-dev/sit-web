using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;

/// <summary>
/// Summary description for ESB
/// </summary>
public partial class ESB
{
    /*public static DateTime CutDate = new DateTime(2016, 11, 1);
    public static DateTime MaxCutDate = new DateTime(2016, 12, 29);*/
    public static string FixHuaweiDate(DateTime date, bool horas=false) {
        /*if (date < CutDate) { // es menor al corte
            date= date.AddDays(36);
            if (date > MaxCutDate) {
                date= date.AddDays(-1);
            }
        }*/
        return Query.GetMySQLDateFormat(date, horas);
    }

    public static string _GetDeviceCode(string value, int index, int index2) {

        if (string.IsNullOrEmpty(value))
            return null;
        string[] values = value.Split(';');
        if (values.Length > index)
            return values[index];
        if (values.Length > index2)
            return values[index2];
        return null;
    }

    public static INPUTDATAINFO _HuaweiUpdate(Conector conector, string ods, string contenido) {

        int status = 0;
        int.TryParse(contenido, out status);
        INPUTDATAINFO inputdatainfo = new INPUTDATAINFO();
        INPUTDATAINFOIMPORTINFO info= inputdatainfo.IMPORTINFO;

        // Desconocidos
        info.OPERATORNAME = "Claro Colombia";
        info.CUSTOMERTYPE = "End User"; // End User or Operator or Dealer
        info.DEALWAY = "Self Repair";
        // info.JOINTINGDEPICT = ""; // Creo que van en blanco porque son resoldaduras.

        // Fin desconocidos
        // info.REPAIRENGINEER = "Mateo Ejemplo Prado"; // Actualmente se esta enviando asi pero deberia ir nombre del tecnico que lo hizo

        Query query = new Query("ods");

        info.USERJOB = ods;
        if (status > 2) { // es una nueva ODS
            int number = (status-1) / 2;
            info.USERJOB += "-" + number.ToString();
        }

        query += "factura";
        query += "datos";

        MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + ods));
        if (reader != null && reader.Read())
        {
            int datos= Convert.ToInt32(reader["datos"]);
            if ((datos & 1) == 1) // Fuera de garantia
                info.WARRANTYDETAIL = "OW";
            else if ((datos & 8) == 8 || (datos & 16) == 16)
                info.WARRANTYDETAIL = "DOA";
            else if((datos&32)==32)
                info.WARRANTYDETAIL = "AIW";
            else info.WARRANTYDETAIL = "W"; // W garantia y OOW fuera de garantia
            info.INVOICECODE= reader["factura"].ToString();
        }
        bool facturado = false;

        query = new Query("clienteods");

        query += "documento";
        query += "nombre";
        query += "telefono";
        // query += "direccion";
        // query += "email";

        reader = conector.Query(query.GetSelect("ods=" + ods));
        if (reader != null && reader.Read()) {

            info.CUSTOMERNAME= reader["nombre"].ToString();
            info.PURCHASECUSTOMER = reader["documento"].ToString();
            info.CONTACTPHONETEL = 
            info.BUYPHONETEL = reader["telefono"].ToString();
        }

        query = new Query("telefono");

        query += "modelo";
        query += "esn";
        query += "propiedades";
        query += "numero";
        query += "compra";
        query += "color";

        Shared color = null;
        Shared modelo = null;
        Shared nuevoModelo = null;

        reader = conector.Query(query.GetSelect("telefono.id=" + ods));
        if (reader != null && reader.Read()) {

            info.CONTACTPHONEMOBILE = 
            info.BUYPHONEMOBILE = reader["numero"].ToString();
            info.PURCHASEDATE = "";
            try { info.PURCHASEDATE = Query.GetMySQLDateFormat((DateTime)reader["compra"]); } catch { }
            info.PSID = Shared.ExtractIMEI(reader["esn"].ToString());
            info.SN = Shared.ExtractSN(reader["propiedades"].ToString());
            modelo = Shared.Get(reader["modelo"].ToString());
            color = Shared.Get(reader["color"].ToString());
            info.PRODUCTMODEL = modelo.szParametro2;
            if (info.WARRANTYDETAIL == "AIW" && HuaweiUtils.ModelosAIW2.Contains(modelo.Nombre))
                info.WARRANTYDETAIL = "AIW2";
            // info.BOARDITEMCODE = 
                info.ITEMCODE = _GetDeviceCode(color.szParametro1, 1, 0);
            if (string.IsNullOrEmpty(info.ITEMCODE)) {
                // info.BOARDITEMCODE = 
                info.ITEMCODE = _GetDeviceCode(modelo.szParametro3, 2, 0);
            }
        }

        DateTime ingreso= DateTime.MinValue;
        int totaldays = 0;

        query = new Query("fechas");

        query += "ingreso";
        query += "reparacion";
        query += "salidafinal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            ingreso = (DateTime)reader["ingreso"];
            info.ACCEPTDATE = FixHuaweiDate(ingreso, true);
            try
            {
                DateTime reparacion = (DateTime)reader["reparacion"];
                info.TAKEDATE =
                info.FINISHDATE = FixHuaweiDate(reparacion, true);
                totaldays = (int)(reparacion - ingreso).TotalDays;
                // La de entrega es la misma de reparacion.
                // info.TAKEDATE = Query.GetMySQLDateFormat((DateTime)reader["salidafinal"], true);
            }
            catch { }
            if (status > 2)
            {
                if(string.IsNullOrEmpty(info.TAKEDATE)) // solo se mandan casos completos en estos casos
                    return null;
                info.ACCEPTDATE = FixHuaweiDate(((DateTime)reader["reparacion"]).AddDays(-1), true);
            }
        }

        // Fix BuyDate
        /*if (ingreso < CutDate && !string.IsNullOrEmpty(info.PURCHASEDATE)) {
            DateTime buyDate = Query.GetFromMySQLDate(info.PURCHASEDATE);
            if ((ingreso - buyDate).TotalDays > 324) {
                info.PURCHASEDATE = FixHuaweiDate(buyDate);
            }
        }*/

        query = new Query("descripcion");

        query += "observacionesUsuario";
        query["problemadescripcion"] = "GetProblemas(problema)";
        query += "problema";
        query += "nuevo_modelo";
        query += "propiedadesEx";
        query += "estado";
        query += "fisica";
        query += "serial";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {

            if (totaldays>9 && HuaweiUtils.EstadosPendientes.Contains(reader["estado"].ToString())) {
                throw new Exception("Días de reparación " + totaldays + " estado " + Shared.Get(reader["estado"].ToString()).Nombre);
            }

            string fisica = reader["fisica"].ToString();

            info.WITHBATTERY= reader["serial"].ToString() == "" ? "NO" : "YES";
            info.WITHCHARGER = fisica[3] == 0x02 ? "NO" : "YES"; // es cuando seleccionan no
            info.ACCESSORIES = fisica[7] == 0x02 && fisica[9] == 0x02 && fisica[2] == 0x02 ? "NO" : "YES"; // manos libres, cable usb, tarjeta de memoria
            info.CUSTOMERFAULT = reader["problemadescripcion"].ToString();
            info.NEWPSID = Shared.ExtractIMEI(reader["propiedadesEx"].ToString());
            info.NEWSN = Shared.ExtractSN(reader["propiedadesEx"].ToString());
            info.REMARK = reader["observacionesUsuario"].ToString().Replace("\"", "");
            if (info.REMARK.Length > HuaweiUtils.RemarkMaxLen)
                info.REMARK = info.REMARK.Substring(0, HuaweiUtils.RemarkMaxLen);

            string estado = reader["propiedadesEx"].ToString();
            if (!string.IsNullOrEmpty(estado) && estado.Contains("?")) {
                estado= estado.Split('?')[0];
                if (info.WARRANTYDETAIL == "W") { // Solo para los que ingresaron en garantia
                    if (HuaweiUtils.EstadosFinalesGarantia.Contains(estado)) {
                        info.WARRANTYDETAIL = "W"; // W garantia y OOW fuera de garantia
                    } else info.WARRANTYDETAIL = "OW";
                }
                if (HuaweiUtils.EstadosFinalesFacturado.Contains(estado))
                {
                    facturado = true;
                    info.REMARK = "Penalized";
                }
            }
            
            if (!string.IsNullOrEmpty(info.NEWPSID)) { // es un cambio de telefono

                nuevoModelo = Shared.Get(reader["nuevo_modelo"].ToString());
                info.BOARDITEMCODE = // info.ITEMCODE;
                info.NEWITEMCODE = string.IsNullOrEmpty(color.szParametro1) ? nuevoModelo.szParametro3.Split(';')[0].Trim() : color.szParametro1.Split(';')[0].Trim();
            }

            int problema = Convert.ToInt32(reader["problema"]);
            foreach (Shared problem in Shared.Get(Shared.Tipos.Problemas))
            {
                if ((problema & problem.parametro1.Value) == problem.parametro1.Value)
                {
                    info.CUSTOMERFAULTDESCRIPTION = problem.szParametro1;
                    break;
                }
            }
        }

        query = new Query("empleados");

        // query += "sucursal";
        query += "tecnico";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
			info.REPAIRENGINEER= CUsuario.GetNombre(reader["tecnico"].ToString());
        }

        query = new Query("partes");

        query += "partes.numeroparte";
        query += "partes.csintoma";
        query += "partes.creparacion";
        query += "partes.codigo";

        reader = conector.Query(query.GetSelect("partes.ods=" + ods + " ORDER BY items.valor DESC,SUBSTRING_INDEX(creparacion.descripcion,'?',-1) DESC", 
            "LEFT JOIN shared AS creparacion ON (creparacion.id=partes.creparacion)"
            + " LEFT JOIN items ON (items.id=partes.numeroparte)"
            ));
        if (reader != null)
        {
            int pos = 0;
            while (reader.Read())
            {
                Shared sintoma = Shared.Get(reader["csintoma"].ToString());
                Shared reparacion = Shared.Get(reader["creparacion"].ToString());
                Repuesto repuesto= Repuesto.Get(reader["numeroparte"].ToString());
                string codigoRepuesto = reader["codigo"].ToString().ToUpper();
                info.REPAIRWAY = HuaweiUtils.AddRepairWay(info.REPAIRWAY, reparacion.Extra);
                if (string.IsNullOrEmpty(info.SPARENUM1))
                {
                    info.SPARECODE1 = string.IsNullOrEmpty(repuesto.Nombre) || repuesto.Nombre.StartsWith("H9") || repuesto.Nombre.StartsWith("H00") ? null : repuesto.Codigo;
                    info.SPARENUM1 = string.IsNullOrEmpty(info.SPARECODE1) ? "" : "1";
                }
                else if (string.IsNullOrEmpty(info.SPARENUM2)) {
                    info.SPARECODE2 = string.IsNullOrEmpty(repuesto.Nombre) || repuesto.Nombre.StartsWith("H9") || repuesto.Nombre.StartsWith("H00") ? null : repuesto.Codigo;
                    info.SPARENUM2 = string.IsNullOrEmpty(info.SPARECODE2) ? "" : "1";
                } else if (string.IsNullOrEmpty(info.SPARENUM3)) {
                    info.SPARECODE3 = string.IsNullOrEmpty(repuesto.Nombre) || repuesto.Nombre.StartsWith("H9") || repuesto.Nombre.StartsWith("H00") ? null : repuesto.Codigo;
                    info.SPARENUM3 = string.IsNullOrEmpty(info.SPARECODE2) ? "" : "1";
                }

                if (!string.IsNullOrEmpty(codigoRepuesto) && !string.IsNullOrEmpty(repuesto.Codigo)
                    && !repuesto.Nombre.StartsWith("H9") && !repuesto.Nombre.StartsWith("H00")
                    && repuesto.Codigo.ToUpper().Trim() != codigoRepuesto.ToUpper().Trim())
                {
                    throw new Exception("Repuesto " + repuesto.Codigo + " no coincide con " + codigoRepuesto);
                }

                switch (pos)
                {
                    case 0:
                        info.FAULT1 = sintoma.szParametro3;
                        break;
                    case 1:
                        info.FAULT2 = sintoma.szParametro3;
                        break;
                    case 2:
                        info.FAULT3 = sintoma.szParametro3;
                        break;
                    default:
                        if (!string.IsNullOrEmpty(info.FAULTOTHERS))
                            info.FAULTOTHERS += ",";
                        info.FAULTOTHERS = sintoma.szParametro3;
                        break;
                }

                if (facturado)
                {
                    info.REPAIRWAY = info.WARRANTYDETAIL == "DOA" ? "101A" : "101";
                    info.NEWPSID =
                    info.NEWSN =
                    info.BOARDITEMCODE =
                    info.NEWITEMCODE = null;
                } else {
                    if (reparacion.Nombre == HuaweiUtils.CodigoReparacionTarjeta)
                    {// es un cambio de board
                        string[] codigos = nuevoModelo.szParametro3.Split(';');
                        if (codigos.Length > 1 && !string.IsNullOrEmpty(codigos[1]))
                        {
                            // info.REPAIRWAY = reparacion.Extra;
                            info.BOARDITEMCODE =
                            info.NEWITEMCODE = codigos[1].Trim();
                        }
                    }
                    else if (reparacion.Nombre == HuaweiUtils.CodigoCambioEquipo)
                    {
                        // info.REPAIRWAY = reparacion.Extra;
                    }
                }
                pos++;
            }
        }

        if (string.IsNullOrEmpty(info.PURCHASEDATE))
            info.PURCHASEDATE = "2000-01-01";
        if (string.IsNullOrEmpty(info.BUYPHONEMOBILE))
            info.BUYPHONEMOBILE = "0000142";
        if (string.IsNullOrEmpty(info.BUYPHONETEL))
            info.BUYPHONETEL = "0000142";

        // Verificamos si el IMEI de salida es el mismo de entrada entonces es un facturado, reportar como actualizacion de software
        /*if (info.PSID == info.NEWPSID) {
            // Dejamos el sintoma uno
            // info.FAULT1 = 
            info.SPARECODE1 =
            info.SPARENUM1 =
            info.FAULT2 =
            info.SPARECODE2 =
            info.SPARENUM2 =
            info.FAULT3 =
            info.SPARECODE3 =
            info.SPARENUM3 =
            info.FAULTOTHERS =
            info.NEWPSID =
            info.NEWSN= 
            info.BOARDITEMCODE =
            info.NEWITEMCODE = null;

            // Ahora la reparacion es actualizacion de software
            info.REPAIRWAY = HuaweiUtils.CodigoReparacionActualizacionSoftware;
            info.REMARK = "Penalized";
        } else*/
        /*if (!string.IsNullOrEmpty(info.NEWPSID)) {
            string newitemcode, boarditemcode;
            try {
                if (HuaweiUtils.GetItemCodeByIMEI(info.NEWPSID, out newitemcode, out boarditemcode))
                {
                    info.NEWITEMCODE = newitemcode;
                    info.BOARDITEMCODE = boarditemcode;
                }
            } catch { }
        }*/

        // Obtenemos el IMEI de Huawei
        if (!string.IsNullOrEmpty(info.NEWPSID))
        {
            List<Shared> codes = Shared.Get(Shared.Tipos.HuaweiBomCode);
            Shared code= codes.Find(x=>x.Nombre==info.NEWPSID);
            if (code != null) {
                info.BOARDITEMCODE =
                info.NEWITEMCODE = code.Descripcion;
            } else {
                throw new Exception("NEWPSID no encontrado: " + info.NEWPSID);
            }
        }

        // Verificamos que no se valla ningun campo en null
        Type type = info.GetType();
        foreach (System.Reflection.PropertyInfo pi in type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
        {
            if (type.GetProperty(pi.Name).GetValue(info) == null)
                type.GetProperty(pi.Name).SetValue(info, "");
        }

        // Esto solo espara las pruebas 
        if (!string.IsNullOrEmpty(HuaweiUtils.OverrideModel)) 
            info.PRODUCTMODEL = HuaweiUtils.OverrideModel;

        if (!string.IsNullOrEmpty(HuaweiUtils.OverrideItemCode))
        {
            // info.BOARDITEMCODE= 
            info.ITEMCODE = HuaweiUtils.OverrideItemCode;
            if (!string.IsNullOrEmpty(info.NEWITEMCODE))
                info.NEWITEMCODE = info.ITEMCODE;
        }
        /*if (!string.IsNullOrEmpty(HuaweiUtils.OverrideMainBoard) && !string.IsNullOrEmpty(info.BOARDITEMCODE))
            info.NEWITEMCODE= info.BOARDITEMCODE = HuaweiUtils.OverrideMainBoard;*/
        return inputdatainfo;
    }

    public static string HuaweiUpdate(Conector conector, string ods, string contenido, Query query)
    {
        INPUTDATAINFO info = new INPUTDATAINFO();

        if (!string.IsNullOrEmpty(contenido) && contenido.StartsWith("<"))
        {
            info = Serializar.DesSerializeXML<INPUTDATAINFO>(contenido, false, false);
        } else {
            info = _HuaweiUpdate(conector, ods, contenido);
            if (info == null) {
                query["nResultado"] = -2;
                return "No se encontro fecha de reparación";
            }
            query["contenido"] = Serializar.SerializeXML(info, false, false);
        }

        string resultado = HuaweiUtils.MakeRequest(info);
        Match match = HuaweiUtils.cleanXMLReponse.Match(resultado);
        OUTPUTDATAINFO result = Serializar.DesSerializeXML<OUTPUTDATAINFO>(match.Groups[1].Value, false, false);
        query["nResultado"] = result.RETURNCODE==100 ? 0 : result.RETURNCODE;
        if (result.RETURNCODE == 100) {
			// Creo que nohacemos nada con esto
            string uploadid= result.IMPORTID.ToString();
            ESB.InsertWebService(conector, ods, uploadid, NombreWebService.HuaweiCheck);
        } else {
            query["error"] = result.RETURNDESCRIPTION;
        }
        return resultado;
    }
}