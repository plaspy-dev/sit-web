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
                                /*if (ActualizarODS(context, conector, ods)) {
                                    conector.QueryMod("UPDATE telefono SET motorola=SYSDATE() WHERE id=" + ods);
                                }*/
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
    
    public bool IsReusable {
        get {
            return false;
        }
    }

}