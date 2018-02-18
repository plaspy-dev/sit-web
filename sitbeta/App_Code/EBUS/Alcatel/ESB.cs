using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using Alcatel;
using Newtonsoft.Json;
using SDG.Componentes;
using System.Net;
using System.IO;
using MySql.Data.MySqlClient;
using System.Globalization;
using Amazon.S3.Model;

/// <summary>
/// Summary description for ESB
/// </summary>
public partial class ESB
{
    public static string _AlcatelSendRequest(string _url, string contenido, Query query) {

        Uri url = new Uri(AlcatelUtils.EndPoint + _url);
        OAuth wb = new OAuth(url, OAuth.HTTPVerb.POST, AlcatelUtils.OAuthToken);
        wb.formData = UTF8Encoding.UTF8.GetBytes(contenido);

        try
        {
            using (HttpWebResponse wr = wb.ExecuteRequest())
            {
                using (StreamReader sr = new StreamReader(wr.GetResponseStream()))
                {
                    string value = sr.ReadToEnd();
                    query["nResultado"] = 0;
                    return value;
                }
            }
        }
        catch (WebException we)
        {
            using (WebResponse response = we.Response)
            {
                HttpWebResponse httpResponse = (HttpWebResponse)response;
                query["nResultado"] = (int)httpResponse.StatusCode;
                using (StreamReader data = new StreamReader(response.GetResponseStream()))
                {
                    query["resultado"] = data.ReadToEnd();
                }
            }
            throw we;
        }
    }

    public static string AlcatelInRepairProcess(Conector conector, string ods, string caseId, Query query)
    {
        string contenido = "";
        InRepairProcess info = null;
        if (!string.IsNullOrEmpty(caseId) && caseId.StartsWith("{"))
        {
            info = JsonConvert.DeserializeObject<InRepairProcess>(caseId);
            contenido = caseId;
        }
        else
        {
            info = new InRepairProcess();
            info.DeviceUpdateFill(conector, ods);
            if (info.advanced_exchange)
                return "Advance Exchange";

            Query qods = new Query("partes");

            qods += "csintoma";
            qods += "creparacion";

            MySqlDataReader reader= conector.Query(qods.GetSelect("ods={0}", null, Query.GetValor(ods)));
            if (reader != null) {
                while (reader.Read()) {
                    Shared sintoma= Shared.Get(reader["csintoma"].ToString());
                    if (!string.IsNullOrEmpty(sintoma.Nombre))
                        info.diagnostic.Add(sintoma.Nombre);
                    Shared reparacion = Shared.Get(reader["creparacion"].ToString());
                    if (!string.IsNullOrEmpty(reparacion.Nombre))
                        info.proposal_solution.Add(reparacion.Nombre);
                }
            }

            contenido = JsonConvert.SerializeObject(info);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        
        return _AlcatelSendRequest("/api/rest/notifications/in_repair_process", contenido, query);
    }

    public static string AlcatelRepairComplete(Conector conector, string ods, string caseId, Query query)
    {
        string contenido = "";
        RepairComplete info = null;
        if (!string.IsNullOrEmpty(caseId) && caseId.StartsWith("{"))
        {
            info = JsonConvert.DeserializeObject<RepairComplete>(caseId);
            contenido = caseId;
        }
        else
        {
            info = new RepairComplete();

            info.DeviceUpdateFill(conector, ods);
            if (info.advanced_exchange)
                return "Advance Exchange";

            Query qods = new Query("ods");

            qods += "observacionUsuario";

            MySqlDataReader reader = conector.Query(qods.GetSelect("numero={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                info.solution = reader["observacionUsuario"].ToString();
            }

            contenido = JsonConvert.SerializeObject(info);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        return _AlcatelSendRequest("/api/rest/notifications/repair_complete", contenido, query);
    }

    public static string AlcatelDeviceSendCustomer(Conector conector, string ods, string caseId, Query query) {
        string contenido = "";
        DeviceSendToCustomer info = null;
        if (!string.IsNullOrEmpty(caseId) && caseId.StartsWith("{"))
        {
            info = JsonConvert.DeserializeObject<DeviceSendToCustomer>(caseId);
            contenido = caseId;
        }
        else
        {
            info = new DeviceSendToCustomer();
            info.DeviceUpdateFill(conector, ods);

            Query qods = new Query("movimiento");

            qods += "llegadaf";
            qods += "guiaf";

            MySqlDataReader reader = conector.Query(qods.GetSelect("id={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read()) {
                info.send_device_date= Query.GetMySQLDateFormat((DateTime)reader["llegadaf"]);
                info.tracking_number = reader["guiaf"].ToString();
            }

            contenido = JsonConvert.SerializeObject(info);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        return _AlcatelSendRequest("/api/rest/notifications/device_send_to_customer", contenido, query);
    }

    public static string AcaltelNotifyInvalidWarranty(Conector conector, string ods, string caseId, Query query)
    {
        string contenido = "";
        NotifyInvalidWarranty info = null;
        if (!string.IsNullOrEmpty(caseId) && caseId.StartsWith("{"))
        {
            info = JsonConvert.DeserializeObject<NotifyInvalidWarranty>(caseId);
            contenido = caseId;
        }
        else
        {
            info = new NotifyInvalidWarranty();

            info.DeviceUpdateFill(conector, ods);
            if (info.advanced_exchange)
                return "Advance Exchange";

            info.failure_code = "UNAUTHORIZED_MODIFICATION";

            Query qods = new Query("descripcion");

            qods += "precios";
            qods += "pendiente";

            MySqlDataReader reader = conector.Query(qods.GetSelect("id={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                string[] repuestos = reader["pendiente"].ToString().Split(',');
                string[] preciorepuestos =reader["precios"].ToString().Split(',');
                List<Reparacion> reparacion = new List<Reparacion>();
                for (int i = 0; i < repuestos.Length; i++)
                {                    
                    decimal valor = 0;
                    try { valor = Convert.ToDecimal(preciorepuestos[i], CultureInfo.InvariantCulture); } catch { }
                    if (valor == 0)
                    {
                        Repuesto _repuesto = Repuesto.GetNombre(repuestos[i]);
                        valor = _repuesto.Valor;
                    }
                    info.oow_quote += valor;
                }
            }

            qods = new Query("partes");

            qods += "creparacion";

            reader= conector.Query(qods.GetSelect("ods={0} AND creparacion IS NOT NULL", null, Query.GetValor(ods)));
            if (reader != null) {
                while (reader.Read()) {
                    Shared reparacion = Shared.Get(reader["creparacion"].ToString());
                    if(!string.IsNullOrEmpty(reparacion.Extra))
                        info.failure_code = reparacion.Extra;
                }
            }

            StringBuilder builder = new StringBuilder();
            builder.Append("<html><body>");

            List<S3Object> archivos = S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosReparacion + "/" + ods + ".");
            archivos.AddRange(S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosReparacion + "/" + ods + "-"));
            foreach (S3Object file in archivos)
            {
                if (file.Key.EndsWith(".jpg"))
                {
                    using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = file.Key }))
                    {
                        byte[] buffer = new byte[16 * 1024];
                        using (MemoryStream ms = new MemoryStream())
                        {
                            int read;
                            while ((read = response.ResponseStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                ms.Write(buffer, 0, read);
                            }
                            builder.AppendFormat("<img src=\"data:image/jpg;base64,{0}\" style=\"max-width: 100%;\" />", Convert.ToBase64String(ms.ToArray()));
                        }
                    }
                }
            }
            builder.Append("</body></html>");
            info.oow_prof= Convert.ToBase64String(PDFConverter.ConvertToPDF(builder.ToString()));

            contenido = JsonConvert.SerializeObject(info);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        return _AlcatelSendRequest("/api/rest/notifications/invalid_warranty", contenido, query);
    }

    public static string AlcatelConfirmationReceivedDeviceCustomer(Conector conector, string ods, string caseId, Query query) {


        string contenido = "";
        NotifyToReceivedDeviceCustomer info = null;
        if (!string.IsNullOrEmpty(caseId) && caseId.StartsWith("{"))
        {
            info = JsonConvert.DeserializeObject<NotifyToReceivedDeviceCustomer>(caseId);
            contenido = caseId;
        }
        else
        {
            info = new NotifyToReceivedDeviceCustomer();
            info.case_number = caseId.Replace(AlcatelUtils.AdvanceExchangePrefix, "");
            info.failure_code = null;

            Query qods = new Query("ods");

            qods += "observacionUsuario";

            MySqlDataReader reader = conector.Query(qods.GetSelect("numero={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                info.comment = reader["observacionUsuario"].ToString();
            }

             qods = new Query("descripcion");

            qods += "alcatel_failure";

            reader = conector.Query(qods.GetSelect("id={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                string failure= reader["alcatel_failure"].ToString();
                if (string.IsNullOrEmpty(failure) || failure == "0")
                {
                } else {
                    Shared value = Shared.Get(failure);
                    info.failure_code = value.Descripcion;
                }
            }

            StringBuilder builder = new StringBuilder();
            builder.Append("<html><body>");

            List<S3Object> archivos = S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosReparacion + "/" + ods + ".");
            archivos.AddRange(S3Bucket.ListFilesObject(S3Bucket.CarpetaFotosReparacion + "/" + ods + "-"));
            foreach (S3Object file in archivos)
            {
                if (file.Key.EndsWith(".jpg"))
                {
                    using (GetObjectResponse response = S3Bucket.amazonS3Client.GetObject(new GetObjectRequest() { BucketName = S3Bucket.BucketName, Key = file.Key }))
                    {
                        byte[] buffer = new byte[16 * 1024];
                        using (MemoryStream ms = new MemoryStream())
                        {
                            int read;
                            while ((read = response.ResponseStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                ms.Write(buffer, 0, read);
                            }
                            builder.AppendFormat("<img src=\"data:image/jpg;base64,{0}\" style=\"max-width: 100%;\" />", Convert.ToBase64String(ms.ToArray()));
                        }
                    }
                }
            }
            builder.Append("</body></html>");
            info.oow_prof = Convert.ToBase64String(PDFConverter.ConvertToPDF(builder.ToString()));

            info.status = string.IsNullOrEmpty(info.failure_code);

            contenido = JsonConvert.SerializeObject(info);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        return _AlcatelSendRequest("/api/rest/ae/confirmed_device_receipt", contenido, query);
    }

    public static string AlcatelConfirmation(Conector conector, string ods, string caseId, Query query, Alcatel.Confirmations.Origins origin) {

        string contenido = "";
        Confirmations info = null;
        if (!string.IsNullOrEmpty(caseId) && caseId.StartsWith("{"))
        {
            info = JsonConvert.DeserializeObject<Confirmations>(caseId);
            contenido = caseId;
        } else {
            info = new Confirmations(origin, caseId);
            contenido = JsonConvert.SerializeObject(info);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        string response= _AlcatelSendRequest("/api/rest/confirmation", contenido, query);
        if (!string.IsNullOrEmpty(response)) {
            Query qods = new Query("ods");

            qods["AlcatelCaseNumber"] = info.case_numbers[0].case_number;

            if (conector.QueryMod(qods.GetUpdate("numero={0}", Query.GetValor(ods))) == -1)
            {

            }
        }
        return response;
    }
}