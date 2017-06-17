using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using Servientrega;
using SDG.SIT;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;

/// <summary>
/// Summary description for Guia
/// </summary>
public class Guia
{
    public static CultureInfo cultureen = new CultureInfo("en");

    public Guia() {}

    public static InformacionGuiaMov GetGuia(Conector conector, string guia)
    {
        if (!IsGuia(guia))
            return null;

        InformacionGuiaMov info= (InformacionGuiaMov)Cache.Get("guia_" + guia);
        if (info == null) {
            string resultado = conector.QueryString("SELECT resultado FROM guia WHERE numero={0}", guia);
            try { info = JsonConvert.DeserializeObject<InformacionGuiaMov>(resultado); } catch { }
            if (info == null)
                info = new InformacionGuiaMov();
            // info=Serializar.DesSerializeBinary<InformacionGuiaMov>(resultado);
            Cache.Set("guia_" + guia, info);
        }
        return info==null || string.IsNullOrEmpty(info.NumGui) ? null : info;
    }

    public static void Clean(string guia) {

        Cache.Remove("guia_" + guia);
    }

    public static bool IsGuia(string guia) {
        if (string.IsNullOrEmpty(guia) || guia.Length<3)
            return false;
        foreach (char i in guia) {
            if (!Char.IsDigit(i))
                return false;
        }
        return true;
    }

    public static DateTime? ParseDate(string date) {
        try { return DateTime.Parse(date, cultureen); } catch { }
        return null;
    }

    public static DateTime? SaveGuia(Conector conector, InformacionGuiaMov info) {

        InformacionMov movimiento = null;
        DateTime? fechaestado = ParseDate(info.FecEst);
        if (fechaestado == null)
            return null;

        try { movimiento = info.Mov.Last(); } catch { return null; }

        Query guia = new Query("guia");

        guia["numero"] = info.NumGui;
        guia["fechaestado"] = Query.GetMySQLDateFormat(fechaestado.Value, true);
        guia["estado"] = info.IdEstAct;
        guia["proceso"] = movimiento.IdProc;
        guia["resultado"] = JsonConvert.SerializeObject(info, SITVersion.JSONFormating);

        if (conector.QueryMod(guia.GetInsert(true)) == -1)
            return null;

        Clean(info.NumGui);

        UpdateEstado(conector, Shared.Tipos.EstadoGuia, info.IdEstAct.ToString(), info.EstAct);
        UpdateEstado(conector, Shared.Tipos.ProcesoGuia, movimiento.IdProc.ToString(), movimiento.NomMov);

        return fechaestado;
    }

    public static bool UpdateGuiaEnvio(Conector conector, InformacionGuiaMov info)
    {
        if (info.IdEstAct == 0)
        { // no existe
            return false;
        }

        DateTime? fechaestado = SaveGuia(conector, info);
        if (fechaestado == null)
            return false;

        Query query = new Query("envio");

        query["llegada"] = Query.GetMySQLDateFormat(fechaestado.Value, true);

        if (conector.QueryMod(query.GetUpdate("guia=" + Query.GetValor(info.NumGui)), false, fechaestado) == -1)
            return false;

        return true;
    }

    public static bool UpdateGuia(Conector conector, InformacionGuiaMov info, object ciudad=null) {

        if (info.IdEstAct == 0)
        { // no existe
            return false;
        }

        DateTime? fechaestado= SaveGuia(conector, info);
        if (fechaestado == null)
            return false;

        if (ciudad != null && ciudad == DBNull.Value) {// Es una regional

            List<string> odss = new List<string>();
            Query query = new Query("movimiento");

            query += "movimiento.id";

            MySqlDataReader reader= conector.Query(query.GetSelect("guiaf={0} AND cac.szReservado IS NULL"
                , "LEFT JOIN empleados ON (empleados.id=movimiento.id) LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)"
                , Query.GetValor(info.NumGui)));
            if (reader != null) {
                while (reader.Read()) {
                    odss.Add(reader["id"].ToString());
                }
            }

            if (odss.Count > 0) {

                string szOdss = string.Join(",", odss);
                query = new Query("empleados");

                query["entregadopor"] = info.IdEstAct == 3 ? CUsuario.UsuarioServientrega : "";

                if (conector.QueryMod(query.GetUpdate("id IN ({0})", szOdss)) == -1)
                    return false;

                query = new Query("fechas");

                query["salidaFinal"] = info.IdEstAct == 3 ? Query.GetMySQLDateFormat(fechaestado.Value, true) : null;

                if (conector.QueryMod(query.GetUpdate("id IN ({0})", szOdss)) == -1)
                    return false;
            }
        }

        return true;
    }

    public static void UpdateEstado(Conector conector, Shared.Tipos tipo, string name, string description) {

        List<Shared> Estados = Shared.Get(tipo);

        if (!Estados.Exists(x => x.Nombre == name))
        {
            Query shared = new Query("shared");

            shared["nombre"] = name;
            shared["descripcion"] = description;
            shared["nReservado"] = (int)tipo;

            conector.QueryMod(shared.GetInsert());

            Shared.Remove(tipo);
        }
    }
}