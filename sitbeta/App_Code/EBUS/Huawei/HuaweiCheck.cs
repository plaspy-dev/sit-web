using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using SDG.Componentes;

/// <summary>
/// Summary description for HuaweiCheck
/// </summary>
public partial class ESB
{
    public static string HuaweiCheck(Conector conector, string ods, string contenido, Query query)
    {
        INPUTDATAINFOUPLOAD info;

        if (!string.IsNullOrEmpty(contenido) && contenido.StartsWith("<"))
        {
            info = Serializar.DesSerializeXML<INPUTDATAINFOUPLOAD>(contenido, false, false);
        } else {
            info = new INPUTDATAINFOUPLOAD();
            info.UPLOADID = contenido;
            query["contenido"] = Serializar.SerializeXML(info, false, false);
        }

        string resultado = HuaweiUtils.MakeRequest(info);
        Match match = HuaweiUtils.cleanXMLReponse.Match(resultado);
        OUTPUTDATAINFOUPLOAD result = Serializar.DesSerializeXML<OUTPUTDATAINFOUPLOAD>(match.Groups[1].Value, false, false);
        query["nResultado"] = result.RETURNCODE==100 && result.FAILNUM == 0 ? 0 : result.RETURNCODE;
        if (result.RETURNCODE == 100 && result.FAILNUM==0) {
        } else {                
            string error=null;
            if(result.JOBRESULT!=null)
                error= result.JOBRESULT.CAUSATION;
            if (string.IsNullOrEmpty(error))
                error = result.RETURNDESCRIPTION;
            query["error"] = error;

            if (result.RETURNCODE == 103) // The uploaded ticket execution is not complete
                throw new Exception(error);
        }
        return resultado;
    }
}