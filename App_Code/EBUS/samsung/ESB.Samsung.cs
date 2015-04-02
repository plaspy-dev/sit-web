using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SDG.EBUS.Samsung;

public partial class ESB
{
    private static Regex regexSN = new Regex("SN:(\\w+)", RegexOptions.IgnoreCase);
    public static string ExtractSN(string valor)
    {
        Match match = regexSN.Match(valor);
        if (match.Success)
            return match.Groups[1].Value;
        return null;
    }

    public static string SamsungProcess(Conector conector, string ods, Query query, bool update)
    {
        string contenido = ActualizarODSSamsung(conector, ods, update);
        if (string.IsNullOrEmpty(contenido)) // no actualizamos si no existe el token de samsung
            return null;

        query["contenido"] = contenido;
        saGSPNdev request = new saGSPNdev();
        request.Url = SamsungUtils.SamsungEndPoint;

        string response = request.CreateRepairTicket_Latin(contenido);
        SDG.EBUS.Samsung.Response.rootdoc respuesta = Serializar.DesSerializeXML<SDG.EBUS.Samsung.Response.rootdoc>(response);
        query["nResultado"] = respuesta.RetCode.ToString();
        if (respuesta.RetCode == 0 && !update) // es un caso nuevo
        {
            Query queryods = new Query("ods");
            queryods["samsungTicket"] = respuesta.TicketNo;
            if (conector.QueryMod(queryods.GetUpdate("ods={0}", ods)) == -1)
            {
                // hace algo con el error
            }
        }
        return response;
    }

    public static string ActualizarODSSamsung(Conector conector, string ods, bool update=false) {

        Query query;
        MySqlDataReader reader;
        rootdoc info = new rootdoc(update);
        info.ASCTicketNo = ods;
        Shared estado = null;
		// info.WtyExceptionCode, esto es en caso que se rechace la garantia
        // info.ShipInNo, esta es la guia, no la tenemos al inicio
        // info.AppointmentDate, no tenemos agendamiento
        // info.AppointmentTime, no tenemos agendamiento
        // info.Gender, no tenemos el genero
        // info.Title, no tenemos el genero
        // info.District, no manejamos distrito
        // info.Zipcode, no manejamos zip

        // esto creo que tiene que ver con los domicilios
        // info.FirstVisitDate
        // info.FirstVisitTime
        // info.LastVisitDate
        // info.LastVisitTime

        // creo que tiene que ver con los 
        // info.WTYLaborType 
        // info.WTYServiceType 
        // info.WTYConditionCode 
        // info.WTYSymptomCode 
        // info.DefectBlockCode 
        // info.RepairDesc 

        if (update)
        {
            query = new Query("ods");

            query += "samsungTicket";
            reader = conector.Query(query.GetSelect("ods=" + ods));
            if (reader != null && reader.Read())
            {
                info.TicketNo = reader["samsungTicket"].ToString();
            }
            if (string.IsNullOrEmpty(info.TicketNo))
                return null;


            query = new Query("partes");
            
            query += "numeroparte";

            reader = conector.Query(query.GetSelect("ods=" + ods + " ORDER BY id"));
            if (reader != null)
            {
                int pos=0;
                while (reader.Read())
                {
                    rootdoc.RootTable.TableRow row = new rootdoc.RootTable.TableRow();
                    row.PartsSegNo = pos.ToString("0000");
                    Repuesto repuesto= Repuesto.Get(reader["numeroparte"].ToString());
                    row.PartsNo = repuesto.Codigo;
                    // row.SamsungOrderNo, esto esta con las ordenes de compra
                    // row.PartsStatus, no se a que se refiere
                    // row.RepairLocation, no se a que se refiere
                    // row.MaterialSerial, no llevamos seriales de los repuestos
                    // row.DeleteFlag, toca sincronizar los materiales con samsung, toca almacenarlos serializados en la base de datos.
                    info.Table.Row.Add(row);
                    pos++;
                }
            }
        }

		query = new Query("descripcion");

        query += "observacionesUsuario";
        query["problema"] = "GetProblemas(problema)";
        if (update) {
            query += "nuevo_modelo";
            query += "propiedadesEx";
        }

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
			info.DefectDesc= reader["problema"].ToString();
            info.Remark = reader["observacionesUsuario"].ToString();

            if (update) {
                info.NewModelCode= Shared.Get(reader["nuevo_modelo"].ToString()).Nombre;
                info.NewImei = Shared.ExtractIMEI(reader["propiedadesEx"].ToString());
                string szEstado= reader["propiedadesEx"].ToString().Split('?')[0];
                if (!string.IsNullOrEmpty(szEstado)) {
                    Shared estadoActual = Shared.Get(szEstado);
                    estado = Shared.Get(estadoActual.parametro2.ToString());
                }
            }
        }

        query = new Query("fechas");

        query += "ingreso";
        if (update)
        {
            query += "revision";
            query += "reparacion";
            query += "salidafinal";
        }

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {

            DateTime ingreso=(DateTime)reader["ingreso"];
            info.ReceiveDate = ingreso.ToString("yyyyMMdd");
            info.ReceiveTime = ingreso.ToString("HHmmss");
            
            info.UnitReceivedDate = info.ReceiveDate;
            info.UnitReceivedTime = info.ReceiveTime;
            info.CustDate = info.ReceiveDate;
            info.CustTime = info.ReceiveTime;

            if (update) {
                if (reader["revision"] != DBNull.Value) { 
                    DateTime revision= (DateTime)reader["revision"];
                    info.EngineerAssignDate = revision.ToString("yyyyMMdd");
                    info.EngineerAssignTime = revision.ToString("HHmmss");
                }
                if (reader["reparacion"] != DBNull.Value) {
                    DateTime reparacion = (DateTime)reader["reparacion"];
                    info.RepairCompleteDate = reparacion.ToString("yyyyMMdd");
                    info.RepairCompleteTime = reparacion.ToString("HHmmss");
                }
                if (reader["salidafinal"] != DBNull.Value) { 
                    DateTime entrega= (DateTime)reader["salidafinal"];
                    info.DeliveryDate = entrega.ToString("yyyyMMdd");
                    info.DeliveryTime = entrega.ToString("HHmmss");
                }
            }
        }

        query = new Query("clienteods");

        query += "documento";
        query += "nombre";
        query += "telefono";
        query += "direccion";
        query += "email";

        reader = conector.Query(query.GetSelect("ods=" + ods));
        if (reader != null && reader.Read())
        {
            string nombre = reader["nombre"].ToString();
            int pos = nombre.IndexOf(" ");
            info.CustFName = nombre.Substring(0, pos);
            if (pos != -1)
                info.CustLName = nombre.Substring(pos + 1);
            info.HomePhone= reader["telefono"].ToString();
            info.UniqueID = reader["documento"].ToString();
            info.OfficePhone = reader["telefono"].ToString();
            info.Email = reader["email"].ToString();
            info.Address = reader["direccion"].ToString();
        }

        query = new Query("empleados");

        query += "sucursal";
        if (update) {
            query += "tecnico";
        }
        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            Shared sucursal = Shared.Get(reader["sucursal"].ToString());
            info.City = sucursal.Descripcion;
            info.State = Shared.GetDepartamento(conector, sucursal.Descripcion);
            if (update) { 
                Shared tecnico= Shared.Get(reader["tecnico"].ToString());
                info.EngineerCode = tecnico.Descripcion;
                info.EngineerName = tecnico.Nombre;
            }
        }

        query = new Query("telefono");

        query += "modelo";
        query += "esn";
        query += "propiedades";
        query += "numero";
        query += "compra";

        reader = conector.Query(query.GetSelect("telefono.id=" + ods));
        if (reader != null && reader.Read())
        {
            string compra = reader["compra"].ToString();

            info.ModelCode = Shared.Get(reader["modelo"].ToString()).Nombre;
            info.Serial = ExtractSN(reader["propiedades"].ToString());
            info.IMEI = Shared.ExtractIMEI(reader["esn"].ToString());

            if (reader["compra"] != DBNull.Value)
                info.PurchaseDate = ((DateTime)reader["compra"]).ToString("yyyyMMdd");

            info.CellPhone = reader["numero"].ToString();
            if (string.IsNullOrEmpty(info.HomePhone))
                info.HomePhone = info.CellPhone;
        }

        if (update) {
            info.Status= estado.szReservado;
            info.DelayReason = estado.Nombre;
        }

        Regex regex = new Regex("(<\\?xml.*?>| xmlns:(xs.=\".*\"))");
        string resultado = regex.Replace(Serializar.SerializeXML(info, false, false), "");
        /*regex= new Regex("<(\\w+)>([^<>]+)?<\\/\\1>", RegexOptions.IgnoreCase);
        resultado = regex.Replace(resultado, "<$1><![CDATA[$2]]></$1>");*/
        return resultado;
    }
}