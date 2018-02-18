using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class MovimientosV7
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(MovimientosV7));

        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        protected int Registro;
        [FieldFixedLength(4)]
        protected string TipoRegistro="0470";
        [FieldFixedLength(2)]
        protected string SubTipoRegistro="00";
        [FieldFixedLength(2)]
        protected string VersionRegistro="07";
        [FieldFixedLength(3)]
        protected string Compania="001";
        [FieldFixedLength(3)]
        public string CentroOperacion;
        [FieldFixedLength(3)]
        protected string TipoDocumento;
        [FieldFixedLength(8)]
        [FieldAlign(AlignMode.Right, '0')]
        public int ConsecutivoDocumento=1;
        [FieldFixedLength(10)]
        [FieldAlign(AlignMode.Right, '0')]
        public int NumeroRegistro;
        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        public int Item;
        [FieldFixedLength(50)]
        protected string ReferenciaItem;
        [FieldFixedLength(20)]
        protected string CodigoBarras;
        [FieldFixedLength(20)]
        public string Extension1;
        [FieldFixedLength(20)]
        public string Extension2;
        [FieldFixedLength(5)]
        public string Bodega;
        [FieldFixedLength(10)]
        public string Ubicacion;
        [FieldFixedLength(15)]
        public string Lote;
        [FieldFixedLength(3)]
        public string Concepto="610";
        [FieldFixedLength(2)]
        public string Motivo;
        [FieldFixedLength(4)]
        public string UnidadMedida;
        [FieldFixedLength(20)]
        [FieldAlign(AlignMode.Right, '0')]
        [FieldConverter(typeof(DecimalConverter), 4)]
        public decimal CantidadBase=1;
        [FieldFixedLength(20)]
        [FieldAlign(AlignMode.Right, '0')]
        [FieldConverter(typeof(DecimalConverter), 4)]
        public decimal CantidadAdicional =0;
        [FieldFixedLength(20)]
        [FieldAlign(AlignMode.Right, '0')]
        [FieldConverter(typeof(DecimalConverter), 4)]
        public decimal CostoPromedioUnitario=1;
        [FieldFixedLength(3)]
        public string CentroOperacionesMovimiento;
        [FieldFixedLength(15)]
        public string CentroCostoMovimiento;
        [FieldFixedLength(20)]
        protected string UnidadNegocio="4050";
        [FieldFixedLength(15)]
        protected string Proyecto;
        [FieldFixedLength(255)]
        protected string Notas;
        [FieldFixedLength(2000)]
        protected string Descripcion;

        public MovimientosV7() { }
        public MovimientosV7(SolicitudUNOE.TipoDocumento type, int number, int itemrow, string motivo)
        {
            TipoDocumento = type.ToString();
            ConsecutivoDocumento = number;
            Registro = itemrow; // siempre comienza en 3
            Motivo= motivo;
            if (motivo == "01")
                NumeroRegistro = 1;
            else NumeroRegistro = 2;
        }
    }
}