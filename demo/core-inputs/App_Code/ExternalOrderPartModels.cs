using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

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
    public enum TipoDocumento
    {
        RG,
        RV,
        SAI, // Salida
        EAI // Entradas
    }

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

    public SolicitudUNOE(string idAlmacen, TipoDocumento tipo, List<RepuestoUNOE> repuestosUNOE, string BodegaUNO=null)
    {
        AlmacenId = idAlmacen;
        Repuestos = repuestosUNOE;
        Tipo = tipo;
        Bodega = BodegaUNO;
    }

    public SolicitudUNOE(string idAlmacen, List<RepuestoUNOE> repuestosUNOE) : this(idAlmacen, TipoDocumento.EAI, repuestosUNOE)
    {
    }

    public SolicitudUNOE() { }
}
