using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Collections;

public partial class fabricante_imei : System.Web.UI.Page
{
    class resultados
    {

        string m_szMIN;
        string m_szODS;
        string m_szIngreso;

        public resultados(string min, string ods, string ingreso)
        {

            m_szMIN = min;
            m_szODS = ods;
            m_szIngreso = ingreso;
        }

        public string MIN
        {
            get
            {
                return m_szMIN;
            }
        }
        public string ODS
        {
            get
            {
                return m_szODS;
            }
        }
        public string Ingreso
        {
            get
            {
                return m_szIngreso;
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        if (!IsPostBack)
            LMensaje.Text = Request["mensaje"];
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        Panel2.Visible = false;
        using (CConector conector = new CConector())
        {
            TablasH parser = new TablasH();
            string texto = TIMEI.Text.Replace("'", "").Replace("\"", "");
            MySqlDataReader reader = conector.Query(parser.BuildFullQuery("SELECT telefono.numero AS 'MIN',ods.numero AS ODS,DATE_FORMAT(fechas.ingreso,'%d/%m/%Y') AS Ingreso FROM ods LEFT JOIN telefono ON (telefono.id=ods.numero) LEFT JOIN descripcion ON (descripcion.id=ods.numero) LEFT JOIN fechas ON (fechas.id=ods.numero) WHERE telefono.esn='IMEI:" + texto + "' ORDER BY fechas.ingreso ASC"));
            ArrayList resultado = new ArrayList();
            LMensaje.Text = "";

            if (reader != null)
            {
                while (reader.Read())
                {
                    resultado.Add(new resultados(
                        reader["MIN"].ToString(),
                        reader["ODS"].ToString(),
                        reader["Ingreso"].ToString()));
                }
                if (resultado.Count == 0)
                {
                    LMensaje.Text = "No se encontraron resultados para el IMEI '" + TIMEI.Text + "'";
                }
            }
            else
            {
                LMensaje.Text = conector.LastError;
            }
            GResultados.DataSource = resultado;
            GResultados.DataBind();
            Panel2.Visible = resultado.Count > 0;
        }
    }
}
