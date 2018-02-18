using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class MovimientoSeriales
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(MovimientoSeriales));

        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        protected int Registro = 3;
        [FieldFixedLength(4)]
        protected string TipoRegistro = "0479";
        [FieldFixedLength(2)]
        protected string SubTipoRegistro = "00";
        [FieldFixedLength(2)]
        protected string VersionRegistro = "01";
        [FieldFixedLength(3)]
        protected string Compania = "001";
        [FieldFixedLength(3)]
        public string CentroOperacion;
        [FieldFixedLength(3)]
        protected string TipoDocumento;
        [FieldFixedLength(8)]
        [FieldAlign(AlignMode.Right, '0')]
        protected int ConsecutivoDocumento;
        [FieldFixedLength(10)]
        [FieldAlign(AlignMode.Right, '0')]
        public int NumeroRegistro;
        [FieldFixedLength(50)]
        public string Serial;
        [FieldFixedLength(8)]
        [FieldConverter(ConverterKind.Date, "yyyyMMdd")]
        public DateTime Entrega;
        [FieldFixedLength(255)]
        public string Notas;

        public MovimientoSeriales() { }
        public MovimientoSeriales(SolicitudUNOE.TipoDocumento type, int number, int itemrow)
        {
            TipoDocumento = type.ToString();
            ConsecutivoDocumento = number;
            Registro = itemrow; // siempre comienza en 3 y uno mas que los ingresos
            switch (type)
            {
                case SolicitudUNOE.TipoDocumento.SAI:
                    break;
                case SolicitudUNOE.TipoDocumento.EAI:
                    break;
            }
        }        
    }
}