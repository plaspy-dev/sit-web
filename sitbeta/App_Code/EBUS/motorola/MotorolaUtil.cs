using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Text.RegularExpressions;
using SDG.Componentes;
using SDG.SIT;
using MySql.Data.MySqlClient;

namespace SDG.EBUS.Motorola
{
    public class CreateData
    {
        public class RepairData
        {
            public string UserName { get; set; }
            public string Password { get; set; }
            public string Language { get; set; }
            public string MASCCode { get; set; }
            public string Complaint { get; set; }
            public string NoteText { get; set; }
            public string AccountNumber { get; set; }
            public bool IsCompany { get; set; }
            public string EmailAddress { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Address1 { get; set; }
            public string Address2 { get; set; }
            public string Address3 { get; set; }
            public string Address4 { get; set; }
            public string City { get; set; }
            public string Country { get; set; }
            public string State { get; set; }
            public string Zip { get; set; }
            public string MobilePhone { get; set; }
            public string Phone { get; set; }
            public string PreferredLanguage { get; set; }
            public bool IDEN { get; set; }
            public string POPReceiptNumber { get; set; }
            public string PurchaseDate { get; set; }
            public string Serial { get; set; }
            public string External_WO_Number { get; set; }
            public bool MailIn { get; set; }
            public string Priority { get; set; }
            public string SpecialHandlingNotes { get; set; }
            public string SpecialHandling { get; set; }
            public string AirCarrier { get; set; }
            public string MSN { get; set; }
            public string Model { get; set; }
            public string RedirectURL { get; set; }
            public string Program { get; set; }

            public RepairData()
            {

                IDEN = false;
                IsCompany = false;

                UserName = MotorolaUtil.UserMotorola;
                Password = MotorolaUtil.PasswordMotorola;
                AirCarrier = "CLP";
                Priority = "Normal";
                SpecialHandling = "Normal";
                PreferredLanguage = "es-ES";
                Language = "es-ES";
                Country = "CO";
                Program = "LATAM Motorola Group";

                Zip = "111001";
                SpecialHandlingNotes = "";
                RedirectURL = Utilidades.GetURLFullPath("~/Motorola/Respuesta");
                Address2 = "";
                Address3 = "";
                Address4 = "";
            }
        }

        public RepairData Repair = new RepairData();
    }

    public class MotorolaUtil
    {
        // servidor de pruebas
        public static readonly string MotorolaEndPointWS = ConfigurationManager.AppSettings["Motorola:EndPointWebServices"];
        public static readonly string MotorolaSFTPServer = ConfigurationManager.AppSettings["Motorola:SFTP:Server"];

        public static readonly string MotorolaCreateURL = ConfigurationManager.AppSettings["Motorola:Create"];
        public static readonly string MotorolaRepairURL = ConfigurationManager.AppSettings["Motorola:Repair"];
        public static readonly string MotorolaRepairURLTest = ConfigurationManager.AppSettings["Motorola:RepairTest"];
        public static readonly string MotorolaParentURL = ConfigurationManager.AppSettings["Motorola:URLParent"];

        public static readonly string UserMotorola = ConfigurationManager.AppSettings["Motorola:User"];
        public static readonly string PasswordMotorola = ConfigurationManager.AppSettings["Motorola:Password"];

        public const string IdMarcaMotorola = "703";
        public const string DefaultCAC = "199"; // CAC interno.

        public MotorolaUtil() { }

        public static string SetMSN(string propiedades, string Model)
        {
            string MSN = "";

            Regex regexMSN = new Regex("msn:(\\w+)", RegexOptions.IgnoreCase);
            Match match = regexMSN.Match(propiedades);
            if (match.Success)
                MSN = match.Groups[1].Value;

            if (string.IsNullOrEmpty(MSN))
            {  // usamos el generico
                string modelo = Model;
                if (string.IsNullOrEmpty(Model))
                    modelo = "XXX";
                MSN = string.Format("{0}XNXXXXX", modelo.Substring(0, 3));
            }
            return MSN;
        }

        public static string CreateODSMotorola(Conector conector, string ods)
        {
            // elinamos los archivos con excepciones que tengamos
            CreateData rep = new CreateData();
            CreateData.RepairData info = rep.Repair;

            info.External_WO_Number = ods;
            info.MASCCode = "";

            Query query = new Query("telefono");

            query += "esn";
            query += "shared.szParametro2";
            query += "propiedades";
            query += "numero";
            query += "compra";

            MySqlDataReader reader = conector.Query(query.GetSelect("telefono.id=" + ods, "LEFT JOIN shared ON (shared.id=telefono.modelo)"));
            if (reader != null && reader.Read())
            {
                info.Serial = Shared.ExtractIMEI(reader["esn"].ToString());
                info.Model = reader["szParametro2"].ToString(); // modelo
                info.MobilePhone = reader["numero"].ToString();
                info.PurchaseDate = Query.GetFromMySQLDate(reader["compra"]);

                info.MSN= MotorolaUtil.SetMSN(reader["propiedades"].ToString(), info.Model);
                if (string.IsNullOrEmpty(info.MobilePhone))
                    info.MobilePhone = "1111111111";
            }

            query = new Query("empleados");

            query += "sucursal";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                Shared sucursal = Shared.Get(reader["sucursal"].ToString());
                info.MailIn = false;
                info.City = sucursal.Descripcion;
                info.State = Shared.GetDepartamento(conector, sucursal.Descripcion).Descripcion; // sucursal.Descripcion;
                if (string.IsNullOrEmpty(sucursal.szParametro1)) { // utilizamos el CAC interno por defecto.
                    sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
                    info.MailIn = true;
                }
                info.MASCCode = sucursal.szParametro1;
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
                info.EmailAddress = reader["email"].ToString();
                info.Phone = reader["telefono"].ToString();
                info.Address1 = reader["direccion"].ToString();
                string nombre = reader["nombre"].ToString().Trim();
                int pos = nombre.IndexOf(" ");
                info.FirstName = pos==-1 ? nombre : nombre.Substring(0, pos).Trim();
                if (pos != -1)
                    info.LastName = nombre.Substring(pos + 1).Trim();
                if (string.IsNullOrEmpty(info.Phone))
                    info.Phone = "1111111111";
            }

            query = new Query("descripcion");

            query += "observacionesUsuario";
            query += "problema";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                info.NoteText = reader["observacionesUsuario"].ToString();
                int problema = Convert.ToInt32(reader["problema"]);
                foreach (Shared problem in Shared.Get(Shared.Tipos.Problemas))
                {
                    if ((problema & problem.parametro1.Value) == problem.parametro1.Value)
                    {
                        info.Complaint = problem.Extra;
                        break;
                    }
                }
            }

            // desconocidos
            info.POPReceiptNumber = "";
            info.AccountNumber = "";

            Regex regex = new Regex("(<\\?xml.*?>| xmlns:(xs.=\".*?\"))");
            string resultado = regex.Replace(Serializar.SerializeXML(rep, false, false), "");
            /*regex= new Regex("<(\\w+)>([^<>]+)?<\\/\\1>", RegexOptions.IgnoreCase);
            resultado = regex.Replace(resultado, "<$1><![CDATA[$2]]></$1>");*/
            return resultado;
        }
    }
}