using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Reflection;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Xml.Serialization;
using System.ComponentModel;
using System.ServiceModel;
using System.Web.Services.Protocols;
using SDG.EBUS.Motorola;

/// <summary>
/// Descripción breve de ESB
/// </summary>
public partial class ESB
{
    public enum NombreWebService {

        [Description("Consulta archivo")]
        ConsultarArchivo=0,
        [Description("Amdocs UpdateCase")]
        AmdocsUpdateCase=1,
        [Description("Amdocs AddNotes")]
        AmdocsAddNotesToCase=2,
        /*[Description("Motorola Create")]
        MotorolaCreate=3,
        [Description("Motorola Update")]
        MotorolaUpdateCase =4,*/
        [Description("Samsung Create")]
        SamsungCreate =5,
        [Description("Samsung Update")]
        SamsungUpdate =6,
        /*[Description("Motorola Ship")]
        MotorolaShip =7,
        [Description("Motorola Ship WS")]
        MotorolaShipWS =8,
        [Description("Motorola Parts Hold")]
        MotorolaPartsHold =9,
        [Description("Motorola Update Test")]
        MotorolaUpdateCaseTest =10,*/
        [Description("UNOE Entrada")]
        UNOEEntrada = 11,
        [Description("UNOE Salida")]
        UNOESalida = 12,
        [Description("UNOE Requisición")]
        UNOERequisicion = 13,
        [Description("UNOE Pedidos")]
        UNOEPedidos = 14,
        [Description("Huawei Update")]
        HuaweiUpdate = 15,
        [Description("Huawei Check")]
        HuaweiCheck = 16,
        [Description("Sony Create Initial")]
        SonyCreateInitial = 17,
        [Description("Sony Update Event")]
        SonyUpdateEvent = 18,
        [Description("Sony Repair")]
        SonyRepair = 19,
        [Description("Sony Stock")]
        SonyStock = 20,
        [Description("UNOE Requisicion GT")]
        UNOERequisionGT = 21,
        [Description("Alcatel Confirmation")]
        AlcatelConfirmation= 22,
        [Description("Alcatel In Repair Process")]
        AlcatelInRepairProcess = 23,
        [Description("Alcatel Repair Complete")]
        AlcatelRepairComplete = 24,
        [Description("Alcatel Notify Invalid Warranty")]
        AlcatelNotifyInvalidWarranty = 25,
        [Description("Alcatel Device Send To Customer")]
        AlcatelDeviceSendToCustomer = 26,
        [Description("Alcatel Confirmation OOW")]
        AlcatelConfirmationOOW = 27,
        [Description("Alcatel Received device of the customer")]
        AlcatelConfirmationReceivedDeviceCustomer = 28
    }

    public static string GetNombreServicio(NombreWebService valor)
    {
        try
        {
            return ((DescriptionAttribute)valor.GetType().GetField(valor.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), true)[0]).Description;
        } catch { }
        return "";
    }

	public ESB() {}
    public bool InsertMessage(Conector conector, string ods, object objeto, NombreWebService tipo) {

        Query query=new Query("webservices_bus");

        query["ods"]= ods;
        query["contenido"]=Serializar.SerializeXML(objeto);
        query["tipo"] = ((int)tipo).ToString();
        
        if(conector.QueryMod(query.GetInsert())==-1)
            return false;

        return true;
    }

    public static object ConsumeMessage(Conector conector, string id) {

        Query query = new Query("webservices_bus");

        object resultado = null;

        query += "ods";
        query += "contenido";
        query+="tipo";

        MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
        if (reader != null && reader.Read()) {
            
            query = new Query("webservices_bus");
            query["recepcion"] = "SYSDATE()";
            query["transmision"] = "SYSDATE()";
            query["intentos"] = null; // borramos los proximos reitentos
            query["nextTry"] = null;

            string ods= reader["ods"].ToString();
            string contenido = reader["contenido"].ToString();

            NombreWebService tipo = (NombreWebService)Convert.ToInt32(reader["tipo"]);
            try
            {
                switch (tipo)
                {
                    case NombreWebService.AmdocsUpdateCase:
                        Amdocs.UpdateCase.UpdateCaseService updatecase = new Amdocs.UpdateCase.UpdateCaseService();
                        updatecase.Url = ConfigurationManager.AppSettings["Amdocs.UpdateCase"];

                        Amdocs.UpdateCase.UpdateCaseRequest request = Serializar.DesSerializeXML<Amdocs.UpdateCase.UpdateCaseRequest>(contenido, false, false);

                        Amdocs.UpdateCase.UpdateCaseResponse respuesta = updatecase.UpdateCase(request);
                        resultado = respuesta.status;
                        query["resultado"] = Serializar.SerializeXML(respuesta, false, false);
                        query["nResultado"] = respuesta.status;
                        // devuelve 0 en la respueta respuesta.status=="0"
                        break;
                    case NombreWebService.AmdocsAddNotesToCase:
                        // Actualizacion del caso de amdocs
                        Amdocs.UpdateCaseNotes.UpdateCaseNotesService addnotes = new Amdocs.UpdateCaseNotes.UpdateCaseNotesService();
                        addnotes.Url = ConfigurationManager.AppSettings["Amdocs.UpdateCaseNotes"];

                        Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest requestNotes = Serializar.DesSerializeXML<Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest>(contenido, false, false);
                        Amdocs.UpdateCaseNotes.UpdateCaseNotesResponse respuestaNotes = addnotes.UpdateCaseNotes(requestNotes);
                        resultado = respuestaNotes.status;
                        query["resultado"] = Serializar.SerializeXML(respuestaNotes, false, false);
                        query["nResultado"] = respuestaNotes.status;
                        break;
                    case NombreWebService.ConsultarArchivo:
                        Digitalizacion.SIT archivos = new Digitalizacion.SIT();
                        archivos.Url = ConfigurationManager.AppSettings["Digitalizacion.SIT"];
                        query["resultado"] = archivos.getODS(ods);
                        break;
                    /*case NombreWebService.MotorolaUpdateCase:
                        query["resultado"] = MotorolaUpdateCase(conector, ods, query, contenido, MotorolaUtil.MotorolaRepairURL);
                        break;
                    case NombreWebService.MotorolaUpdateCaseTest:
                        query["resultado"] = MotorolaUpdateCase(conector, ods, query, contenido, MotorolaUtil.MotorolaRepairURLTest);
                        break;*/
                    case NombreWebService.SamsungCreate:
                        query["resultado"] = SamsungProcess(conector, ods, null, query, false);
                        break;
                    case NombreWebService.SamsungUpdate:
                        query["resultado"] = SamsungProcess(conector, ods, contenido, query, true);
                        break;
                    /*case NombreWebService.MotorolaShip:
                        query["resultado"] = MotorolaShipCase(conector, ods, query, contenido);
                        break;
                    case NombreWebService.MotorolaCreate:
                        query["resultado"] = MotorolaCreate(conector, ods, query, contenido);
                        break;
                    case NombreWebService.MotorolaShipWS:
                        query["resultado"]= MotorolaShipWS(conector, ods, query, contenido);
                        break;
                    case NombreWebService.MotorolaPartsHold:
                        query["resultado"] = MotorolaPartsHold(conector, ods, query, contenido);
                        break;*/
                    case NombreWebService.UNOEEntrada:
                        query["resultado"] = UNOEEntrada(conector, ods, contenido, query);
                        break;
                    case NombreWebService.UNOESalida:
                        query["resultado"] = UNOESalida(conector, ods, contenido, query);
                        break;
                    case NombreWebService.UNOERequisicion:
                        query["resultado"] = UNOERequisicion(conector, ods, contenido, query);
                        break;
                    case NombreWebService.HuaweiUpdate:
                        query["resultado"] = HuaweiUpdate(conector, ods, contenido, query);
                        break;
                    case NombreWebService.HuaweiCheck:
                        query["resultado"] = HuaweiCheck(conector, ods, contenido, query);
                        break;
                    case NombreWebService.SonyCreateInitial:
                        query["resultado"] = SonyCreate(conector, ods, contenido, query, "INITIAL");
                        break;
                    case NombreWebService.SonyUpdateEvent:
                        query["resultado"] = SonyUpdate(conector, ods, contenido, query);
                        break;
                    case NombreWebService.SonyRepair:
                        query["resultado"] = SonyRepair(conector, ods, contenido, query, false);
                        break;
                    case NombreWebService.UNOERequisionGT:
                        query["resultado"] = UNOERequisicionGT(conector, ods, contenido, query);
                        break;
                    case NombreWebService.AlcatelConfirmation:
                        query["resultado"] = AlcatelConfirmation(conector, ods, contenido, query, Alcatel.Confirmations.Origins.NEW_CASES);
                        break;
                    case NombreWebService.AlcatelInRepairProcess:
                        query["resultado"] = AlcatelInRepairProcess(conector, ods, contenido, query);
                        break;
                    case NombreWebService.AlcatelRepairComplete:
                        query["resultado"] = AlcatelRepairComplete(conector, ods, contenido, query);
                        break;
                    case NombreWebService.AlcatelNotifyInvalidWarranty:
                        query["resultado"] = AcaltelNotifyInvalidWarranty(conector, ods, contenido, query);
                        break;
                    case NombreWebService.AlcatelDeviceSendToCustomer:
                        query["resultado"] = AlcatelDeviceSendCustomer(conector, ods, contenido, query);
                        break;
                    case NombreWebService.AlcatelConfirmationOOW:
                        query["resultado"] = AlcatelConfirmation(conector, ods, contenido, query, Alcatel.Confirmations.Origins.OOW_CASE);
                        break;
                    case NombreWebService.AlcatelConfirmationReceivedDeviceCustomer:
                        query["resultado"] = AlcatelConfirmationReceivedDeviceCustomer(conector, ods, contenido, query);
                        break;
                    default:
                        return null;
                }
            } catch (SoapException ex) {
                resultado = ex.ToString();
                query["resultado"] = resultado;
                query["nResultado"] = "-1";
                Logs.Write("{0} {1}", id, resultado);
            } catch (Exception ex) {
                resultado = ex.GetType().Name + ": " + ex.ToString();
                query["error"] = resultado;
                query.AddCampo("intentos", "intentos+1", false);
                query.AddCampo("nextTry", "NOW()+INTERVAL POW(2, intentos) SECOND", false);
                Logs.Write("{0} {1}", id, resultado);
            }

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                return null;
            return resultado;
        }
        return resultado;
    }

    public static bool InsertWebService(Conector conector, string ods, string contenido, NombreWebService webService, bool bcontenido=false) {

        Query query = new Query("webservices_bus");

        query["ods"] = ods;
        query["contenido"] = contenido;
        query["tipo"] = ((int)webService).ToString();
        query["creacion"]="SYSDATE()";
        if (bcontenido) {
            if (webService == NombreWebService.SonyRepair) {
                SonyRepair(conector, ods, contenido, query, true);
            }
        }

        return conector.QueryMod(query.GetInsert()) != -1;
    }

    public static bool GetArchivo(Conector conector, string ods) {

        return InsertWebService(conector, ods, ods, NombreWebService.ConsultarArchivo);
    }
}
