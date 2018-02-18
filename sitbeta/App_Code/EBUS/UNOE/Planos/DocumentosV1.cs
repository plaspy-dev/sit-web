using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class DocumentosV1
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(DocumentosV1));

        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        protected int Registro;
        [FieldFixedLength(4)]
        protected string TipoRegistro = "0450";
        [FieldFixedLength(2)]
        protected string SubTipoRegistro = "00";
        [FieldFixedLength(2)]
        protected string VersionRegistro = "01";
        [FieldFixedLength(3)]
        protected string Compania = "001";
        [FieldFixedLength(1)]
        protected string TipoConsecutivo = "1";
        [FieldFixedLength(3)]
        public string CentroOperacion;
        [FieldFixedLength(3)]
        protected string TipoDocumento;
        [FieldAlign(AlignMode.Right, '0')]
        [FieldFixedLength(8)]
        public int ConsecutivoDocumento = 1;
        [FieldFixedLength(8)]
        [FieldConverter(ConverterKind.Date, "yyyyMMdd")]
        public DateTime Fecha;
        [FieldFixedLength(15)]
        protected string Tercero;
        [FieldFixedLength(3)]
        protected string ClaseDocumento = "070";
        [FieldFixedLength(1)]
        protected string Estado = "1";
        [FieldFixedLength(1)]
        protected string Impresión = "0";
        [FieldFixedLength(255)]
        public string Notas;
        [FieldFixedLength(3)]
        public string Concepto = "610";
        [FieldFixedLength(5)]
        public string BodegaSalida;
        [FieldFixedLength(5)]
        public string BodegaEntrada;
        [FieldFixedLength(15)]
        protected string DocumentoAlterno;

        public DocumentosV1() { }
        public DocumentosV1(SolicitudUNOE.TipoDocumento type, int registro)
        {
            TipoDocumento = type.ToString();
            Registro = registro;
            DocumentoAlterno = string.Format("{0:X}", (int)(DateTime.Now - SolicitudUNOE.MinDate).TotalSeconds);
        }
    }
}