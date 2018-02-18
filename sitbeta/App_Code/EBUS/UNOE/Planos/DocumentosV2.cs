using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class DocumentosV2
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(DocumentosV2));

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
        [FieldFixedLength(3)]
        public string ClaseDocumento;
        [FieldFixedLength(1)]
        public string Estado = "1";
        [FieldFixedLength(1)]
        public string Impreso = "0";
        [FieldFixedLength(255)]
        public string Notas;
        [FieldFixedLength(3)]
        public string Concepto;
        [FieldFixedLength(5)]
        public string AlmacenSalida; // para las salidas es 602 y para las entradas es el 601, concepto
        [FieldFixedLength(5)]
        public string AlmacenEntrada;
        [FieldFixedLength(21)] // realmente es de 15, los otros 6 son parametros del documento
        public string DocumentoAlterno; // Documento Alterno
        [FieldFixedLength(476)]
        protected string pad4 = "00000000                                                                                                                                          0000000000.0000000000000000000.0000000000000000000.0000 00000000000000.0000                                                                                                                                                                                                                                                               ";

        public DocumentosV2() { }
        public DocumentosV2(SolicitudUNOE.TipoDocumento type, int number)
        {
            TipoDocumento = type.ToString();
            DocumentNumber = number;
            DocumentoAlterno = string.Format("{0:X}", (int)(DateTime.Now - SolicitudUNOE.MinDate).TotalSeconds);
            switch (type)
            {
                // case SolicitudUNOE.TipoDocumento.EAI:
                // case SolicitudUNOE.TipoDocumento.PNC:
                case SolicitudUNOE.TipoDocumento.EA:
                    ClaseDocumento = "061";
                    Concepto = "601";
                    break;
                case SolicitudUNOE.TipoDocumento.RG:
                case SolicitudUNOE.TipoDocumento.RV:
                case SolicitudUNOE.TipoDocumento.SAI:
                    ClaseDocumento = "062";
                    Concepto = "602";
                    break;
                case SolicitudUNOE.TipoDocumento.RCL:
                    ClaseDocumento = "070";
                    Concepto = "610";
                    break;
                case SolicitudUNOE.TipoDocumento.TR:
                    ClaseDocumento = "67";
                    Concepto = "607";
                    break;
            }
        }
    }
}