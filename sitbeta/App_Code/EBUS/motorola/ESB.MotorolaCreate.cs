using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MotorolaWS;
using MySql.Data.MySqlClient;
using SDG.EBUS.Motorola;

/// <summary>
/// Summary description for MotorolaCreate
/// </summary>
public partial class ESB
{
    public class MotorolaRequestC
    {
        public MotorolaRequest Request { get; set; }
        public AuthenticationHeader Header { get; set; }

        public MotorolaRequestC() { }

        public MotorolaRequestC(MotorolaRequest request, AuthenticationHeader header) {
            Request = request;
            Header = header;
        }
    }

    public static MotorolaRequestC MotorolaCreateODS(Conector conector, string ods) {

        MotorolaRequest request = new MotorolaRequest();
        AuthenticationHeader header = new AuthenticationHeader();
        MotorolaRequestC motorolaRequest = new MotorolaRequestC(request, header);

        request.DeviceInfo = new DeviceDetails();
        request.RMAInfo = new RMADetails();
        request.ReqType = RequestType.CreateSerializedRMA;

        header.FirstRow = 0;
        header.MaxRow = 0;

        request.DeviceInfo.IdentifierType = IDType.IMEI;
        request.RMAInfo.ServiceChannel = "LATAM Motorola Group";
        request.RMAInfo.SupplierWONumber = ods;
        request.RMAInfo.CustomerCountry = "CO";

        Query query = new Query("ods");

        query += "motorolaWorkOrder";

        MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + ods));
        if (reader != null && reader.Read())
        {
            // esto es en caso que se a una actualizacion
            request.RMAInfo.SMWONumber = reader["motorolaWorkOrder"].ToString();
        }

        query = new Query("telefono");

        query += "esn";
        query += "shared.szParametro2";
        query += "propiedades";
        query += "numero";
        query += "compra";

        reader = conector.Query(query.GetSelect("telefono.id=" + ods, "LEFT JOIN shared ON (shared.id=telefono.modelo)"));
        if (reader != null && reader.Read())
        {
            request.DeviceInfo.UnitIdentifier = Shared.ExtractIMEI(reader["esn"].ToString());
            request.DeviceInfo.Model = reader["szParametro2"].ToString(); // modelo
            request.RMAInfo.ConsumerMobilePhone = reader["numero"].ToString();
            request.RMAInfo.MSN = MotorolaUtil.SetMSN(reader["propiedades"].ToString(), request.DeviceInfo.Model);
            try
            {
                request.DeviceInfo.POPDate = ((DateTime)reader["compra"]).ToString("MM/dd/yyyy");
            }
            catch { }
        }

        query = new Query("clienteods");

        query += "documento";
        query += "nombre";
        query += "telefono";
        query += "direccion";
        query += "email";

        reader = conector.Query(query.GetSelect("ods=" + ods));
        if (reader != null && reader.Read())
        {
            // request.RMAInfo.CustomerNumber = reader["documento"].ToString();
            request.RMAInfo.ConsumerEmail = reader["email"].ToString();
            request.RMAInfo.CustomerPhone = reader["telefono"].ToString();
            request.RMAInfo.ConsumerAddress1 = reader["direccion"].ToString();
            string nombre = reader["nombre"].ToString().Trim();
            int pos = nombre.IndexOf(" ");
            request.RMAInfo.ConsumerFirstName = pos == -1 ? nombre : nombre.Substring(0, pos).Trim();
            if (pos != -1)
                request.RMAInfo.ConsumerLastName = nombre.Substring(pos + 1).Trim();
            if (string.IsNullOrEmpty(request.RMAInfo.CustomerPhone))
                request.RMAInfo.CustomerPhone = "1111111111";
        }


        query = new Query("empleados");

        query += "sucursal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            // info.MailIn = false;
            Shared sucursal = Shared.Get(reader["sucursal"].ToString());
            request.RMAInfo.CustomerCity = sucursal.Descripcion;
            request.RMAInfo.CustomerState = Shared.GetDepartamento(conector, sucursal.Descripcion).Descripcion; // sucursal.Descripcion;
            if (string.IsNullOrEmpty(sucursal.szParametro1))
            { // utilizamos el CAC interno por defecto.
                sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
                // info.MailIn = true;
            }
            header.Username = sucursal.szParametro1;
            header.Password = string.IsNullOrEmpty(sucursal.szParametro3) ? "fixture-local-only" : sucursal.szParametro3;
        }

        query = new Query("descripcion");

        // query += "observacionesUsuario";
        query += "problema";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            // info.NoteText = reader["observacionesUsuario"].ToString();
            int problema = Convert.ToInt32(reader["problema"]);
            foreach (Shared problem in Shared.Get(Shared.Tipos.Problemas))
            {
                if ((problema & problem.parametro1.Value) == problem.parametro1.Value)
                {
                    request.RMAInfo.ConsumerComplaint = problem.Extra;
                    break;
                }
            }
        }

        return motorolaRequest;
    }

    public static string MotorolaCreate(Conector conector, string ods, Query query, string contenido) {

        ESBSoapClient client = new ESBSoapClient();
        client.Endpoint.Address = new System.ServiceModel.EndpointAddress(MotorolaUtil.MotorolaEndPointWS);
        MotorolaRequestC motorolaRequest = null;

        if (string.IsNullOrEmpty(contenido))
        {
            motorolaRequest = MotorolaCreateODS(conector, ods);
            query["contenido"] = Serializar.SerializeXML(motorolaRequest, false, false);
        } else {
            motorolaRequest = Serializar.DesSerializeXML<MotorolaRequestC>(contenido, false, false);
        }

        MotorolaResponse response = client.MotorolaProcess(motorolaRequest.Header, motorolaRequest.Request);

        query["nResultado"] = response.ERROR_DETAILS.ERROR_CODE;
        if (Convert.ToInt32(response.ERROR_DETAILS.ERROR_CODE) == 0) { // success
            Query queryods = new Query("ods");
            queryods["motorolaWorkOrder"] = response.RMA_DETAIL.SM_WO_NUMBER;
            if (conector.QueryMod(queryods.GetUpdate("numero={0}", ods)) == -1)
            { // error actualizando
            }
        } else {
            query["error"] = response.ERROR_DETAILS.ERROR_MESSAGE;
        }

        return Serializar.SerializeXML(response, false, false);
    }
}