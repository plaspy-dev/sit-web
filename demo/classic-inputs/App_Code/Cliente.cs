using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using SDG.SIT;

/// <summary>
/// Descripción breve de Cliente
/// </summary>
[Serializable]
public class Cliente
{
    public string Documento {get;set;}
    public string Nombre {get;set;}    
    public string Telefono {get;set;}
    public string Direccion {get;set;}
    public string Email {get;set;}
    public int? CAC {get;set;}
    public string Tipo { get; set; }

	public Cliente()
	{
	}

    public static Cliente GetCliente(string documento) {
        Cliente info = (Cliente)Cache.Get("cliente" + documento);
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
                query += "tipo";

                MySqlDataReader reader = conector.Query(query.GetSelect("documento=" + Query.GetValor(documento)));
                if (reader != null && reader.Read())
                {
                    info.Documento = reader["documento"].ToString();
                    info.Nombre = reader["nombre"].ToString();
                    info.Telefono = reader["telefono"].ToString();
                    info.Direccion= reader["direccion"].ToString();
                    info.Email = reader["email"].ToString();
                    info.Tipo = reader["tipo"].ToString();
                    try { info.CAC = Convert.ToInt32(reader["cac"]); } catch {}
                }
            }

            Cache.Set("cliente" + documento, info);
        }
        return (info==null || info.Documento==null) ? null : info;
    }

    public static void RemoveCliente(string documento)
    {
        Cache.Remove("cliente" + documento);
    }
}
