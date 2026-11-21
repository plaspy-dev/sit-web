using System.ComponentModel;
public class ESB {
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
}
