using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;

/// <summary>
/// Descripción breve de Repuesto
/// </summary>
public class Repuesto
{
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Codigo { get; set; }
    public Decimal Valor  { get; set; }

	public Repuesto()
	{
	}

    public static Repuesto Get(string id)
    {
        Repuesto item = (Repuesto)Cache.Get("ri_" + id);
        if (item == null)
        {
            using (CConector conector = new CConector())
            {
                item = new Repuesto();
                Query query = new Query("items");
                
                query += "id";
                query += "nombre";
                query += "descripcion";
                query += "valor";
                query += "codigo";

                MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
                if (reader != null && reader.Read())
                {
                    item.Nombre = reader["nombre"].ToString();
                    item.Id = reader["id"].ToString();
                    item.Descripcion = reader["descripcion"].ToString();
                    item.Codigo = reader["codigo"].ToString();
                    item.Valor = Convert.ToDecimal(reader["valor"]);
                }
            }
            Cache.Set("ri_" + id, item);
        }
        return item;
    }

    public static void Remove(string id)
    {
        Cache.Remove("ri_" + id);
    }
}
