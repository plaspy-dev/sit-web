using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using Newtonsoft.Json;
using SDG.Componentes;
using System.Configuration;

/// <summary>
/// Summary description for UnoE
/// </summary>
public class UnoE
{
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
        int costo = 0;
        try { costo= (int)Convert.ToDouble(query); } catch { }
        return costo<1 ? 1 : costo;
    }

    public static string GetUnidad(ConectorMS conector, string itemId) {

        // string query = string.Format("SELECT f120_id_unidad_inventario,f120_id_unidad_orden FROM t120_mc_items WHERE f120_id={0};", Query.GetValor(itemId));
        string query = string.Format("SELECT f120_id_unidad_inventario FROM t120_mc_items WHERE f120_id={0};", Query.GetValor(itemId));
        string unidad = (string)HttpRuntime.Cache["unoeci_" + itemId];
        if (unidad == null) {
            unidad= conector.QueryString(query);
            HttpRuntime.Cache.Insert("unoeci_" + itemId, unidad, null, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return unidad;
    }

    public static RepuestoUNOE GetSerialInfo(ConectorMS conector, string serial) {

        SqlDataReader reader =  conector.Query(string.Format(@"select TOP 1 
f350_id_co,
f350_id_tipo_docto,
f350_consec_docto,
f350_fecha,
f120_id,
f121_id_ext1_detalle,
f121_id_ext2_detalle
from dbo.t479_cm_movto_seriales
inner join dbo.t470_cm_movto_invent on f470_rowid = f479_rowid_movto_inv
inner join dbo.t350_co_docto_contable on f470_rowid_docto = f350_rowid
inner join t417_cm_seriales on f417_rowid = f479_rowid_serial
inner join [dbo].[t121_mc_items_extensiones] on [f121_rowid] = f417_rowid_item_ext
inner join [dbo].[t120_mc_items] on [f120_rowid] = [f121_rowid_item]
where f417_id = '{0}'
ORDER BY f350_fecha", serial));
        if (reader != null && reader.Read()) {

            RepuestoUNOE info = new RepuestoUNOE();
            info.IdDocumento = reader["f350_id_co"].ToString() + "-" + reader["f350_id_tipo_docto"].ToString() + "-" + reader["f350_consec_docto"].ToString();
            // reader["f350_fecha"]
            info.IdUNOE = reader["f120_id"].ToString().Trim();
            info.Extension1 = reader["f121_id_ext1_detalle"].ToString().Trim();
            info.Extension2 = reader["f121_id_ext2_detalle"].ToString().Trim();
            return info;
        }
        return null;
    }

    public static List<RepuestoUNOE> GetDisponibles(ConectorMS conector, string bodega, string repuestoIdUNOE, string serial)
    {
        List<RepuestoUNOE> lista = new List<RepuestoUNOE>();
        SqlDataReader reader = conector.Query(string.Format(@"SELECT
            f120_id,bod.f150_id,f401_id_ubicacion_aux,itemext.f121_id_ext1_detalle,itemext.f121_id_ext2_detalle,cm.existencia,t417_cm_seriales.f417_id,f401_id_lote
FROM
        t120_mc_items AS itm
                INNER JOIN t121_mc_items_extensiones AS itemext
                    ON itm.f120_rowid = itemext.f121_rowid_item
                INNER JOIN(
                                SELECT f401_rowid_bodega, f401_rowid_item_ext, SUM(f401_cant_existencia_1) as existencia,f401_id_ubicacion_aux,f401_id_lote
                                FROM t401_cm_existencia_lote
                                where f401_cant_existencia_1 > 0
                                AND f401_id_ubicacion_aux IN ('B001','M001')
                                GROUP BY f401_rowid_bodega,f401_id_lote, f401_rowid_item_ext,f401_id_ubicacion_aux
                            ) AS cm
                    ON cm.f401_rowid_item_ext = itemext.f121_rowid
                INNER JOIN t150_mc_bodegas AS bod
                    ON bod.f150_rowid = cm.f401_rowid_bodega
                LEFT JOIN t417_cm_seriales ON 
					t417_cm_seriales.f417_rowid_item_ext=itemext.f121_rowid
					AND t417_cm_seriales.f417_rowid_bodega=f401_rowid_bodega
            WHERE
            bod.f150_id={0}
            AND itm.f120_id={1}
            AND ({2} IS NULL OR ({2}=t417_cm_seriales.f417_id AND f417_ind_estado=1))
            ", Query.GetValor(bodega)
            , Query.GetValor(repuestoIdUNOE)
            , Query.GetValor(serial)
            ));

        if (reader != null)
        {
            while (reader.Read()) {
                RepuestoUNOE info = new RepuestoUNOE();

                info.IdUNOE = reader["f120_id"].ToString().Trim();
                info.Bodega = reader["f150_id"].ToString().Trim();
                info.Ubicacion = reader["f401_id_ubicacion_aux"].ToString().Trim();
                info.Extension1 = reader["f121_id_ext1_detalle"].ToString().Trim();
                info.Extension2 = reader["f121_id_ext2_detalle"].ToString().Trim();
                if (reader["f401_id_lote"] != DBNull.Value)
                    info.Lote = reader["f401_id_lote"].ToString();
                if (reader["f417_id"]!=DBNull.Value)
                    info.Serial = reader["f417_id"].ToString().Trim();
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
        t120_mc_items AS itm
                INNER JOIN t121_mc_items_extensiones AS itemext
                    ON itm.f120_rowid = itemext.f121_rowid_item
                INNER JOIN(
                                SELECT f401_rowid_bodega, f401_rowid_item_ext, SUM(f401_cant_existencia_1) as existencia
                                FROM t401_cm_existencia_lote
                                where f401_cant_existencia_1 > 0
                                AND f401_id_ubicacion_aux IN ('B001','M001')
                                GROUP BY f401_rowid_bodega, f401_rowid_item_ext
                            ) AS cm
                    ON cm.f401_rowid_item_ext = itemext.f121_rowid
                INNER JOIN t150_mc_bodegas AS bod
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