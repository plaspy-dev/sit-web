using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    public class Importar
    {
        public string NombreConexion { get; set; }
        public string IdCia { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }
        [XmlArray]
        [XmlArrayItem(ElementName = "Linea")]
        public List<string> Datos { get; set; }
        public Importar()
        {
            IdCia = "1";
            Usuario = UNOEUtils.Usuario;
            Clave = UNOEUtils.Contrasena;
            NombreConexion = UNOEUtils.NombreConexion;
            Datos = new List<string>();
            // Header
            Datos.Add("000000100000001001");
        }

        public void AddFooter()
        {
            // Footer
            Datos.Add(string.Format("{0:0000000}99990001001", Datos.Count + 1));
        }

        public static string CleanString(string value)
        {
            if (value.EndsWith("\r") || value.EndsWith("\n"))
                return CleanString(value.Substring(0, value.Length - 1));
            return value;
        }
    }


    [Serializable]
    [FixedLengthRecord]
    public class PlainUNOE
    {
        public static DateTime MinDate = new DateTime(2017, 03, 01);
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(PlainUNOE));

        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        public int Consecutivo = 2;
        [FieldFixedLength(8)]
        protected string pad0 = "04500002"; // tipo registro, sub tipo y version registro
        [FieldFixedLength(4)]
        protected string pad01 = "0011"; // compañia y tipo consecutivo 1 para automatico y 2 para usar el enviado
        [FieldFixedLength(3)]
        public string CentroCostoBase;
        [FieldFixedLength(3)]
        public string TipoDocumento; // SAI salidas, EAI para entradas
        [FieldFixedLength(8)]
        [FieldAlign(AlignMode.Right, '0')]
        public int DocumentNumber; // Pangea tiene un consecutivo general para todas las entradas sin importar el almacen ni el numero de UNOE, es solo para guardarlo como referencia y luego consultar el numero definitivo.
        // Para obtener el numero final del documento se usa esto 
        // SELECT f350_id_co +'-'+ RTRIM(f350_id_tipo_docto) + '-' + CAST(f350_consec_docto as varchar(20)) FROM t350_co_docto_contable WHERE f350_id_tipo_docto='SAI' AND f350_referencia='11458';
        [FieldFixedLength(8)]
        [FieldConverter(ConverterKind.Date, "yyyyMMdd")]
        public DateTime Fecha;
        [FieldFixedLength(15)]
        protected string pad2 = "               "; // tercero, clase 
        [FieldFixedLength(5)]
        public string Desconocido; // para entradas es el 06110 y para salidas es el 06210, clase documento y estado, impresion, etc.
        [FieldFixedLength(255)]
        public string Notas;
        [FieldFixedLength(8)]
        public string Desconocido2; // para las salidas es 602 y para las entradas es el 601, concepto
        [FieldFixedLength(5)]
        public string Almacen;
        [FieldFixedLength(21)] // realmente es de 15, los otros 6 son parametros del documento
        public string DocumentoAlterno; // Documento Alterno
        [FieldFixedLength(476)]
        protected string pad4 = "00000000                                                                                                                                          0000000000.0000000000000000000.0000000000000000000.0000 00000000000000.0000                                                                                                                                                                                                                                                               ";

        public PlainUNOE() { }
        public PlainUNOE(SolicitudUNOE.TipoDocumento type, int number)
        {
            TipoDocumento = type.ToString();
            DocumentNumber = number;
            DocumentoAlterno = string.Format("{0:X}", (int)(DateTime.Now - MinDate).TotalSeconds);
            switch (type)
            {
                case SolicitudUNOE.TipoDocumento.EAI:
                    Desconocido = "06110";
                    Desconocido2 = "601     ";
                    break;
                case SolicitudUNOE.TipoDocumento.RG:
                case SolicitudUNOE.TipoDocumento.RV:
                case SolicitudUNOE.TipoDocumento.SAI:
                    Desconocido = "06210";
                    Desconocido2 = "602     ";
                    break;
            }
        }
    }

    [Serializable]
    [FixedLengthRecord]
    public class PlainUNOESerial
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(PlainUNOESerial));
        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        public int Consecutivo = 3;
        [FieldFixedLength(9)]
        protected string pad0 = "047900010";
        [FieldFixedLength(2)]
        public string Motivo = "01";// motivo del ingreso siempre es 01 "Salida a inventario"
        [FieldFixedLength(3)]
        public string CentroOperaciones;
        [FieldFixedLength(3)]
        public string TipoDocumento; // en las salidas es SAI y en las entradas es EAI
        [FieldFixedLength(8)]
        [FieldAlign(AlignMode.Right, '0')]
        public int DocumentNumber;
        [FieldFixedLength(10)]
        protected string pad1 = "0000000001";
        [FieldFixedLength(313)]
        public string Serial;
        public PlainUNOESerial() { }
        public PlainUNOESerial(SolicitudUNOE.TipoDocumento type, int number, int itemrow)
        {
            TipoDocumento = type.ToString();
            DocumentNumber = number;
            Consecutivo = itemrow + 4; // siempre comienza en 3 y uno mas que los ingresos
            switch (type)
            {
                case SolicitudUNOE.TipoDocumento.SAI:
                    break;
                case SolicitudUNOE.TipoDocumento.EAI:
                    break;
            }
        }
    }

    [Serializable]
    [FixedLengthRecord]
    public class PlainUNOEItems
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(PlainUNOEItems));
        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        public int Consecutivo = 3;
        [FieldFixedLength(8)]
        protected string pad0 = "04700005";
        [FieldFixedLength(3)]
        public string Compania = "001";// Esta es la compania
        [FieldFixedLength(3)]
        public string CentroOperaciones;
        [FieldFixedLength(3)]
        public string TipoDocumento; // en las salidas es SAI y en las entradas es EAI
        [FieldFixedLength(8)]
        [FieldAlign(AlignMode.Right, '0')]
        public int DocumentNumber;
        [FieldFixedLength(10)]
        [FieldAlign(AlignMode.Right, '0')]
        public int NumeroDeRegistros = 1;
        [FieldFixedLength(55)]
        protected string pad1; // segun el manual son solo espacios
        [FieldFixedLength(5)]
        public string Almacen;
        [FieldFixedLength(10)]
        public string Ubicacion;
        [FieldFixedLength(15)]
        public string Lote;
        [FieldFixedLength(10)]
        public string Desconocido1; // en las salidas es 160201002 y en las entradas es 160103002, realmente es 60201002 y 60103002, donde concepto, motivo
        [FieldFixedLength(6)]
        public string CentroDeOperacion;
        [FieldFixedLength(24)]
        protected string pad2 = "                        ";
        [FieldFixedLength(4)]
        public string UnidadMedida= "UND ";
        [FieldFixedLength(15)]
        [FieldAlign(AlignMode.Right, '0')]
        public int Cantidad;
        [FieldFixedLength(26)]
        protected string pad3 = ".0000000000000000000.0000 ";
        [FieldFixedLength(14)]
        [FieldAlign(AlignMode.Right, '0')]
        public int CostoPromedio;
        [FieldFixedLength(2300)]
        protected string pad4 = ".0000                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       ";
        [FieldFixedLength(4)]
        public string UnidadDeMedida = "UND ";
        [FieldFixedLength(10)]
        public string UbicacionItem;
        [FieldFixedLength(15)]
        public string LoteEntrada;
        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        public int Item;
        [FieldFixedLength(50)]
        protected string ReferenciaItem;
        [FieldFixedLength(20)]
        protected string CodigoBarras;
        [FieldFixedLength(20)]
        public string Extension1 = "001";
        [FieldFixedLength(20)]
        public string Extension2 = "";
        [FieldFixedLength(20)]
        public string UnidadNegocioMovimiento;
        public PlainUNOEItems() { }
        public PlainUNOEItems(SolicitudUNOE.TipoDocumento type, int number, int itemrow, bool serial)
        {
            TipoDocumento = type.ToString();
            DocumentNumber = number;
            Consecutivo = itemrow + 3; // siempre comienza en 3
            NumeroDeRegistros = itemrow + 1; // es el numero de registro
            switch (type)
            {
                case SolicitudUNOE.TipoDocumento.RG:
                case SolicitudUNOE.TipoDocumento.RV:
                case SolicitudUNOE.TipoDocumento.SAI:
                    Desconocido1 = "60201002";
                    break;
                case SolicitudUNOE.TipoDocumento.EAI:
                    Desconocido1 = serial ? "60101002" : "60103002";
                    break;
            }
        }
    }
}