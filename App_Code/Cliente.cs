using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;

/// <summary>
/// Descripción breve de Cliente
/// </summary>
public class Cliente
{
    public string Documento {get;set;}
    public string Nombre {get;set;}    
    public string Telefono {get;set;}
    public string Direccion {get;set;}
    public string Email {get;set;}
    public int? CAC {get;set;}

	public Cliente()
	{
	}

    public static Cliente GetCliente(string documento) {
        Cliente info = (Cliente)HttpRuntime.Cache.Get("cliente" + documento);
        if (info == null) {
            info = new Cliente();
            using (CConector conector = new CConector())
            {
                Query query = new Query("cliente");

                query += "documento";
                query += "nombre";
                query += "telefono";
                query += "direccion";
                query += "email";
                query += "cac";

                MySqlDataReader reader = conector.Query(query.GetSelect("documento=" + Query.GetValor(documento)));
                if (reader != null && reader.Read())
                {
                    info.Documento = reader["documento"].ToString();
                    info.Nombre = reader["nombre"].ToString();
                    info.Telefono = reader["telefono"].ToString();
                    info.Direccion= reader["direccion"].ToString();
                    info.Email = reader["email"].ToString();
                    try { info.CAC = Convert.ToInt32(reader["cac"]); } catch {}
                }
            }

            HttpRuntime.Cache.Insert("cliente" + documento, info, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (info==null || info.Documento==null) ? null : info;
    }

    public static void RemoveCliente(string documento)
    {
        HttpRuntime.Cache.Remove("cliente" + documento);
    }
}
