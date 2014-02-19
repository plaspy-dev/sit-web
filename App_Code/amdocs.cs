using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using SDG.Componentes;
using MySql.Data.MySqlClient;

/// <summary>
/// Conector de servicios entre AMDOCS y SIT
/// </summary>
[WebService(Namespace = "http://org-21.example.test/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
[System.Web.Script.Services.ScriptService]
public class amdocs : System.Web.Services.WebService {

    public amdocs () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    public ResponseCreateCase CreateRepairCase(string CaseId, string Priority, string Status, string ProductLine, string ContactFirstName, string ContactLastName
        , string ContactPhoneNumber, List<string> CaseTypeLevels, string Notes, DateTime CreationDate, string AgentId, string Market
        , string AffiliateId, List<FlexibleAttributeVO> FlexibleAttributes, List<AdditionalAttributeVO> AdditionalAttributes)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  CreateRepairCaseOld");

        return new amdocs2().CreateRepairCase(CaseId, Priority, Status, ProductLine, ContactFirstName, ContactLastName, ContactPhoneNumber, CaseTypeLevels
            , Notes, CreationDate, AgentId, Market, AffiliateId, FlexibleAttributes, AdditionalAttributes);

        /*Logs.WriteLog(Serializar.SerializeXML(CaseTypeLevels, false));
        Logs.WriteLog(Serializar.SerializeXML(FlexibleAttributes, false));
        Logs.WriteLog(Serializar.SerializeXML(AdditionalAttributes, false));

        Query query = new Query("amdocs_case");

        query["id"] = CaseId;
        query["prioridad"]=Priority;
        query["estado"]=Status;
        query["linea_producto"]=ProductLine;
        query["nombre"]=ContactFirstName;
        query["apellido"]=ContactLastName;
        query["telefono"]=ContactPhoneNumber;
        query["notas"]=Notes;
        query["creacion"]=Query.GetMySQLDateFormat(CreationDate, true);
        query["agente"]=AgentId;
        query["mercado"]=Market;
        query["idAfiliado"]=AffiliateId;

        // CaseTypeLevels
        // FlexibleAttributes
        // AdditionalAttributes

        using(CConector conector= new CConector()) {
            if (conector.QueryMod(query.GetInsert()) == -1) {
                /*BusinessExceptionFault exception = new BusinessExceptionFault { 
                    errorCode= "500", errorMsg=conector.GetLastError()
                };
                throw new FaultException<BusinessExceptionFault>(exception);
                throw new Exception(conector.GetLastError());
            }
        }

        return new ResponseCreateCase(CaseId);*/
    }

    [WebMethod]
    public void UpdateTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatusDescription, string CaseStatus, string AgentId, DateTime UpdateDate
        , string Market, string AffiliateId, List<FlexibleAttributeVO> FlexibleAttribute)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  UpdateTicketOld");
        new amdocs2().UpdateTicket(CaseId, ExternalTicketId, SystemName, OldStatusDescription, CaseStatus, AgentId, UpdateDate, Market, AffiliateId, FlexibleAttribute);

        /*Logs.WriteLog(Serializar.SerializeXML(FlexibleAttribute, false));

        // ExternalTicketId --> omitido es el mismo caseid
        // SystemName --> omitido es el nombre de SIT
        // OldStatusDescription --> no me importa

        Query query = new Query("amdocs_case");

        query["estado"] = CaseStatus;
        query["modificacion"] = Query.GetMySQLDateFormat(UpdateDate, true);
        query["agente"] = AgentId;
        query["mercado"] = Market;
        query["idAfiliado"] = AffiliateId;
        // FlexibleAttribute

        using (CConector conector = new CConector())
        {
            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(CaseId))) == -1)
            {
                throw new Exception(conector.GetLastError());
            }
        }*/
    }

    [WebMethod]
    public void AddNotesToTicket(string CaseId,string ExternalTicketId,string SystemName,string Notes,string AgentId,string Market,string AffiliateId)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  AddNotesToTicketOld");
        // ExternalTicketId --> omitido es el mismo caseid
        // SystemName --> omitido es el nombre de SIT

        new amdocs2().AddNotesToTicket(CaseId, ExternalTicketId, SystemName, Notes, AgentId, Market, AffiliateId);

        /*Query query = new Query("amdocs_case");

        query["id"] = CaseId;
        query.AddCampo("notas", "CONCAT(notas,'\r\n'," + Query.GetValor(Notes) + ")",false);
        query["agente"] = AgentId;
        query["mercado"] = Market;
        query["idAfiliado"] = AffiliateId;

        using (CConector conector = new CConector())
        {
            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(CaseId))) == -1)
            {
                throw new Exception(conector.GetLastError());
            }
        }*/
    }

    [WebMethod]
    public void CloseTicket(string CaseId,string ExternalTicketId,string SystemName,string OldStatus,string NewStatus,string Notes,string ResolutionCode1
        ,string ResolutionCode2,string AgentId,List<string> CaseTypeLevels,string Market,string AffiliateId,DateTime CloseDate)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  CloseTicketOld");
        new amdocs2().CloseTicket(CaseId, ExternalTicketId, SystemName, OldStatus, NewStatus, Notes, ResolutionCode1, ResolutionCode2, AgentId, CaseTypeLevels, Market, AffiliateId, CloseDate);
        /*Logs.WriteLog(Serializar.SerializeXML(CaseTypeLevels, false));

        // ExternalTicketId --> omitido es el mismo caseid
        // SystemName --> omitido es el nombre de SIT
        // OldStatus --> no me interesa

        Query query = new Query("amdocs_case");

        query["id"] = CaseId;
        query["estado"] = NewStatus;
        query.AddCampo("notas", "CONCAT(notas,'\r\n'," + Query.GetValor(Notes) + ")", false);
        query["agente"] = AgentId;
        query["mercado"] = Market;
        query["idAfiliado"] = AffiliateId;
        query["resolucion1"] = ResolutionCode1;
        query["resolucion2"] = ResolutionCode2;
        query["cierre"] = Query.GetMySQLDateFormat(CloseDate, true);

        // CaseTypeLevels

        using (CConector conector = new CConector())
        {
            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(CaseId))) == -1)
            {
                throw new Exception(conector.GetLastError());
            }
        }*/
    }

    /*public class ResponseCheckResource {
        public DateTime? WarrantyExtensionDate { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int TotalRepairmentTime { get; set; }
    }*/

    [WebMethod]
    public ResponseCheckResource CheckResource(string TypeDevice, string Value)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  CheckResourceOld");
        return new amdocs2().CheckResource(TypeDevice, Value);

        /*ResponseCheckResource respuesta = new ResponseCheckResource();
        respuesta.WarrantyExtensionDate = null;

        Query query = new Query("telefono");

        query["ingreso"]="fechas.ingreso";
        query["disponible"] = "IF(movimiento.id IS NULL, fechas.reparacion, movimiento.llegada)";
        query["dias"] = "DATEDIFF(IF(movimiento.id IS NULL, fechas.reparacion, movimiento.llegada),fechas.ingreso)";
        query["compra"] = "telefono.compra";
        query["modelo"] = "modelo.nombre";
        query["modeloc"] = "modelo.descripcion";
        query["marca"] = "marca.nombre";
        query["estadofinal"] = "estadoFinal.nombre";

        using (CConector conector = new CConector())
        {
            MySqlDataReader reader= conector.Query(query.GetSelect("WHERE esn=" + Query.GetValor("IMEI:" + Value) + " ORDER BY fechas.ingreso"
                                , "LEFT JOIN fechas ON (fechas.id=telefono.id)"
                                + " LEFT JOIN movimiento ON (movimiento.id=telefono.id)"
                                + " LEFT JOIN descripcion ON (descripcion.id=telefono.id)"
                                +" LEFT JOIN shared AS estadoFinal ON (estadoFinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))"
                                + " LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)"
                                + " LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)"));
            if (reader != null)
            {
                while (reader.Read())
                {
                    string estadofinal = reader["estadofinal"].ToString();
                    respuesta.TotalRepairmentTime += Convert.ToInt32(reader["dias"]); // agregamos los dias que estuvo en reparacion.
                    respuesta.Model = reader["modeloc"].ToString();
                    respuesta.Make = reader["marca"].ToString();
                    try { 
                        DateTime compra= (DateTime)reader["compra"];
                        respuesta.WarrantyExtensionDate = compra.AddDays(respuesta.TotalRepairmentTime);
                    } catch{}
                }
            }
        }
        return respuesta;*/
    }
}

