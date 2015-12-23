using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MotorolaWS;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SDG.EBUS.Motorola;

/// <summary>
/// Summary description for ESB
/// </summary>
public partial class ESB
{
    public class MotorolaRequestP
    {
        public MotorolaPartsHoldRequest Request { get; set; }
        public AuthenticationHeader Header { get; set; }

        public MotorolaRequestP() { }

        public MotorolaRequestP(MotorolaPartsHoldRequest request, AuthenticationHeader header)
        {
            Request = request;
            Header = header;
        }
    }

    public static MotorolaRequestP MotorolaPartsHoldCreate(Conector conector, string ods, string repuestos)
    {
        if (string.IsNullOrEmpty(repuestos))
            return null;

        MotorolaPartsHoldRequest request = new MotorolaPartsHoldRequest();
        AuthenticationHeader header = new AuthenticationHeader();
        MotorolaRequestP motorolaRequest = new MotorolaRequestP(request, header);

        header.FirstRow = 0;
        header.MaxRow = 0;

        request.SupplierWONumber = ods;

        Shared sucursal = null;

        Query query = new Query("ods");

        query += "motorolaWorkOrder";

        MySqlDataReader reader = conector.Query(query.GetSelect("numero={0}", null, Query.GetValor(ods)));
        if (reader != null && reader.Read())
        {
            request.SMWONumber = reader["motorolaWorkOrder"].ToString();
        }


        if (string.IsNullOrEmpty(request.SMWONumber))
            return null;

        query = new Query("telefono");

        query += "esn";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            request.UnitIdentifier = Shared.ExtractIMEI(reader["esn"].ToString());
        }

        query = new Query("empleados");

        query += "sucursal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            sucursal = Shared.Get(reader["sucursal"].ToString());
            if (string.IsNullOrEmpty(sucursal.szParametro1))  // utilizamos el CAC interno por defecto.
                sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
        }

        query = new Query("movimiento");

        query += "envio"; // Envio
        query += "enviof"; // devolucion

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            // se envio hacia algun lado pero no se ha devuelto.
            if (reader["envio"] != DBNull.Value && reader["enviof"] == DBNull.Value) 
                sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
        }

        List<string> lrespuestos = new List<string>();
        foreach (string repuesto in repuestos.Split(',')) {

            Repuesto info= Repuesto.GetNombre(repuesto);
            lrespuestos.Add(string.IsNullOrEmpty(info.Codigo) ? repuesto : info.Codigo);
        }

        request.PartNumbers = lrespuestos.ToArray();

        header.Username = sucursal.szParametro1;
        header.Password = string.IsNullOrEmpty(sucursal.szParametro3) ? "fixture-local-only" : sucursal.szParametro3;

        return motorolaRequest;
    }

    public static string MotorolaPartsHold(Conector conector, string ods, Query query, string contenido)
    {
        ESBSoapClient client = new ESBSoapClient();
        client.Endpoint.Address = new System.ServiceModel.EndpointAddress(MotorolaUtil.MotorolaEndPointWS);

        MotorolaRequestP motorolaRequest = null;

        try
        {
            motorolaRequest = Serializar.DesSerializeXML<MotorolaRequestP>(contenido, false, false);
        } catch { }
        if(motorolaRequest==null || motorolaRequest.Header==null || motorolaRequest.Request==null) { 
            motorolaRequest = MotorolaPartsHoldCreate(conector, ods, contenido);
            query["contenido"] = Serializar.SerializeXML(motorolaRequest, false, false);
        }

        if (motorolaRequest == null) {
            query["nResultado"] = -1;
            return string.Format("Empty List ({0})", contenido);
        }

        MotorolaPartsHoldResponse response = client.MotorolaPartsHoldProcess(motorolaRequest.Header,  motorolaRequest.Request);

        query["nResultado"] = response.ERROR_CODE;
        if (Convert.ToInt32(response.ERROR_CODE) == 0)
        { // success
        } else {
            query["error"] = response.ERROR_MESSAGE;
        }

        return Serializar.SerializeXML(response, false, false);
    }
}