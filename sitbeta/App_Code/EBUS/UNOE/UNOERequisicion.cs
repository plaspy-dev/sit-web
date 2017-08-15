using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using SDG.Componentes;
using UNOE.GT;
using UNOEGT;

public partial class ESB
{
    //protected static Output _UNOERequisicion(string ods, string bodegaId, string solicitante, List<RepuestoUNOE> Repuestos, Query query)
    //{
    //    RQDocumento documento = new RQDocumento();

    //    documento.FECHA = DateTime.Now;
    //    documento.FECHA_ENTREGA = DateTime.Now;
    //    documento.F_CIA = 001;
    //    documento.ID_CO = "003";
    //    documento.ID_TIPO_DOCUMENTO = "REQ";
    //    documento.ID_TERCERO = ""; // debe ir el NIT de OrganizationExample21
    //    documento.ID_SOLICITANTE = solicitante; // "A001"; // es necesario crear un solicitante por bodega
    //    documento.IND_ESTADO = 1;
    //    documento.IND_IMPRESION = 0;
    //    documento.NUM_DIAS_ENTREGA = 1;
    //    documento.NOTAS = ods;

    //    List<RQMovimiento> listado = new List<RQMovimiento>();

    //    foreach (var repuesto in Repuestos)
    //    {
    //        RQMovimiento movimiento = new RQMovimiento();

    //        movimiento.ID_ITEM = Convert.ToInt32(repuesto.IdUNOE);
    //        movimiento.ID_BODEGA = bodegaId; // Almacen;
    //        movimiento.ID_MOTIVO = "01";
    //        movimiento.CANT_BASE = 1;
    //        movimiento.ID_CO_MOVTO = "003";
    //        movimiento.ID_CCOSTO_MOVTO = "100103";
    //        movimiento.ID_PROYECTO = "";
    //        movimiento.NOTAS = "";
    //        movimiento.ID_UN_MOVTO = "4050"; // unidad de negocio

    //        listado.Add(movimiento);
    //    }
    //    documento.detalle = listado.ToArray();

    //    Output response = UNOEClient.requisiciones(documento);
    //    query["nResultado"] = response.estado;
    //    if (response.estado == 0)
    //    {
    //        /*foreach (var repuesto in Repuestos)
    //        {
    //            Query querys = new Query("solicitud_items");

    //            querys += "unoe";

    //            List<MovementUNOE> listado = Serializar.DesSerializeXML<List<MovementUNOE>>(conector.QueryString(querys.GetSelect("id=" + Query.GetValor(repuesto.Key))), false, false);
    //            MovementUNOE info = new MovementUNOE(response.mensaje, bodega.Id, response.resultado_sa.Where(x => x.id_item == repuesto.Value).ToList());
    //            listado.Add(info);

    //            querys["unoe"] = Serializar.SerializeXML(listado, false, false);

    //            if (conector.QueryMod(querys.GetUpdate("id=" + Query.GetValor(repuesto.Key))) == -1)
    //            {
    //                // no se puede mandar excepcion porque la transaccion ya esta
    //                // throw new Exception(conector.LastError);
    //            }
    //        }*/
    //    }
    //    else
    //    {
    //        query["error"] = response.mensaje;
    //    }

    //    return response;
    //}

    public static wsGenerarPlanoSoapClient WSClientUNOEGT = new wsGenerarPlanoSoapClient();
    public const string DataPathGT = @"C:\inetpub\wwwroot\GTIntegration\Planos\";
    public static DateTime MinDateUNOE = new DateTime(2017, 03, 01);

    public static string UNOERequisicionGT(Conector conector, string ods, string contenido, Query query) {

        string dataPath = DataPathGT;

        MyDataSet info = new MyDataSet();

        info.Documentos = new MyDataSetDocumentos();
        info.Movimientos = new List<MyDataSetMovimientos>();


        SolicitudUNOE repuestos = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);
        string bodegapordefecto = "MC050";

        Shared CAC = Shared.Get(Shared.CAC_INTERNO);
        Shared CACSolicitante = Shared.Get(repuestos.AlmacenId);
        List<BodegaUNOE> bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4).Where(x => x.Requisicion == true && x.Repuestos).ToList();
        List<BodegaUNOE> bodegassolicitante = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4).Where(x=>x.Requisicion==true && x.Repuestos).ToList();
        BodegaUNOE solicitante = bodegassolicitante.Find(x => x.TipoBodega == BodegaUNOE.Tipo.Solicitante);
        string codigoSolicitante = solicitante==null || string.IsNullOrEmpty(solicitante.Id) ? "A001" : solicitante.Id;

        info.Documentos.CENTRO_OPERACIONES = "008"; // es el mismo de la bodega
        info.Documentos.CONSEC_DOCUMENTO = 1; // el consecutivo debe ser automatico
        info.Documentos.CODIGO_SOLICITANTE = codigoSolicitante; // cada CAC tendria un codigo de solicitante
        info.Documentos.FECHA_DOCUMENTO = SITVersion.IsDebug ? "20170222" : DateTime.Now.ToString("yyyyMMdd");
        info.Documentos.FECHA_ENTREGA = DateTime.Now.ToString("yyyyMMdd");
        // info.Documentos.CLASE_REQUISICION = CACSolicitante.Id==CAC.Id ? "74" : "75"; // 74=Requisiciones internas consumos,75=Requisiciones internas transferencias,76=Requisiciones internas transito
        info.Documentos.CLASE_REQUISICION = "75";
        info.Documentos.ESTADO_DOCTO = 1; // 0=En elaboración, 1=Aprobado/Contabilizado, 2=Anulado
        info.Documentos.NOTAS = ods;
        // info.Documentos.CONCEPTO = 602; // 601 entreada de inventario, 602 es salida y 607 tambien de transferencia
        info.Documentos.CONCEPTO = (ushort) (CACSolicitante.Id==CAC.Id ? 602 : 607); // 601 entreada de inventario, 602 es salida y 607 tambien de transferencia
        info.Documentos.BODEGA_ENTRADA_TRANSF = bodegassolicitante[0].Id; // la bodega de entrada debe ser el punto
        info.Documentos.BODEGA_SALIDA_TRANSF = bodegapordefecto;
        info.Documentos.DOCUMENTO_REF = "1";
        info.Documentos.IDREQUISICION = string.Format("{0:X}", (int)(DateTime.Now - MinDateUNOE).TotalSeconds);

        for(int i=0;i< repuestos.Repuestos.Count; i++)
        {
            RepuestoUNOE repuesto = repuestos.Repuestos[i];
            MyDataSetMovimientos Movimientos = new MyDataSetMovimientos();

            Movimientos.CENTRO_OPERACIONES = info.Documentos.CENTRO_OPERACIONES; // esta es la misma de la bodega, es el de la bodega de entrada
            Movimientos.CONSECUTIVO_DOCTO = info.Documentos.CONSEC_DOCUMENTO;
            Movimientos.NUMERO_REGISTRO = i+1;
            Movimientos.CODIGO_ITEM = Convert.ToInt32(repuesto.IdUNOE); // 181667 H0690, protector
            Movimientos.EXT1 = "001";
            Movimientos.EXT2 = "";
            Movimientos.BODEGA = bodegapordefecto; // es la bodega de salida que deberia ser la interno
                                          // Movimientos.CONCEPTO = 602; // concepto el mismo de arriba?
            Movimientos.CONCEPTO = info.Documentos.CONCEPTO; // concepto el mismo de arriba?
            Movimientos.MOTIVO = "01"; // siempre es 01
            Movimientos.UNIDAD_MEDIDA = "UND";
            Movimientos.CANTIDAD_BASE = 1;
            Movimientos.CANTIDAD_ADICIONAL = 0;
            Movimientos.FECHA_ENTREGA = DateTime.Now.ToString("yyyyMMdd"); // esto iria en blanco
            Movimientos.CENTRO_OPER_MOVTO = "008"; // es el mismo del centro de operaciones del movimiento
            Movimientos.CENTRO_COSTO_MOVTO = "100103";
            Movimientos.NOTAS_MOVTO = ods;
            Movimientos.DESCRIPCION = "";
            Movimientos.UNIDAD_NEGOCIO = 4050; // siempre es 4050

            info.Movimientos.Add(Movimientos);
        }

        // Al generar requisiciones del tipo 75 no se muestran los items que se agregan.
        // 
        string xml = info.GetDataSet().GetXml();

        string response = WSClientUNOEGT.ImportarRequisicionDS(2, "Requisiciones", 2, "OrganizationExample21", "gt", "gt", info.GetDataSet(), ref dataPath);
        int number = 0;
        if (int.TryParse(response, out number)) {
            query["nResultado"] = number;
        } else {
            // response
            query["error"] = response;
            query["nResultado"] = -1;
        }

        return response;
    }

    public static string UNOERequisicion(Conector conector, string ods, string contenido, Query query)
    {
        return null;
        /*SolicitudUNOE repuestos = JsonConvert.DeserializeObject<SolicitudUNOE>(contenido);

        Shared CAC = Shared.Get(Shared.CAC_INTERNO);
        Shared CACSolicitante = Shared.Get(repuestos.Almacen);
        List<BodegaUNOE> bodegas = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4);
        List<BodegaUNOE> bodegassolicitante = JsonConvert.DeserializeObject<List<BodegaUNOE>>(CAC.szParametro4);
        BodegaUNOE solicitante = bodegassolicitante.Find(x => x.TipoBodega == BodegaUNOE.Tipo.Solicitante);
        string codigoSolicitante = "A001";
        if (solicitante != null)
            codigoSolicitante = solicitante.Id;

        List<Output> resultados = new List<Output>();

        foreach (BodegaUNOE bodega in bodegas.Where(x => x.TipoBodega == BodegaUNOE.Tipo.Bodega && x.Repuestos))
        {
            List<RepuestoUNOE> Repuestos = new List<RepuestoUNOE>();

            foreach (var repuesto in repuestos.Repuestos.ToList())
            {
                OrganizationExample21_Inventario[] items = UNOERClient.lista_Item_Inventario(repuesto.IdUNOE, bodega.Id, "", "");
                foreach (OrganizationExample21_Inventario item in items)
                {
                    if (item.cant_disponible > 0)
                    {
                        Repuestos.Add(repuesto);
                        repuestos.Repuestos.Remove(repuesto);
                        break;
                    }
                }
            }

            if (Repuestos.Count == 0)
                continue;

            Output response = _UNOERequisicion(ods, bodega.Id, codigoSolicitante, Repuestos, query);
            resultados.Add(response);
        }

        // Agregamos errores para los que faltaron por inventario
        if (repuestos.Repuestos.Count > 0)
        {
            // Falta revisar por marca cual es la bodega donde se hacen requisiciones
            Output response = _UNOERequisicion(ods, bodegas[0].Id, codigoSolicitante, repuestos.Repuestos, query);
            resultados.Add(response);
        }
        return resultados.Count == 0 ? null : Serializar.SerializeXML(resultados, false, false, true);*/
    }
}