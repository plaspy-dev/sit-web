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
    public static INPUTDATAINFO _HuaweiUpdate(Conector conector, string ods) {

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

        query += "factura";
        query += "datos";

        MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + ods));
        if (reader != null && reader.Read())
        {
            int datos= Convert.ToInt32(reader["datos"]);
            if((datos&1)==1) // Fuera de garantia
                info.WARRANTYDETAIL = "OOW"; 
            else info.WARRANTYDETAIL = "W"; // W garantia y OOW fuera de garantia
            info.INVOICECODE= reader["factura"].ToString();
        }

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
            info.PURCHASEDATE = Query.GetMySQLDateFormat(reader["compra"].ToString());
            info.PSID = Shared.ExtractIMEI(reader["esn"].ToString());
            info.SN = Shared.ExtractSN(reader["propiedades"].ToString());
            modelo = Shared.Get(reader["modelo"].ToString());
            color = Shared.Get(reader["color"].ToString());
            info.PRODUCTMODEL = modelo.Nombre;
            info.ITEMCODE = string.IsNullOrEmpty(color.szParametro1) ? modelo.szParametro2.Split(';')[0].Trim() : color.szParametro1.Trim();
        }

        query = new Query("fechas");

        query += "ingreso";
        query += "reparacion";
        query += "salidafinal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            info.ACCEPTDATE= Query.GetMySQLDateFormat((DateTime)reader["ingreso"], true);
            try {
                info.FINISHDATE = Query.GetMySQLDateFormat((DateTime)reader["reparacion"], true);
                info.TAKEDATE = Query.GetMySQLDateFormat((DateTime)reader["salidafinal"], true);
            } catch { }
        }

        query = new Query("descripcion");

        query += "observacionesUsuario";
        query["problemadescripcion"] = "GetProblemas(problema)";
        query += "problema";
        query += "nuevo_modelo";
        query += "propiedadesEx";
        query += "fisica";
        query += "serial";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {

            string fisica = reader["fisica"].ToString();

            info.WITHBATTERY= reader["serial"].ToString() == "" ? "NO" : "YES";
            info.WITHCHARGER = fisica[3] == 0x02 ? "NO" : "YES"; // es cuando seleccionan no
            info.ACCESSORIES = fisica[7] == 0x02 && fisica[9] == 0x02 && fisica[2] == 0x02 ? "NO" : "YES"; // manos libres, cable usb, tarjeta de memoria
            info.CUSTOMERFAULT = reader["problemadescripcion"].ToString();
            info.NEWPSID = Shared.ExtractIMEI(reader["propiedadesEx"].ToString());
            info.NEWSN = Shared.ExtractSN(reader["propiedadesEx"].ToString());
            info.REMARK = reader["observacionesUsuario"].ToString();
            if (info.REMARK.Length > HuaweiUtils.RemarkMaxLen)
                info.REMARK = info.REMARK.Substring(0, HuaweiUtils.RemarkMaxLen);

            string estado = reader["propiedadesEx"].ToString();
            if (!string.IsNullOrEmpty(estado) && estado.Contains("?")) {
                estado= estado.Split('?')[0];
                if (HuaweiUtils.EstadosFinalesGarantia.Contains(estado)) {
                    info.WARRANTYDETAIL = "W"; // W garantia y OOW fuera de garantia
                } else info.WARRANTYDETAIL = "OOW";
            }
            
            if (!string.IsNullOrEmpty(info.NEWPSID)) { // es un cambio de telefono

                nuevoModelo = Shared.Get(reader["nuevo_modelo"].ToString());
                info.BOARDITEMCODE = info.ITEMCODE;
                info.NEWITEMCODE = string.IsNullOrEmpty(color.szParametro1) ? nuevoModelo.szParametro2.Split(';')[0].Trim() : color.szParametro1.Trim();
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

        query += "numeroparte";
        query += "csintoma";
        query += "creparacion";

        reader = conector.Query(query.GetSelect("ods=" + ods + " ORDER BY id"));
        if (reader != null)
        {
            int pos = 0;
            while (reader.Read())
            {
                Shared sintoma = Shared.Get(reader["csintoma"].ToString());
                string reparacion = Shared.Get(reader["creparacion"].ToString()).Nombre;
                if (reparacion == HuaweiUtils.CodigoReparacionTarjeta) {// es un cambio de board
                    string []codigos= nuevoModelo.szParametro2.Split(';');
                    if (codigos.Length > 1 && !string.IsNullOrEmpty(codigos[1]))
                    {
                        info.REPAIRWAY = reparacion;
                        info.NEWITEMCODE = codigos[1].Trim();
                        info.BOARDITEMCODE = info.NEWITEMCODE;
                    }
                }
                switch (pos) {
                    case 0:
                        info.FAULT1 = sintoma.Nombre;
                        info.SPARECODE1 = Repuesto.Get(reader["numeroparte"].ToString()).Codigo;
                        info.SPARENUM1 = string.IsNullOrEmpty(info.SPARECODE1) ? "" : "1";
                        info.REPAIRWAY = reparacion;
                        break;
                    case 1:
                        info.FAULT2 = sintoma.Nombre;
                        info.SPARECODE2 = Repuesto.Get(reader["numeroparte"].ToString()).Codigo;
                        info.SPARENUM2 = string.IsNullOrEmpty(info.SPARECODE2) ? "" : "1";
                        break;
                    case 2:
                        info.FAULT3 = sintoma.Nombre;
                        info.SPARECODE3 = Repuesto.Get(reader["numeroparte"].ToString()).Codigo;
                        info.SPARENUM3 = string.IsNullOrEmpty(info.SPARECODE2) ? "" : "1";
                        break;
                    default:
                        if (!string.IsNullOrEmpty(info.FAULTOTHERS))
                            info.FAULTOTHERS += ",";
                        info.FAULTOTHERS = sintoma.Nombre;
                        break;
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
            info.ITEMCODE = HuaweiUtils.OverrideItemCode;
            if (!string.IsNullOrEmpty(info.NEWITEMCODE))
                info.NEWITEMCODE = info.ITEMCODE;
        }
        if (!string.IsNullOrEmpty(HuaweiUtils.OverrideMainBoard) && !string.IsNullOrEmpty(info.BOARDITEMCODE))
            info.NEWITEMCODE= info.BOARDITEMCODE = HuaweiUtils.OverrideMainBoard;
        return inputdatainfo;
    }

    public static string HuaweiUpdate(Conector conector, string ods, string contenido, Query query)
    {
        INPUTDATAINFO info = new INPUTDATAINFO();

        if (!string.IsNullOrEmpty(contenido) && contenido.StartsWith("<"))
        {
            info = Serializar.DesSerializeXML<INPUTDATAINFO>(contenido, false, false);
        } else {
            info = _HuaweiUpdate(conector, ods);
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