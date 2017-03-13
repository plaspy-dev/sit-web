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
}

[Serializable]
public class RepuestoUNOE
{
    public string IdUNOE { get; set; }
    public string IdSolicitud { get; set; }
    public string Serial { get; set; }
    public string Extension1 { get; set; }
    public string Extension2 { get; set; }
    public string Lote { get; set; }
    public int Cantidad { get; set; }
    public string Bodega { get; set; }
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

    public string Almacen { get; set; }
    // public string Solicitante { get; set; }
    public string Marca { get; set; }
    public TipoDocumento Tipo { get; set; }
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