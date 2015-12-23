using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MotorolaWS;
using MySql.Data.MySqlClient;
using SDG.EBUS.Motorola;

/// <summary>
/// Summary description for ESB
/// </summary>
public partial class ESB
{
    public class MotorolaRequestS
    {
        public MotorolaShipReceiveRequest Request { get; set; }
        public AuthenticationHeader Header { get; set; }

        public MotorolaRequestS() { }
        public MotorolaRequestS(MotorolaShipReceiveRequest request, AuthenticationHeader header)
        {
            Request = request;
            Header = header;
        }
    }

    public static MotorolaRequestS MotorolaCreateShip(Conector conector, string ods, ArchivoPlano.CustomShippingType estado)
    {
        MotorolaShipReceiveRequest request = new MotorolaShipReceiveRequest();
        AuthenticationHeader header = new AuthenticationHeader();
        MotorolaRequestS motorolaRequest = new MotorolaRequestS(request, header);

        header.FirstRow = 0;
        header.MaxRow = 0;

        request.SupplierWONumber = ods;
        request.TrackingNumber = "";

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

        query = new Query("descripcion");
        query += "PropiedadesEx";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            request.SwapUnitIdentifier = Shared.ExtractIMEI(reader["PropiedadesEx"].ToString());
        }
        if (string.IsNullOrEmpty(request.SwapUnitIdentifier))
            request.SwapUnitIdentifier = "";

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

        switch (estado)
        {
            case ArchivoPlano.CustomShippingType.ReceiveFromL2:
                query += "enviof";
                sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
                break;
            case ArchivoPlano.CustomShippingType.ReceiveFromL3L4:
                query += "llegada";
                query += "guiaf";
                break;
            case ArchivoPlano.CustomShippingType.ShipToL3L4:
                query += "envio";
                query += "guia";
                break;
            case ArchivoPlano.CustomShippingType.ReturnToRegional:
                query += "llegadaf";
                query += "guiaf";
                estado = ArchivoPlano.CustomShippingType.ReturnToCustomer;
                break;
            case ArchivoPlano.CustomShippingType.ReturnToCustomer:
                query = new Query("fechas");
                query += "salidaFinal";
                break;
        }

        reader = conector.Query(query.GetSelect("id={0}", null, ods));
        if (reader != null && reader.Read())
        {
            // fecha = (DateTime)reader[0];
            try { request.TrackingNumber = reader[1].ToString(); } catch { }
        }

        request.Type = (ShippingType)(int)estado;

        header.Username = sucursal.szParametro1;
        header.Password = string.IsNullOrEmpty(sucursal.szParametro3) ? "fixture-local-only" : sucursal.szParametro3;

        return motorolaRequest;
    }

    public static string MotorolaShipWS(Conector conector, string ods, Query query, string contenido)
    {
        ESBSoapClient client = new ESBSoapClient();
        client.Endpoint.Address = new System.ServiceModel.EndpointAddress(MotorolaUtil.MotorolaEndPointWS);

        MotorolaRequestS motorolaRequest = null;

        ArchivoPlano.CustomShippingType estado = ArchivoPlano.CustomShippingType.Ninguno;

        try
        {
            if (contenido.Length < 2) {// es el estado
                estado = (ArchivoPlano.CustomShippingType)Convert.ToInt32(contenido);
            }
        } catch { }
        if (estado!=ArchivoPlano.CustomShippingType.Ninguno)
        {
            motorolaRequest = MotorolaCreateShip(conector, ods, estado);
            query["contenido"] = Serializar.SerializeXML(motorolaRequest, false, false);
        } else {
            motorolaRequest = Serializar.DesSerializeXML<MotorolaRequestS>(contenido, false, false);
        }

        if (motorolaRequest == null)
        {
            query["nResultado"] = -1;
            return string.Format("WorkOrderError ({0})", contenido);
        }

        MotorolaShipReceiveResponse response = client.MotorolaShipReceiveProcess(motorolaRequest.Header, motorolaRequest.Request);

        query["nResultado"] = response.ERROR_CODE;
        if (Convert.ToInt32(response.ERROR_CODE) == 0) { // success
        } else {
            query["error"] = response.ERROR_MESSAGE;
        }

        return Serializar.SerializeXML(response, false, false);
    }
}