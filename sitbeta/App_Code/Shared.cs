using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Collections;
using System.Configuration;
using SDG.SIT;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Dynamic;

/// <summary>
/// Descripción breve de Shared
/// </summary>
[Serializable]
public class Shared
{
    public enum Tipos {
        Ciudades=1,
        Sucursales=5,
        Marcas=6,
        Sintomas=7,
        CodigosReparacion=8,
        EstadoInspeccionFisica=9,
        InspeccionFisica=10,
        CondicionIngreso=11,
        Problemas=12,
        Modelos = 13,
        EstadoFinal=14,
        DiasFestivos=17,
        TipoSeedStock=18,
        TipoRepuestos=19,
        ModeloCompatibles=20,
        ParametrosEstadoFinal=21,
        Historico=22,
        EstadoIntermedio=25,
        Memoria=26,
        Regionales=27,
        Imeis=28,
        RepuestosObligatorios=29,
        Colores=30,
        Inconsistencias=31,
        DiagnosticoFueraGarantia=32,
        ParametrosCambioDeServicio=33,
        ParametrosFacturados=34,
        TipoCorrecciones=35,
        DomicilioObservaciones=36,
        DomicilioStatus=37,
        MotivoNoPrestamo=38,
        CodigoFalla=39,
        MotorolaCodigoProblema=40,
        SamsungStatus=41,
        MotivoEstadoIntemedio=42,
        TipoServicio=43,
        TipoCliente=44,
        GrupoTelefono=45,
        GrupoRepuesto=46,
        RepuestosObligatoriosCR = 47,
        Consultas=48,
        MotivoDevolucionRepuestos=49,
        AlmacenUNOE=50,
        VerificacionObligatoria=51,
        VerificacionOpcional=52,
        ResultadoCalidad=53,
        ResultadoCobro=54,
        EstadoGuia=55,
        ProcesoGuia=56,
        SolicitudReingreso=57,
        IMEIMensaje=58,
        ResultadoReclamacion=59,
        MotivoGarantia = 60,
        PartesDireccion= 61,
        ParametrosFueraDeGarantia=62,
        HuaweiBomCode=63,
        ConsultorPrestamo=64,
        BodegaDevolucionUNOE=65,
        BodegasTelefonosZonaFranca = 66,
        TamanoServientrega=67,
        AlcatelCodigoFalla=68,
        ResultadoContacto = 10001,
        DomicilioMensajero = 10002,
    };

    public class CAC {
        public string Direccion { get; set; }
        public string Telefono { get; set; }
    };

    private static Regex regexIMEI = new Regex("IMEI:?(.)(\\d{15})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static Regex regexSN = new Regex("(?:S\\/?N):(\\w+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static Random random = new Random();

    public const string CAC_ABIERTO="6599";
    public const string CAC_INTERNO = "199";
    public const string EstadoIntermedioPrespuesto = "4296";
    public const string IdMarcaApple = "7071";

    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string szReservado { get; set; }
    public int nReservado { get; set; }
    public int? parametro1 { get; set; }
    public int? parametro2 { get; set; }
    public int? parametro3 { get; set; }
    public string Extra { get; set; }
    public string szParametro1 { get; set; }
    public string szParametro2 { get; set; }
    public string szParametro3 { get; set; }
    public string szParametro4 { get; set; }
    public string szParametro5 { get; set; }
    protected string JSON { get; set; }
    public dynamic JObject {
        get {
            try
            {
                if (!string.IsNullOrEmpty(JSON))
                    return JsonConvert.DeserializeObject(JSON, SITVersion.JSONFormating);
            }
            catch { }
            return null;
        }
    }

    public Shared() {
	}

    public Shared(string id, string nombre) : this() {
        Id = id;
        Nombre = nombre;
    }

    public static string SerializeJSON(object value) {
        if (value == null)
            return null;
        return JsonConvert.SerializeObject(value, SITVersion.JSONFormating);
    }

    public T Desserialize<T>() {
        if(string.IsNullOrEmpty(JSON))
            return default(T);
        try {
            return JsonConvert.DeserializeObject<T>(JSON);
        } catch { }
        return default(T);
    }

    public static DateTime QuitarDiasHabiles(int dias) {

        return QuitarDiasHabiles(DateTime.Now, dias);
    }

    public static DateTime QuitarDiasHabiles(DateTime fecha, int dias) {

        List<Shared> festivos= Shared.Get(Shared.Tipos.DiasFestivos);
        for (int i = 0; i < dias; i++) {
            if (fecha.DayOfWeek==DayOfWeek.Sunday || festivos.Exists(x => x.Nombre == fecha.ToShortDateString())) 
                i--;
            fecha= fecha.AddDays(-1);
        }
        return fecha;
    }

    public static int DayDiff(DateTime date1, DateTime date2) {

        int diff = (int)(date1 - date2).TotalDays;
        int diffh = diff;
        List<Shared> festivos = Shared.Get(Shared.Tipos.DiasFestivos);
        for (int i = 0; i < diff; i++) {
            if (date1.DayOfWeek == DayOfWeek.Sunday || festivos.Exists(x => x.Nombre == date1.ToShortDateString()))
                diffh--;
            date1 = date1.AddDays(-1);
        }
        return diffh;
    }

    public static void Remove(string id)
    {
        Cache.Remove("sh_" + id);
    }

    public static void RemoveConfiguracion(string nombre)
    {
        Cache.Remove("shc_" + nombre);
    }

    public static List<Shared> GetColores(string modeloId) {

        return Get(Tipos.Colores).Where(x => x.Nombre == modeloId).ToList();
    }

    public static Shared GetModeloUNOE(string id) {

        Shared item = (Shared)Cache.Get("shmuno_" + id);
        if (item == null) {

            item = new Shared();
            Query query = new Query("shared");

            query += "id";

            using (CConector conector = new CConector()) {

                MySqlDataReader reader= conector.Query(query.GetSelect("nReservado=13 AND (szReservado IS NULL OR szReservado!=-1) AND szParametro4 LIKE '%{{\"i\":\"{0}\"%'", null, id));
                if (reader != null) {
                    if (reader.Read()) {
                        item = Shared.Get(reader["id"].ToString());
                    }
                    Cache.Set("shmuno_" + id, item);
                }
            }
        }
        return item;
    }

    public static Shared GetConfiguracion(string nombre) {

        Shared item = (Shared)Cache.Get("shc_" + nombre);
        if (item == null)
        {
            using (CConector conector = new CConector())
            {
                item = new Shared();
                Query query = new Query("shared");
                query += "id";
                query += "nombre";
                query += "descripcion";
                query += "szReservado";
                query += "szParametro1";
                query += "szParametro2";
                query += "szParametro3";
                query += "szParametro4";
                query += "szParametro5";
                query += "jobject";

                MySqlDataReader reader = conector.Query(query.GetSelect("nReservado=16 AND nombre=" + Query.GetValor(nombre)));
                if (reader != null && reader.Read())
                {
                    item.Nombre = reader["nombre"].ToString();
                    item.Id = reader["id"].ToString();
                    item.Descripcion = reader["descripcion"].ToString();
                    item.szReservado = reader["szReservado"].ToString();
                    item.szParametro1 = reader["szParametro1"].ToString();
                    item.szParametro2 = reader["szParametro2"].ToString();
                    item.szParametro3 = reader["szParametro3"].ToString();
                    item.szParametro4 = reader["szParametro4"].ToString();
                    item.szParametro5 = reader["szParametro5"].ToString();
                    item.JSON = reader["jobject"].ToString();
                }
            }
            Cache.Set("shc_" + nombre, item);
        }
        return item;
    }

    public static void FillCheckList(CheckBoxList lista, Tipos tipo, params string[] param)
    {
        string key = "shq_" + tipo;
        if (param != null)
        {
            foreach (string p in param)
            {
                key += "_" + p;
            }
        }
        
        List<Shared> shared = (List<Shared>)Cache.Get(key);
        if (shared == null)
        {
            shared = new List<Shared>();
            lista.DataBind();
            foreach (ListItem item in lista.Items)
            {
                shared.Add(new Shared(item.Value, item.Text));
            }
            Cache.Set(key, shared);
        } else {
            lista.DataSourceID = "";
            lista.DataSource = shared;
            lista.DataBind();
        }
    }

    public static void FillDropDown(DropDownList lista, Tipos tipo, params string []parametros) {

        string key="shq_" + tipo;
        foreach (string parametro in parametros) 
            key += "_" + parametro;

        List<Shared> shared = (List<Shared>)Cache.Get(key);
        if (shared == null)
        {
            shared = new List<Shared>();
            if (string.IsNullOrEmpty(lista.DataSourceID))
                lista.DataSourceID = lista.Attributes["sd"];
            lista.DataBind();
            foreach (ListItem item in lista.Items)
            {
                shared.Add(new Shared(item.Value, item.Text));
            }
            lista.Attributes["sd"] = lista.DataSourceID;
            lista.DataSourceID = "";
            Cache.Set(key, shared);
        } else {
            if (!string.IsNullOrEmpty(lista.DataSourceID))
            {
                lista.Attributes["sd"] = lista.DataSourceID;
                lista.DataSourceID = "";
            }
            lista.Items.Clear();
            lista.DataSource = shared;
            lista.DataBind();
            lista.DataSource = null;
        }
    }

    public static void Remove(Tipos tipo)
    {
        Cache.Remove("shl_" + tipo);
        string key= "shq_" + tipo;
        Cache.Remove(key); // las consultas
        Cache.FlushAll(key);
    }

    public static List<Shared> Get(Tipos tipo) {

        List<Shared> lista = (List<Shared>)Cache.Get("shl_" + tipo);
        if (lista == null)
        {
            using (CConector conector = new CConector())
            {
                lista = new List<Shared>();
                Query query = new Query("shared");
                query += "id";
                query += "nombre";
                query += "descripcion";
                query += "szReservado";
                query += "nReservado";
                query += "parametro1";
                query += "parametro2";
                query += "parametro3";
                query += "szParametro1";
                query += "szParametro2";
                query += "szParametro3";
                query += "szParametro4";
                query += "szParametro5";
                query += "jobject";
                query += "extra";
                
                MySqlDataReader reader = conector.Query(query.GetSelect("nReservado=" + Query.GetValor(((int)tipo).ToString()) + " AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre"));
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        Shared item = new Shared();
                        item.Nombre = reader["nombre"].ToString();
                        item.Id = reader["id"].ToString();
                        item.Descripcion = reader["descripcion"].ToString();
                        item.szReservado = reader["szReservado"].ToString();
                        item.Extra = reader["extra"].ToString();
                        if (reader["parametro1"] != DBNull.Value)
                            item.parametro1 = Convert.ToInt32(reader["parametro1"]);
                        if (reader["parametro2"] != DBNull.Value)
                            item.parametro2 = Convert.ToInt32(reader["parametro2"]);
                        if (reader["parametro3"] != DBNull.Value)
                            item.parametro3 = Convert.ToInt32(reader["parametro3"]);
                        item.nReservado = Convert.ToInt32(reader["nReservado"]);
                        item.szParametro1 = reader["szParametro1"].ToString();
                        item.szParametro2 = reader["szParametro2"].ToString();
                        item.szParametro3 = reader["szParametro3"].ToString();
                        item.szParametro4 = reader["szParametro4"].ToString();
                        item.szParametro5 = reader["szParametro5"].ToString();
                        item.JSON = reader["jobject"].ToString();
                        lista.Add(item);
                    }
                }
                Cache.Set("shl_" + tipo, lista);
            }
        }
        return lista;
    }

    public static Shared Get(string id)
    {
        if (string.IsNullOrEmpty(id))
            return new Shared();
        Shared item = (Shared)Cache.Get("sh_" + id);
        if (item==null)
        {
            item = new Shared();
            using (CConector conector = new CConector())
            {

                Query query = new Query("shared");
                query += "id";
                query += "nombre";
                query += "descripcion";
                query += "szReservado";
                query += "nReservado";
                query += "parametro1";
                query += "parametro2";
                query += "parametro3";
                query += "szParametro1";
                query += "szParametro2";
                query += "szParametro3";
                query += "szParametro4";
                query += "szParametro5";
                query += "jobject";
                query += "extra";

                MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
                if (reader != null && reader.Read())
                {
                    item.Nombre = reader["nombre"].ToString();
                    item.Id = reader["id"].ToString();
                    item.Descripcion = reader["descripcion"].ToString();
                    item.szReservado = reader["szReservado"].ToString();
                    item.Extra = reader["extra"].ToString();
                    item.szParametro1 = reader["szParametro1"].ToString();
                    item.szParametro2 = reader["szParametro2"].ToString();
                    item.szParametro3 = reader["szParametro3"].ToString();
                    item.szParametro4 = reader["szParametro4"].ToString();
                    item.szParametro5 = reader["szParametro5"].ToString();
                    if (reader["parametro1"] != DBNull.Value)
                        item.parametro1 = Convert.ToInt32(reader["parametro1"]);
                    if (reader["parametro2"] != DBNull.Value)
                        item.parametro2 = Convert.ToInt32(reader["parametro2"]);
                    if (reader["parametro3"] != DBNull.Value)
                        item.parametro3 = Convert.ToInt32(reader["parametro3"]);
                    item.nReservado = Convert.ToInt32(reader["nReservado"]);
                    item.JSON = reader["jobject"].ToString();
                }
            }
            Cache.Set("sh_" + id, item);
        }
        return item;
    }

    public static DateTime GetMaximunDateTime(params object[] values)
    {
        List<DateTime> fechas = new List<DateTime>();
        for (int i = 0; i < values.Length; i++)
        {
            try
            {
                fechas.Add(Convert.ToDateTime(values[i]));
            }
            catch { }
        }
        return fechas.Max();
    }

    public static int GetMaxLength(string texto)
    {

        int maximo = 0;
        string[] valores = texto.Split(',');
        for (int i = 0; i < valores.Length; i++)
        {
            string[] temp = valores[i].Split('-');
            for (int j = 0; j < temp.Length; j++)
            {
                int numero = Convert.ToInt32(temp[j]);
                if (numero > maximo)
                    maximo = numero;
            }
        }
        return maximo;
    }

    public static bool LuhnChk(string numero)
    {
        //// check whether input string is null or empty
        if (string.IsNullOrEmpty(numero))
        {
            return false;
        }

        //// 1.	Starting with the check digit double the value of every other digit 
        //// 2.	If doubling of a number results in a two digits number, add up
        ///   the digits to get a single digit number. This will results in eight single digit numbers                    
        //// 3. Get the sum of the digits
        int sumOfDigits = numero.Where((e) => e >= '0' && e <= '9')
                        .Reverse()
                        .Select((e, i) => ((int)e - 48) * (i % 2 == 0 ? 1 : 2))
                        .Sum((e) => e / 10 + e % 10);


        //// If the final sum is divisible by 10, then the credit card number
        //   is valid. If it is not divisible by 10, the number is invalid.            
        return sumOfDigits % 10 == 0;
    }

    public static void DisableAllControls(ControlCollection controles, params Control[] skiped)
    {
        foreach (Control info in controles)
        {
            if (skiped.Contains(info))
                continue;
            if (info.HasControls())
                DisableAllControls(info.Controls, skiped);
            if (info is TextBox)
            {
                ((TextBox)info).ReadOnly = true;
                ((TextBox)info).CssClass += " dis";
            }
            else if (info is DropDownList)
            {
                ((DropDownList)info).Enabled = false;
            }
            else if (info is CheckBox)
            {
                ((CheckBox)info).Enabled = false;
            }
            else if (info is CheckBoxList)
            {
                ((CheckBoxList)info).Enabled = false;
            }
            else if (info is DataList)
            {
                ((DataList)info).Enabled = false;
            }
            else if (info is GridView)
            {
                ((GridView)info).Enabled = false;
            }
        }
    }

    public static int GetInspeccionFisicaPos(object id) {

        List<Shared> lista= Shared.Get(Shared.Tipos.InspeccionFisica).OrderBy(x => Convert.ToInt32(x.Id)).ToList();
        return lista.IndexOf(lista.Find(x => x.Id == id.ToString()));
    }

    public static string ExtractSN(string valor, int maxlength=-1)
    {
        if (!string.IsNullOrEmpty(valor))
        {
            Match match = regexSN.Match(valor);
            if (match.Success)
                return maxlength == -1 ? match.Groups[1].Value : match.Groups[1].Value.Substring(0, maxlength);
        }
        return null;
    }

    public static string ExtractIMEI(string valor) {
        if (!string.IsNullOrEmpty(valor))
        {
            Match match = regexIMEI.Match(valor);
            if (match.Success)
                return match.Groups[2].Value;
        }
        return null;
    }

    public static Shared GetDepartamento(Conector conector, string ciudad)
    {
        string Iddepartamento = (string)Cache.Get("nc_" + ciudad);
        if (Iddepartamento == null)
        {
            Iddepartamento = conector.QueryString("SELECT id FROM shared WHERE nReservado=1 AND nombre={0} AND (szReservado IS NULL OR szReservado!=-1);", Query.GetValor(ciudad));
            Cache.Set("nc_" + ciudad, Iddepartamento);
        }
        return Shared.Get(Iddepartamento);
    }

    public static int GetCountSeparator() {

        return random.Next(0xffff);
    }

    public static int GetCountFromMD5(string value, string countSeparator)
    {
        if (string.IsNullOrEmpty(countSeparator))
            return -1;
        try
        {
            string szNumber = "";
            int i = 0;
            for (i = 0; i < value.Length; i++)
            {
                if (value[i] == countSeparator[0] && value.Substring(i, 4)==countSeparator)
                    break;
                szNumber += value[i];
            }
            int nLength = Convert.ToInt32(szNumber, 16);
            i+=countSeparator.Length;
            szNumber = "";
            for (int j = 0; j < nLength; j++)
            {
                szNumber += value[i + 6 * (j + 1)];
            }
            return Convert.ToInt32(szNumber, 16);
        } catch { }
        return -1;
    }
}