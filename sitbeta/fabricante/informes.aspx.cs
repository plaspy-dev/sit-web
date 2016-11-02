using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;
using System.Text;
using System.Data;

public partial class fabricante_informes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        SetDataSource();
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        if(!string.IsNullOrEmpty(usuario["marcas"]))
            SMarca.SelectParameters["marcas"].DefaultValue = usuario["marcas"];
        SMarca.SelectParameters["grupo"].DefaultValue = usuario.GetGrupo().ToString();

        if (!IsPostBack)
        {
            List<Consulta> todas = Consulta.GetFabricante();
            List<Consulta> consultas=new List<Consulta>();
            List<Shared> marcas = Shared.Get(Shared.Tipos.Marcas);

            foreach (Consulta info in todas) {

                try
                {
                    string nombre= info.Atributos["marca"].ToLower();
                    bool found = false;
                    foreach (string smarca in nombre.Split(',')) {
                        Shared marca = marcas.Find(x => x.Nombre.ToLower() == nombre);
                        if (marca == null || !usuario.CanAccessMark(marca.Id))
                            continue;
                        found = true;
                    }
                    if (!found)
                        continue;
                } catch { } // no tiene el atributo marca
                consultas.Add(info);
            }

            DConsulta.DataSource = consultas;
            DConsulta.DataBind();

            Consulta fabricante= consultas.Find(x => x.Nombre.ToLower() == "fabricante");
            Utilidades.SelectInDropDown(DConsulta, Conector.GetCookie("fab", fabricante==null ? "" : fabricante.Id));

            THasta.Text = DateTime.Now.ToShortDateString();
            TDesde.Text = DateTime.Now.AddDays(-30).ToShortDateString();
        }
    }

    public void SetDataSource() {

        Consulta consulta = Consulta.GetFabricante().Find(x => x.Id == DConsulta.SelectedValue);
        if (consulta == null)
            return;

        string condicion = "";
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if (!usuario.CanAdmin())
        {
            if (usuario["marcas"] == null)
            {
                return;
            }
            condicion += " AND modelo.parametro1 IN (" + usuario["marcas"] + ")";
        }
        SResultados.SelectCommand = consulta.FinalQuery + condicion;
    }

    protected void BRealizar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        try
        {
            if (!IsValid)
                return;
        } catch { }

        DateTime desde = Convert.ToDateTime(TDesde.Text);
        DateTime hasta = Convert.ToDateTime(THasta.Text);

        TimeSpan span = hasta - desde;
        if (span.TotalDays > 30)
        {
            THasta.Focus();
            LMensaje.Text = "Por favor ingrese un rango de fechas menor a 30 días";
            LMensaje.ForeColor = System.Drawing.Color.Red;
            GResultados.Visible = false;
            LTotal.Text = "";
            return;
        }

        Consulta consulta = Consulta.GetFabricante().Find(x => x.Id == DConsulta.SelectedValue);
        if (consulta== null)
            return;

        string condicion = "";
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if (!usuario.CanAdmin())
        {
            if (usuario["marcas"] == null)
            {
                return;
            }
            condicion += " AND modelo.parametro1 IN (" + usuario["marcas"] + ")";
        }
        Conector.SetCookie("fab", DConsulta.SelectedValue);

        Title = consulta.Nombre;
        GResultados.Columns.Clear();

        for (int i = 0; i < consulta.Columnas.Count; i++)
        {
            Regex reg = new Regex("[^a-zA-Z0-9]");
            if (consulta.Columnas[i].Valor == "$ods.numero") // es el numero de la ODS
            {
                HyperLinkField field = new HyperLinkField();
                field.SortExpression =
                    field.DataTextField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");
                field.HeaderText = consulta.Columnas[i].Titulo;
                field.DataNavigateUrlFormatString = "~/Fabricante/ODS?ods={0}";
                field.DataNavigateUrlFields = new string[] { field.DataTextField };
                field.Target = "_blank";
                field.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                GResultados.Columns.Add(field);
            }
            else
            { // es otro campo cualquiera
                BoundField bound = new BoundField();
                bound.SortExpression =
                    bound.DataField = reg.Replace(consulta.Columnas[i].Titulo.Normalize(NormalizationForm.FormD), "");
                bound.HeaderText = consulta.Columnas[i].Titulo;
                switch (consulta.Columnas[i].Tipo)
                {
                    case Consulta.Columna.Tipos.Fecha:
                        bound.DataFormatString = "{0:d}";
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.FechaHora:
                        bound.ItemStyle.Wrap = false;
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.Entero:
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                    case Consulta.Columna.Tipos.Real:
                        bound.DataFormatString = "{0:#,#}";
                        bound.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        break;
                }
                GResultados.Columns.Add(bound);
            }
        }

#if DEBUG
        LMensaje.Text = consulta.FinalQuery + condicion;
#endif
        SResultados.SelectCommand = consulta.FinalQuery + condicion;
        GResultados.Visible = true;

        ((ing)Master).SetPrintFilePost(GResultados.Rows.Count>0 ? "informe.html" : "", false);

        /*
        CConector conector = tabla.GetConector();
        TablasH parser = new TablasH();

        MySqlDataReader reader = conector.Query("SELECT ingreso FROM fechas WHERE id=" + parser.m_naLimites[0].ToString());
        if (reader != null && reader.Read())
        {

            DateTime limite = (DateTime)reader[0];
            if (desde < limite) // esta mezclado
            {
                if (hasta < limite)
                    // ambas fechas estan en el historico
                    szQuery = parser.ParseQuery(szQuery, 1);
                else
                    szQuery = parser.BuildFullQuery(szQuery);
            }
        }
        tabla.SetQuery(szQuery);

        tabla.FillGrilla(GResultados, false);
        // LResultados.Text = "";
        LResultados.Text = (tabla.GetNumero() - 1) + " Resultados";
        HDescargar.Visible = tabla.GetNumero() > 1;
        HTxt.Visible = tabla.GetNumero() > 1;
        GResultados.EmptyDataText = "No se encontraron resultados";*/
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
        print.Contenido = print.Contenido.Replace("$szFechaActual$", DateTime.Now.ToString());
    }
}
