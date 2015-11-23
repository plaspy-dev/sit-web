using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using System.Runtime.Serialization;
using SDG.Componentes;
using System.ComponentModel;
using MySql.Data.MySqlClient;

public class AmdocsHelpers
{
    public enum TipoSolicitud {
        [Description("Reparación")]
        Rep,
        [Description("Ley 1480 Devolución del Precio pagado")]
        DevValPagado,
        [Description("Ley 1480 Cambio del equipo")]
        CambEqp
    }

    /*[System.Obsolete("Es necesario colocar este metodo cuando se crea un caso nuevo en Amdocs es necesario migrar la VPN", false)]
    private static void UpdateCases(Conector conector, Conector conectorUpdate) {

        Query query = new Query("amdocs_case");

        query += "id";
        query += "flexible_attributes";
        // query += "additional_attributes";
        // procesamos primero los que no tienen procesado nada, este codigo es para futura remocion
        MySqlDataReader reader = conector.Query(query.GetSelect(@"ods IS NULL 
                                AND creacion>SYSDATE()-INTERVAL 1 HOUR 
                                AND processed IS NULL"));
        if (reader != null)
        {
            while (reader.Read())
            {
                query = new Query("amdocs_case");
                List<FlexibleAttributeVO> FlexibleAttributes = Serializar.DesSerializeXML<List<FlexibleAttributeVO>>(reader["flexible_attributes"].ToString(), true);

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
                        Shared cac = cacs.Find(x => x.szParametro2 == flexible.FlexAttriValue);
                        if (cac != null)
                            query["cacId"] = cac.Id;
                    }
                }
                query["processed"] = "SYSDATE()";

                conectorUpdate.QueryMod(query.GetUpdate("id={0}", Query.GetValor(reader["id"].ToString())));
            }
        }
    }*/

    public static string GetCase(string imei, string min) {

        using (CConector conector = new CConector())
        {
            /*using (CConector conectorUpdate = new CConector())
                UpdateCases(conector, conectorUpdate);*/
            return conector.QueryString("SELECT id FROM amdocs_case WHERE ods IS NULL AND creacion>SYSDATE()-INTERVAL 1 HOUR AND (imei={0} OR min={1})", Query.GetValor(Shared.ExtractIMEI(imei)), Query.GetValor(min));
        }
    }

    public static string GetCase(string documento) {

        using (CConector conector = new CConector())
        {
            /*using (CConector conectorUpdate = new CConector())
                UpdateCases(conector, conectorUpdate);*/
            return conector.QueryString("SELECT id FROM amdocs_case WHERE ods IS NULL AND creacion>SYSDATE()-INTERVAL 1 HOUR AND documento={0}", Query.GetValor(documento));
        }
    }
}

[Serializable]
[DataContract]
public class FlexibleAttributeVO
{
    [DataMember]
    public string FlexAttrName { get; set; }
    [DataMember]
    public string FlexAttriValue { get; set; }
}
[Serializable]
[DataContract]
public class AdditionalAttributeVO
{
    [DataMember]
    public string AttrName { get; set; }
    [DataMember]
    public string AttriValue { get; set; }
}
[Serializable]
[DataContract]
public class ResponseCreateCase
{
    [DataMember]
    public string ExternalTicketId { get; set; }
    [DataMember]
    public string ExternalTicketSystemName { get; set; }
    public ResponseCreateCase()
    {
    }
    public ResponseCreateCase(string id)
    {
        ExternalTicketId = id;
        ExternalTicketSystemName = "SIT";
    }
}
[Serializable]
[DataContract]
public class ResponseCheckResource
{
    [DataMember]
    public DateTime? WarrantyExtensionDate { get; set; }
    [DataMember]
    public string Make { get; set; }
    [DataMember]
    public string Model { get; set; }
    [DataMember]
    public int TotalRepairmentTime { get; set; }
}

[Serializable]
[DataContract]
public class BusinessExceptionFault
{
    [DataMember]
    public string errorCode { get; set;}
    [DataMember]
    public string errorMsg { get; set; }
    [DataMember]
    public string message { get; set; }
}

public class AmdocsStatus {

    // importante para cualquier caso que sea cambio de IMEI es necesario parasarlo a Open.
    public enum Estado {
        [Description("New Case")]
        NewCase,
        [Description("Analisis")]
        Analisis,
        [Description("Fixing")]
        Fixing,
        [Description("Pending Parts")]
        PendingParts,
        [Description("IMEI Repaired")]
        IMEIRepaired,
        [Description("Pending Change IMEI")]
        PendingChangeIMEI,
        [Description("IMEI Replace")]
        IMEIReplaced,
        [Description("Rechazado")]
        Rechazado,
        [Description("Cerrado-Final")]
        CerradoFinal,
        [Description("Domicilio")]
        Domicilio,
        [Description("Enviado Cambiado")]
        EnviadoCambiado,
        [Description("Enviado Rechazado")]
        EnviadoRechazado,
        [Description("Enviado Reparado")]
        EnviadoReparado
    }

    public static string GetNombreStatus(Estado valor)
    {
        try
        {
            return ((DescriptionAttribute)valor.GetType().GetField(valor.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), true)[0]).Description;
        } catch { }
        return "";
    }

    public static List<string> GetEstados() {

        List<string> lista = new List<string>();
        foreach (Estado info in (Estado[])Enum.GetValues(typeof(Estado)))
        {
            lista.Add(GetNombreStatus(info));
        }
        return lista.OrderBy(x=>x).ToList();
    }

    public static Estado GetEnumEstado(string Nombre)
    {
        foreach (Estado info in (Estado[])Enum.GetValues(typeof(Estado)))
        {
            if (GetNombreStatus(info) == Nombre)
                return info;
        }
        // por defecto devuelve el primero
        return Estado.NewCase;
    }
}