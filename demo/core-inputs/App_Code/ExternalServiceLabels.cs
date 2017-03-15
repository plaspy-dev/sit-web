using System.ComponentModel;
public class ESB {
    public enum NombreWebService {

        [Description("Consulta archivo")]
        ConsultarArchivo=0,
        [Description("Amdocs UpdateCase")]
        AmdocsUpdateCase=1,
        [Description("Amdocs AddNotes")]
        AmdocsAddNotesToCase=2,
        [Description("Motorola Create")]
        MotorolaCreate,
        [Description("Motorola Update")]
        MotorolaUpdateCase,
        [Description("Samsung Create")]
        SamsungCreate,
        [Description("Samsung Update")]
        SamsungUpdate,
        [Description("Motorola Ship")]
        MotorolaShip,
        [Description("Motorola Ship WS")]
        MotorolaShipWS,
        [Description("Motorola Parts Hold")]
        MotorolaPartsHold,
        [Description("Motorola Update Test")]
        MotorolaUpdateCaseTest,
        [Description("UNOE Entrada")]
        UNOEEntrada,
        [Description("UNOE Salida")]
        UNOESalida,
        [Description("UNOE Requisición")]
        UNOERequisicion,
        [Description("UNOE Pedidos")]
        UNOEPedidos,
        [Description("Huawei Update")]
        HuaweiUpdate,
        [Description("Huawei Check")]
        HuaweiCheck,
        [Description("Sony Create Initial")]
        SonyCreateInitial,
        [Description("Sony Update Event")]
        SonyUpdateEvent,
        [Description("Sony Repair")]
        SonyRepair,
        [Description("Sony Stock")]
        SonyStock,
    }
    public static string GetNombreServicio(NombreWebService valor)
    {
        try
        {
            return ((DescriptionAttribute)valor.GetType().GetField(valor.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), true)[0]).Description;
        } catch { }
        return "";
    }
}
