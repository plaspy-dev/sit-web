using System;
using System.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using FileHelpers;

public class UNOEUtils
{
    public const string EstadoFinalCambioDeServicio = "690";
    public static string BodegaNoConforme = ConfigurationManager.AppSettings["UNOE:BodegaNoConforme"];
    public static string BodegaNoConformeUbicacion = ConfigurationManager.AppSettings["UNOE:BodegaNoConformeUbicacion"];
    public static string Usuario = ConfigurationManager.AppSettings["UNOE:UserName"];
    public static string Contrasena = ConfigurationManager.AppSettings["UNOE:Password"];
    public static string NombreConexion = ConfigurationManager.AppSettings["UNOE:ConnectionName"];
}

[Serializable]
public class RepuestoUNOE
{
    [JsonProperty("is")]
    public string Id { get; set; }
    [JsonProperty("i")]
    public string IdUNOE { get; set; }
    [JsonProperty("id")]
    public string IdDocumento { get; set; }
    [JsonProperty("s")]
    public string Serial { get; set; }
    [JsonProperty("e1")]
    public string Extension1 { get; set; }
    [JsonProperty("e2")]
    public string Extension2 { get; set; }
    [JsonProperty("l")]
    public string Lote { get; set; }
    [JsonProperty("c")]
    public int Cantidad { get; set; }
    [JsonProperty("b")]
    public string Bodega { get; set; }
    [JsonProperty("u")]
    public string Ubicacion { get; set; }
    [JsonProperty("co")]
    public decimal? Costo { get; set; }
    [JsonProperty("n")]
    public string Nombre { get; set; }
    [JsonProperty("bo")]
    public string BodegaOriginal { get; set; }
    [JsonIgnore]
    public SolicitudUNOE.TipoDocumento TipoDocumento { get; set; }

    public RepuestoUNOE() { }
    public RepuestoUNOE(string idsolicitud, string idunoe, string serial = null, string idSIT=null) : this()
    {
        IdUNOE = idunoe;
        IdDocumento = idsolicitud;
        Serial = serial;
        Id = idSIT;
    }
}

public class DecimalConverter : ConverterBase
{
    private int mDecimals = 2;
    private string format = "0.00";
    public DecimalConverter() { }
    public DecimalConverter(int decimals) {
        mDecimals = decimals;
        if (decimals != 2) {
            format = "0.";
            for (int i = 0; i < decimals; i++)
                format += "0";
        }
    }
    public override object StringToField(string from)
    {
        return Convert.ToDecimal(from, CultureInfo.InvariantCulture);
    }

    public override string FieldToString(object from)
    {
        decimal d = (decimal)from;
        return d.ToString(format, CultureInfo.InvariantCulture);
    }
}

[Serializable]
public class SolicitudUNOE
{
    public static DateTime MinDate = new DateTime(2017, 03, 01);

    public enum TipoDocumento
    {
        RG,
        RV,
        SAI, // Salida
        EAI, // Entradas
        RCL, // Movimiento de seriales
        TR, // Traslados
        // PNC, // producto no conforme
        EA, // Legalizacion
    };

    public enum TipoEntrada
    {
        Ninguna = 0,
        Legalizacion = 1,
        NoConforme = 2
    };

    [JsonProperty("a")]
    public string AlmacenId { get; set; }
    [JsonProperty("b")]
    public string Bodega { get; set; }
    [JsonProperty("t")]
    public TipoDocumento Tipo { get; set; }
    [JsonProperty("d")]
    public string Documento { get; set; }
    [JsonProperty("r")]
    public List<RepuestoUNOE> Repuestos { get; set; }
    [JsonProperty("te")]
    public TipoEntrada? Entrada { get; set; }

    public SolicitudUNOE(string idAlmacen, TipoDocumento tipo, List<RepuestoUNOE> repuestosUNOE, string BodegaUNO=null)
    {
        AlmacenId = idAlmacen;
        Repuestos = repuestosUNOE;
        Tipo = tipo;
        Bodega = BodegaUNO;
    }

    public SolicitudUNOE(string idAlmacen, List<RepuestoUNOE> repuestosUNOE) : this(idAlmacen, TipoDocumento.EA, repuestosUNOE)
    {
    }

    public SolicitudUNOE(string idAlmacen, TipoEntrada entrada, List<RepuestoUNOE> repuestosUNOE) : this(idAlmacen, TipoDocumento.EA, repuestosUNOE)
    {
        Entrada= entrada;
    }

    public SolicitudUNOE() { }
}

[Serializable]
public class MovementUNOE
{
    public string IdSalida { get; set; }
    public string IdEntrada { get; set; }
    public string AlmacenUNOE { get; set; }
    public DateTime Fecha { get; set; }
    // public List<Resultado_SA> Trazabilidad { get; set; }

    public MovementUNOE()
    {
        Fecha = DateTime.Now;
    }

    public MovementUNOE(string salida, string almacen/*, List<Resultado_SA> trazabilidad*/) : this()
    {

        IdSalida = salida;
        // Trazabilidad = trazabilidad;
        AlmacenUNOE = almacen;
    }

    public MovementUNOE(string entrada) : this()
    {
        IdEntrada = entrada;
    }
}

[Serializable]
public class ItemUNOE
{
    public ItemUNOE() { }
    [JsonProperty("i")]
    public string Id { get; set; }
    [JsonProperty("n")]
    public string Nombre { get; set; }
}

[Serializable]
public class BodegaUNOE : ItemUNOE
{
    public enum Tipo
    {
        Bodega,
        Solicitante
    }

    [JsonProperty("r")]
    public bool Repuestos { get; set; }
    [JsonProperty("re")]
    public bool? Requisicion { get; set; }
    [JsonProperty("t")]
    public Tipo TipoBodega { get; set; }
    [JsonProperty("l")]
    public string Legalizacion { get; set; }
    [JsonProperty("nc")]
    public string NoConforme { get; set; }

    public BodegaUNOE() { }
}