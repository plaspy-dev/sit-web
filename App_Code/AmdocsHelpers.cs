using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using System.Runtime.Serialization;
using SDG.Componentes;
using System.ComponentModel;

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

    public static Estado GetEnumProducto(string Nombre)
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