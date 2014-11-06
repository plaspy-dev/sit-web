using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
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
        public string s { get; set; }
        public c() { }
        public c(string id) {
            i = id;
        }
        public c(string id, string usuario, string mensaje, string para, string sucursal)
        {
            i = id;
            u = usuario;
            m = mensaje;
            t = para;
            s = sucursal;
        }
    }
    public chat () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession=true)]
    public List<c> gm(string i) {
        CUsuario usuario= (CUsuario)Usuario.GetInstance(false);
        if (usuario == null)
        {
            System.Threading.Thread.Sleep(3000);
            return null;
        }

        List<c> chat= new List<c>();
        char[] delimiterChars = { ' ', ',', '.', ':', '\t' };
        Control control = new Control();

        using (CConector conector = new CConector()) {

            Query query = new Query("chat2");
            try { Convert.ToInt32(i); } catch { i = "0"; } // no es un numero
            if (i == "0" || string.IsNullOrEmpty(i))
            {
                query["i"]= "MAX(id)";
                chat.Add(new c(conector.QueryString(query.GetSelect(""))));
            } else {
                query += "digitador";
                query += "texto";
                query += "id";
                query += "para";
                MySqlDataReader reader = conector.Query(query.GetSelect("id>" + Query.GetValor(i) + " AND reservado IS NULL LIMIT 100"));
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        string msg = reader["texto"].ToString();
                        foreach (string texto in msg.Split(delimiterChars))
                        {
                            try
                            {
                                int numero = Convert.ToInt32(texto);
                                if (numero < 100000000)
                                    msg = msg.Replace(texto, string.Format("<a href='{0}?ods={1}' target='_blank'>{1}</a>", control.ResolveUrl("~/sit/ingreso.aspx"), numero));
                            }
                            catch { }
                        }

                        chat.Add(new c(reader["id"].ToString()
                            , CUsuario.GetNombre(reader["digitador"].ToString())
                            , msg
                            , CUsuario.GetNombre(reader["para"].ToString())
                            , CUsuario.GetCACUsuario(reader["digitador"].ToString())
                            ));
                    }
                }
            }

            // actualizamos el status del chat.
            query = new Query("chat_status");
            query["fecha"] = "SYSDATE()";

            string id = conector.QueryString(query.GetSelect("usuario=" + usuario.GetID()));
            if (string.IsNullOrEmpty(id))
            {
                query["usuario"] = usuario.GetID();
                query["nombre"] = usuario.GetNombre();
                query["cac"] = Shared.Get(usuario.GetCaCPrincipal()).Nombre;
                conector.QueryMod(query.GetInsert());
            }
            else
            {
                conector.QueryMod(query.GetUpdate("usuario=" + usuario.GetID()));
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
            msg=HttpUtility.HtmlEncode(msg);

            Query query = new Query("chat2");

            query["fecha"] = "SYSDATE()";
            query["digitador"]= usuario.GetID();
            query["texto"]= msg;
            query["para"] = CUsuario.GetIdUsuario(t);

            conector.QueryMod(query.GetInsert());
        }
    }
}
