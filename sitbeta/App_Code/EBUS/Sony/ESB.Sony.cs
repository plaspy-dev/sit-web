using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using SIT.EBUS.Sony;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;

public partial class ESB
{
    /*
     * 
     * Note: You have started to develop a Create Return RECEIVED. The CR RECEIVED will be used only for the devices that you have received to the Repair Centre as a surprise. 
        CR INITIAL will be used to the devices that have received to the 80 CAVs from the customers. When you are creating the CR INITIAL, please do not include the <cac:ProcessSite></cac:ProcessSite> section. 

     */
    public static string _SonyCreate(Conector conector, string ods, string processLevel, string consecutivo) {

        MySqlDataReader reader;
        CreateReturn createreturn = new CreateReturn();
        createreturn.ReturnOrdersBySite = new ReturnOrdersBySite[1];
        createreturn.ReturnOrdersBySite[0] = new ReturnOrdersBySite();
        createreturn.ReturnOrdersBySite[0].ReturnOrders = new ReturnOrdersBySiteReturnOrder[1];
        createreturn.ReturnOrdersBySite[0].ReturnOrders[0] = new ReturnOrdersBySiteReturnOrder();
        createreturn.ReturnOrdersBySite[0].OrderCreationSite = new ReturnOrdersBySiteOrderCreationSite();
        ReturnOrdersBySiteReturnOrder info= createreturn.ReturnOrdersBySite[0].ReturnOrders[0];
        info.ReturnedProduct = new ReturnOrdersBySiteReturnOrderReturnedProduct();
        info.ReturnedProduct.Product = new ReturnOrdersBySiteReturnOrderReturnedProductProduct();

        // no para el nivel initial
        /*
        info.ProcessLevel = "RECEIVED";
        info.ProcessSite = new ReturnOrdersBySiteReturnOrderProcessSite();
        info.ProcessSite.PartyClass = "SERVICECENTER";
        info.ProcessSite.ID = "AMCO4002";*/

        ReturnOrdersBySiteReturnOrderReturnedProductProduct product = info.ReturnedProduct.Product;
        product.Item = new ReturnOrdersBySiteReturnOrderReturnedProductProductItem();

        createreturn.ReturnOrdersBySite[0].CustomerID = "SOMC";
        info.OrderType = "REPAIR";
        info.ProcessLevel = processLevel;
        if (processLevel == "RECEIVED") {
            info.ProcessSite = new ReturnOrdersBySiteReturnOrderProcessSite();
            info.ProcessSite.PartyClass = "SERVICECENTER";
            info.ProcessSite.ID = "AMCO4002";
        }

        product.Category = "MOBILEPHONE";
        product.ProductClass = "HANDSET";
        product.Manufacturer = "SOMC";
        product.Serialized = "YES";
        info.ReturnedProduct.PopAttached = "NO";

        /* Table 2 - Party Classes
         * CONSUMER	Consumer of the product
POINTOFSALE	Where the product was sold, also known as retailer, market unit.
SERVICECENTER	Service Center (Can be a repair center or an assessment center).
HUB	Intermediate Hub
SERVICEPROVIDER	A service provider can for instance be a network carrier for a mobile phone.
TRANSPORTPROVIDER	Transport provider / forwarder / carrier.
RECYCLINGCENTER	Recycling center / recycling partner.
         */
        createreturn.ReturnOrdersBySite[0].OrderCreationSite.PartyClass = "POINTOFSALE";
        createreturn.ReturnOrdersBySite[0].OrderCreationSite.ID = "COOP01";
        

        /* Code according to master data, indicating the ownership of the product. */
        product.OwnershipCode = "2139"; // ???

        info.ClientOrderReference = ods;
        if (!string.IsNullOrEmpty(consecutivo))
            info.ClientOrderReference += "-" + consecutivo;

        Query query = new Query("ods");
        int condiciondeingreso = 0;

        query += "datos";
        reader = conector.Query(query.GetSelect("numero=" + ods));
        if (reader != null && reader.Read())
        {
            condiciondeingreso= Convert.ToInt32(reader["datos"]);
        }
        else
        {
            throw new Exception("ODS " + ods + " eliminada");
        }


        /*query = new Query("clienteods");

        query += "documento";

        reader = conector.Query(query.GetSelect("ods=" + ods));
        if (reader != null && reader.Read())
        {
            info.ClientOrderReference= reader["documento"].ToString();
        }*/

        query = new Query("fechas");

        query += "ingreso";
        

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {

            info.OrderCreateDate = (DateTime)reader["ingreso"];
        }

        query = new Query("telefono");

        query += "esn";
        query += "modelo";
        query += "compra";
        query += "color";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            product.Item.ProductID = Shared.ExtractIMEI(reader["esn"].ToString());
            Shared modelo = Shared.Get(reader["modelo"].ToString());
            Shared color = Shared.Get(reader["color"].ToString());
            product.Code= string.IsNullOrEmpty(color.szParametro1) ? modelo.szParametro2 : color.szParametro1.Split(';')[0];
            if (!string.IsNullOrEmpty(product.Code))
                product.Code = product.Code.Trim();
            try
            {
                info.ReturnedProduct.PopDate = (DateTime)reader["compra"];
                info.ReturnedProduct.PopAttached = "YES";
                info.ReturnedProduct.PopSupplier = "Claro"; // Not Mandatory, POP Supplier is the Supplier/vendor of the proof of purchase.
            } catch {
                return null; // solo dentro de garantia
            }
            if (info.ReturnedProduct.PopDate == null)
                return null; // solo dentro de garantia
        }

        query = new Query("empleados");

        query += "sucursal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            Shared sucursal = Shared.Get(reader["sucursal"].ToString());
            /*
             * ID of the site processing the return, used to identify the processing party of the return.	
             * The site ID should exist in the eBuilder After Sales Accelerator solution.
             */
        }

        query = new Query("descripcion");

        query += "problema";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read()) {
            int problema = Convert.ToInt32(reader["problema"]);
            List<ReturnOrdersBySiteReturnOrderReturnedProductSymptom> list = new List<ReturnOrdersBySiteReturnOrderReturnedProductSymptom>();
            foreach (Shared problem in Shared.Get(Shared.Tipos.Problemas))
            {
                if ((problema & problem.parametro1.Value) == problem.parametro1.Value)
                {
                    ReturnOrdersBySiteReturnOrderReturnedProductSymptom symptoms = new ReturnOrdersBySiteReturnOrderReturnedProductSymptom();

                    symptoms.ClaimType = SonyUtils.GetClaimType(condiciondeingreso, null);
                    symptoms.Category = problem.szParametro2.Substring(0, 2);
                    symptoms.Code= problem.szParametro2.Trim();
                    symptoms.Description = problem.Nombre;

                    list.Add(symptoms);
                }
                info.ReturnedProduct.Symptoms = list.Count==0 ? null : list.ToArray();
            }
        }

        return SonyUtils.SerializeXML(createreturn);
    }

    public static string SonyCreate(Conector conector, string ods, string nuevoEstado, Query query, string processLevel)
    {
        string contenido = "";
        if (!string.IsNullOrEmpty(nuevoEstado) && nuevoEstado.StartsWith("<"))
        {
            contenido = nuevoEstado;
            CreateReturn info = SonyUtils.DesSerializeXML<CreateReturn>(nuevoEstado);
        } else {
            if (nuevoEstado == "0")
                nuevoEstado = "";
            contenido = _SonyCreate(conector, ods, processLevel, nuevoEstado);
            if (string.IsNullOrEmpty(contenido)) 
                return null;
            query["contenido"] = contenido;
        }

        string response = SonyUtils.MakeRequest(contenido, SonyUtils.Operations.createreturn);
        string errorMsg = "";
        if (!string.IsNullOrEmpty(response))
        {
            CreateReturnResponse respuesta = SonyUtils.DesSerializeXML<CreateReturnResponse>(response);
            int result = -1;
            if (respuesta.OrderResponseBySite != null)
            {
                foreach (var responseSite in respuesta.OrderResponseBySite)
                {
                    foreach (var order in responseSite.OrderResponse)
                    {
                        if (order.ResponseCode == "SUCCESS" || order.ResponseCode == "SUCCESSFUL")
                        {
                            if (result == -1)
                                result = 0;
                        }
                        else
                        {
                            if (result == -1)
                                result = 1;
                            else result++;
                            if (!string.IsNullOrEmpty(errorMsg))
                                errorMsg += ", ";
                            errorMsg += string.Format("{0} {1}", order.ResponseCode, order.ResponseDescription);
                        }
                    }
                }
            }
            if (respuesta.TechnicalResponse != null) {
                if (respuesta.TechnicalResponse.MessageState == "FAILED") {
                    query["error"] = string.Format("{0} {1}", respuesta.TechnicalResponse.MessageResponseCode, respuesta.TechnicalResponse.MessageResponseDescription);
                }
            }
            query["nResultado"] = result;
            if (result == 0)
            {
                Query queryods = new Query("ods");
                queryods["sonyOrder"] = respuesta.OrderResponseBySite[0].OrderResponse[0].OrderReference;
                if (conector.QueryMod(queryods.GetUpdate("numero={0}", ods)) == -1)
                {
                    // hace algo con el error
                }
            }
            else
            {
                query["error"] = errorMsg;
            }
        }
        return response;
    }

    public static string _SonyUpdate(Conector conector, string ods, string eventCode, string consecutivo)
    {

        MySqlDataReader reader;
        UpdateEvent updateEvent = new UpdateEvent();

        updateEvent.EventBySource = new EventBySource();
        updateEvent.EventBySource.EventPerformedBy = new EventBySourceEventPerformedBy();
                
        updateEvent.EventBySource.EventPerformedBy.PartyClass = "SERVICECENTER";
        updateEvent.EventBySource.EventPerformedBy.ID = "AMCO4002";

        updateEvent.EventBySource.Events = new EventBySourceEvent[1];
        updateEvent.EventBySource.Events[0] = new EventBySourceEvent();

        EventBySourceEvent Event=updateEvent.EventBySource.Events[0];

        Event.ClientOrderReference = ods;
        if (!string.IsNullOrEmpty(consecutivo))
            Event.ClientOrderReference += "-" + consecutivo;

        Event.EventType = "ORDER";
        Event.EventCode = eventCode;
        Event.EventDate = DateTime.Now;

        Query query = new Query("telefono");

        query += "esn";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            Event.ProductID= Shared.ExtractIMEI(reader["esn"].ToString());
        } else {
            throw new Exception("ODS " + ods + " eliminada");
        }

        query = new Query("ods");
        query += "sonyOrder";

        reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(ods)));
        if (reader != null && reader.Read()) {
            Event.OrderReference = reader["sonyOrder"].ToString();
        }

        return SonyUtils.SerializeXML(updateEvent);
    }

    public static string SonyUpdate(Conector conector, string ods, string nuevoEstado, Query query)
    {
        string contenido = "";
        if (!string.IsNullOrEmpty(nuevoEstado) && nuevoEstado.StartsWith("<"))
        {
            contenido = nuevoEstado;
            UpdateEvent info = SonyUtils.DesSerializeXML<UpdateEvent>(nuevoEstado);
        }
        else
        {
            if (nuevoEstado == "0")
                nuevoEstado = "";
            contenido = _SonyUpdate(conector, ods, "RECEIVED", nuevoEstado);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
        }

        string response = SonyUtils.MakeRequest(contenido, SonyUtils.Operations.updateevent);
        string errorMsg = "";
        if (!string.IsNullOrEmpty(response))
        {
            UpdateEventResponse respuesta = SonyUtils.DesSerializeXML<UpdateEventResponse>(response);
            int result = -1;
            if (respuesta.EventResponseByPerformer != null && respuesta.EventResponseByPerformer!=null && respuesta.EventResponseByPerformer.EventResponse!=null) {
                foreach (var order in respuesta.EventResponseByPerformer.EventResponse)
                {
                    if (order.ResponseCode == "SUCCESS" || order.ResponseCode== "SUCCESSFUL")
                    {
                        if (result == -1)
                            result = 0;
                    } else {
                        if (result == -1)
                            result = 1;
                        else result++;
                        if (!string.IsNullOrEmpty(errorMsg))
                            errorMsg += ", ";
                        errorMsg += string.Format("{0} {1}", order.ResponseCode, order.ResponseDescription);
                    }
                }
            }
            if (respuesta.TechnicalResponse != null)
            {
                if (respuesta.TechnicalResponse.MessageState == "FAILED")
                {
                    query["error"] = string.Format("{0} {1}", respuesta.TechnicalResponse.MessageResponseCode, respuesta.TechnicalResponse.MessageResponseDescription);
                }
            }
            query["nResultado"] = result;
            if (result == 0)
            {
                /*Query queryods = new Query("ods");
                queryods["sonyOrder"] = respuesta.OrderResponseBySite[0].OrderResponse[0].OrderReference;
                if (conector.QueryMod(queryods.GetUpdate("numero={0}", ods)) == -1)
                {
                    // hace algo con el error
                }*/
            }
            else
            {
                query["error"] = errorMsg;
            }
        }
        return response;
    }

    public static string _SonyRepair(Conector conector, string ods, string consecutivo)
    {
        string newIMEI = null;
        string codigoreparacion = null;
        bool facturado = false;

        Query query = new Query("ods");
        MySqlDataReader reader;

        ProcessReturn processreturn = new ProcessReturn();
        processreturn.ProcessOrdersBySite.ProcessSite = new ProcessOrdersBySiteProcessSite();

        ProcessOrdersBySite info= processreturn.ProcessOrdersBySite;
        info.ProcessOrders = new ProcessOrdersBySiteProcessOrders();
        info.ProcessOrders.ProcessOrder = new ProcessOrdersBySiteProcessOrdersProcessOrder();

        ProcessOrdersBySiteProcessOrdersProcessOrder process = info.ProcessOrders.ProcessOrder;

        process.ProcessedProduct = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProduct();
        process.ProcessedProduct.Product = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProduct();

        ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProduct product = process.ProcessedProduct.Product;
        product.Item = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProductItem();

        process.ProcessedProduct.Faults = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaults();
        process.ProcessedProduct.Faults.Fault = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFault();

        process.ProcessedProduct.ConfirmedSymptom = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductConfirmedSymptom();
        ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductConfirmedSymptom Symptom = process.ProcessedProduct.ConfirmedSymptom;
        process.ProcessedProduct.Faults.Fault.ProductFault = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultProductFault();
        List<ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart> parts = new List<ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart>();
        List<ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService> services = new List<ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService>();
        ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultProductFault fault = process.ProcessedProduct.Faults.Fault.ProductFault;

        product.Category = "MOBILEPHONE";
        product.ProductClass = "HANDSET";
        product.Manufacturer = "SOMC";
        product.Serialized = "YES";
        product.ItemCondition = "FAULTY";
        product.OwnershipCode = "2139"; // TODO: Request the table codes for OwnershipCode 

        info.ProcessSite.PartyClass = "SERVICECENTER";
        info.ProcessSite.ID = "AMCO4002";

        /*query = new Query("empleados");

        query += "sucursal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
        }*/

        int condiciondeingreso = 0;

        query = new Query("ods");

        query += "observacionFinal";
        query += "sonyOrder";
        query += "datos";

        reader = conector.Query(query.GetSelect("numero=" + ods));
        if (reader != null && reader.Read())
        {
            process.OrderReference = reader["sonyOrder"].ToString();
            process.Remarks = reader["observacionFinal"].ToString();
            if (process.Remarks.Length > 255)
                process.Remarks = process.Remarks.Substring(0, 255);
            condiciondeingreso = Convert.ToInt32(reader["datos"]);
        } else {
            throw new Exception("ODS " + ods + " eliminada");
        }

        process.ClientOrderReference = ods;
        if (!string.IsNullOrEmpty(consecutivo)) 
            process.ClientOrderReference += "-" + consecutivo;
        
        /*query = new Query("clienteods");

        query += "documento";

        reader = conector.Query(query.GetSelect("ods=" + ods));
        if (reader != null && reader.Read())
        {
            process.ClientOrderReference = reader["documento"].ToString();
        }*/

        query = new Query("fechas");

        query += "ingreso";
        query += "elaboracion";
        query += "reparacion";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            process.ProcessDate = (DateTime)(reader[reader["reparacion"] == DBNull.Value ? "elaboracion" : "reparacion"]);
            if (process.ProcessDate.Hour == 0 && process.ProcessDate.Minute == 0) {
                DateTime ingreso = (DateTime)reader["ingreso"];
                process.ProcessDate= process.ProcessDate.Add(ingreso.TimeOfDay).AddMinutes(1);
                if (process.ProcessDate > DateTime.Now)
                    process.ProcessDate = DateTime.Now.AddSeconds(-5);
            }
        }

        string pendientes=null;
        Shared color = null;
        query = new Query("telefono");

        query += "esn";
        query += "modelo";
        query += "color";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            product.Item.ProductID = Shared.ExtractIMEI(reader["esn"].ToString());
            Shared modelo = Shared.Get(reader["modelo"].ToString());
            color = Shared.Get(reader["color"].ToString());
            product.Code = string.IsNullOrEmpty(color.szParametro1) ? modelo.szParametro2 : color.szParametro1.Split(';')[0];
            if (!string.IsNullOrEmpty(product.Code))
                product.Code = product.Code.Trim();
        }

        query = new Query("descripcion");

        query += "PropiedadesEx";
        query += "estado";
        query += "problema";
        query += "parametroefinal";
        query += "nuevo_modelo";
        query += "pendiente";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            /*
             * Table 1 – Relationship		
                This table shows the relationship between the process stage, process outcome and process outcome reason.		
                ProcessStage 	ProcessOutcome	ProcessOutcomeReason
                ASSESS	APPROVE	
	                    REJECT	
                PREPROCESS	PRE_PROCESS	
                REPAIR	REPAIR	
	                    NOT_REPAIRED	BER // Irreparable
		                                NFF // No se encontro falla
		                                CQR // rechazo de la cotizacion
		                                OTHER
	                    GENERATE_QUOTE	
	                    WAIT_FOR_PARTS	
	                    WAIT_FOR_SWAP	
	                    BUILD_TO_STOCKS	
	                    DISMANTLE	
	                    WAIT_FOR_TOOLS	
	                    WAIT_FOR_CAPACITY	
	                    ONHOLD	
                REPLACE	SWAP
             */
            /*Table 2 – ProcessStage
             * Value	Description	Example
                ASSESS	Assess is used for DOA and ELF to validate if they are valid claims.	DOA is assessed as approved since the sales kit is complete. 
                PREPROCESS	First screening of the product when received at the service center.	Order is escalated, returned to origin, put on hold or confirmed for repair. These values are defined as actions.
                REPAIR	A repair process has been performed on the order, can result in a repaired or unrepaired outcome.	A product has successfully been repaired.
                REPLACE	Used when the product has been swapped or replaced.	A product has been swapped 
             */
            Shared estado = Shared.Get(reader["PropiedadesEx"]==DBNull.Value ? reader["estado"].ToString() : reader["PropiedadesEx"].ToString().Split('?')[0]);
            string[] estadosony = estado.szParametro3.Split(';');
            newIMEI = Shared.ExtractIMEI(reader["PropiedadesEx"].ToString());
            if (estado.nReservado == (int)Shared.Tipos.EstadoIntermedio) {
                pendientes= reader["pendiente"].ToString();
            }
            process.ProcessStage = string.IsNullOrEmpty(newIMEI) ? "REPAIR" : "REPLACE";
            /* Table 3 – ProcessOutcome
             * Value	Description	
                APPROVE	Assessment was approved. 	
                REJECT	Assessment was rejected.	
                PRE_PROCESS	Indicate that the order has been preprocessed.	
                REPAIR	Order/product was repaired.	
                NOT_REPAIRED	Order/product wasn’t repaired.	
                GENERATE_QUOTE	Quoted state is used for out of warranty products when they have been quoted and are waiting for an approval.	
                WAIT_FOR_PARTS	Waiting for parts.	
                WAIT_FOR_SWAP	Waiting for swap.	
                SWAP	Product has been replaced/swapped by other product.	
                BUILD_TO_STOCKS	Unit has been repaired and put to stock.	
                DISMANTLE	Unit has been dissassembled into parts and put into stock.	
             */
            process.ProcessOutcome = estadosony[0];
            /*
             * Table 4 – ProcessOutcomeReason		
                The ProcessOutcomeReason element is used to define the reason of the ProcessOutcome.		
                Value	Description	
                BER	Beyond Economical Repair.	
                NFF	No Faults Found.	
                CQR	Customer Quotation Rejected.	
                OTHER	Other.	
             */
            process.ProcessOutcomeReason = estadosony.Length>1 ? estadosony[1] : "";

            /*int problema = Convert.ToInt32(reader["problema"]);

            foreach (Shared problem in Shared.Get(Shared.Tipos.Problemas))
            {
                if ((problema & problem.parametro1.Value) == problem.parametro1.Value)
                {
                    ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductConfirmedSymptom Symptom = process.ProcessedProduct.ConfirmedSymptom;

                    Symptom.Category = problem.szParametro2.Substring(0, 2);
                    Symptom.Code = problem.szParametro2;
                    Symptom.Description = problem.Nombre;
                    Symptom.ClaimType = SonyUtils.GetClaimType(condiciondeingreso);

                    // Symptom.ExistenceCode = "INTERMITTENT"; // OPTIONAL
                    break;
                }
            }*/

            if (HuaweiUtils.EstadosFinalesFacturado.Contains(estado.Id))
            {
                facturado = true;
                process.Remarks = "Penalized";

                process.ProcessStage = "REPAIR";
                process.ProcessOutcome = "NOT_REPAIRED";
                process.ProcessOutcomeReason = "OTHER";

                codigoreparacion = "34";
            } else if (!string.IsNullOrEmpty(newIMEI)) {
                Shared modelo = Shared.Get(reader["nuevo_modelo"].ToString());

                using (CConectorMS conectorms = new CConectorMS())
                {
                    RepuestoUNOE telefono= UnoE.GetSerialInfo(conectorms, newIMEI);
                    if(telefono==null)
                        throw new Exception("Nuevo IMEI no encontrado: " + newIMEI);
                    if (telefono.Extension2 == "003") { // Board
                        // Agregamos el repuesto
                        process.ProcessStage = "REPAIR";
                        process.ProcessOutcome = "REPAIR";

                        codigoreparacion = "36";
                        ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart part = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart();
                        part.Part = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPart();
                        part.Part.Category = "MOBILEPHONE";
                        part.Part.ProductClass = "MAINBOARD";
                        part.Part.Manufacturer = "SOMC";
                        part.Part.Serialized = "YES";
                        part.Part.ItemCondition = "NEWORREFURBISHED";
                        part.Part.Code = string.IsNullOrEmpty(modelo.szParametro2) ? modelo.szParametro2 : modelo.szParametro2.Split(';')[0];
                        part.Part.Item = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPartItem();
                        part.Part.Item.ProductID = newIMEI;
                        if (!string.IsNullOrEmpty(part.Part.Code))
                            part.Part.Code = part.Part.Code.Trim();

                        part.PartQty = 1;
                        parts.Add(part);
                    } else { // es un telefono
                             /*
                      * SHORTAGE_TOOLS
                         SHORTAGE_PART 
                         SHORTAGE_SWAP 
                         CAPACITY 
                         REPAIR_PROCESS 
                         MANUFACT_REQ
                         LIQUID_DAMAGE 
                      */
                        codigoreparacion = "11";
                        Shared parametro = Shared.Get(reader["parametroefinal"].ToString());
                        process.ProcessedProduct.SwapReasonCode = parametro.szReservado;
                        process.ProcessedProduct.ReplacementProduct = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProduct();
                        process.ProcessedProduct.ReplacementProduct.Product = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProduct();
                        ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProduct swap = process.ProcessedProduct.ReplacementProduct.Product;
                        swap.Category = "MOBILEPHONE";
                        swap.ProductClass = telefono.Extension2=="001" ? "HANDSET" : "HANDSET"; // search in UNOE database
                        swap.Manufacturer = "SOMC";
                        swap.Serialized = "YES";

                        swap.Code = string.IsNullOrEmpty(modelo.szParametro2) ? modelo.szParametro2 : modelo.szParametro2.Split(';')[0];
                        if (!string.IsNullOrEmpty(swap.Code))
                            swap.Code = swap.Code.Trim();
                        swap.Item = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProductItem();
                        swap.Item.ProductID = newIMEI;
                        /*  NEW
                            REFURBISHED
                            REPAIRED
                            FAULTY
                            NEWORREFURBISHED
                         */
                        swap.ItemCondition = "NEWORREFURBISHED";
                    }
                }
            }
        }

        query = new Query("partes");

        query += "partes.numeroparte";
        query += "partes.csintoma";
        query += "partes.creparacion";

        reader = conector.Query(query.GetSelect("partes.ods=" + ods + " ORDER BY items.valor DESC,SUBSTRING_INDEX(creparacion.descripcion,'?',-1) DESC",
            "LEFT JOIN shared AS creparacion ON (creparacion.id=partes.creparacion)"
            + " LEFT JOIN items ON (items.id=partes.numeroparte)"
            ));
        if (reader != null)
        {
            while (reader.Read())
            {
                Shared creparacion = Shared.Get(reader["creparacion"].ToString());
                Repuesto repuesto = Repuesto.Get(reader["numeroparte"].ToString());
                Shared sintoma = Shared.Get(reader["csintoma"].ToString());

                if (string.IsNullOrEmpty(Symptom.Code) && !string.IsNullOrEmpty(sintoma.Nombre)) {
                    Symptom.Category = sintoma.Nombre.Substring(0, 2);
                    Symptom.Code = sintoma.Nombre.Trim();
                    Symptom.Description = sintoma.Descripcion;
                    Symptom.ClaimType = SonyUtils.GetClaimType(condiciondeingreso, process.ProcessOutcome);
                }

                // OrganizationExample21 does not implement product fault
                if (string.IsNullOrEmpty(fault.Category) && !string.IsNullOrEmpty(creparacion.szParametro3))
                {
                    Match match = SonyUtils.RegexFault.Match(creparacion.szParametro3);
                    if (match.Success) {
                        fault.Category = match.Groups[1].Value; // TODO: the ProductFault categories
                        fault.Code = match.Groups[2].Value.Trim(); // TODO: the ProductFault codes
                        fault.Description = creparacion.Descripcion;
                        fault.ClaimType = SonyUtils.GetClaimType(condiciondeingreso, process.ProcessOutcome);
                    }
                    /*fault.Category = "HW"; // TODO: the ProductFault categories
                    fault.Code = "11"; // TODO: the ProductFault codes
                    fault.Description = "Hardware 11";
                    fault.ClaimType = SonyUtils.GetClaimType(condiciondeingreso);*/
                    /*fault.Category = "SW"; // TODO: the ProductFault categories
                    fault.Code = "20"; // TODO: the ProductFault codes
                    fault.Description = "Descripcion";
                    fault.ClaimType = SonyUtils.GetClaimType(condiciondeingreso);*/
                }

                if (facturado) {
                    ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService Service = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService();
                    Service.Code = codigoreparacion; // TODO: Request services codes
                    if (!string.IsNullOrEmpty(Service.Code))
                        Service.Code = Service.Code.Trim();
                    Service.Description = "Penalized"; // Free texto description
                    services.Add(Service);
                    break;
                }

                if (!string.IsNullOrEmpty(creparacion.Nombre))
                {
                    if (creparacion.Nombre.StartsWith("OOW"))
                    { // sobreescribimos el estado final
                        process.ProcessOutcome = "NOT_REPAIRED";
                        process.ProcessOutcomeReason = "OTHER"; // user abuse
                        fault.ClaimType = "NON-WARRANTY";
                        services.Clear(); // limpiamos la reparacion y el servicio
                        parts.Clear();
                        break;
                    }
                    ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService Service = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService();
                    if ((creparacion.Nombre == "11" || creparacion.Nombre == "36") && !string.IsNullOrEmpty(codigoreparacion)) {
                        creparacion= Shared.Get(Shared.Tipos.CodigosReparacion).Find(x=> x.parametro1!=null && x.parametro1.ToString()==SonyUtils.SonyId && x.Nombre==codigoreparacion) ?? creparacion;
                    }
                    Service.Code = creparacion.Extra; // TODO: Request services codes
                    if (!string.IsNullOrEmpty(Service.Code))
                        Service.Code = Service.Code.Trim();
                    Service.Description = creparacion.Descripcion; // Free texto description
                    services.Add(Service);
                }


                if (!string.IsNullOrEmpty(repuesto.Id) && !repuesto.Nombre.StartsWith("E0"))
                {
                    ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart part = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart();
                    part.Part = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPart();
                    part.Part.Category = "MOBILEPHONE";
                    part.Part.ProductClass = "PARTS";
                    part.Part.Manufacturer = "SOMC";
                    part.Part.Serialized = "NO";
                    part.Part.ItemCondition = "NEW";
                    part.Part.Code = repuesto.Codigo.Trim();

                    part.PartQty = 1;
                    parts.Add(part);
                }
            }
        }


        // esto es para telefonos pendientes
        if (!string.IsNullOrEmpty(pendientes)) {

            parts.Clear();

            fault.Category = "OTHER"; // TODO: the ProductFault categories
            fault.Code = "119"; // TODO: the ProductFault codes
            fault.Description = "Equipo en proceso de reparación, pendiente asignación";
            fault.ClaimType = SonyUtils.GetClaimType(condiciondeingreso, process.ProcessOutcome);

            foreach (string nombreRepuesto in pendientes.Split(new char[] { ',', ';'}, StringSplitOptions.RemoveEmptyEntries)) {

                if (nombreRepuesto.StartsWith("E9"))
                    continue;

                Repuesto repuesto= Repuesto.GetNombre(nombreRepuesto);

                if (!string.IsNullOrEmpty(repuesto.Nombre) && !repuesto.Nombre.StartsWith("E0"))
                {
                    ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart part = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart();
                    part.Part = new ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPart();
                    part.Part.Category = "MOBILEPHONE";
                    part.Part.ProductClass = "PARTS";
                    part.Part.Manufacturer = "SOMC";
                    part.Part.Serialized = "NO";
                    part.Part.Code = repuesto.Codigo.Trim();

                    part.PartQty = 1;
                    parts.Add(part);
                }
            }

            if(parts.Count==0) // es un cambio pendiente
                process.ProcessOutcome = "WAIT_FOR_SWAP";
        }
        
        process.ProcessedProduct.Faults.Fault.AssociatedParts = parts.Count==0 ? null : parts.ToArray();
        process.ProcessedProduct.Faults.Fault.Services = services.Count==0 ? null : services.ToArray();
        if (string.IsNullOrEmpty(fault.Category))
            process.ProcessedProduct.Faults = null;
        return SonyUtils.SerializeXML(processreturn);
    }


    public static string SonyRepair(Conector conector, string ods, string nuevoEstado, Query query, bool onlyrequest)
    {
        string contenido = "";
        if (!string.IsNullOrEmpty(nuevoEstado) && nuevoEstado.StartsWith("<"))
        {
            contenido = nuevoEstado;
            ProcessReturn info = SonyUtils.DesSerializeXML<ProcessReturn>(nuevoEstado);
        }
        else
        {
            if (nuevoEstado == "0")
                nuevoEstado = "";
            contenido = _SonyRepair(conector, ods, nuevoEstado);
            if (string.IsNullOrEmpty(contenido))
                return null;
            query["contenido"] = contenido;
            if (onlyrequest)
                return contenido;
        }

        string response = SonyUtils.MakeRequest(contenido, SonyUtils.Operations.processreturn);
        string errorMsg = "";
        if (!string.IsNullOrEmpty(response))
        {
            ProcessReturnResponse respuesta = SonyUtils.DesSerializeXML<ProcessReturnResponse>(response);
            int result = -1;
            if (respuesta.OrderResponseBySite != null)
            {
                foreach (var responseSite in respuesta.OrderResponseBySite)
                {
                    foreach (var order in responseSite.OrderResponse)
                    {
                        if (order.ResponseCode == "SUCCESS" || order.ResponseCode == "SUCCESSFUL")
                        {
                            if (result == -1)
                                result = 0;
                        }
                        else
                        {
                            if (result == -1)
                                result = 1;
                            else result++;
                            if (!string.IsNullOrEmpty(errorMsg))
                                errorMsg += ", ";
                            errorMsg += string.Format("{0} {1}", order.ResponseCode, order.ResponseDescription);
                        }
                    }
                }
            }
            if (respuesta.TechnicalResponse != null)
            {
                if (respuesta.TechnicalResponse.MessageState == "FAILED")
                {
                    query["error"] = string.Format("{0} {1}", respuesta.TechnicalResponse.MessageResponseCode, respuesta.TechnicalResponse.MessageResponseDescription);
                }
            }
            query["nResultado"] = result;
            if (result == 0)
            {
                /*Query queryods = new Query("ods");
                queryods["sonyOrder"] = respuesta.OrderResponseBySite[0].OrderResponse[0].OrderReference;
                if (conector.QueryMod(queryods.GetUpdate("numero={0}", ods)) == -1)
                {
                    // hace algo con el error
                }*/
            }
            else
            {
                query["error"] = errorMsg;
            }
        }
        return response;
    }
}