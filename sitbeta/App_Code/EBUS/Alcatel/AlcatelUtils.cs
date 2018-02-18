using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

/// <summary>
/// Summary description for AlcatelUtils
/// </summary>
namespace Alcatel
{
    public class Device_Update
    {
        public string device_brand { get; set; }
        public string device_model { get; set; }
        public string device_sales_reference { get; set; }
        public string device_color { get; set; }
        public string device_old_imei { get; set; }
        public string device_new_imei { get; set; }
    }

    public class AlcatelBase {
        public string case_number { get; set; }
        [JsonIgnore]
        public bool advanced_exchange { get; set; }
        [JsonIgnore]
        public bool advanced_exchange_received { get; set; }
        public Device_Update device_update { get; set; }

        public AlcatelBase() {
            device_update = new Device_Update();
        }

        public void DeviceUpdateFill(Conector conector, string ods) {

            Query qods = new Query("amdocs_case");

            qods += "id";
            qods += "flexible_attributes";

            MySqlDataReader reader = conector.Query(qods.GetSelect("ods={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                case_number = reader["id"].ToString();
                if (case_number.StartsWith(AlcatelUtils.AdvanceExchangePrefix))
                {
                    advanced_exchange_received = true;
                    case_number = case_number.Replace(AlcatelUtils.AdvanceExchangePrefix, "");
                }
                
                Item item = JsonConvert.DeserializeObject<Item>(reader["flexible_attributes"].ToString());
                advanced_exchange= item.advanced_exchange;
                device_update.device_brand = item.device_brand;
                device_update.device_model = item.device_model;
                device_update.device_sales_reference = item.device_sales_reference;
                device_update.device_color = item.device_color;
                device_update.device_old_imei = item.device_imei;
            }

            qods = new Query("descripcion");

            qods += "PropiedadesEx";

            reader = conector.Query(qods.GetSelect("id={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                device_update.device_new_imei = Shared.ExtractIMEI(reader["PropiedadesEx"].ToString());
            }
        }
    }

    public class AlcatelUtils
    {
        public const string AlcatelBrandId = "3013";
        public static readonly string ConsumerKey = ConfigurationManager.AppSettings["Alcatel:ConsumerKey"];
        public static readonly string ConsumerSecret = ConfigurationManager.AppSettings["Alcatel:ConsumerSecret"];
        public static readonly string TokenKey = ConfigurationManager.AppSettings["Alcatel:TokenKey"];
        public static readonly string TokenSecret = ConfigurationManager.AppSettings["Alcatel:TokenSecret"];
        public static readonly string EndPoint = ConfigurationManager.AppSettings["Alcatel:EndPoint"];
        public const string Presupuesto = "4296";
        public const string AdvanceExchangePrefix = "SITAE-";

        public static OAuth.OAuthTokens OAuthToken = new OAuth.OAuthTokens() { AccessToken= TokenKey, ConsumerKey= ConsumerKey, AccessTokenSecret= TokenSecret, ConsumerSecret= ConsumerSecret };

        public AlcatelUtils()
        {
            //
            // TODO: Add constructor logic here
            //
        }
    }
}