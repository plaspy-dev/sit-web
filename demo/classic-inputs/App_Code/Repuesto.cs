using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Web.UI.WebControls;
using System.Collections;
using SDG.SIT;

/// <summary>
/// Descripción breve de Repuesto
/// </summary>
public class Repuesto
{
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Codigo { get; set; }
    public string Ubicacion { get; set; }
    public Decimal Valor  { get; set; }

	public Repuesto()
	{
	}

    public static Repuesto Get(string id)
    {
        if (string.IsNullOrEmpty(id))
            return new Repuesto();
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
                query += "ubicacion";

                MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
                if (reader != null && reader.Read())
                {
                    item.Nombre = reader["nombre"].ToString();
                    item.Id = reader["id"].ToString();
                    item.Descripcion = reader["descripcion"].ToString();
                    item.Codigo = reader["codigo"].ToString();
                    item.Valor = Convert.ToDecimal(reader["valor"]);
                    item.Ubicacion = reader["ubicacion"].ToString();
                }
                Cache.Set("ri_" + id, item);
            }
        }
        return item;
    }

    public static void FillDropDown(DropDownList lista, params string[] parametros)
    {
        string key = "rpq_";
        foreach (string parametro in parametros)
            key += "_" + parametro;

        List<Shared> shared = (List<Shared>)Cache.Get(key);
        if (shared == null)
        {
            shared = new List<Shared>();
            if (string.IsNullOrEmpty(lista.DataSourceID))
                lista.DataSourceID = lista.Attributes["sd"];
            try { lista.DataBind(); } catch { return;  }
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

    public static void Remove(string id)
    {
        Cache.Remove("ri_" + id);
        string key = "rpq_" + id;
        Cache.Remove(key); // las consultas
        Cache.FlushAll("rpq_");
    }
}
