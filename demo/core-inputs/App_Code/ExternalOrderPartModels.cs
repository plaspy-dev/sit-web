using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using UNOET;

public class RepuestoUNOE
{
    public string IdUNOE { get; set; }
    public string IdSolicitud { get; set; }
    public string Serial { get; set; }
    public string Extension1 { get; set; }
    public string Extension2 { get; set; }

    public RepuestoUNOE() {}
    public RepuestoUNOE(string idsolicitud, string idunoe, string serial="") : this() {
        IdUNOE = idunoe;
        IdSolicitud = idsolicitud;
        Serial = serial;
    }
}

public class SolicitudUNOE
{

    public enum TipoSalida
    {
        Entrada,
        RG,
        RV
    }

    public string Almacen { get; set; }
    // public string Solicitante { get; set; }
    public string Marca { get; set; }
    public TipoSalida Tipo { get; set; }
    public List<RepuestoUNOE> Repuestos { get; set; }

    public SolicitudUNOE(string idAlmacen, TipoSalida tipo, List<RepuestoUNOE> repuestosUNOE)
    {
        Almacen = idAlmacen;
        Repuestos = repuestosUNOE;
        Tipo = tipo;
    }

    public SolicitudUNOE(string idAlmacen, List<RepuestoUNOE> repuestosUNOE) : this(idAlmacen, TipoSalida.Entrada, repuestosUNOE)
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
