using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using SDG.Componentes;
//using UNOET;

///// <summary>
///// Summary description for UNOEEntrada
///// </summary>
//public partial class ESB
//{
//    public static string UNOEEntrada(Conector conector, string ods, string contenido, Query query)
//    {
//        SolicitudUNOE repuestos = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);
//        List<Output> responses = new List<Output>();
//        bool serial = repuestos.Repuestos.Count == 1 && !string.IsNullOrEmpty(repuestos.Repuestos[0].Serial);

//        foreach (var repuesto in repuestos.Repuestos) {

//            Query querys = new Query(serial ? "descripcion" : "solicitud_items");
//            querys += "unoe";
//            string unoestring = conector.QueryString(querys.GetSelect("id=" + Query.GetValor(serial ? ods : repuesto.IdSolicitud)));

//            if (string.IsNullOrEmpty(unoestring))
//                continue;
//            List <MovementUNOE> listado = Serializar.DesSerializeXML<List<MovementUNOE>>(unoestring, false, false);

//            MovementUNOE unoe= listado.Last(x => !string.IsNullOrEmpty(x.IdSalida) && (!serial || x.Trazabilidad.Find(y=>y.serial==repuesto.Serial)!=null));
//            Resultado_SA salida= unoe.Trazabilidad.FirstOrDefault();
//            if (salida == null)
//            {
//                salida = new Resultado_SA();
//                salida.ext1 = "001";
//                salida.lote = "";
//                salida.ext2 = "";
//                salida.serial = "";
//            }
//            if (serial) {
//                repuesto.IdUNOE = salida.id_item;
//                salida.lote = "";
//            }

//            EADocumento entrada = new EADocumento();

//            entrada.f350_id_tipo_docto = "EAI"; // siempre
//            entrada.f350_ind_estado = 1;
//            entrada.f350_ind_impresion = 0;

//            entrada.F_CIA = 1; // existen dos compañias 1 todos y 2 interno
//            entrada.f350_id_co = "002"; // cada CAC tiene un centro de operaciones
//            entrada.f350_id_co_base = "002"; // el mismo centro de operacion anterior
//            entrada.f350_fecha = DateTime.Now; // .AddMonths(-7); // septiembre 2015

//            entrada.f350_id_tercero = "";// "830119635"; // es obligatorio y se va a usar un generico
//            entrada.f350_notas = unoe.IdSalida;
//            entrada.f450_id_bodega_entrada = repuesto.IdSolicitud=="0" ? BodegaNoConforme : unoe.AlmacenUNOE; // cada CAC tiene una bodega, BS telefonos, BC repuestos compra, BR repuestos 
//            entrada.f350_docto_alterno = ods;

//            List<EAMovimiento> movimiento = new List<EAMovimiento>();

//            EAMovimiento info = new EAMovimiento();
//            // info.f470_id_motivo = idItem == idProductoSerializado ? "01" : "03"; // motivo del ingreso siempre es 03 "Entrada a inventario" o 01 si es serializado
//            info.f470_id_motivo = "03"; // motivo del ingreso siempre es 03 "Entrada a inventario" o 01 si es serializado
//            info.f470_id_co_movto = "002"; // centro de operaciones siempre es igual a los dos anteriores
//            info.f470_id_ccosto_movto = 100103; // C.Costo..., siempre va en 100103
//                                                // info.f470_costo_prom_uni = "1500"; // el valor se enviaria en blanco y el servicio buscaria el costo promedio actual para llenar el campo
//            info.f470_id_proyecto = 0; // id proyecto 0 siempre
//            info.f470_cant_base = 1;
//            info.f470_notas = "";
//            info.f470_id_item = repuesto.IdUNOE;
//            info.f470_id_un_movto = "4050";
//            info.f470_costo_prom_uni = salida.costo.ToString(CultureInfo.InvariantCulture); // "0"; // este es el costo del repuesto
//            info.f470_id_item_ext1 = salida.ext1;
//            info.f470_id_item_ext2 = salida.ext2;
//            info.f470_id_lote = salida.lote;
//            info.f470_ubicacion = repuesto.IdSolicitud == "0" ? BodegaNoConformeUbicacion : "B001"; // esta ubicacion seria una generica que vamos a usar o puede depender del CAV. esto lo consulta Tatiana

//            if (!string.IsNullOrEmpty(salida.serial))
//                info.seriales = new Serial[] { new Serial() { id_serial = salida.serial } };

//            movimiento.Add(info);

//            entrada.detalle = movimiento.ToArray();
//            Output response = UNOEClient.entradasAlmacen(entrada);

//            query["nResultado"] = response.estado;
//            if (response.estado == 0) {
//                listado.Add(new MovementUNOE(response.mensaje));

//                querys["unoe"] = Serializar.SerializeXML(listado, false, false);
//                if (conector.QueryMod(querys.GetUpdate("id=" + Query.GetValor(serial ? ods : repuesto.IdSolicitud))) == -1)
//                {
//                    // no se puede mandar excepcion porque la transaccion ya esta
//                    // throw new Exception(conector.LastError);
//                }
//            } else {
//                query["error"] = response.mensaje;
//            }
//            responses.Add(response);
//        }
//        return responses.Count==0 ? null : Serializar.SerializeXML(responses, false, false, true);
//    }
//}