using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using SDG.Componentes;
using MySql.Data.MySqlClient;

[WebService(Namespace = "http://org-21.example.test/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
[System.Web.Script.Services.ScriptService]
public class chat : System.Web.Services.WebService {

    [Serializable]
    public class c {

        public string u { get; set; }
        public string m { get; set; }
        public string i { get; set; }
        public string t { get; set; }
        public c() { }
        public c(string id) {
            i = id;
        }
        public c(string id, string usuario, string mensaje, string para)
        {
            i = id;
            u = usuario;
            m = mensaje;
            t = para;
        }
    }
    public chat () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession=true)]
    public List<c> gm(string i) {
        Usuario usuario= Usuario.GetInstance(false);
        if (usuario == null)
        {
            System.Threading.Thread.Sleep(3000);
            return null;
        }
        List<c> chat= new List<c>();
        using (CConector conector = new CConector()) {

            Query query = new Query("chat2");
            if (i == "0" || string.IsNullOrEmpty(i))
            {
                query["i"]= "MAX(id)";
                chat.Add(new c(conector.QueryString(query.GetSelect(""))));
            } else {
                query += "digitador";
                query += "texto";
                query += "id";
                query += "para";
                MySqlDataReader reader = conector.Query(query.GetSelect("id>" + Query.GetValor(i) + " AND reservado IS NULL"));
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        chat.Add(new c(reader["id"].ToString()
                            , CUsuario.GetNombre(reader["digitador"].ToString())
                            , reader["texto"].ToString()
                            , CUsuario.GetNombre(reader["para"].ToString())));
                    }
                }
            }
        }
        return chat;
    }

    [WebMethod(EnableSession = true)]
    public void sm(string msg, string t) {

        Usuario usuario = Usuario.GetInstance(false);
        if (usuario == null)
        {
            System.Threading.Thread.Sleep(3000);
            return;
        }
        using (CConector conector = new CConector())
        {
            Query query = new Query("chat2");

            query["fecha"] = "SYSDATE()";
            query["digitador"]= usuario.GetID();
            query["texto"]= msg;
            query["para"] = CUsuario.GetIdUsuario(t);

            conector.QueryMod(query.GetInsert());
        }
    }
}
