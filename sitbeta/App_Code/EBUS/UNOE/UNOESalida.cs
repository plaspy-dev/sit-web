using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
using SDG.Componentes;
using Newtonsoft.Json;
using SIT.UNOE.Planos;
using UNOE;
using System.Data;

public partial class ESB
{
    public static string UNOESalida(Conector conector, string ods, string contenido, Query query)
    {
        // Obtener la unidad de medida del item
        // select top 10 f120_id_unidad_inventario,f120_id_unidad_orden from t120_mc_items  where f120_id=28921;
        SolicitudUNOE repuestos = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);
        // Tenemos que verificar las existencias, y tambie
        Shared CAC = Shared.Get(repuestos.AlmacenId);
        string errorMessage = "";
        string documentNumbers = "";

        List<BodegaUNOE> bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4);
        bool serial = repuestos.Repuestos.Count == 1 && !string.IsNullOrEmpty(repuestos.Repuestos[0].Serial);

        if (serial)
        {
            string szSerial = repuestos.Repuestos[0].Serial;
            Shared modelo = Shared.Get(repuestos.Repuestos[0].Id);
            List<ItemUNOE> modelosUNOE = JsonConvert.DeserializeObject<List<ItemUNOE>>(modelo.szParametro4);
            repuestos.Repuestos.Clear();
            foreach (ItemUNOE modelouno in modelosUNOE)
            {
                repuestos.Repuestos.Add(new RepuestoUNOE(null, modelouno.Id, szSerial));
            }
        }

        using (CConectorMS conectorms = new CConectorMS(true)) {

            foreach (BodegaUNOE bodega in bodegas.Where(x => x.TipoBodega == BodegaUNOE.Tipo.Bodega && x.Repuestos != serial))
            {
                if (repuestos.Repuestos.Count == 0)
                    break;

                SolicitudUNOE solicitudagregado = new SolicitudUNOE(null, repuestos.Tipo, new List<RepuestoUNOE>(), bodega.Id);

                Importar importar = new Importar();
                // repuestos.Tipo.ToString();
                DocumentosV2 salida = new DocumentosV2(repuestos.Tipo, 1);
                salida.Fecha = DateTime.Now;
                salida.CentroCostoBase = bodega.Id.Substring(bodega.Id.Length-3); // cada CAC tiene un centro de operaciones
                salida.AlmacenEntrada = bodega.Id;
                salida.Notas = ods;

                importar.Datos.Add(Importar.CleanString(DocumentosV2.Engine.WriteString(new DocumentosV2[] { salida })));

                int pos = 0;

                foreach (var repuesto in repuestos.Repuestos.ToList())
                {
                    List<RepuestoUNOE> lista = UnoE.GetDisponibles(conectorms, bodega.Id, repuesto.IdUNOE, repuesto.Serial); // esto es para repuestos, si es serial buscar si el serial existe
                    if (lista == null || lista.Count < 1)
                        continue;
                    RepuestoUNOE repuestoausar = lista.First();

                    MovimientosV5 salidaitems = new MovimientosV5(repuestos.Tipo, salida.DocumentNumber, pos++, serial);
                    repuestoausar.Cantidad = 1;

                    salidaitems.CentroOperaciones = salida.CentroCostoBase; // "002";// el mismo centro de costo anterior
                    salidaitems.CentroDeOperacion = "100103"; // C.Costo..., siempre va en 100103
                    salidaitems.Cantidad = 1;
                    salidaitems.Item = Convert.ToInt32(repuestoausar.IdUNOE);
                    salidaitems.Extension1 = repuestoausar.Extension1;
                    salidaitems.Extension2 = repuestoausar.Extension2;
                    salidaitems.UnidadMedida=
                    salidaitems.UnidadDeMedida = UnoE.GetUnidad(conectorms, repuestoausar.IdUNOE);
                    salidaitems.LoteEntrada= 
                    salidaitems.Lote = repuestoausar.Lote;
                    repuestoausar.Costo = salidaitems.CostoPromedio = UnoE.GetCostoPromedio(conectorms, bodega.Id, salidaitems.Item); // 2500
                    // El costo no se usa puede ir en blanco y UNOE lo calcula automaticamente
                    salidaitems.UnidadNegocioMovimiento = "4050";
                    salidaitems.UbicacionItem =
                    salidaitems.Ubicacion = repuestoausar.Ubicacion;
                    salidaitems.Almacen = salida.AlmacenEntrada;

                    importar.Datos.Add(Importar.CleanString(MovimientosV5.Engine.WriteString(new MovimientosV5[] { salidaitems })));

                    if (!string.IsNullOrEmpty(repuesto.Serial))
                    {
                        MovimientoSeriales seriales = null;
                        seriales = new MovimientoSeriales(repuestos.Tipo, salida.DocumentNumber, pos - 1);
                        seriales.CentroOperacion = salidaitems.CentroOperaciones;
                        seriales.Serial = repuesto.Serial;
                        importar.Datos.Add(Importar.CleanString(MovimientoSeriales.Engine.WriteString(new MovimientoSeriales[] { seriales })));
                        pos++;
                        repuestoausar.IdDocumento = ods;
                    } else {
                        repuestoausar.IdDocumento = repuesto.IdDocumento;
                    }

                    solicitudagregado.Repuestos.Add(repuestoausar);
                    repuestos.Repuestos.Remove(repuesto);
                    if (serial)
                        break;
                }
                if (pos == 0)
                    continue;
                
                importar.AddFooter();
                string data = Serializar.SerializeXML(importar, false, false);
                WSUNOEESoapClient client = new WSUNOEESoapClient();
                short errordata = 0;
                Logs.Write(data);
                DataSet response = client.ImportarXML(data, ref errordata);
                string documentName = "";
                query["nResultado"] = errordata;
                if(errordata==0) {

                    SqlDataReader readerms= 
                    conectorms.Query(string.Format(@"SELECT
f350_id_co +'-'+ RTRIM(f350_id_tipo_docto) + '-' + CAST(f350_consec_docto as varchar(20)) d,
f470_costo_prom_uni c,
f120_id i
FROM t350_co_docto_contable 
LEFT JOIN t470_cm_movto_invent ON (t470_cm_movto_invent.f470_rowid_docto=t350_co_docto_contable.f350_rowid)
LEFT JOIN t121_mc_items_extensiones ON (t121_mc_items_extensiones.f121_rowid=t470_cm_movto_invent.f470_rowid_item_ext)
LEFT JOIN t120_mc_items ON (t120_mc_items.f120_rowid=t121_mc_items_extensiones.f121_rowid_item)
WHERE f350_id_tipo_docto={0} AND f350_referencia={1};"
    , Query.GetValor(salida.TipoDocumento)
    , Query.GetValor(salida.DocumentoAlterno.ToString()))
);
                    if (readerms != null) {
                        while (readerms.Read()) {
                            documentName = readerms["d"].ToString();
                            try { solicitudagregado.Repuestos.Where(x => x.IdUNOE == readerms["i"].ToString()).ToList().ForEach(x => x.Costo = Convert.ToDecimal(readerms["c"])); } catch { }
                        }
                    }
                    /*documentName = conectorms.QueryString(string.Format("SELECT f350_id_co +'-'+ RTRIM(f350_id_tipo_docto) + '-' + CAST(f350_consec_docto as varchar(20)) FROM t350_co_docto_contable WHERE f350_id_tipo_docto={0} AND f350_referencia={1}"
                        , Query.GetValor(salida.TipoDocumento)
                        , Query.GetValor(salida.DocumentoAlterno.ToString())));*/
                    if (!string.IsNullOrEmpty(documentNumbers))
                        documentNumbers += ",";
                    documentNumbers += documentName;

                    solicitudagregado.Documento = documentName;
                    Query querys = new Query(serial ? "descripcion" : "solicitud_items");

                    foreach (var repuestosusados in solicitudagregado.Repuestos.GroupBy(x=>x.IdDocumento).Select(x=> x.Key)) {

                        querys.Clean();
                        querys += "unoe";
                        string json= conector.QueryString(querys.GetSelect("id=" + Query.GetValor(repuestosusados)));
                        List<SolicitudUNOE> lista= null;
                        try {
                            lista = JsonConvert.DeserializeObject<List<SolicitudUNOE>>(json);
                        } catch { }
                        if (lista == null)
                            lista = new List<SolicitudUNOE>();
                        lista.Add(solicitudagregado);
                        querys["unoe"] = JsonConvert.SerializeObject(lista, SITVersion.JSONFormating);

                        if (conector.QueryMod(querys.GetUpdate("id=" + Query.GetValor(repuestosusados))) == -1)
                        {
                            // no se puede mandar excepcion porque la transaccion ya esta
                            // throw new Exception(conector.LastError);
                        }
                    }
                } else {
                    foreach (DataRow row in response.Tables[0].Rows)
                    {
                        foreach (DataColumn column in response.Tables[0].Columns)
                        {
                            errorMessage += string.Format("{0}: {1}\n", column.ColumnName, row[column.ColumnName]);
                        }
                    }
                }
                if (serial)
                    break;
            }

            query["error"] = errorMessage;
            // Agregamos errores para los que faltaron por inventario
            foreach (var repuesto in repuestos.Repuestos.ToList())
            {
                query["nResultado"] = "-2";
                repuesto.Nombre = Repuesto.GetUNOE(repuesto.IdUNOE).Nombre;
                documentNumbers+= "," + JsonConvert.SerializeObject(repuesto, SITVersion.JSONFormating);
            }
            return documentNumbers;
        }
    }
}