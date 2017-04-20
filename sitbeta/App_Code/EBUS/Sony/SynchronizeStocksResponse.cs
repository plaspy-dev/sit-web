using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{
    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebinventory:ubleb:synchronizestocks:response")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebinventory:ubleb:synchronizestocks:response", IsNullable = false)]
    public partial class SynchronizeStocksResponse
    {

        private Header headerField;

        private TechnicalResponse technicalResponseField;

        private SynchronizeStocksResponseSyncStockResponseByWarehouse syncStockResponseByWarehouseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public Header Header
        {
            get
            {
                return this.headerField;
            }
            set
            {
                this.headerField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public TechnicalResponse TechnicalResponse
        {
            get
            {
                return this.technicalResponseField;
            }
            set
            {
                this.technicalResponseField = value;
            }
        }

        /// <remarks/>
        public SynchronizeStocksResponseSyncStockResponseByWarehouse SyncStockResponseByWarehouse
        {
            get
            {
                return this.syncStockResponseByWarehouseField;
            }
            set
            {
                this.syncStockResponseByWarehouseField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebinventory:ubleb:synchronizestocks:response")]
    public partial class SynchronizeStocksResponseSyncStockResponseByWarehouse
    {

        private WarehouseSite warehouseSiteField;

        private ProductsByLocationResponse productsByLocationResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public WarehouseSite WarehouseSite
        {
            get
            {
                return this.warehouseSiteField;
            }
            set
            {
                this.warehouseSiteField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public ProductsByLocationResponse ProductsByLocationResponse
        {
            get
            {
                return this.productsByLocationResponseField;
            }
            set
            {
                this.productsByLocationResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class WarehouseSite
    {

        private string partyClassField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string PartyClass
        {
            get
            {
                return this.partyClassField;
            }
            set
            {
                this.partyClassField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ID
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class ProductsByLocationResponse
    {

        private ProductsByLocationResponseWarehouseLocation warehouseLocationField;

        private ProductsByLocationResponseWarehouseProductResponse[] warehouseProductsResponseField;

        /// <remarks/>
        public ProductsByLocationResponseWarehouseLocation WarehouseLocation
        {
            get
            {
                return this.warehouseLocationField;
            }
            set
            {
                this.warehouseLocationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("WarehouseProductResponse", IsNullable = false)]
        public ProductsByLocationResponseWarehouseProductResponse[] WarehouseProductsResponse
        {
            get
            {
                return this.warehouseProductsResponseField;
            }
            set
            {
                this.warehouseProductsResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ProductsByLocationResponseWarehouseLocation
    {

        private LocationID locationIDField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public LocationID LocationID
        {
            get
            {
                return this.locationIDField;
            }
            set
            {
                this.locationIDField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ProductsByLocationResponseWarehouseProductResponse
    {

        private string categoryField;

        private string productClassField;

        private string manufacturerField;

        private string modelField;

        private string codeField;

        private string serializedField;

        private ushort ownershipCodeField;

        private bool ownershipCodeFieldSpecified;

        private ProductsByLocationResponseWarehouseProductResponseItem[] itemField;

        private string stockTypeField;

        private ushort quantityField;

        private string responseCodeField;

        private string responseDescriptionField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string Category
        {
            get
            {
                return this.categoryField;
            }
            set
            {
                this.categoryField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ProductClass
        {
            get
            {
                return this.productClassField;
            }
            set
            {
                this.productClassField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string Manufacturer
        {
            get
            {
                return this.manufacturerField;
            }
            set
            {
                this.manufacturerField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string Model
        {
            get
            {
                return this.modelField;
            }
            set
            {
                this.modelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string Code
        {
            get
            {
                return this.codeField;
            }
            set
            {
                this.codeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string Serialized
        {
            get
            {
                return this.serializedField;
            }
            set
            {
                this.serializedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public ushort OwnershipCode
        {
            get
            {
                return this.ownershipCodeField;
            }
            set
            {
                this.ownershipCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool OwnershipCodeSpecified
        {
            get
            {
                return this.ownershipCodeFieldSpecified;
            }
            set
            {
                this.ownershipCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Item")]
        public ProductsByLocationResponseWarehouseProductResponseItem[] Item
        {
            get
            {
                return this.itemField;
            }
            set
            {
                this.itemField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string StockType
        {
            get
            {
                return this.stockTypeField;
            }
            set
            {
                this.stockTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public ushort Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ResponseCode
        {
            get
            {
                return this.responseCodeField;
            }
            set
            {
                this.responseCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ResponseDescription
        {
            get
            {
                return this.responseDescriptionField;
            }
            set
            {
                this.responseDescriptionField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ProductsByLocationResponseWarehouseProductResponseItem
    {

        private string productIDField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ProductID
        {
            get
            {
                return this.productIDField;
            }
            set
            {
                this.productIDField = value;
            }
        }
    }
}