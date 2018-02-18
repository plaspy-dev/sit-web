using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    [FixedLengthRecord]
    public class MovimientosV5
    {
        public static FixedFileEngine Engine = new FixedFileEngine(typeof(MovimientosV5));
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
        [FieldFixedLength(3)]
        public string Concepto;
        [FieldFixedLength(2)]
        public string Motivo;
        [FieldFixedLength(3)]
        public string CentroOperacionMotivo;
        [FieldFixedLength(2)]
        protected string Espacios;
        /*[FieldFixedLength(10)]
        public string Desconocido1; // en las salidas es 160201002 y en las entradas es 160103002, realmente es 60201002 y 60103002, donde concepto, motivo*/
        [FieldFixedLength(6)]
        public string CentroDeOperacion;
        [FieldFixedLength(24)]
        protected string pad2 = "                        ";
        [FieldFixedLength(4)]
        public string UnidadMedida = "UND ";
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
        public MovimientosV5() { }
        public MovimientosV5(SolicitudUNOE.TipoDocumento type, int number, int itemrow, bool serial)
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
                    Concepto= "602";
                    Motivo= "01";
                    CentroOperacionMotivo= "002";
                    break;
                case SolicitudUNOE.TipoDocumento.EAI:
                // case SolicitudUNOE.TipoDocumento.PNC:
                case SolicitudUNOE.TipoDocumento.EA:
                    Concepto = "601";
                    Motivo = serial ? "01" : "03";
                    CentroOperacionMotivo = "002";
                    break;
                case SolicitudUNOE.TipoDocumento.RCL:
                    Concepto = "610";
                    Motivo = "01";
                    CentroOperacionMotivo = "002";
                    break;
                case SolicitudUNOE.TipoDocumento.TR:
                    Concepto = "607";
                    Motivo = "01";
                    CentroOperacionMotivo = "002";
                    break;
            }
        }
    }
}