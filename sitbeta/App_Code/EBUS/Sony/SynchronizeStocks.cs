using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{
    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebinventory:ubleb:synchronizestocks:request")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebinventory:ubleb:synchronizestocks:request", IsNullable = false)]
    public partial class SynchronizeStocks
    {

        private Header headerField;

        private LocationsByWarehouse locationsByWarehouseField;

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
        public LocationsByWarehouse LocationsByWarehouse
        {
            get
            {
                return this.locationsByWarehouseField;
            }
            set
            {
                this.locationsByWarehouseField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class LocationsByWarehouse
    {

        private LocationsByWarehouseWarehouseSite warehouseSiteField;

        private string updateTypeField;

        private LocationsByWarehouseProductsByLocation[] productsByLocationField;

        /// <remarks/>
        public LocationsByWarehouseWarehouseSite WarehouseSite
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
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string UpdateType
        {
            get
            {
                return this.updateTypeField;
            }
            set
            {
                this.updateTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ProductsByLocation")]
        public LocationsByWarehouseProductsByLocation[] ProductsByLocation
        {
            get
            {
                return this.productsByLocationField;
            }
            set
            {
                this.productsByLocationField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class LocationsByWarehouseWarehouseSite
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
    public partial class LocationsByWarehouseProductsByLocation
    {

        private LocationsByWarehouseProductsByLocationWarehouseLocation warehouseLocationField;

        private LocationsByWarehouseProductsByLocationWarehouseProduct[] warehouseProductsField;

        /// <remarks/>
        public LocationsByWarehouseProductsByLocationWarehouseLocation WarehouseLocation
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
        [System.Xml.Serialization.XmlArrayItemAttribute("WarehouseProduct", IsNullable = false)]
        public LocationsByWarehouseProductsByLocationWarehouseProduct[] WarehouseProducts
        {
            get
            {
                return this.warehouseProductsField;
            }
            set
            {
                this.warehouseProductsField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class LocationsByWarehouseProductsByLocationWarehouseLocation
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc", IsNullable = false)]
    public partial class LocationID
    {

        private byte levelField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public byte level
        {
            get
            {
                return this.levelField;
            }
            set
            {
                this.levelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class LocationsByWarehouseProductsByLocationWarehouseProduct
    {

        private string categoryField;

        private string productClassField;

        private string manufacturerField;

        private string codeField;

        private string serializedField;

        private LocationsByWarehouseProductsByLocationWarehouseProductItem[] itemField;

        private string ownershipCodeField;

        private string stockTypeField;

        private int quantityField;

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
        [System.Xml.Serialization.XmlElementAttribute("Item")]
        public LocationsByWarehouseProductsByLocationWarehouseProductItem[] Item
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
        public string OwnershipCode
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
        public int Quantity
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
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class LocationsByWarehouseProductsByLocationWarehouseProductItem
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
