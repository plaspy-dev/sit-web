using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Collections;
using SDG.Componentes;

public partial class modificaciones : System.Web.UI.UserControl
{
    class Mods
    {
        protected string _usuario;
        protected string _fecha;

        public Mods(string usuario, string fecha)
        {
            _fecha = fecha;
            _usuario = usuario;
        }

        public string Usuario { get { return _usuario; } }
        public string Fecha { get { return _fecha; } }
    }

    protected string _idModificacion="";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Update();
        }
    }

    public void Update()
    {
        if (string.IsNullOrEmpty(IdModificacion))
            return;

        using (CConector conector = new CConector())
        {
            Query query = new Query("modificacionesweb");

            query["usuario"] = "usuariocc.nombre";
            query["fecha"] = "modificacionesweb.fecha";
            string url = HttpContext.Current.Request.Url.AbsolutePath.Replace(HttpContext.Current.Request.ApplicationPath, "~");
            string condicion = "modificacionesweb.id=" + Query.GetValor(IdModificacion);

            condicion += " AND modificacionesweb.url=" + Query.GetValor(url);
            condicion += " ORDER BY modificacionesweb.fecha";

            MySqlDataReader reader = conector.Query(query.GetSelect(condicion, "LEFT JOIN usuariocc ON (usuariocc.id=modificacionesweb.usuario)"));
            if (reader != null)
            {
                PModificaciones.Visible = false;
                if (reader.Read())
                {
                    PModificaciones.Visible = true;
                    GModificaciones.EmptyDataText = "";
                    LCreadoPor.Text = reader["usuario"].ToString();
                    LFechaCreacion.Text = reader["fecha"].ToString();
                }
                ArrayList lista = new ArrayList();
                while (reader.Read())
                {
                    if (LModificadoPor.Text.Length != 0)
                    {
                        lista.Add(new Mods(LModificadoPor.Text, LFechaModificacion.Text));
                    }
                    LModificadoPor.Text = reader["usuario"].ToString();
                    LFechaModificacion.Text = reader["fecha"].ToString();
                }
                PMasModificaciones.Visible = lista.Count != 0;
                GModificaciones.DataSource = lista;
                GModificaciones.DataBind();
            }
        }
    }

    public string IdModificacion
    {
        set { _idModificacion = value; Update(); }
        get { return _idModificacion; }
    }
}
