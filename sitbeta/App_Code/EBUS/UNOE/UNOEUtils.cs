using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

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
    [JsonProperty("i")]
    public string IdUNOE { get; set; }
    [JsonProperty("is")]
    public string IdSolicitud { get; set; }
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

    public RepuestoUNOE() { }
    public RepuestoUNOE(string idsolicitud, string idunoe, string serial = "") : this()
    {
        IdUNOE = idunoe;
        IdSolicitud = idsolicitud;
        Serial = serial;
    }
}

[Serializable]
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
    public string Almacen { get; set; }
    [JsonProperty("m")]
    public string Marca { get; set; }
    [JsonProperty("t")]
    public TipoDocumento Tipo { get; set; }
    [JsonProperty("r")]
    public List<RepuestoUNOE> Repuestos { get; set; }

    public SolicitudUNOE(string idAlmacen, TipoDocumento tipo, List<RepuestoUNOE> repuestosUNOE)
    {
        Almacen = idAlmacen;
        Repuestos = repuestosUNOE;
        Tipo = tipo;
    }

    public SolicitudUNOE(string idAlmacen, List<RepuestoUNOE> repuestosUNOE) : this(idAlmacen, TipoDocumento.EAI, repuestosUNOE)
    {
    }

    public SolicitudUNOE(string idAlmacen, string marca, List<RepuestoUNOE> repuestosUNOE)
    {

        Almacen = idAlmacen;
        Marca = marca;
        Repuestos = repuestosUNOE;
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
    [JsonProperty("t")]
    public Tipo TipoBodega { get; set; }

    public BodegaUNOE() { }
}