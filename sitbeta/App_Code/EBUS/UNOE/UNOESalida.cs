using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.Componentes;
using Newtonsoft.Json;
using SIT.UNOE.Planos;
using UNOE;
using System.Data;

public partial class ESB
{
    public static string UNOESalida(Conector conector, string ods, string contenido, Query query)
    {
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

        // string bodegasId= string.Join(",", bodegas.Where(x => x.TipoBodega == BodegaUNOE.Tipo.Bodega && x.Repuestos != serial).Select(x => x.Id));

        using (CConectorMS conectorms = new CConectorMS()) {

            foreach (BodegaUNOE bodega in bodegas.Where(x => x.TipoBodega == BodegaUNOE.Tipo.Bodega && x.Repuestos != serial))
            {
                if (repuestos.Repuestos.Count == 0)
                    break;

                SolicitudUNOE solicitudagregado = new SolicitudUNOE(null, repuestos.Tipo, new List<RepuestoUNOE>(), bodega.Id);

                Importar importar = new Importar();
                // repuestos.Tipo.ToString();
                PlainUNOE salida = new PlainUNOE(repuestos.Tipo, 1);
                salida.Fecha = new DateTime(2017, 02, 22); // DateTime.Now;
                salida.CentroCostoBase = "002"; // cada CAC tiene un centro de operaciones
                salida.Almacen = bodega.Id;
                salida.Notas = ods;

                importar.Datos.Add(Importar.CleanString(PlainUNOE.Engine.WriteString(new PlainUNOE[] { salida })));

                int pos = 0;

                foreach (var repuesto in repuestos.Repuestos.ToList())
                {
                    List<RepuestoUNOE> lista = UnoE.GetDisponibles(conectorms, bodega.Id, repuesto.IdUNOE, repuesto.Serial); // esto es para repuestos, si es serial buscar si el serial existe
                    if (lista == null || lista.Count < 1)
                        continue;
                    RepuestoUNOE repuestoausar = lista.First();

                    PlainUNOEItems salidaitems = new PlainUNOEItems(repuestos.Tipo, salida.DocumentNumber, pos++, serial);
                    repuestoausar.Cantidad = 1;

                    salidaitems.CentroOperaciones = salida.CentroCostoBase; // "002";// el mismo centro de costo anterior
                    salidaitems.CentroDeOperacion = "100103"; // C.Costo..., siempre va en 100103
                    salidaitems.Cantidad = 1;
                    salidaitems.Item = Convert.ToInt32(repuestoausar.IdUNOE);
                    salidaitems.Extension1 = repuestoausar.Extension1;
                    salidaitems.Extension2 = repuestoausar.Extension2;
                    repuestoausar.Costo = salidaitems.CostoPromedio = UnoE.GetCostoPromedio(conectorms, bodega.Id, salidaitems.Item); // 2500
                    salidaitems.UnidadMovimiento = "4050";
                    salidaitems.UbicacionItem =
                    salidaitems.Ubicacion = repuestoausar.Ubicacion;
                    salidaitems.Almacen = salida.Almacen;

                    importar.Datos.Add(Importar.CleanString(PlainUNOEItems.Engine.WriteString(new PlainUNOEItems[] { salidaitems })));

                    if (!string.IsNullOrEmpty(repuesto.Serial))
                    {
                        PlainUNOESerial seriales = null;
                        seriales = new PlainUNOESerial(repuestos.Tipo, salida.DocumentNumber, pos - 1);
                        seriales.CentroOperaciones = salidaitems.CentroOperaciones;
                        seriales.Serial = repuesto.Serial;
                        importar.Datos.Add(Importar.CleanString(PlainUNOESerial.Engine.WriteString(new PlainUNOESerial[] { seriales })));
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
                DataSet response = client.ImportarXML(data, ref errordata);
                string documentName = "";
                query["nResultado"] = errordata;
                if(errordata==0) {
                    documentName = conectorms.QueryString(string.Format("SELECT f350_id_co +'-'+ RTRIM(f350_id_tipo_docto) + '-' + CAST(f350_consec_docto as varchar(20)) FROM t350_co_docto_contable WHERE f350_id_tipo_docto={0} AND f350_referencia={1}"
                        , Query.GetValor(salida.TipoDocumento)
                        , Query.GetValor(salida.DocumentoAlterno.ToString())));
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
                return JsonConvert.SerializeObject(repuesto, SITVersion.JSONFormating);
            }
            return documentNumbers;
        }
    }
}