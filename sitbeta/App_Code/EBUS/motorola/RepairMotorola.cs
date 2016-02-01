using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Serialization;
using MySql.Data.MySqlClient;
using SDG.Componentes;

/// <summary>
/// Summary description for RepairMotorola
/// </summary>
namespace SDG.EBUS.Motorola
{
    public class RepairMotorola
    {
        public class Parts
        {

            public string Partnum { get; set; }
            public int Qty { get; set; }
            public string PRDN { get; set; }
            public string PRDC { get; set; }
        }

        public class Repair
        {
            public string MASCCode { get; set; }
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

            public Repair()
            {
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

        public class RepairData
        {

            public Repair Repair = new Repair();
            [XmlElement("")]
            public List<Parts> Parts = new List<Parts>();
        }

        public static string GetUpdateXML(Conector conector, string ods) {
            
            RepairData rep = new RepairData();
            Repair info = rep.Repair;

            info.WorkOrderNumber = ods; // ODS

            Query query = new Query("telefono");

            query += "telefono.esn";
            query += "telefono.modelo";

            MySqlDataReader reader = conector.Query(query.GetSelect("telefono.id=" + ods));
            if (reader != null && reader.Read())
            {
                info.SerialNumber = Shared.ExtractIMEI(reader["esn"].ToString());
                info.RefNum = Shared.Get(reader["modelo"].ToString()).szParametro2;
            }

            query = new Query("descripcion");
            query += "PropiedadesEx";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                string propiedades = reader["PropiedadesEx"].ToString();
                info.ExchangeSerial = Shared.ExtractIMEI(propiedades);
                if (!string.IsNullOrEmpty(info.ExchangeSerial))
                {
                    info.ExchangeMfrSerial = "NA"; // MSN cambiado
                } else info.ExchangeSerial = "";
                string estadof = propiedades.Split('?')[0];
                
                // OOW - fuera de garantia.
                // Reparado fuera de garantia y Revision con costo. 686 y 5924
                info.TransactionCode = "REP";
                // info.TransactionCode = string.IsNullOrEmpty(info.ExchangeSerial) ? "REP" : "PCB"; // son los codigos de motorola
                if (estadof== "686" || estadof== "5924")
                    info.TransactionCode = "RUR";
            }

            query = new Query("partes");

            query["sintoma"] = "csintoma.nombre";
            query["reparacion"] = "creparacion.nombre";
            query["parte"] = "partes.numeroparte";

            reader = conector.Query(query.GetSelect("ods=" + ods, @"LEFT JOIN shared AS csintoma ON (csintoma.id=partes.csintoma)
LEFT JOIN shared AS creparacion ON (creparacion.id=partes.creparacion)"));
            if (reader != null)
            {
                int count = 0;
                while (reader.Read())
                {
                    if (count == 0)
                    {
                        info.PrimaryProblem = reader["sintoma"].ToString(); // sintoma
                        info.PrimaryRepairAction = reader["reparacion"].ToString(); // codigo de reparacion
                    }
                    else if (count == 1) {
                        if (info.PrimaryRepairAction == reader["reparacion"].ToString()) {
                            count--;
                        } else {
                            info.SecondaryProblem = reader["sintoma"].ToString(); // sintoma
                            info.SecondaryRepairAction = reader["reparacion"].ToString(); // codigo de reparacion
                        }
                    }
                    count++;

                    Parts parte = new Parts();
                    parte.Qty = 1;
                    Repuesto repuesto= Repuesto.Get(reader["parte"].ToString());
                    parte.Partnum = repuesto.Codigo;
                    parte.PRDC = repuesto.Ubicacion;
                    parte.PRDN = "000";

                    if (!string.IsNullOrEmpty(parte.Partnum))
                        rep.Parts.Add(parte);
                }
            }

            query = new Query("empleados");

            query += "sucursal";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                Shared sucursal = Shared.Get(reader["sucursal"].ToString());
                if (string.IsNullOrEmpty(sucursal.szParametro1))  // utilizamos el CAC interno por defecto.
                    sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
                info.MASCCode = sucursal.szParametro1;
            }

            query = new Query("ods");

            query += "motorolaWorkOrder";

            reader= conector.Query(query.GetSelect("numero={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                info.WorkOrderNumber = reader["motorolaWorkOrder"].ToString();
            }


            query = new Query("movimiento");

            query["cac"] = "IF(enviof IS NULL, NULL, IF(llegada IS NULL, ciudad, NULL))"; // se supone que debe volver al mismo CAC

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                if (reader["cac"] != DBNull.Value)
                {
                    // este es el original pero siempre lo reemplazamos por interno
                    Shared sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
                    // Shared sucursal = Shared.Get(reader["cac"].ToString());
                    if (!string.IsNullOrEmpty(sucursal.szParametro1))  // solo lo modificamos si esta en un CAC
                        info.MASCCode = sucursal.szParametro1;
                }
            }
            

            Regex regex = new Regex("(<\\?xml.*?>| xmlns:(xs.=\".*?\"))");
            return regex.Replace(Serializar.SerializeXML(rep, false, false), "");

            // no es obligatorio, lo hago para disminuir el tamaño del paquete
            /*mensaje = mensaje.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
            Regex regex = new Regex(@">\s*<");
            mensaje = regex.Replace(mensaje, "><");
            mensaje = mensaje.Replace("\r", "").Replace("\n", "");*/
        }
    }
}