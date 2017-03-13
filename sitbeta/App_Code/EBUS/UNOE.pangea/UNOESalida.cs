using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using SDG.Componentes;
//using UNOET;
//using UNOER;
//using Newtonsoft.Json;

///// <summary>
///// Summary description for UNOESalida
///// </summary>
//public partial class ESB
//{
//    public static JsonSerializerSettings JSONFormating = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
//    public static string BodegaNoConforme = ConfigurationManager.AppSettings["UNOE:BodegaNoConforme"];
//    public static string BodegaNoConformeUbicacion= ConfigurationManager.AppSettings["UNOE:BodegaNoConformeUbicacion"];

//    public static WSConnectionUNOEESoapClient UNOEClient = new WSConnectionUNOEESoapClient();
//    public static OrganizationExample21SoapClient UNOERClient = new OrganizationExample21SoapClient();

//    public static string UNOESalida(Conector conector, string ods, string contenido, Query query) {

//        SolicitudUNOE repuestos = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);
//        // Tenemos que verificar las existencias, y tambie

//        Shared CAC = Shared.Get(repuestos.Almacen);
//        List<BodegaUNOE> bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4);
//        bool serial = repuestos.Repuestos.Count == 1 && !string.IsNullOrEmpty(repuestos.Repuestos[0].Serial);

//        List<Output_SA> resultados = new List<Output_SA>();
        
//        if (serial) {
//            string szSerial = repuestos.Repuestos[0].Serial;
//            Shared modelo = Shared.Get(repuestos.Repuestos[0].IdSolicitud);
//            List<ItemUNOE> modelosUNOE = JsonConvert.DeserializeObject<List<ItemUNOE>>(modelo.szParametro4);
//            repuestos.Repuestos.Clear();
//            foreach (ItemUNOE modelouno in modelosUNOE) {
//                repuestos.Repuestos.Add(new RepuestoUNOE(modelo.Id, modelouno.Id, szSerial));
//            }
//        }

//        foreach (BodegaUNOE bodega in bodegas.Where(x => x.TipoBodega ==BodegaUNOE.Tipo.Bodega && x.Repuestos!=serial)) {
//            // Verificamos existencias en la bodega
//            List<RepuestoUNOE> Repuestos = new List<RepuestoUNOE>();

//            foreach (var repuesto in repuestos.Repuestos.ToList()) {
//                OrganizationExample21_Inventario[] items = UNOERClient.lista_Item_Inventario(repuesto.IdUNOE, bodega.Id, "", "");
//                foreach (OrganizationExample21_Inventario item in items) {
//                    if (item.cant_disponible > 0) {
//                        if (serial) {
//                            if (item.seriales.ToList().Find(x => x.id_serial.Trim()==repuesto.Serial)==null) // no existe el serial
//                                continue;
//                            repuesto.Extension1= item.item_ext1.Trim();
//                            repuesto.Extension2 = item.item_ext2.Trim();
//                            repuestos.Repuestos.Clear();
//                        }
//                        Repuestos.Add(repuesto);
//                        repuestos.Repuestos.Remove(repuesto);
//                        break;
//                    }
//                }
//            }

//            EADocumento salida = new EADocumento();

//            salida.f350_id_tipo_docto = repuestos.Tipo== SolicitudUNOE.TipoSalida.Entrada ? "SAI" : repuestos.Tipo.ToString();// "SAI"; // siempre
//            salida.f350_ind_estado = 1;
//            salida.f350_ind_impresion = 0;

//            salida.F_CIA = 1; // existen dos compañias 1 todos y 2 interno
//            salida.f350_id_co = "002"; // cada CAC tiene un centro de operaciones
//            salida.f350_id_co_base = "002"; // el mismo centro de operacion anterior
//            salida.f350_fecha = DateTime.Now; // .AddMonths(-7);

//            salida.f350_id_tercero = "830119635"; // es obligatorio y se va a usar un generico
//            salida.f350_notas = ods;
//            salida.f450_id_bodega_entrada = bodega.Id; // cada CAC tiene una bodega, BS telefonos, BC repuestos compra, BR repuestos 
//            salida.f350_docto_alterno = ods;

//            List<EAMovimiento> movimiento = new List<EAMovimiento>();

//            if (Repuestos.Count == 0)
//                continue;

//            foreach (var repuesto in Repuestos)
//            {
//                EAMovimiento info = new EAMovimiento();

//                info.f470_id_motivo = "01"; // motivo del ingreso siempre es 01 "Salida a inventario"
//                info.f470_id_co_movto = "002"; // centro de operaciones siempre es igual a los dos anteriores
//                info.f470_id_ccosto_movto = 100103; // C.Costo..., siempre va en 100103
//                info.f470_costo_prom_uni = "0"; // el valor se enviaria en blanco y el servicio buscaria el costo promedio actual para llenar el campo
//                info.f470_id_proyecto = 0; // id proyecto 0 siempre
//                info.f470_cant_base = 1;
//                info.f470_notas = "";
//                info.f470_id_item = repuesto.IdUNOE;
//                info.f470_id_un_movto = "4050";
//                info.f470_id_item_ext1 = repuesto.Extension1;
//                info.f470_id_item_ext2 = repuesto.Extension2;

//                if (info.f470_id_item_ext1 == null)
//                    info.f470_id_item_ext1 = "";
//                if (info.f470_id_item_ext2 == null)
//                    info.f470_id_item_ext2 = "";

//                info.f470_id_lote = "";
//                info.f470_ubicacion = "B001"; // esta ubicacion seria una generica que vamos a usar o puede depender del CAV. esto lo consulta Tatiana

//                if (!string.IsNullOrEmpty(repuesto.Serial)) 
//                    info.seriales = new Serial[] { new Serial() { id_serial = repuesto.Serial } };

//                movimiento.Add(info);
//            }

//            salida.detalle = movimiento.ToArray();
//            Output_SA response = UNOEClient.salidasAlmacen(salida);
//            query["nResultado"] = response.estado;
//            if (response.estado == 0)
//            {
//                foreach (var repuesto in Repuestos)
//                {
//                    Query querys = new Query(serial ? "descripcion" : "solicitud_items");

//                    querys += "unoe";

//                    List<MovementUNOE> listado = Serializar.DesSerializeXML<List<MovementUNOE>>(conector.QueryString(querys.GetSelect("id=" + Query.GetValor(serial ? ods : repuesto.IdSolicitud))), false, false);
//                    MovementUNOE info = new MovementUNOE(response.mensaje, bodega.Id, response.resultado_sa.Where(x => x.id_item == repuesto.IdUNOE).ToList());
//                    if (serial && info.Trazabilidad.Count == 0) {
//                        Resultado_SA result= new Resultado_SA();
//                        result.serial = repuesto.Serial;
//                        result.id_item = repuesto.IdUNOE;
//                        result.ext1 = repuesto.Extension1;
//                        result.ext2 = repuesto.Extension2;
//                        info.Trazabilidad.Add(result);
//                    }
//                    listado.Add(info);

//                    querys["unoe"] = Serializar.SerializeXML(listado, false, false);

//                    if (conector.QueryMod(querys.GetUpdate("id=" + Query.GetValor(serial ? ods : repuesto.IdSolicitud))) == -1)
//                    {
//                        // no se puede mandar excepcion porque la transaccion ya esta
//                        // throw new Exception(conector.LastError);
//                    }
//                }
//            } else {
//                query["error"] = response.mensaje;
//            }
//            resultados.Add(response);
//        }
//        // Agregamos errores para los que faltaron por inventario
//        foreach (var repuesto in repuestos.Repuestos.ToList())
//        {
//            Output_SA output= new Output_SA();
//            output.estado = -2;
//            output.mensaje = JsonConvert.SerializeObject(repuesto, JSONFormating);
//            resultados.Add(output);
//            query["nResultado"] = "-2";
//        }
//        return resultados.Count==0 ? null : Serializar.SerializeXML(resultados, false, false, true);
//    }
//}