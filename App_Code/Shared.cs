using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Collections;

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
        Garantia=11,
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
        DomicilioMensajero = 10002,
    };

    public static string CAC_ABIERTO="6599";
    public static string CAC_INTERNO = "199";

    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string szReservado { get; set; }
    public int nReservado { get; set; }
    public int? parametro1 { get; set; }
    public int? parametro2 { get; set; }
    public string Extra { get; set; }
    public string szParametro1 { get; set; }
    public string szParametro2 { get; set; }

	public Shared()
	{
        nReservado = 0;
	}

    public Shared(string id, string nombre) {
        Id = id;
        Nombre = nombre;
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

    public static void Remove(string id)
    {
        Cache.Remove("sh_" + id);
    }

    public static void RemoveConfiguracion(string nombre)
    {
        Cache.Remove("shc_" + nombre);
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

                MySqlDataReader reader = conector.Query(query.GetSelect("nReservado=16 AND nombre=" + Query.GetValor(nombre)));
                if (reader != null && reader.Read())
                {
                    item.Nombre = reader["nombre"].ToString();
                    item.Id = reader["id"].ToString();
                    item.Descripcion = reader["descripcion"].ToString();
                    item.szReservado = reader["szReservado"].ToString();
                    item.szParametro1 = reader["szParametro1"].ToString();
                    item.szParametro2 = reader["szParametro2"].ToString();
                }
            }
            Cache.Set("shc_" + nombre, item);
        }
        return item;
    }

    public static void FillCheckList(CheckBoxList lista, Tipos tipo)
    {
        string key = "shq_" + tipo;
        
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
        }
        else
        {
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
        foreach (DictionaryEntry i in HttpRuntime.Cache) { // las consultas con parametros
            if (i.Key.ToString().StartsWith(key)) {
                Cache.Remove(i.Key.ToString());
            }
        }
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
                query += "szParametro1";
                query += "szParametro2";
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
                        item.nReservado = Convert.ToInt32(reader["nReservado"]);
                        item.szParametro1 = reader["szParametro1"].ToString();
                        item.szParametro2 = reader["szParametro2"].ToString();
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
        Shared item = (Shared)Cache.Get("sh_" + id);
        if (item==null)
        {
            using (CConector conector = new CConector())
            {
                item = new Shared();
                Query query = new Query("shared");
                query += "id";
                query += "nombre";
                query+="descripcion";
                query += "szReservado";
                query += "nReservado";
                query += "parametro1";
                query += "parametro2";
                query += "szParametro1";
                query += "szParametro2";
                query += "extra";

                MySqlDataReader reader= conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
                if (reader != null && reader.Read()) {
                    item.Nombre = reader["nombre"].ToString();
                    item.Id = reader["id"].ToString();
                    item.Descripcion = reader["descripcion"].ToString();
                    item.szReservado = reader["szReservado"].ToString();
                    item.Extra = reader["extra"].ToString();
                    item.szParametro1 = reader["szParametro1"].ToString();
                    item.szParametro2 = reader["szParametro2"].ToString();
                    if(reader["parametro1"]!=DBNull.Value)
                        item.parametro1 = Convert.ToInt32(reader["parametro1"]);
                    if (reader["parametro2"] != DBNull.Value)
                        item.parametro2 = Convert.ToInt32(reader["parametro2"]);
                    item.nReservado = Convert.ToInt32(reader["nReservado"]);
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

    public static string GetRegularExpression(string configuracion) {

        string resultado = "";
        string[] valores = configuracion.Split(',');
        for (int i = 0; i < valores.Length; i++)
        {
            if (valores[i] == "0")
                continue;
            if (resultado.Length != 0)
                resultado += "|";
            resultado += "^([a-zA-Z0-9]{" + valores[i].Replace("-", ",") + "})$";
        }
        return resultado;
    }

    public static string ReplaceMask(string mascara, ref List<string> mascaras)
    {
        if (string.IsNullOrEmpty(mascara))
            return "";
        // vamos a agregar sentencias de escape a toda la palabra
        bool dentro = false;
        for (int i = 0; i < mascara.Length; i++) {
            if (mascara[i] == '[')
                dentro = true;
            else if (dentro && mascara[i] == ']')
                dentro = false;
            else if (!dentro) { 
                mascara= mascara.Insert(i, "\\\\");
                i+=2;
            }
        }
        
        mascara = mascara.Replace("[0-9]", "9")
                    .Replace("[A-Z]", "A")
                    .Replace("[0-9A-Z]", "#")
                    .Replace("[A-Z0-9]", "#")
                    .Replace("[A-Z-0-9]", "#")
                    .Replace("[0-9-A-Z]", "#");

        for (int i = 0; i < mascaras.Count; i++)
            mascara = mascara.Replace(mascaras[i], Convert.ToChar(i + 97).ToString());

        int inicio;
        while ((inicio = mascara.IndexOf("[")) != -1)
        {
            int final = mascara.IndexOf("]");
            if (final == -1)
                break;
            string valor = mascara.Substring(inicio, final - inicio + 1);
            string mask= valor.Trim();
            mask = mask.Substring(1, mask.Length - 2);
            mascaras.Add("[" + mask.ToLower() + mask.ToUpper() + "]");
            mascara = mascara.Replace(valor, Convert.ToChar(mascaras.Count - 1 + 97).ToString());
        }
        return mascara;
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

    public static string GetJavaScriptInputMask(TextBox text, string mascara, bool clearOnKillFocus) {

        text.Attributes["title"] = " ";
        return "setTimeout(function() { $('#" 
            + text.ClientID 
            + "').inputmask('" 
            + mascara 
            + "', {" 
            + (clearOnKillFocus ? "" : "clearMaskOnLostFocus:false," )
            + "onBeforePaste: function (pastedValue) { return ''; }"
            + ",onKeyValidation: function (result) { onChangeMask('#" 
            + text.ClientID 
            + "', '" 
            + mascara.Replace("\\", "") 
            + @"',result.pos); } })
            .tooltip()
            .focus(function() {
                var pos= $(this).inputmask('getemptymask').indexOf('_');
                if(pos!=-1)
                    onChangeMask('#'+$(this).attr('id'), '" + mascara.Replace("\\", "") + @"', pos-1);
            })
            .focusout(function() {
                $('.ui-tooltip').hide();
                $(this).tooltip('option', 'content',$(this).inputmask('getemptymask')).tooltip('close');
            }).focusout();
            }, 100);";
    }

    public static void DisableAll(ControlCollection controles)
    {
        foreach (Control info in controles)
        {
            if (info.HasControls())
                DisableAll(info.Controls);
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
}