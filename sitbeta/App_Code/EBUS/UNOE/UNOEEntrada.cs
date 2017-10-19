using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using SDG.Componentes;
using SIT.UNOE.Planos;
using UNOE;

public partial class ESB
{
    public static string UNOEEntrada(Conector conector, string ods, string contenido, Query query)
    {
        SolicitudUNOE solicitudentrada = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);
        Dictionary<string, List<SolicitudUNOE>> solicitudes = new Dictionary<string, List<SolicitudUNOE>>();
        List<RepuestoUNOE> repuestosAIngresar = new List<RepuestoUNOE>();
        string documentNumbers = "";
        string errorMessage = "";
        bool serial = false;

        foreach (var solicitud in solicitudentrada.Repuestos) {

            List<SolicitudUNOE> lista = null;
            if (string.IsNullOrEmpty(solicitud.IdDocumento))
                solicitud.IdDocumento = ods;
            serial = !string.IsNullOrEmpty(solicitud.Serial);

            if (solicitudes.ContainsKey(solicitud.IdDocumento)) {
                lista = solicitudes[solicitud.IdDocumento];
            } else {
                Query querys = new Query(serial ? "descripcion" : "solicitud_items");

                querys += "unoe";

                string json = conector.QueryString(querys.GetSelect("id=" + Query.GetValor(solicitud.IdDocumento)));
                lista = JsonConvert.DeserializeObject<List<SolicitudUNOE>>(json);
                solicitudes[solicitud.IdDocumento] = lista;
            }

            SolicitudUNOE ultimasolicitud= lista.Where(x => x.Entrada==null && x.Repuestos.Exists(y=> serial ? y.Serial==solicitud.Serial : y.IdUNOE==solicitud.IdUNOE)).Last();
            RepuestoUNOE repuestoingresado= ultimasolicitud.Repuestos.Find(x => serial ? x.Serial == solicitud.Serial : x.IdUNOE == solicitud.IdUNOE);
            repuestoingresado.Bodega = ultimasolicitud.Bodega;

            Shared bodegadevolucionunoe= Shared.Get(Shared.Tipos.BodegaDevolucionUNOE).Find(x => x.Nombre == ultimasolicitud.Bodega);

            switch (solicitudentrada.Entrada) {
                case SolicitudUNOE.TipoEntrada.Legalizacion:
                    if (bodegadevolucionunoe == null || string.IsNullOrEmpty(bodegadevolucionunoe.Extra))
                        throw new Exception("No se encontro el almacén de legalización de " + repuestoingresado.Bodega);
                    repuestoingresado.Bodega = bodegadevolucionunoe.Extra;
                    repuestoingresado.Costo = 1;
                    break;
                case SolicitudUNOE.TipoEntrada.NoConforme:
                    if (bodegadevolucionunoe == null || string.IsNullOrEmpty(bodegadevolucionunoe.szReservado))
                        throw new Exception("No se encontro el almacén de no conformes de " + repuestoingresado.Bodega);
                    repuestoingresado.Bodega = bodegadevolucionunoe.szReservado;
                    break;
            }
            repuestosAIngresar.Add(repuestoingresado);
        }

        using (CConectorMS conectorms = new CConectorMS(true))
        {
            foreach (string bodega in repuestosAIngresar.GroupBy(x => x.Bodega).Select(x => x.Key))
            {
                Importar importar = new Importar();

                SolicitudUNOE solicitudagregado = new SolicitudUNOE(null, SolicitudUNOE.TipoDocumento.EAI, new List<RepuestoUNOE>(), bodega);

                PlainUNOE entrada = new PlainUNOE(SolicitudUNOE.TipoDocumento.EAI, 1);
                entrada.Fecha = DateTime.Now;
                entrada.CentroCostoBase = bodega.Substring(bodega.Length - 3); // cada CAC tiene un centro de operaciones
                entrada.Almacen = bodega;
                entrada.Notas = ods;

                importar.Datos.Add(Importar.CleanString(PlainUNOE.Engine.WriteString(new PlainUNOE[] { entrada })));

                int pos = 0;

                foreach (var repuesto in repuestosAIngresar)
                {
                    PlainUNOEItems entradaitems = new PlainUNOEItems(SolicitudUNOE.TipoDocumento.EAI, entrada.DocumentNumber, pos++, serial);

                    entradaitems.CentroOperaciones = entrada.CentroCostoBase; // "002";// el mismo centro de costo anterior
                    entradaitems.CentroDeOperacion = "100103"; // C.Costo..., siempre va en 100103
                    entradaitems.Cantidad = 1;
                    entradaitems.Item = Convert.ToInt32(repuesto.IdUNOE);
                    entradaitems.Extension1 = repuesto.Extension1;
                    entradaitems.Extension2 = repuesto.Extension2;
                    entradaitems.CostoPromedio = (int)repuesto.Costo;
                    entradaitems.LoteEntrada=
                    entradaitems.Lote = repuesto.Lote;
                    entradaitems.UnidadNegocioMovimiento = "4050";
                    entradaitems.UbicacionItem =
                    entradaitems.Ubicacion = repuesto.Ubicacion;
                    entradaitems.Almacen = bodega;
                    entradaitems.UnidadMedida =
                    entradaitems.UnidadDeMedida =
                    entradaitems.UnidadMedida =
                    entradaitems.UnidadDeMedida = UnoE.GetUnidad(conectorms, repuesto.IdUNOE);

                    importar.Datos.Add(Importar.CleanString(PlainUNOEItems.Engine.WriteString(new PlainUNOEItems[] { entradaitems })));

                    if (!string.IsNullOrEmpty(repuesto.Serial))
                    {
                        PlainUNOESerial seriales = null;
                        seriales = new PlainUNOESerial(SolicitudUNOE.TipoDocumento.EAI, entrada.DocumentNumber, pos - 1);
                        seriales.CentroOperaciones = entradaitems.CentroOperaciones;
                        seriales.Serial = repuesto.Serial;
                        importar.Datos.Add(Importar.CleanString(PlainUNOESerial.Engine.WriteString(new PlainUNOESerial[] { seriales })));
                        pos++;
                    }

                    repuesto.Bodega = null;
                    solicitudagregado.Repuestos.Add(repuesto);
                }

                importar.AddFooter();
                string data = Serializar.SerializeXML(importar, false, false);
                WSUNOEESoapClient client = new WSUNOEESoapClient();
                short errordata = 0;
                Logs.Write(data);
                DataSet response = client.ImportarXML(data, ref errordata);
                string documentName = "";
                query["nResultado"] = errordata;
                if (errordata == 0)
                {
                    documentName = conectorms.QueryString(string.Format("SELECT f350_id_co +'-'+ RTRIM(f350_id_tipo_docto) + '-' + CAST(f350_consec_docto as varchar(20)) FROM t350_co_docto_contable WHERE f350_id_tipo_docto={0} AND f350_referencia={1}"
                        , Query.GetValor(entrada.TipoDocumento)
                        , Query.GetValor(entrada.DocumentoAlterno.ToString())));
                    if (!string.IsNullOrEmpty(documentNumbers))
                        documentNumbers += ",";
                    documentNumbers += documentName;

                    solicitudagregado.Documento = documentName;
                    solicitudagregado.Entrada = solicitudentrada.Entrada;
                    Query querys = new Query(serial ? "descripcion" : "solicitud_items");

                    foreach (var repuestosusados in solicitudagregado.Repuestos.GroupBy(x => x.IdDocumento).Select(x => x.Key))
                    {
                        querys.Clean();
                        querys += "unoe";
                        string json = conector.QueryString(querys.GetSelect("id=" + Query.GetValor(repuestosusados)));
                        List<SolicitudUNOE> lista = null;
                        try
                        {
                            lista = JsonConvert.DeserializeObject<List<SolicitudUNOE>>(json);
                        }
                        catch { }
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
                }
                else
                {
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
        }

        query["error"] = errorMessage;
        // Agregamos errores para los que faltaron por inventario
        return documentNumbers;
    }
}