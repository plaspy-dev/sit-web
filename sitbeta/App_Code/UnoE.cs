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