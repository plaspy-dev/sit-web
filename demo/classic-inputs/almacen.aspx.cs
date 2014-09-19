using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class almacen : System.Web.UI.Page
{
    public class Marcas
    {
        private string _marca;
        private bool _enable;

        public Marcas(string smarca)
        {
            _marca = smarca;
            _enable = false;
        }

        public Marcas(string smarca, bool benable)
        {
            _marca = smarca;
            _enable = benable;
        }

        public string marca
        {
            get
            {
                return _marca;
            }
            set
            {
                _marca = value;
            }
        }

        public bool enable
        {
            get
            {
                return _enable;
            }
            set
            {
                _enable = value;
            }
        }
    }

    protected CConector conector;
    protected CUsuario usuario;
    protected ArrayList pMarcas;

    protected void Page_Load(object sender, EventArgs e)
    {

        usuario = (CUsuario) Usuario.GetUsuario();
        pMarcas = (ArrayList)Session["pmarcas"];

        if (!IsPostBack)
        {
            pMarcas = new ArrayList();
            conector = new CConector();
            MySqlDataReader reader = conector.Query("SELECT nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre;");
            if (reader != null)
            {
                while (reader.Read())
                {
                    if (usuario.CanAccess(reader["nombre"].ToString()))
                        pMarcas.Add(new Marcas(reader["nombre"].ToString()));
                }
            }
            Session["pmarcas"] = pMarcas;
            GMarcas.DataSource = pMarcas;
            GMarcas.DataBind();
            if (pMarcas.Count == 1)
            {
                Response.Redirect("~/archivos.aspx?marca=" + ((Marcas)pMarcas[0]).marca);
            }
        }
    }
}
