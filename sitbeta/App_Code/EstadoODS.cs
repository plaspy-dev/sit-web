using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;
using SDG.Componentes;

/// <summary>
/// Summary description for EstadoODS
/// </summary>
public static class EstadoODS
{
    public static TablasH tablas = new TablasH();

    public static string GetCurrentCaC(MySqlDataReader reader, ref string cacId)
    {
        string message = Shared.Get(cacId).Nombre;
        if (reader["envio"] != DBNull.Value)
        { // no tiene movimiento
            message = "Transito hacia " + Shared.Get(reader["ciudad"].ToString()).Nombre;
            cacId = null; // esta en transito
            if (reader["enviof"] != DBNull.Value)
            {// ya llego al destino
                cacId = reader["ciudad"].ToString();
                message = Shared.Get(reader["ciudad"].ToString()).Nombre;
            }
            if (reader["llegada"] != DBNull.Value)
            { // fue devuelto
                message = "Transito hacia " + Shared.Get(reader["ciudadf"].ToString()).Nombre;
                cacId = null;
            }
            if (reader["llegadaf"] != DBNull.Value)
            { // ya llego al destino
                cacId = reader["ciudadf"].ToString();
                message = Shared.Get(reader["ciudadf"].ToString()).Nombre;
            }
        } else if (reader["enviof"] != DBNull.Value) { // regional
            cacId = Shared.CAC_INTERNO;
            if (reader["llegada"] != DBNull.Value) { // fue devuelto
                message = "Transito hacia " + Shared.Get(reader["ciudadf"].ToString()).Nombre;
                cacId = null;
            }
        }
        return message;
    }

    public static string GetCurrentCaC(Conector conector, string ods, ref string cacId) {

        Query query = new Query("movimiento");

        query += "enviof";
        query += "envio";
        query += "ciudad";
        query += "ciudadf";
        query += "llegada";
        query += "llegadaf";

        MySqlDataReader reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(ods)), ods));
        if (reader != null && reader.Read())
        {
            return EstadoODS.GetCurrentCaC(reader, ref cacId);
        }
       
        return Shared.Get(cacId).Nombre;
    }
}