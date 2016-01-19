using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Xml.Serialization;

[Serializable]
[XmlRoot("dictionary")]
public class SerializableDictionary<TKey, TValue>
    : Dictionary<TKey, TValue>, IXmlSerializable
{
    public SerializableDictionary(SerializationInfo info, StreamingContext context): base(info, context)
    {
    }

    public SerializableDictionary() {
    }
    #region IXmlSerializable Members
    public System.Xml.Schema.XmlSchema GetSchema()
    {
        return null;
    }

    public void ReadXml(System.Xml.XmlReader reader)
    {
        XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
        XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));

        bool wasEmpty = reader.IsEmptyElement;
        reader.Read();

        if (wasEmpty)
            return;

        while (reader.NodeType != System.Xml.XmlNodeType.EndElement)
        {
            if (typeof(TKey) == typeof(string))
            {
                TKey key = (TKey)(object)reader.Name;
                TValue value= typeof(TValue) == typeof(string) ? (TValue)(object)"" : Activator.CreateInstance<TValue>();
                reader.ReadStartElement();
                if (reader.NodeType != System.Xml.XmlNodeType.EndElement) // verificamos que no este en blanco
                {
                    if (typeof(TValue) == typeof(string))
                        value = (TValue)(object)reader.ReadContentAsString();
                    else value = (TValue)valueSerializer.Deserialize(reader);

                    reader.ReadEndElement();
                    reader.MoveToContent();
                }
                this.Add(key, value);
            } else {
                reader.ReadStartElement("item");

                reader.ReadStartElement("key");
                TKey key = (TKey)keySerializer.Deserialize(reader);
                reader.ReadEndElement();

                reader.ReadStartElement("value");
                TValue value = (TValue)valueSerializer.Deserialize(reader);
                reader.ReadEndElement();

                this.Add(key, value);

                reader.ReadEndElement();
                reader.MoveToContent();
            }
        }
        reader.ReadEndElement();
    }

    public void WriteXml(System.Xml.XmlWriter writer)
    {
        XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
        XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));

        foreach (TKey key in this.Keys)
        {
            if (typeof(TKey) == typeof(string))
            {
                writer.WriteStartElement((string)(object)key);
                if(typeof(TValue)==typeof(string))
                    writer.WriteString((string)(object)this[key]);
                else valueSerializer.Serialize(writer, this[key]);
                writer.WriteEndElement();
            } else {
                writer.WriteStartElement("item");

                writer.WriteStartElement("key");
                keySerializer.Serialize(writer, key);
                writer.WriteEndElement();

                writer.WriteStartElement("value");
                TValue value = this[key];
                valueSerializer.Serialize(writer, value);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }
        }
    }
    #endregion
}