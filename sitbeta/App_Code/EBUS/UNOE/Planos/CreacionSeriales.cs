using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class CreacionSeriales
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(CreacionSeriales));

        [FieldFixedLength(7)]
        [FieldAlign(AlignMode.Right, '0')]
        protected int Registro;
        [FieldFixedLength(4)]
        protected string TipoRegistro="0417";
        [FieldFixedLength(2)]
        protected string SubTipoRegistro="00";
        [FieldFixedLength(2)]
        protected string VersionRegistro="02";
        [FieldFixedLength(3)]
        protected string Compania="001";
        [FieldFixedLength(1)]
        protected string Overwrite="0";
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
        [FieldFixedLength(50)]
        public string Serial;
        [FieldFixedLength(1)]
        protected string Estado="0";
        [FieldFixedLength(1)]
        protected string IndicadorManual="1";
        [FieldFixedLength(5)]
        public string Bodega;
        [FieldFixedLength(10)]
        public string Ubicacion;
        [FieldFixedLength(15)]
        public string Lote;
        [FieldFixedLength(15)]
        protected string Proveedor;
        [FieldFixedLength(3)]
        protected string Sucursal;
        [FieldFixedLength(8)]
        protected string GarantiaProveedor;
        [FieldFixedLength(15)]
        protected string Cliente;
        [FieldFixedLength(3)]
        protected string SucursalCliente;
        [FieldFixedLength(8)]
        protected string GarantiaCliente;
        [FieldFixedLength(15)]
        protected string ContadoCliente;
        [FieldFixedLength(15)]
        protected string EntradaTercero;
        [FieldFixedLength(15)]
        protected string SalidaTercero;
        [FieldFixedLength(8)]
        protected string Ingreso;
        [FieldFixedLength(8)]
        protected string Salida;
        [FieldFixedLength(50)]
        protected string Serial1;
        [FieldFixedLength(50)]
        protected string Serial2;
        [FieldFixedLength(50)]
        protected string Serial3;
        [FieldFixedLength(50)]
        protected string Serial4;
        [FieldFixedLength(50)]
        protected string Serial5;

        public CreacionSeriales() { }
        public CreacionSeriales(int row)
        {
            Registro = row;
            //
            // TODO: Add constructor logic here
            //
        }
    }
}