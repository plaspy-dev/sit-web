using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class DocumentosV4
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(DocumentosV4));

        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        protected int Registro;
        [FieldFixedLength(4)]
        protected string TipoRegistro="0450";
        [FieldFixedLength(2)]
        protected string SubTipoRegistro="00";
        [FieldFixedLength(2)]
        protected string VersionRegistro="04";
        [FieldFixedLength(3)]
        protected string Compania="001";
        [FieldFixedLength(1)]
        protected string TipoConsecutivo="1";
        [FieldFixedLength(3)]
        public string CentroOperacion;
        [FieldFixedLength(3)]
        protected string TipoDocumento;
        [FieldAlign(AlignMode.Right, '0')]
        [FieldFixedLength(8)]
        protected int ConsecutivoDocumento=1;
        [FieldFixedLength(8)]
        [FieldConverter(ConverterKind.Date, "yyyyMMdd")]
        public DateTime Fecha;
        [FieldFixedLength(15)]
        protected string Tercero;
        [FieldFixedLength(3)]
        protected string ClaseDocumento="070";
        [FieldFixedLength(1)]
        protected string Estado="1";
        [FieldFixedLength(1)]
        protected string Impresión="1";
        [FieldFixedLength(255)]
        public string Notas;
        [FieldFixedLength(3)]
        public string Concepto="610";
        [FieldFixedLength(5)]
        public string BodegaSalida;
        [FieldFixedLength(2)]
        public string Motivo="01";
        [FieldFixedLength(15)]
        protected string DocumentoAlterno;
        [FieldFixedLength(10)]
        protected string CodigoVehiculo;
        [FieldFixedLength(15)]
        protected string CodigoTransportador;
        [FieldFixedLength(3)]
        protected string CodigoSucursalTransportador;
        [FieldFixedLength(15)]
        protected string CodigoConductor;
        [FieldFixedLength(50)]
        protected string NombreConductor;
        [FieldFixedLength(15)]
        protected string IdentificacionConductor;
        [FieldFixedLength(30)]
        protected string Guia;
        [FieldFixedLength(15)]
        [FieldConverter(typeof(DecimalConverter), 4)]
        [FieldAlign(AlignMode.Right, '0')]
        protected decimal Cajas;
        [FieldFixedLength(20)]
        [FieldConverter(typeof(DecimalConverter), 4)]
        [FieldAlign(AlignMode.Right, '0')]
        protected decimal Peso;
        [FieldFixedLength(20)]
        [FieldConverter(typeof(DecimalConverter), 4)]
        [FieldAlign(AlignMode.Right, '0')]
        protected decimal Volumen;
        [FieldFixedLength(20)]
        [FieldConverter(typeof(DecimalConverter), 4)]
        [FieldAlign(AlignMode.Right, '0')]
        protected decimal ValorAsegurado;
        [FieldFixedLength(255)]
        protected string NotasTransportador;

        public DocumentosV4() { }
        public DocumentosV4(SolicitudUNOE.TipoDocumento type, int registro)
        {
            TipoDocumento = type.ToString();
            Registro = registro;
            DocumentoAlterno = string.Format("{0:X}", (int)(DateTime.Now - SolicitudUNOE.MinDate).TotalSeconds);
        }
    }
}