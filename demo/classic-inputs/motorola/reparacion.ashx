<%@ WebHandler Language="C#" Class="motorola_reparacion" %>

using System;
using System.IO;
using System.Web;
using System.Net;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public class motorola_reparacion : IHttpHandler {

    // servidor de pruebas
    public const string MotorolaURLParent = "http://mototest.servicecentral.com/servicemanagerrr/";
    public const string MotorolaURL = "http://mototest.servicecentral.com/servicemanagerrr/ProcessMessage.aspx?QueryType=MASCUpdate&Language=en-US";
    // servidor de produccion.
    // public const string MotorolaURLParent = "http://moto.servicecentral.com/servicemanagerrr/";
    // public const string MotorolaURL = "http://moto.servicecentral.com/servicemanagerrr/ProcessMessage.aspx?QueryType=MASCUpdate&Language=en-US";
    public const string IdMarcaMotorola = "703";
    public const string FechaMinima = "2014-01-01";
    public const int MaxODS = 5;
    public const string EstadosFinales = "689,690,4940,5422,6155,6158,6884";
    public const string DefaultCAC = "199"; // CAC interno.

    public class Parts {

        public string Partnum { get; set; }
        public int Qty { get; set; }
        public string PRDN { get; set; }
        public string PRDC { get; set; }
    }
    
    public class Repair {

        public string MASCCode {get; set;}
        public string WorkOrderNumber { get; set; }
        public string SerialNumber { get; set; }
        public string PrimaryProblem { get; set; }
        public string PrimaryRepairAction { get; set; }
        public string SecondaryProblem { get; set; }
        public string SecondaryRepairAction { get; set; }
        public string TransactionCode { get; set; }
        public string Carrier { get; set; }
        public string SoftwareVersionIn { get; set; }
        public string SoftwareVersionOut { get; set; }
        public string SpecialProject { get; set; }
        public string RefNum { get; set; }
        public string ExchangeSerial { get; set; }
        public string ExchangeMfrSerial { get; set; }
        public bool IDEN { get; set; }

        public Repair() {

            MASCCode = "";
            Carrier = "CLP"; // es el codigo de claro
            SoftwareVersionIn = "NA"; // software de entrada no se esta recogiendo
            SoftwareVersionOut = "NA"; // software de salida no se esta recogiendo.
            SpecialProject = "";
            IDEN = false;
            PrimaryProblem = "";
            PrimaryRepairAction = "";
            SecondaryProblem = "";
            SecondaryRepairAction = "";
            ExchangeMfrSerial = "";
            ExchangeSerial = "";
        }
    }

    public class RepairData {

        public Repair Repair = new Repair();
        public List<Parts> Parts = new List<Parts>();
    }

    /*public static string SerializeXML(object objeto)
    {
        if (objeto == null)
            return null;
        StringBuilder builder = new StringBuilder();

        XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
        ns.Add("", ""); 

        XmlSerializer s = new XmlSerializer(objeto.GetType(), "");
        using (StringWriter writer = new StringWriter(builder))
        {
            s.Serialize(writer, objeto, ns);
        }
        string myXml = builder.ToString();
        return myXml;
    }*/
    
    public void ProcessRequest (HttpContext context) {

        context.Response.Buffer = false;
        context.Response.ContentType = "text/html";
        context.Response.Write("<html><body>");


        using (CConector conectorlectura = new CConector())
        using (CConector conector = new CConector())
        {
            Query query = new Query("telefono");

            query += "telefono.id";
            query += "fechas.reparacion";
            query += "fechas.salidafinal";

            MySqlDataReader readerlectura = conectorlectura.Query(query.GetSelect(
                string.Format("modelo.parametro1={0} AND motorola IS NULL AND fechas.ingreso>{1} AND fechas.reparacion IS NOT NULL AND descripcion.propiedadesEx IN ({2})"
                            , IdMarcaMotorola, Query.GetValor(FechaMinima), EstadosFinales)
                , "LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) LEFT JOIN fechas ON (fechas.id=telefono.id) LEFT JOIN descripcion ON (descripcion.id=telefono.id)"));

            if (readerlectura != null) {
                int count = 1;
                while (readerlectura.Read())
                {
                    string ods = readerlectura["id"].ToString();
                    
                    context.Response.Write(ods);
                    
                    DateTime? FechaDisponible=null;
                    bool entregado=false;

                    if (readerlectura["reparacion"] != DBNull.Value)
                        FechaDisponible = (DateTime)readerlectura["reparacion"];
                    if (readerlectura["salidafinal"] != DBNull.Value)
                        entregado = true;

                    context.Response.Write(string.Format(" {0} {1}", FechaDisponible, entregado));
                    
                    if (FechaDisponible!=null)
                    { // tiene fecha de devolucion.
                        query = new Query("movimiento");

                        query += "envio";
                        query += "llegada";

                        MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ods)));
                        if (reader != null && reader.Read())
                        {
                            if (reader["envio"] != DBNull.Value) {
                                if (reader["llegada"] == DBNull.Value)
                                    FechaDisponible = null;
                            }
                        }

                        context.Response.Write(string.Format(" {0} {1}", FechaDisponible, entregado));
                        
                        if (FechaDisponible!=null)
                        {
                            if (!entregado) // si no esta entregado, se cancela para dentro de dos dias.
                                entregado = FechaDisponible < DateTime.Now.AddDays(-2);
                            context.Response.Write(string.Format(" {0}", entregado));
                            if (entregado) { // solo lo enviamos si esta entregado
                                // aqui hacemos algo con la ODS
                                if (ActualizarODS(context, conector, ods)) {
                                    conector.QueryMod("UPDATE telefono SET motorola=SYSDATE() WHERE id=" + ods);
                                }
                            }
                        }
                    }
                    context.Response.Write("<br/>");
                    count++;
                    if (count > MaxODS)
                        break;
                }
            }
        }        
        context.Response.Write("</body></html>");
    }

    public bool ActualizarODS(HttpContext context, Conector conector, string ods) {

        // elinamos los archivos con excepciones que tengamos
        string file = Path.Combine(ConfigurationManager.AppSettings["Path:MotorolaLogs"], "Update", ods + ".txt");
        if (File.Exists(file))
            File.Delete(file);
        
        RepairData rep = new RepairData();
        Repair info = rep.Repair;

        info.WorkOrderNumber = ods; // ODS

        Query query = new Query("telefono");

        query += "telefono.esn";
        query+="shared.nombre";

        MySqlDataReader reader = conector.Query(query.GetSelect("telefono.id=" + ods, "LEFT JOIN shared ON (shared.id=telefono.modelo)"));
        if (reader != null && reader.Read()) {
            string nombre=reader["esn"].ToString();
            info.SerialNumber = nombre.Trim().Substring(nombre.Length-15, 15);
            info.RefNum = reader["nombre"].ToString(); // modelo
        }

        query = new Query("descripcion");
        query+="PropiedadesEx";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {

            string cambio = reader["PropiedadesEx"].ToString();
            int pos = cambio.IndexOf("IMEI:");
            if (pos != -1)
            {
                info.ExchangeSerial = cambio.Substring(pos + 5).Trim().Substring(0, 15); // IMEI cambiado
                info.ExchangeMfrSerial = "NA"; // MSN cambiado
            }
        }

        query = new Query("partes");
        
        query["sintoma"]="csintoma.nombre";
        query["reparacion"]="creparacion.nombre";
        query["parte"]= "LPAD(items.codigo,11,'0')";
        
        reader= conector.Query(query.GetSelect("ods=" + ods, @"LEFT JOIN shared AS csintoma ON (csintoma.id=partes.csintoma)
LEFT JOIN shared AS creparacion ON (creparacion.id=partes.creparacion)
LEFT JOIN items ON (items.id=partes.numeroparte)"));
        if(reader!=null) {
            int count=0;
            while(reader.Read()) {
                
                if(count==0) {
                    info.PrimaryProblem = reader["sintoma"].ToString(); // sintoma
                    info.PrimaryRepairAction = reader["reparacion"].ToString(); // codigo de reparacion
                } else if(count==1) {
                    info.SecondaryProblem = reader["sintoma"].ToString(); // sintoma
                    info.SecondaryRepairAction = reader["reparacion"].ToString(); // codigo de reparacion
                }
                
                Parts parte = new Parts();
                parte.Qty = 1;
                parte.Partnum = reader["parte"].ToString();
                parte.PRDC = "C";
                parte.PRDN = "000";

                if(!string.IsNullOrEmpty(parte.Partnum))
                    rep.Parts.Add(parte);
            }
        }

        query = new Query("empleados");

        query += "sucursal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {
            Shared sucursal= Shared.Get(reader["sucursal"].ToString());
            if (string.IsNullOrEmpty(sucursal.szParametro1))  // utilizamos el CAC interno por defecto.
                sucursal = Shared.Get(DefaultCAC);
            info.MASCCode = sucursal.szParametro1;
        }
        
        // esto es solo para pruebas
        info.MASCCode = "00000000";
        /*info.WorkOrderNumber = "WO003553";
        info.SerialNumber = "000000000001016";*/
        info.WorkOrderNumber = "WO003565";
        info.SerialNumber = "000000000001032";
        // fin pruebas
        
        info.TransactionCode = string.IsNullOrEmpty(info.ExchangeSerial) ? "REP" : "PCB"; // son los codigos de motorola
        
        /*info.WorkOrderNumber = "WO003552"; // ODS
        info.SerialNumber = "000000000001040"; // IMEI
        info.PrimaryProblem = "P0034"; // sintoma
        info.PrimaryRepairAction = "R0034"; // codigo de reparacion
        info.SecondaryProblem = ""; // segundo sintoma
        info.SecondaryRepairAction = ""; // segunda reparacion
        /*info.TransactionCode = "REP"; // son los codigos de motorola
        info.Carrier = "CLP"; // es el codigo de claro
        /*info.SoftwareVersionIn = "NA"; // software de entrada no se esta recogiendo
        info.SoftwareVersionOut = "NA"; // software de salida no se esta recogiendo.
        info.SpecialProject = "";
        info.RefNum = "EX430"; // modelo
        /*info.ExchangeSerial = "000000000001057"; // IMEI cambiado
        info.IDEN = false;
        info.ExchangeMfrSerial = "ABC1234"; // MSN cambiado

        Parts parte = new Parts();
        parte.Qty = 1;
        parte.Partnum = "01003926001";
        parte.PRDC = "C";
        parte.PRDN = "000";

        rep.Parts.Add(parte);*/
        // rep.Parts.Add(parte);

        Regex regex = new Regex("(<\\?xml.*?>| xmlns:(xs.=\".*\"))");
        string mensaje = regex.Replace(Serializar.SerializeXML(rep, false, false), "");
        
        // no es obligatorio, lo hago para disminuir el tamaño del paquete
        /*mensaje = mensaje.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
        Regex regex = new Regex(@">\s*<");
        mensaje = regex.Replace(mensaje, "><");
        mensaje = mensaje.Replace("\r", "").Replace("\n", "");*/

        string formContent = "RepairData=" + HttpUtility.UrlEncode(HttpUtility.HtmlEncode(mensaje));

        // context.Response.Write("<br/>" + HttpUtility.HtmlEncode(mensaje) + "<br/>");

        SaveFileLog(ods + ".xml", mensaje);
        bool retorno=false;
            
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(MotorolaURL);
            request.Method = "POST";

            byte[] byteArray = Encoding.UTF8.GetBytes(formContent);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;
            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();

            dataStream = response.GetResponseStream();
            StreamReader sreader = new StreamReader(dataStream);
            string responseFromServer = HttpUtility.UrlDecode(sreader.ReadToEnd());

            retorno = responseFromServer.ToLower().Contains("work order update successful") || responseFromServer.ToLower().Contains("success:");
            
            SaveFileLog((retorno ? "" : "e") + ods + ".html", responseFromServer.Replace("App_Themes/", MotorolaURLParent + "App_Themes/"));
            
            // retornamos siempre falso para que no actualice la informacion
            retorno = false;
            
            // context.Response.Write(responseFromServer);

            reader.Close();
            dataStream.Close();
            response.Close();
        } catch (Exception ex) {
            context.Response.Write(ex.ToString());
            SaveFileLog(ods+".txt", ex.ToString() + "\n\n" + ex.StackTrace);
            return false;
        }
        
        return retorno;
    }

    public bool SaveFileLog(string file, string contenido) {

        file = Path.Combine(ConfigurationManager.AppSettings["Path:MotorolaLogs"], "Update", file);
        if (File.Exists(file))
            File.Delete(file);
        File.WriteAllText(file, contenido);
        return true;
    }
    
    public bool IsReusable {
        get {
            return false;
        }
    }

}