using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace UNOE.GT
{
    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class MyDataSet
    {

        private MyDataSetDocumentos documentosField;

        private List<MyDataSetMovimientos> movimientosField;

        /// <remarks/>
        public MyDataSetDocumentos Documentos
        {
            get
            {
                return this.documentosField;
            }
            set
            {
                this.documentosField = value;
            }
        }

        /// <remarks/>
        public List<MyDataSetMovimientos> Movimientos
        {
            get
            {
                return this.movimientosField;
            }
            set
            {
                this.movimientosField = value;
            }
        }

        protected void FillDataTable(DataTable dataTable, object item, bool addColumns = true)
        {

            Type elementType = item.GetType();
            //add a column to table for each public property on T
            DataRow row = dataTable.NewRow();
            foreach (var propInfo in elementType.GetProperties())
            {
                Type ColType = Nullable.GetUnderlyingType(propInfo.PropertyType) ?? propInfo.PropertyType;
                if (addColumns)
                    dataTable.Columns.Add(propInfo.Name, ColType);
                row[propInfo.Name] = propInfo.GetValue(item, null) ?? DBNull.Value;
            }
            dataTable.Rows.Add(row);
        }

        public DataSet GetDataSet()
        {

            DataSet data = new DataSet();
            DataTable documentos = new DataTable("Documentos");
            DataTable movimientos = new DataTable("Movimientos");
            FillDataTable(documentos, Documentos);
            for(int i=0; i<Movimientos.Count; i++)
                FillDataTable(movimientos, Movimientos[i], i==0);

            data.Tables.Add(documentos);
            data.Tables.Add(movimientos);

            return data;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class MyDataSetDocumentos
    {

        private string cENTRO_OPERACIONESField;

        private int cONSEC_DOCUMENTOField;

        private string fECHA_DOCUMENTOField;

        private string cODIGO_SOLICITANTEField;

        private string fECHA_ENTREGAField;

        private string cLASE_REQUISICIONField;

        private byte eSTADO_DOCTOField;

        private string nOTASField;

        private ushort cONCEPTOField;

        private object bODEGA_SALIDA_TRANSFField;

        private object bODEGA_ENTRADA_TRANSFField;

        private string dOCUMENTO_REFField;

        /// <remarks/>
        public string CENTRO_OPERACIONES
        {
            get
            {
                return this.cENTRO_OPERACIONESField;
            }
            set
            {
                this.cENTRO_OPERACIONESField = value;
            }
        }

        /// <remarks/>
        public int CONSEC_DOCUMENTO
        {
            get
            {
                return this.cONSEC_DOCUMENTOField;
            }
            set
            {
                this.cONSEC_DOCUMENTOField = value;
            }
        }

        /// <remarks/>
        public string FECHA_DOCUMENTO
        {
            get
            {
                return this.fECHA_DOCUMENTOField;
            }
            set
            {
                this.fECHA_DOCUMENTOField = value;
            }
        }

        /// <remarks/>
        public string CODIGO_SOLICITANTE
        {
            get
            {
                return this.cODIGO_SOLICITANTEField;
            }
            set
            {
                this.cODIGO_SOLICITANTEField = value;
            }
        }

        /// <remarks/>
        public string FECHA_ENTREGA
        {
            get
            {
                return this.fECHA_ENTREGAField;
            }
            set
            {
                this.fECHA_ENTREGAField = value;
            }
        }

        /// <remarks/>
        public string CLASE_REQUISICION
        {
            get
            {
                return this.cLASE_REQUISICIONField;
            }
            set
            {
                this.cLASE_REQUISICIONField = value;
            }
        }

        /// <remarks/>
        public byte ESTADO_DOCTO
        {
            get
            {
                return this.eSTADO_DOCTOField;
            }
            set
            {
                this.eSTADO_DOCTOField = value;
            }
        }

        /// <remarks/>
        public string NOTAS
        {
            get
            {
                return this.nOTASField;
            }
            set
            {
                this.nOTASField = value;
            }
        }

        /// <remarks/>
        public ushort CONCEPTO
        {
            get
            {
                return this.cONCEPTOField;
            }
            set
            {
                this.cONCEPTOField = value;
            }
        }

        /// <remarks/>
        public object BODEGA_SALIDA_TRANSF
        {
            get
            {
                return this.bODEGA_SALIDA_TRANSFField;
            }
            set
            {
                this.bODEGA_SALIDA_TRANSFField = value;
            }
        }

        /// <remarks/>
        public object BODEGA_ENTRADA_TRANSF
        {
            get
            {
                return this.bODEGA_ENTRADA_TRANSFField;
            }
            set
            {
                this.bODEGA_ENTRADA_TRANSFField = value;
            }
        }

        /// <remarks/>
        public string DOCUMENTO_REF
        {
            get
            {
                return this.dOCUMENTO_REFField;
            }
            set
            {
                this.dOCUMENTO_REFField = value;
            }
        }

        public string IDREQUISICION { get; set; }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class MyDataSetMovimientos
    {

        private string cENTRO_OPERACIONESField;

        private int cONSECUTIVO_DOCTOField;

        private int nUMERO_REGISTROField;

        private int cODIGO_ITEMField;

        private string eXT1Field;

        private string eXT2Field;

        private string bODEGAField;

        private ushort cONCEPTOField;

        private string mOTIVOField;

        private string uNIDAD_MEDIDAField;

        private byte cANTIDAD_BASEField;

        private byte cANTIDAD_ADICIONALField;

        private string fECHA_ENTREGAField;

        private string cENTRO_OPER_MOVTOField;

        private string cENTRO_COSTO_MOVTOField;

        private string nOTAS_MOVTOField;

        private string dESCRIPCIONField;

        private ushort uNIDAD_NEGOCIOField;

        /// <remarks/>
        public string CENTRO_OPERACIONES
        {
            get
            {
                return this.cENTRO_OPERACIONESField;
            }
            set
            {
                this.cENTRO_OPERACIONESField = value;
            }
        }

        /// <remarks/>
        public int CONSECUTIVO_DOCTO
        {
            get
            {
                return this.cONSECUTIVO_DOCTOField;
            }
            set
            {
                this.cONSECUTIVO_DOCTOField = value;
            }
        }

        /// <remarks/>
        public int NUMERO_REGISTRO
        {
            get
            {
                return this.nUMERO_REGISTROField;
            }
            set
            {
                this.nUMERO_REGISTROField = value;
            }
        }

        /// <remarks/>
        public int CODIGO_ITEM
        {
            get
            {
                return this.cODIGO_ITEMField;
            }
            set
            {
                this.cODIGO_ITEMField = value;
            }
        }

        /// <remarks/>
        public string EXT1
        {
            get
            {
                return this.eXT1Field;
            }
            set
            {
                this.eXT1Field = value;
            }
        }

        /// <remarks/>
        public string EXT2
        {
            get
            {
                return this.eXT2Field;
            }
            set
            {
                this.eXT2Field = value;
            }
        }

        /// <remarks/>
        public string BODEGA
        {
            get
            {
                return this.bODEGAField;
            }
            set
            {
                this.bODEGAField = value;
            }
        }

        /// <remarks/>
        public ushort CONCEPTO
        {
            get
            {
                return this.cONCEPTOField;
            }
            set
            {
                this.cONCEPTOField = value;
            }
        }

        /// <remarks/>
        public string MOTIVO
        {
            get
            {
                return this.mOTIVOField;
            }
            set
            {
                this.mOTIVOField = value;
            }
        }

        /// <remarks/>
        public string UNIDAD_MEDIDA
        {
            get
            {
                return this.uNIDAD_MEDIDAField;
            }
            set
            {
                this.uNIDAD_MEDIDAField = value;
            }
        }

        /// <remarks/>
        public byte CANTIDAD_BASE
        {
            get
            {
                return this.cANTIDAD_BASEField;
            }
            set
            {
                this.cANTIDAD_BASEField = value;
            }
        }

        /// <remarks/>
        public byte CANTIDAD_ADICIONAL
        {
            get
            {
                return this.cANTIDAD_ADICIONALField;
            }
            set
            {
                this.cANTIDAD_ADICIONALField = value;
            }
        }

        /// <remarks/>
        public string FECHA_ENTREGA
        {
            get
            {
                return this.fECHA_ENTREGAField;
            }
            set
            {
                this.fECHA_ENTREGAField = value;
            }
        }

        /// <remarks/>
        public string CENTRO_OPER_MOVTO
        {
            get
            {
                return this.cENTRO_OPER_MOVTOField;
            }
            set
            {
                this.cENTRO_OPER_MOVTOField = value;
            }
        }

        /// <remarks/>
        public string CENTRO_COSTO_MOVTO
        {
            get
            {
                return this.cENTRO_COSTO_MOVTOField;
            }
            set
            {
                this.cENTRO_COSTO_MOVTOField = value;
            }
        }

        /// <remarks/>
        public string NOTAS_MOVTO
        {
            get
            {
                return this.nOTAS_MOVTOField;
            }
            set
            {
                this.nOTAS_MOVTOField = value;
            }
        }

        /// <remarks/>
        public string DESCRIPCION
        {
            get
            {
                return this.dESCRIPCIONField;
            }
            set
            {
                this.dESCRIPCIONField = value;
            }
        }

        /// <remarks/>
        public ushort UNIDAD_NEGOCIO
        {
            get
            {
                return this.uNIDAD_NEGOCIOField;
            }
            set
            {
                this.uNIDAD_NEGOCIOField = value;
            }
        }
    }
}