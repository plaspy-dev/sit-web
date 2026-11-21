using System;
using System.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using FileHelpers;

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
