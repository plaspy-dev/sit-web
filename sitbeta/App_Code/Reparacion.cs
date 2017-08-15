using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

[Serializable]
public class Reparacion
{
    public static Random random = new Random();
    protected string _IdRepuesto;

    public int Id { get; set; }
    public string IdTabla { get; set; }
    public bool Autoriza { get; set; }
    public string IdSintoma { get; set; }
    public string IdReparacion { get; set; }
    public string IdRepuesto
    {
        get
        {
            return _IdRepuesto;
        }
        set
        {
            Valor = 0;
            if (_IdRepuesto != value && !string.IsNullOrEmpty(value)) // Actualizamos el precio solo cuando se cambia el repuesto
                Valor = Repuesto.Get(value).Valor;
            _IdRepuesto = value;
        }
    }
    public string IdFalla { get; set; }
    public int GeneratedKey { get; set; }
    public decimal Valor { get; protected set; }
    public bool Eliminado { get; set; }
    public string NombreRepuesto { get; set; }
    public string DescripcionRepuesto { get; set; }
    public string CodigoFabricante { get; set; }
    public bool RepuestoSaved { get; set; }
    public bool ReparacionSaved { get; set; }
    public bool FallaSaved { get; set; }

    public Reparacion(int row)
    {
        Id = row;
        GeneratedKey = random.Next();
    }

    public Reparacion(int row, string idtabla, bool autoriza, string sintoma, string reparacion, string repuesto, string falla, decimal valor, string codigo)
    {
        Id = row;
        Autoriza = autoriza;
        IdTabla = idtabla;
        IdSintoma = sintoma;
        IdReparacion = reparacion;
        _IdRepuesto = repuesto;
        IdFalla = falla;
        GeneratedKey = random.Next();
        Valor = valor;
        CodigoFabricante = codigo;
        if (!string.IsNullOrEmpty(idtabla)) {
            RepuestoSaved = !string.IsNullOrEmpty(repuesto);
            ReparacionSaved = !string.IsNullOrEmpty(reparacion);
            FallaSaved = !string.IsNullOrEmpty(falla);
        }
        if (valor == 0)
            Valor = Repuesto.Get(_IdRepuesto).Valor;
    }

    protected Reparacion(string repuesto, string precioRepuesto)
    {

        NombreRepuesto = repuesto;
        Repuesto info = Repuesto.GetNombre(NombreRepuesto);
        _IdRepuesto = info.Id;
        DescripcionRepuesto = info.Descripcion;
        try { Valor = Convert.ToDecimal(precioRepuesto, CultureInfo.InvariantCulture); } catch { }
        if (Valor == 0)
            Valor = info.Valor;
        if (string.IsNullOrEmpty(_IdRepuesto))
            _IdRepuesto = NombreRepuesto;
    }

    protected Reparacion(string repuesto, decimal precioRepuesto)
    {
        NombreRepuesto = repuesto;
        Repuesto info = Repuesto.GetNombre(NombreRepuesto);
        _IdRepuesto = info.Id;
        Valor = precioRepuesto;
        DescripcionRepuesto = info.Descripcion;
        if (string.IsNullOrEmpty(_IdRepuesto))
            _IdRepuesto = NombreRepuesto;
    }

    protected Reparacion(string repuesto)
    {
        NombreRepuesto = repuesto;
        Repuesto info = Repuesto.GetNombre(NombreRepuesto);
        IdRepuesto = info.Id;
        DescripcionRepuesto = info.Descripcion;
        if (string.IsNullOrEmpty(_IdRepuesto))
            _IdRepuesto = NombreRepuesto;
    }

    public void UpdateValue(List<Reparacion> pendientes, List<Reparacion> reparacion)
    {

        Valor = GetValor(pendientes, reparacion, IdRepuesto);
    }

    public static Decimal GetValor(List<Reparacion> pendientes, List<Reparacion> reparacion, string IdRepuesto)
    {

        if (string.IsNullOrEmpty(IdRepuesto))
            return 0m;
        Reparacion info = null;
        if (pendientes != null)
            info = pendientes.Find(x => x.IdRepuesto == IdRepuesto);
        if (info == null && reparacion != null)
            info = reparacion.Find(x => x.IdRepuesto == IdRepuesto);
        return info == null ? Repuesto.Get(IdRepuesto).Valor : info.Valor;
    }

    public static Decimal GetValorNombre(List<Reparacion> pendientes, List<Reparacion> reparacion, string nombrerepuesto)
    {
        return GetValor(pendientes, reparacion, Repuesto.GetNombre(nombrerepuesto).Id);
    }

    public static List<Reparacion> SetPrecios(string pendientes, string precios)
    {

        string[] repuestos = pendientes.Split(',');
        string[] preciorepuestos = precios.Split(',');
        List<Reparacion> reparacion = new List<Reparacion>();
        for (int i = 0; i < repuestos.Length; i++)
        {
            try
            {
                reparacion.Add(new Reparacion(repuestos[i], preciorepuestos[i]));
            }
            catch
            {
                reparacion.Add(new Reparacion(repuestos[i]));
            }
        }
        return reparacion;
    }

    public static List<Reparacion> RebuildPrecios(List<Reparacion> pendientes, List<Reparacion> reparacion, string repuestospendientes)
    {

        string[] repuestos = repuestospendientes.Split(',');
        List<Reparacion> listado = new List<Reparacion>();
        for (int i = 0; i < repuestos.Length; i++)
        {
            listado.Add(new Reparacion(repuestos[i], Reparacion.GetValorNombre(pendientes, reparacion, repuestos[i])));
        }
        return listado;
    }

    public static string GetPrecios(List<Reparacion> pendientes)
    {

        if (pendientes == null)
            return null;
        string resultado = "";
        foreach (Reparacion info in pendientes)
        {
            if (!string.IsNullOrEmpty(resultado))
                resultado += ",";
            resultado += info.Valor.ToString(CultureInfo.InvariantCulture);
        }
        return resultado;
    }
};