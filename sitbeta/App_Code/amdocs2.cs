using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using SDG.Componentes;
using MySql.Data.MySqlClient;

// NOTA: si cambia aquí el nombre de clase "amdocs2", también debe actualizar la referencia a "amdocs2" en Web.config.
// [ServiceBehavior(Namespace = "https://service.example.invalid")]
[ServiceBehavior]
public class amdocs2 : Iamdocs2
{
    public ResponseCreateCase CreateRepairCase(string CaseId, string Priority, string Status, string ProductLine, string ContactFirstName, string ContactLastName
        , string ContactPhoneNumber, List<string> CaseTypeLevels, string Notes, DateTime CreationDate, string AgentId, string Market
        , string AffiliateId, List<FlexibleAttributeVO> FlexibleAttributes, List<AdditionalAttributeVO> AdditionalAttributes)
    {
        /*Logs.WriteLog(DateTime.Now.ToString() + ":  CreateRepairCase");
        Logs.WriteLog("CaseTypeLevels");
        foreach (string valor in CaseTypeLevels)
            Logs.WriteLog(valor);
        Logs.WriteLog("FlexibleAttributes");
        foreach (FlexibleAttributeVO valor in FlexibleAttributes)
            Logs.WriteLog(valor.FlexAttrName + "=" + valor.FlexAttriValue);
        Logs.WriteLog("AdditionalAttributes");
        foreach(AdditionalAttributeVO valor in AdditionalAttributes)
            Logs.WriteLog(valor.AttrName + "=" + valor.AttriValue);*/

        Query query = new Query("amdocs_case");

        query["id"] = CaseId;
        query["prioridad"] = Priority;
        query["estado"] = Status;
        query["linea_producto"] = ProductLine;
        query["nombre"] = ContactFirstName;
        query["apellido"] = ContactLastName;
        query["telefono"] = ContactPhoneNumber;
        query["notas"] = Notes;
        query["creacion"] = Query.GetMySQLDateFormat(CreationDate, true);
        query["agente"] = AgentId;
        query["mercado"] = Market;
        query["idAfiliado"] = AffiliateId;

        // verificamos que el caso tenga un MIN asociado.
        /*FlexibleAttributeVO flexibleMin= FlexibleAttributes.Find(x=>x.FlexAttrName=="ServTec_MSISDN");
        if (flexibleMin == null) {
            BusinessExceptionFault exception = new BusinessExceptionFault {
                errorCode = "400",
                errorMsg = "Error. No existe FlexibleAttributes ServTec_MSISDN"
            };
            throw new FaultException<BusinessExceptionFault>(exception);
        }
        query["min"] = flexibleMin.FlexAttriValue;*/

        query["flexible_attributes"] = Serializar.SerializeXML(FlexibleAttributes, true);
        query["additional_attributes"] = Serializar.SerializeXML(AdditionalAttributes, true);

        FlexibleAttributeVO flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "ServTec_MSISDN");
        if (flexible != null)
            query["min"] = flexible.FlexAttriValue;
        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "Repair_IdentifierNumber");
        if (flexible != null)
            query["documento"] = flexible.FlexAttriValue;
        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "ServTec_IMEI");
        if (flexible != null)
            query["imei"] = flexible.FlexAttriValue;
        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "dealerId");
        if (flexible != null)
        {
            query["cac"] = flexible.FlexAttriValue;
            if (!string.IsNullOrEmpty(flexible.FlexAttriValue))
            {
                List<Shared> cacs = Shared.Get(Shared.Tipos.Sucursales);
                Shared cac= cacs.Find(x => x.szParametro2 == flexible.FlexAttriValue);
                if (cac != null)
                    query["cacId"] = cac.Id;
            }
        }
        query["processed"] = "SYSDATE()";

        
        // CaseTypeLevels
        // FlexibleAttributes
        // AdditionalAttributes

        using (CConector conector = new CConector())
        {
            if (conector.QueryMod(query.GetInsert()) == -1)
            {
                string mensaje = conector.LastError.Contains("Duplicate entry") ? ("Caso existente " + CaseId) : "Error ingresando el caso";
                BusinessExceptionFault exception = new BusinessExceptionFault { 
                    errorCode= "500", errorMsg= mensaje
                };
                throw new FaultException<BusinessExceptionFault>(exception);
                // throw new Exception(conector.LastError);
            }
        }

        return new ResponseCreateCase(CaseId);
    }

    public void UpdateTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatusDescription, string CaseStatus, string AgentId, DateTime UpdateDate
        , string Market, string AffiliateId, List<FlexibleAttributeVO> FlexibleAttribute)
    {
        /*Logs.WriteLog(DateTime.Now.ToString() + ":  UpdateTicket");
        Logs.WriteLog("FlexibleAttribute");
        foreach (FlexibleAttributeVO valor in FlexibleAttribute)
            Logs.WriteLog(valor.FlexAttrName + "=" + valor.FlexAttriValue);*/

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
                throw new Exception(conector.LastError);
            }
        }
    }

    public void AddNotesToTicket(string CaseId, string ExternalTicketId, string SystemName, string Notes, string AgentId, string Market, string AffiliateId)
    {
        // Logs.WriteLog(DateTime.Now.ToString() + ":  AddNotesToTicket");
        // ExternalTicketId --> omitido es el mismo caseid
        // SystemName --> omitido es el nombre de SIT

        Query query = new Query("amdocs_case");

        query["id"] = CaseId;
        query.AddCampo("notas", "CONCAT(notas,'\r\n'," + Query.GetValor(Notes) + ")", false);
        query["agente"] = AgentId;
        query["mercado"] = Market;
        query["idAfiliado"] = AffiliateId;

        using (CConector conector = new CConector())
        {
            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(CaseId))) == -1)
            {
                throw new Exception(conector.LastError);
            }
        }
    }

    public void CloseTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatus, string NewStatus, string Notes, string ResolutionCode1
        , string ResolutionCode2, string AgentId, List<string> CaseTypeLevels, string Market, string AffiliateId, DateTime CloseDate)
    {
        /*Logs.WriteLog(DateTime.Now.ToString() + ":  CloseTicket");
        Logs.WriteLog("CaseTypeLevels");
        foreach (string valor in CaseTypeLevels)
            Logs.WriteLog(valor);*/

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
                throw new Exception(conector.LastError);
            }
        }
    }

    public ResponseCheckResource CheckResource(string TypeDevice, string Value)
    {
        // Logs.WriteLog(DateTime.Now.ToString() + ":  CheckResource");

        ResponseCheckResource respuesta = new ResponseCheckResource();
        DateTime? reparacion=null;
        Shared modelo = null;

        using (CConector conector = new CConector())
        {
            Query query = new Query("extension_garantia");

            /*query += "ods";
            query += "reparacion";
            query += "compra";
            query += "cambio_equipo";*/
            query += "modelo";
            query["fecha_inicial"] = "IF(cambio_equipo=1,reparacion,compra)";
            query["fecha_final"] = "IF(cambio_equipo=1,reparacion+INTERVAL 1 YEAR, IF((compra+INTERVAL 1 YEAR)>(reparacion+INTERVAL 3 MONTH), compra+INTERVAL 1 YEAR, reparacion+INTERVAL 3 MONTH))";

            // calculamos la fecha final de garantia
            MySqlDataReader reader = conector.Query(query.GetSelect("imei=" + Query.GetValor(Value) + " ORDER BY reparacion DESC LIMIT 1"));
            if (reader != null && reader.Read())
            {
                try {
                    modelo = Shared.Get(reader["modelo"].ToString());
                    respuesta.WarrantyExtensionDate = (DateTime)reader["fecha_final"];
                    reparacion = (DateTime)reader["fecha_inicial"];
                } catch { }
            }

            query = new Query("telefono");

            query+="modelo";
            query["dias"] = "SUM(DATEDIFF(fechas.reparacion,fechas.ingreso))";

            reader = conector.Query(query.GetSelect(string.Format("telefono.esn={0} {1}{2}"
                                                                   , Query.GetValor("IMEI:" + Value)
                                                                   , reparacion==null ? "" : "AND fechas.ingreso>"
                                                                   , reparacion==null ? "" : Query.GetValor(Query.GetMySQLDateFormat(reparacion.Value, true)))
                                    , "LEFT JOIN fechas ON (fechas.id=telefono.id)"));
            if (reader != null && reader.Read())
            {
                try {
                    if(modelo==null)
                        modelo= Shared.Get(reader["modelo"].ToString());
                    respuesta.TotalRepairmentTime = Convert.ToInt32(reader["dias"]);
                } catch { }
            }

            if (modelo!= null)
            {
                Shared marca = Shared.Get(modelo.parametro1.ToString());
                respuesta.Model = modelo.Descripcion;
                respuesta.Make = marca.Nombre;
            }
        }
        return respuesta;
    }
}
