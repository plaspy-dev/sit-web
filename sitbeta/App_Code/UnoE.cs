using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using Newtonsoft.Json;
using SDG.Componentes;

/// <summary>
/// Summary description for UnoE
/// </summary>
public class UnoE
{
    /*public class RepuestoUNOE {
        public string IdRepuesto { get; set; }
        public int Cantidad { get; set; }
        public string Extension1 { get; set; }
        public string Extension2 { get; set; }
        public string Bodega { get; set; }
        public string Ubicacion { get; set; }
    }*/

    public static string GetCACSUNOE(string cacId)
    {
        if (string.IsNullOrEmpty(cacId))
            return "";
        Shared cac = Shared.Get(cacId);

        List<BodegaUNOE> bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(cac.szParametro4);
        if (bodegas == null || bodegas.Count == 0)
            return "";

        return string.Join(",", bodegas.Select(n => "'" + n.Id + "'").ToList());
    }

    public static int GetCostoPromedio(ConectorMS conector, string almacen, int itemId)
    {
        string query = string.Format(@"SELECT f400_costo_prom_uni as costo_item
FROM t400_cm_existencia
LEFT JOIN t150_mc_bodegas ON (t150_mc_bodegas.f150_rowid=t400_cm_existencia.f400_rowid_bodega)
LEFT JOIN t121_mc_items_extensiones ON (t121_mc_items_extensiones.f121_rowid=t400_cm_existencia.f400_rowid_item_ext)
LEFT JOIN t120_mc_items ON (t120_mc_items.f120_rowid=t121_mc_items_extensiones.f121_rowid_item)
WHERE 
f120_id={0} AND 
f150_id='{1}';", itemId, almacen);
        query = conector.QueryString(query);
        try { return (int)Convert.ToDouble(query); } catch { }
        return 1;
    }

    public static List<RepuestoUNOE> GetDisponibles(ConectorMS conector, string bodega, string repuestoIdUNOE)
    {
        List<RepuestoUNOE> lista = new List<RepuestoUNOE>();
        SqlDataReader reader = conector.Query(string.Format(@"SELECT
            f120_id,bod.f150_id,f401_id_ubicacion_aux,itemext.f121_id_ext1_detalle,itemext.f121_id_ext2_detalle,cm.existencia
FROM
        OrganizationExample21.dbo.t120_mc_items AS itm
                INNER JOIN OrganizationExample21.dbo.t121_mc_items_extensiones AS itemext
                    ON itm.f120_rowid = itemext.f121_rowid_item
                INNER JOIN(
                                SELECT f401_rowid_bodega, f401_rowid_item_ext, SUM(f401_cant_existencia_1) as existencia,f401_id_ubicacion_aux
                                FROM OrganizationExample21.dbo.t401_cm_existencia_lote
                                where f401_cant_existencia_1 > 0
                                AND f401_id_ubicacion_aux IN ('B001','M001')
                                GROUP BY f401_rowid_bodega, f401_rowid_item_ext,f401_id_ubicacion_aux
                            ) AS cm
                    ON cm.f401_rowid_item_ext = itemext.f121_rowid
                INNER JOIN OrganizationExample21.dbo.t150_mc_bodegas AS bod
                    ON bod.f150_rowid = cm.f401_rowid_bodega
            WHERE
            bod.f150_id={0}
            AND itm.f120_id={1}
            GROUP BY bod.f150_id,
            ", Query.GetValor(bodega)
            , Query.GetValor(repuestoIdUNOE)
            ));

        if (reader != null)
        {
            while (reader.Read()) {
                RepuestoUNOE info = new RepuestoUNOE();

                info.IdUNOE = reader["f120_id"].ToString();
                info.Bodega = reader["f150_id"].ToString();
                info.Ubicacion = reader["f401_id_ubicacion_aux"].ToString();
                info.Extension1 = reader["f121_id_ext1_detalle"].ToString();
                info.Extension2 = reader["f121_id_ext2_detalle"].ToString();
                try { info.Cantidad= Convert.ToInt32(reader["existencia"]); } catch { }
                lista.Add(info);
            }
        }

        return lista;
    }

    public static int GetCantidad(CConectorMS conector, string cacId, string repuestoId) {

        Repuesto repuesto= Repuesto.Get(repuestoId);
        if (string.IsNullOrEmpty(repuesto.IdUnoE))
            return 0;

        string cacs = GetCACSUNOE(cacId);
        if (string.IsNullOrEmpty(cacs))
            return 0;

        SqlDataReader reader= conector.Query(string.Format(@"SELECT
            SUM(CAST(cm.existencia AS NUMERIC(25, 0))) AS cant_disponible
FROM
        OrganizationExample21.dbo.t120_mc_items AS itm
                INNER JOIN OrganizationExample21.dbo.t121_mc_items_extensiones AS itemext
                    ON itm.f120_rowid = itemext.f121_rowid_item
                INNER JOIN(
                                SELECT f401_rowid_bodega, f401_rowid_item_ext, SUM(f401_cant_existencia_1) as existencia
                                FROM OrganizationExample21.dbo.t401_cm_existencia_lote
                                where f401_cant_existencia_1 > 0
                                AND f401_id_ubicacion_aux IN ('B001','M001')
                                GROUP BY f401_rowid_bodega, f401_rowid_item_ext
                            ) AS cm
                    ON cm.f401_rowid_item_ext = itemext.f121_rowid
                INNER JOIN OrganizationExample21.dbo.t150_mc_bodegas AS bod
                    ON bod.f150_rowid = cm.f401_rowid_bodega
            WHERE
            bod.f150_id IN({0})
            AND itm.f120_id={1}
            ", cacs
            , Query.GetValor(repuesto.IdUnoE)
            ));

        if (reader != null && reader.Read()) {

            try { return Convert.ToInt32(reader["cant_disponible"]); } catch { }
        }

        return 0;
    }
}