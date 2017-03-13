using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using SDG.Componentes;
//using UNOER;
//using UNOET;

///// <summary>
///// Summary description for UNOERequisicion
///// </summary>
//public partial class ESB
//{
//    protected static Output _UNOERequisicion(string ods, string bodegaId, string solicitante, List<RepuestoUNOE> Repuestos, Query query) {

//        RQDocumento documento = new RQDocumento();

//        documento.FECHA = DateTime.Now;
//        documento.FECHA_ENTREGA = DateTime.Now;
//        documento.F_CIA = 001;
//        documento.ID_CO = "003";
//        documento.ID_TIPO_DOCUMENTO = "REQ";
//        documento.ID_TERCERO = ""; // debe ir el NIT de OrganizationExample21
//        documento.ID_SOLICITANTE = solicitante; // "A001"; // es necesario crear un solicitante por bodega
//        documento.IND_ESTADO = 1;
//        documento.IND_IMPRESION = 0;
//        documento.NUM_DIAS_ENTREGA = 1;
//        documento.NOTAS = ods;

//        List<RQMovimiento> listado = new List<RQMovimiento>();

//        foreach (var repuesto in Repuestos)
//        {
//            RQMovimiento movimiento = new RQMovimiento();

//            movimiento.ID_ITEM = Convert.ToInt32(repuesto.IdUNOE);
//            movimiento.ID_BODEGA = bodegaId; // Almacen;
//            movimiento.ID_MOTIVO = "01";
//            movimiento.CANT_BASE = 1;
//            movimiento.ID_CO_MOVTO = "003";
//            movimiento.ID_CCOSTO_MOVTO = "100103";
//            movimiento.ID_PROYECTO = "";
//            movimiento.NOTAS = "";
//            movimiento.ID_UN_MOVTO = "4050"; // unidad de negocio

//            listado.Add(movimiento);
//        }
//        documento.detalle = listado.ToArray();

//        Output response = UNOEClient.requisiciones(documento);
//        query["nResultado"] = response.estado;
//        if (response.estado == 0)
//        {
//            /*foreach (var repuesto in Repuestos)
//            {
//                Query querys = new Query("solicitud_items");

//                querys += "unoe";

//                List<MovementUNOE> listado = Serializar.DesSerializeXML<List<MovementUNOE>>(conector.QueryString(querys.GetSelect("id=" + Query.GetValor(repuesto.Key))), false, false);
//                MovementUNOE info = new MovementUNOE(response.mensaje, bodega.Id, response.resultado_sa.Where(x => x.id_item == repuesto.Value).ToList());
//                listado.Add(info);

//                querys["unoe"] = Serializar.SerializeXML(listado, false, false);

//                if (conector.QueryMod(querys.GetUpdate("id=" + Query.GetValor(repuesto.Key))) == -1)
//                {
//                    // no se puede mandar excepcion porque la transaccion ya esta
//                    // throw new Exception(conector.LastError);
//                }
//            }*/
//        }
//        else
//        {
//            query["error"] = response.mensaje;
//        }

//        return response;
//    }

//    public static string UNOERequisicion(Conector conector, string ods, string contenido, Query query)
//    {
//        SolicitudUNOE repuestos = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);

//        Shared CAC = Shared.Get(Shared.CAC_INTERNO);
//        Shared CACSolicitante = Shared.Get(repuestos.Almacen);
//        List<BodegaUNOE> bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4);
//        List<BodegaUNOE> bodegassolicitante = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4);
//        BodegaUNOE solicitante= bodegassolicitante.Find(x => x.TipoBodega == BodegaUNOE.Tipo.Solicitante);
//        string codigoSolicitante = "A001";
//        if (solicitante != null)
//            codigoSolicitante = solicitante.Id;

//        List<Output> resultados = new List<Output>();

//        foreach (BodegaUNOE bodega in bodegas.Where(x => x.TipoBodega == BodegaUNOE.Tipo.Bodega && x.Repuestos))
//        {
//            List<RepuestoUNOE> Repuestos = new List<RepuestoUNOE>();

//            foreach (var repuesto in repuestos.Repuestos.ToList())
//            {
//                OrganizationExample21_Inventario[] items = UNOERClient.lista_Item_Inventario(repuesto.IdUNOE, bodega.Id, "", "");
//                foreach (OrganizationExample21_Inventario item in items)
//                {
//                    if (item.cant_disponible > 0)
//                    {
//                        Repuestos.Add(repuesto);
//                        repuestos.Repuestos.Remove(repuesto);
//                        break;
//                    }
//                }
//            }

//            if (Repuestos.Count == 0)
//                continue;

//            Output response= _UNOERequisicion(ods, bodega.Id, codigoSolicitante, Repuestos, query);
//            resultados.Add(response);
//        }

//        // Agregamos errores para los que faltaron por inventario
//        if (repuestos.Repuestos.Count>0) {
//            // Falta revisar por marca cual es la bodega donde se hacen requisiciones
//            Output response = _UNOERequisicion(ods, bodegas[0].Id, codigoSolicitante, repuestos.Repuestos, query);
//            resultados.Add(response);
//        }
//        return resultados.Count == 0 ? null : Serializar.SerializeXML(resultados, false, false, true);
//    }
//}