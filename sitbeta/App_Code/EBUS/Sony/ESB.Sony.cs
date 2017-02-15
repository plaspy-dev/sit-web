using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;

public partial class ESB
{
    public static string SonyCreate(Conector conector, string ods, string nuevoEstado, Query query)
    {
        // SIT.ESB.Sony.CreateReturnType algo = new SIT.ESB.Sony.CreateReturnType();
        /*string contenido = "";
        if (!string.IsNullOrEmpty(nuevoEstado) && nuevoEstado.StartsWith("<"))
        {
            contenido = nuevoEstado;
            rootdoc info = Serializar.DesSerializeXML<rootdoc>(nuevoEstado, false, false);
            nuevoEstado = info.Status + ";" + info.DelayReason;
        }
        else
        {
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
            }
            else
            {
                query["error"] = respuesta.ErrMsg;
            }
        }
        return response;*/
        return null;
    }

    public static string SonyRepair(Conector conector, string ods, string nuevoEstado, Query query)
    {
        /*string contenido = "";
        if (!string.IsNullOrEmpty(nuevoEstado) && nuevoEstado.StartsWith("<"))
        {
            contenido = nuevoEstado;
            rootdoc info = Serializar.DesSerializeXML<rootdoc>(nuevoEstado, false, false);
            nuevoEstado = info.Status + ";" + info.DelayReason;
        }
        else
        {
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
            }
            else
            {
                query["error"] = respuesta.ErrMsg;
            }
        }
        return response;*/
        return null;
    }
}