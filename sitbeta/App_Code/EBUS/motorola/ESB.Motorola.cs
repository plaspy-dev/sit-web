using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using HtmlAgilityPack;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SDG.EBUS.Motorola;
using SDG.SIT;
using Renci.SshNet;
using System.Configuration;

/// <summary>
/// Summary description for ESB
/// </summary>
public partial class ESB
{
    public static string MotorolaUpdateCase(Conector conector, string ods, Query query, string contenido)
    {
        string mensaje = "";
        if (string.IsNullOrEmpty(contenido))
        {
            mensaje = RepairMotorola.GetUpdateXML(conector, ods);
            query["contenido"] = mensaje;
        } else {
            mensaje = contenido;
        }

        string formContent = "RepairData=" + HttpUtility.UrlEncode(mensaje.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;"));

        bool retorno = false;
        
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(MotorolaUtil.MotorolaRepairURL);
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
        query["nResultado"] = retorno ? "0" : "1";

        string resultado = responseFromServer.Replace("App_Themes/", MotorolaUtil.MotorolaParentURL + "App_Themes/");

        dataStream.Close();
        response.Close();
        
        return resultado;
    }

    public static Stream GenerateStreamFromString(string s)
    {
        MemoryStream stream = new MemoryStream();
        StreamWriter writer = new StreamWriter(stream);
        writer.Write(s);
        writer.Flush();
        stream.Position = 0;
        return stream;
    }

    public static string MotorolaShipCase(Conector conector, string ods, Query query, string contenido) { 

        ArchivoPlano.EstadoArchivosPlanos estado= ArchivoPlano.EstadoArchivosPlanos.Ninguno;
        try {
            if (contenido.Length < 2) // es el estado
                estado = (ArchivoPlano.EstadoArchivosPlanos) Convert.ToInt32(contenido);
        } catch {}
        if (estado != ArchivoPlano.EstadoArchivosPlanos.Ninguno) {
            contenido = ArchivoPlano.GenerateFile(conector, ods, estado);
            query["contenido"] = contenido;
        }

        using (SftpClient clientFTP = new SftpClient(ConfigurationManager.AppSettings["Motorola:SFTP:Server"], ConfigurationManager.AppSettings["Motorola:SFTP:User"], ConfigurationManager.AppSettings["Motorola:SFTP:Password"]))
        {
            clientFTP.Connect();
            using (Stream s = GenerateStreamFromString(contenido))
                clientFTP.UploadFile(s, string.Format("{0}_{2}_{1}.txt", ods, (int)estado, DateTime.Now.ToString("yyyyMMddHHmmss")));
            clientFTP.Disconnect();
        }

        query["nResultado"] = "0";
        // aqui subimos el archivo o algo asi
        return "OK";
    }
}