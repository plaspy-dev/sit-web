using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using MotorolaWS;

namespace SDG.EBUS.Motorola
{
    public class ArchivoPlano
    {
        public enum EstadoArchivosPlanos
        {
            Ninguno=0,
            ItemsShippedFromL2, // envio
            ItemsReceivedFromL2, // enviof
            ItemsReceivedFromL3, // llegada
            ItemsReturnedtoCustomer, // salidaFinal
            ItemsReturntoCustomerRegional, // llegadaf
        }

        public enum CustomShippingType
        {
            Ninguno=-1,
            ShipToL3L4 = ShippingType.ShipToL3L4,
            ReceiveFromL2 = ShippingType.ReceiveFromL2,
            ShipToL2 = ShippingType.ShipToL2,
            ReceiveFromL3L4 = ShippingType.ReceiveFromL3L4,
            ReturnToCustomer = ShippingType.ReturnToCustomer,
            BulkShip = ShippingType.BulkShip,
            ReturnToRegional = 0x80000
        }

        public ArchivoPlano()
        {
        }

        public static string GenerateFile(Conector conector, string ods, EstadoArchivosPlanos estado) {

            string resultado = "";
            Shared sucursal = null;
            DateTime? fecha=null;
            string workOrder=null;
            string IMEI="", NuevoIMEI="", guia="";

            Query query = new Query("ods");

            query += "motorolaWorkOrder";

            MySqlDataReader reader= conector.Query(query.GetSelect("numero={0}", null, Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                workOrder= reader["motorolaWorkOrder"].ToString();
            }

            if(string.IsNullOrEmpty(workOrder))
                return null;

            query = new Query("descripcion");
            query += "PropiedadesEx";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                NuevoIMEI = Shared.ExtractIMEI(reader["PropiedadesEx"].ToString());
            }

            query = new Query("telefono");

            query += "esn";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                IMEI = Shared.ExtractIMEI(reader["esn"].ToString());
            }

            query = new Query("empleados");

            query += "sucursal";

            reader = conector.Query(query.GetSelect("id=" + ods));
            if (reader != null && reader.Read())
            {
                sucursal = Shared.Get(reader["sucursal"].ToString());
                if (string.IsNullOrEmpty(sucursal.szParametro1))  // utilizamos el CAC interno por defecto.
                    sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
            }

            query = new Query("movimiento");

            switch (estado) { 
                case EstadoArchivosPlanos.ItemsReceivedFromL2:
                    query += "enviof";
                    sucursal = Shared.Get(MotorolaUtil.DefaultCAC);
                    break;
                case EstadoArchivosPlanos.ItemsReceivedFromL3:
                    query += "llegada";
                    query += "guiaf";
                    break;
                case EstadoArchivosPlanos.ItemsShippedFromL2:
                    query += "envio";
                    query += "guia";
                    break;
                case EstadoArchivosPlanos.ItemsReturntoCustomerRegional:
                    query += "llegadaf";
                    query += "guiaf";
                    estado = EstadoArchivosPlanos.ItemsReturnedtoCustomer;
                    break;
                case EstadoArchivosPlanos.ItemsReturnedtoCustomer:
                    query = new Query("fechas");
                    query += "salidaFinal";
                    break;
            }

            reader = conector.Query(query.GetSelect("id={0}", null, ods));
            if (reader != null && reader.Read())
            {
                fecha = (DateTime)reader[0];
                try { guia = reader[1].ToString(); } catch { }
            }

            resultado += "H," + estado.ToString() + "," + sucursal.szParametro1 + "," + Query.GetMySQLDateFormat(fecha.Value, true).Replace("-", "") + Environment.NewLine;
            resultado += "D," + workOrder + "," + IMEI + "," + NuevoIMEI + "," + guia + Environment.NewLine; // la ultima es la guia pero no es obligatoria
            resultado += "F,1"; // cantidad de lineas

            return resultado;
        }
    }
}