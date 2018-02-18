using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using FileHelpers;

namespace SIT.UNOE.Planos
{
    [Serializable]
    public class Importar
    {
        public string NombreConexion { get; set; }
        public string IdCia { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }
        [XmlArray]
        [XmlArrayItem(ElementName = "Linea")]
        public List<string> Datos { get; set; }
        public Importar()
        {
            IdCia = "1";
            Usuario = UNOEUtils.Usuario;
            Clave = UNOEUtils.Contrasena;
            NombreConexion = UNOEUtils.NombreConexion;
            Datos = new List<string>();
            // Header
            Datos.Add("000000100000001001");
        }

        public void AddFooter()
        {
            // Footer
            Datos.Add(string.Format("{0:0000000}99990001001", Datos.Count + 1));
        }

        public static string CleanString(string value)
        {
            if (value.EndsWith("\r") || value.EndsWith("\n"))
                return CleanString(value.Substring(0, value.Length - 1));
            return value;
        }
    }
}