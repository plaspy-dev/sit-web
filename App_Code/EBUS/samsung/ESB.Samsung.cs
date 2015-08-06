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
    private static Regex regexNumberPhone = new Regex("^(\\d)\\1*$");
    private static Regex regexSN = new Regex("SN:(\\w+)", RegexOptions.IgnoreCase);
    public static string ExtractSN(string valor)
    {
        Match match = regexSN.Match(valor);
        if (match.Success)
            return match.Groups[1].Value;
        return null;
    }

    public static string SamsungProcess(Conector conector, string ods, string nuevoEstado, Query query, bool update)
    {
        string contenido = "";
        if (!string.IsNullOrEmpty(nuevoEstado) && nuevoEstado.StartsWith("<")) {
            contenido = nuevoEstado;
        } else {
            contenido = ActualizarODSSamsung(conector, ods, update, ref nuevoEstado);
            if (string.IsNullOrEmpty(contenido)) // no actualizamos si no existe el token de samsung
                return null;
            query["contenido"] = contenido;
        }
        saGSPNdev request = new saGSPNdev();
        request.Url = SamsungUtils.SamsungEndPoint;

        string response = update ? request.UpdateRepairTicket_Latin(contenido) : request.CreateRepairTicket_Latin(contenido);
        if (!string.IsNullOrEmpty(response))
        {
            SDG.EBUS.Samsung.Response.rootdoc respuesta = Serializar.DesSerializeXML<SDG.EBUS.Samsung.Response.rootdoc>(response, false, false);
            query["nResultado"] = respuesta.RetCode.ToString();
            if (respuesta.RetCode == 0)
            {
                Query queryods = new Query("ods");
                queryods["samsungTicket"] = respuesta.TicketNo + ";" + nuevoEstado;
                if (conector.QueryMod(queryods.GetUpdate("numero={0}", ods)) == -1)
                {
                    // hace algo con el error
                }
            } else {
                query["error"] = respuesta.ErrMsg;
            }
        }
        return response;
    }

    public static string ActualizarODSSamsung(Conector conector, string ods, bool update, ref string estado) {

        Query query;
        MySqlDataReader reader;
        rootdoc info = new rootdoc(update);
        info.ASCTicketNo = ods;
        string EstadoSamsung = "";
        string ReasonSasmung = "";
		// info.WtyExceptionCode, esto es en caso que se rechace la garantia
        /*
            Company	Code	Description
            C390	OTWE1	One time Extension (L/P)
            C390	VOID1	Impact Damage
            C390	VOID2	Liquid Damage
            C390	VOID3	Phone Lock
            C390	VOID4	Overseas Model
         */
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
        // info.WTYConditionCode // codigos IRIS
        // info.WTYSymptomCode 
        // info.DefectBlockCode 
        // info.RepairDesc // codigos IRIS

        if (update)
        {
            query = new Query("ods");

            query += "samsungTicket";
            reader = conector.Query(query.GetSelect("numero=" + ods));
            if (reader != null && reader.Read())
            {
                string[] ticket= reader["samsungTicket"].ToString().Split(';');
                info.TicketNo= ticket[0];
                if(ticket.Length>1)
                    EstadoSamsung= ticket[1];
                if (ticket.Length > 2)
                    ReasonSasmung = ticket[2];
            }
            if (string.IsNullOrEmpty(info.TicketNo))
                return null;

            query = new Query("partes");
            
            query += "numeroparte";
            query += "csintoma";
            query += "creparacion";

            reader = conector.Query(query.GetSelect("ods=" + ods + " ORDER BY id"));
            if (reader != null)
            {
                int pos=0;
                while (reader.Read())
                {
                    if (string.IsNullOrEmpty(info.WTYSymptomCode))
                    {
                        Shared codigoreparacion = Shared.Get(reader["creparacion"].ToString());
                        if (!string.IsNullOrEmpty(codigoreparacion.Nombre))
                        {
                            info.WTYSymptomCode = Shared.Get(reader["csintoma"].ToString()).Nombre;
                            info.WTYDefectCode = codigoreparacion.Nombre[0].ToString();
                            info.WTYRepairCode = codigoreparacion.Nombre.Substring(1);
                            info.RepairDesc = codigoreparacion.Descripcion;
                        }
                    }

                    if (reader["numeroparte"] != DBNull.Value)
                    {
                        rootdoc.RootTable.TableRow row = new rootdoc.RootTable.TableRow();
                        row.PartsSegNo = pos.ToString("0000");
                        Repuesto repuesto = Repuesto.Get(reader["numeroparte"].ToString());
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

            query = new Query("movimiento");

            query +="guia";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read()) {
                info.ShipInNo = reader["guia"].ToString();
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
                /*string szEstado= reader["propiedadesEx"].ToString().Split('?')[0];
                if (!string.IsNullOrEmpty(szEstado)) {
                    Shared estadoActual = Shared.Get(szEstado);
                    estado = Shared.Get(estadoActual.parametro2.ToString());
                }*/
            }
        }

        query = new Query("fechas");

        query += "ingreso";
        if (update)
        {
            // query += "elaboracion";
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
                info.EngineerAssignDate = info.ReceiveDate;
                info.EngineerAssignTime = info.ReceiveTime;

                /*if (reader["elaboracion"] != DBNull.Value) {
                    DateTime revision = (DateTime)reader["elaboracion"];
                    info.EngineerAssignDate = revision.ToString("yyyyMMdd");
                    info.EngineerAssignTime = revision.ToString("HHmmss");
                }*/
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
            info.CustFName = pos==-1 ? nombre : nombre.Substring(0, pos);
            if (pos != -1)
                info.CustLName = nombre.Substring(pos + 1);
            if (string.IsNullOrEmpty(info.CustLName))
                info.CustLName = info.CustFName;
            info.HomePhone= reader["telefono"].ToString();
            info.UniqueID = reader["documento"].ToString();
            info.OfficePhone = reader["telefono"].ToString();
            info.Email = reader["email"].ToString();
            if (!Notificaciones.IsValidEmail(info.Email))
                info.Email = null;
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
            if (update) {
                info.EngineerCode = reader["tecnico"].ToString();
                info.EngineerName = CUsuario.GetNombre(reader["tecnico"].ToString());
            }
            info.State = Shared.GetDepartamento(conector, sucursal.Descripcion).szReservado;
            if (string.IsNullOrEmpty(info.State) || info.State=="-1")
                info.State = "11"; // seleccionamos el de interno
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
            info.ModelCode = Shared.Get(reader["modelo"].ToString()).Nombre;
            info.Serial = ExtractSN(reader["propiedades"].ToString());
            info.IMEI = Shared.ExtractIMEI(reader["esn"].ToString());

            if (reader["compra"] != DBNull.Value)
                info.PurchaseDate = ((DateTime)reader["compra"]).ToString("yyyyMMdd");

            info.CellPhone = reader["numero"].ToString();
            if (string.IsNullOrEmpty(info.HomePhone))
                info.HomePhone = info.CellPhone;
            if (!string.IsNullOrEmpty(SamsungUtils.OverrideModel))
                info.ModelCode = SamsungUtils.OverrideModel;
            /*
            GT-E1075ZKLCOM
GT-E1085ZKLCOM
UN32C4000PXZL
GT-B3410
UN40B7000WFXZL
LN40A450C1XZL
LN32A550P3RXZL
WB15N3W1/YE
UN46B7000WFXZL
UN32C5000QRXZL
LN32R71BAX/XAO
            */
        }

        if (update) {

            if (!string.IsNullOrEmpty(estado)) { 
                string []estados=estado.Split(';');
                info.Status= estados[0];
                if(estados.Length>1)
                    info.DelayReason = estados[1];
            } else if (!string.IsNullOrEmpty(EstadoSamsung)) {
                info.Status = EstadoSamsung;
                info.DelayReason = ReasonSasmung;
            }
            /*
            Company	Code	Description
        -	ST030	Pending
        -	ST035	Repair Completed
        -	ST040	Goods Delivered
        -	ST051	Cancelled by Agent
        -	ST052	Cancelled by ASC
             */
            /*info.Status = "ST015";
            info.DelayReason = "HA005"; // Acknowledged (ASC)*/

            if (string.IsNullOrEmpty(info.Status))
            {
                info.Status = "ST025";
                info.DelayReason = "HE005"; // Repair in progress
            }

            /*
             Company	Status Code	Reason Code	Description
             
-	ST030	Pending
-	ST030	HP030	Waiting for Confirmation from customer
-	ST030	HP035	Waiting for Confirmation from SAMSUNG (SAW)
-	ST030	HP040	Parts Not Available (Samsung)
-	ST030	HP045	Parts Not available (ASC)
-	ST030	HPZ42	Parts picking process
-	ST030	HPZ43	Parts ship in progress
-	ST030	HPZ51	Parts delivered on ASC
-	ST035	Repair Completed
-	ST035	HL005	Repair Completed
-	ST035	HL015	Ship out repaired product
-	ST035	HLZ11	Waiting for product pick-up (Already informed/Customer)
-	ST040	Goods Delivered
-	ST040	HG005	Goods delivered
-	ST040	HG010	Warranty claimed
-	ST052	Cancelled by ASC
             */
            estado = info.Status + ";" + info.DelayReason;
        }

        info.CellPhone= CheckNumberPhone(info.CellPhone);
        info.HomePhone= CheckNumberPhone(info.HomePhone);

        Regex regex = new Regex("(<\\?xml.*?>| xmlns:(xs.=\".*\"))");
        string resultado = regex.Replace(Serializar.SerializeXML(info, false, false), "");
        /*regex= new Regex("<(\\w+)>([^<>]+)?<\\/\\1>", RegexOptions.IgnoreCase);
        resultado = regex.Replace(resultado, "<$1><![CDATA[$2]]></$1>");*/
        return resultado;
    }

    public static string CheckNumberPhone(string number) {
        if (!string.IsNullOrEmpty(number))
        {
            if (!regexNumberPhone.Match(number).Success)
                return number;
        }
        return "0310000142";
    }
}