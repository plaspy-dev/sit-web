using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class administrador_consulta : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {

            /*Consulta temp = Serializar.DesSerializeXML<Consulta>(Shared.Get("22154").Descripcion, false, false);
            temp.Id = "5";*/

            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            BMigrate.Visible = Configuracion.DEBUG && usuario.Login=="fredy";
            ViewState["consulta"] = new Consulta();

            foreach (Consulta.Tipo info in (Consulta.Tipo[])Enum.GetValues(typeof(Consulta.Tipo)))
                DTipo.Items.Add(new ListItem(info.ToString(), ((int)info).ToString()));

            if (string.IsNullOrEmpty(Request.QueryString["t"])) {
                DTipo_SelectedIndexChanged(sender, e);
            } else {
                foreach (Consulta.Columna.Tipos info in (Consulta.Columna.Tipos[])Enum.GetValues(typeof(Consulta.Columna.Tipos)))
                {
                    if (info == Consulta.Columna.Tipos.NoHtmlEncode)
                        continue;
                    DTipoA.Items.Add(new ListItem(info.ToString()));
                }

                foreach (Consulta.Columna.Enabled info in (Consulta.Columna.Enabled[])Enum.GetValues(typeof(Consulta.Columna.Enabled))) {
                    LParametros.Items.Add(new ListItem(info.ToString(), ((int)info).ToString()));
                }

                R.DataSource = Consulta.Variable.Get();
                R.DataBind();

                DTipo.SelectedValue = Request.QueryString["t"];

                PConsulta.Visible = Convert.ToInt32(DTipo.SelectedValue) == (int)Consulta.Tipo.Planilla;
                PClaims.Visible= Convert.ToInt32(DTipo.SelectedValue) == (int)Consulta.Tipo.Claim || Convert.ToInt32(DTipo.SelectedValue) == (int)Consulta.Tipo.Fabricante;
                PEstado.Visible= Convert.ToInt32(DTipo.SelectedValue) == (int)Consulta.Tipo.Claim;

                List<Consulta> consultas= GetConsultas();
                LPlanilla.DataSource = consultas;
                LPlanilla.DataBind();
                if(!string.IsNullOrEmpty(Request.QueryString["c"]))
                {
                    LPlanilla.SelectedValue = Request.QueryString["c"];
                    SelectQuery(consultas.Find(x => x.Id == LPlanilla.SelectedValue));
                }
            }
        }
    }

    public void SelectQuery(Consulta consulta) {

        BCancelarE_Click(null, null);

        if (consulta==null)
            return;

        if (PConsulta.Visible)
        {
            string[] usuarios = (string.IsNullOrEmpty(consulta.Usuarios) ? "" : consulta.Usuarios).Split(',');
            LUsuarios.DataBind();
            foreach (ListItem item in LUsuarios.Items)
            {
                item.Selected = string.IsNullOrEmpty(consulta.Usuarios) || usuarios.Contains(item.Value);
            }

            string[] grupos = (string.IsNullOrEmpty(consulta.Grupos) ? "" : consulta.Grupos).Split(',');
            LGrupos.DataBind();
            foreach (ListItem item in LGrupos.Items)
            {
                item.Selected = grupos.Contains(item.Value);
            }

            foreach (ListItem item in LParametros.Items)
            {
                int valor = Convert.ToInt32(item.Value);
                item.Selected = (consulta.Enabled & valor) == valor;
            }
        }
        else if (PClaims.Visible)
        {
            if (Convert.ToInt32(DTipo.SelectedValue) == (int)Consulta.Tipo.Fabricante)
            {
                string marca = "";
                if (consulta.Atributos.ContainsKey("marca"))
                    marca = consulta.Atributos["marca"];
                string[] marcas = marca.Split(',');
                LMarcas.DataBind();
                foreach (ListItem item in LMarcas.Items)
                {
                    item.Selected = string.IsNullOrEmpty(marca) || marcas.Contains(item.Text);
                }
            }
            else if (consulta.Atributos.ContainsKey("marcas"))
            {
                string[] marcas = consulta.Atributos["marcas"].Split(',');
                LMarcas.DataBind();
                foreach (ListItem item in LMarcas.Items)
                {
                    item.Selected = marcas.Contains(item.Text);
                }
            }
            if (PEstado.Visible)
            {
                string estadoFinal = "";
                if (consulta.Atributos.ContainsKey("estadofinal"))
                    estadoFinal = consulta.Atributos["estadofinal"];

                string[] estados = consulta.Atributos["estadofinal"].Split(',');
                LEstados.DataBind();
                foreach (ListItem item in LEstados.Items)
                {
                    item.Selected = string.IsNullOrEmpty(estadoFinal) || estados.Contains(item.Text);
                }
            }
        }

        TNombre.Text =
            LTitulo.Text = consulta.Nombre.Trim();
        TQuery.Text = consulta.Query.Trim();
        GColumnas.DataSource = consulta.Columnas;
        GColumnas.DataBind();

        GExtra.DataSource = consulta.Atributos;
        GExtra.DataBind();

        BDescargar.Visible = true;
        ViewState["consulta"] = consulta;
    }

    public List<Consulta> GetConsultas() {
        switch ((Consulta.Tipo)Convert.ToInt32(DTipo.SelectedValue))
        {
            case Consulta.Tipo.Planilla:
                return Consulta.GetConsultas();
            case Consulta.Tipo.Claim:
                return Consulta.GetClaims();
            case Consulta.Tipo.Fabricante:
                return Consulta.GetFabricante();
        }
        return null;
    }

    protected void DTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?t=" + DTipo.SelectedValue);
    }

    protected void LPlanilla_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?t=" + DTipo.SelectedValue + "&c=" + LPlanilla.SelectedValue);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        Consulta consulta = (Consulta)ViewState["consulta"];

        consulta.Nombre = TNombre.Text;
        consulta.Query = TQuery.Text;
        bool todos = true;
        bool ninguno = true;

        if (PConsulta.Visible)
        {
            consulta.Usuarios = "0";
            todos = true;
            foreach (ListItem item in LUsuarios.Items)
            {
                if (item.Selected)
                {
                    ninguno = false;
                    consulta.Usuarios += "," + item.Value;
                } else todos = false;
            }
            if (todos)
                consulta.Usuarios = null;
            else if (ninguno)
                consulta.Usuarios = "-1";

            consulta.Grupos = "0";
            foreach (ListItem item in LGrupos.Items)
            {
                if (item.Selected)
                    consulta.Grupos += "," + item.Value;
            }
            if (consulta.Grupos == "0")
                consulta.Grupos = null;

            consulta.Enabled = 0;
            foreach (ListItem item in LParametros.Items)
            {
                if (item.Selected)
                    consulta.Enabled |= Convert.ToInt32(item.Value);
            }
        } else if (PClaims.Visible) {
            if (Convert.ToInt32(DTipo.SelectedValue) == (int)Consulta.Tipo.Fabricante)
            {
                string marca = "0";
                consulta.Atributos.Remove("marca");
                todos = true;
                ninguno = true;
                foreach (ListItem item in LMarcas.Items)
                {
                    if (item.Selected)
                    {
                        ninguno = false;
                        marca += "," + item.Value;
                    }
                    else todos = false;
                }
                if (todos)
                    marca = "0";
                else if (ninguno)
                    marca = "-1";
                if (marca != "0")
                    consulta.Atributos["marca"] = marca;
            } else {
                string marca = "0";
                consulta.Atributos.Remove("marcas");

                foreach (ListItem item in LMarcas.Items)
                {
                    if (item.Selected)
                        marca += "," + item.Value;
                }
                if (marca != "0")
                    consulta.Atributos["marcas"] = marca;
            }
            if (PEstado.Visible)
            {
                todos = true;
                ninguno = true;
                string estadosFinales = "0";
                consulta.Atributos.Remove("estadofinal");

                foreach (ListItem item in LEstados.Items)
                {
                    if (item.Selected)
                    {
                        ninguno = false;
                        estadosFinales += "," + item.Value;
                    } else todos = false;
                }
                if (todos)
                    estadosFinales = "0";
                else if (ninguno)
                    estadosFinales = "-1";
                if (estadosFinales != "0")
                    consulta.Atributos["estadofinal"] = estadosFinales;
            }
        }

        if ((!string.IsNullOrEmpty(consulta.Usuarios) || !string.IsNullOrEmpty(consulta.Grupos)) && consulta.Atributos.ContainsKey("permisos")) { // eliminamos los permisos anteriores en caso que existan
            consulta.Atributos.Remove("permisos");
        }
        // aqui guardamos el archivo
        using (CConector conector = new CConector()) {
            Query query = new Query("shared");

            query["nombre"] = consulta.Nombre;
            query["descripcion"] = Serializar.SerializeXML(consulta, false, false);
            query["parametro1"] = DTipo.SelectedValue;
            query["nReservado"] = (int)Shared.Tipos.Consultas;

            if (string.IsNullOrEmpty(consulta.Id))
            {
                if (conector.QueryMod(query.GetInsert()) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            } else {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(consulta.Id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
        }

        Consulta.CleanConsultas();
        BCancelar_Click(sender, e);
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?t=" + DTipo.SelectedValue);
    }

    protected void BAgregar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        string index = (string)ViewState["i"];
        Consulta consulta = (Consulta)ViewState["consulta"];

        if (PColumnas.Visible)
        {
            Consulta.Columna columna = new Consulta.Columna();
            columna.Titulo = TTitulo.Text;
            columna.Tipo = (Consulta.Columna.Tipos)Enum.Parse(typeof(Consulta.Columna.Tipos), DTipoA.SelectedValue);
            columna.Valor = TValor.Text;
            if (!CEncode.Checked)
                columna.Tipo |= Consulta.Columna.Tipos.NoHtmlEncode;
            columna.CssClass = TCssClass.Text;
            columna.Visible = CVisible.Checked;
            columna.DisplayOnPrint = CVisiblePrint.Checked;

            int pos = -1;
            if (TNumero.Text.Length > 0) 
                pos = Convert.ToInt32(TNumero.Text)-1;

            if (pos > consulta.Columnas.Count)
                pos = -1;

            if (!string.IsNullOrEmpty(index))
                consulta.Columnas.RemoveAt(Convert.ToInt32(index));

            if (pos == -1) {
                consulta.Columnas.Add(columna);
            } else {
                consulta.Columnas.Insert(pos, columna);
            }

            GColumnas.DataSource = consulta.Columnas;
            GColumnas.DataBind();

            TTitulo.Focus();
        } else {
            Regex reg = new Regex("[^a-zA-Z0-9]");
            if (!string.IsNullOrEmpty(index))
                consulta.Atributos.Remove(index);
            consulta.Atributos[reg.Replace(TETitulo.Text.Normalize(NormalizationForm.FormD), "")] = TEValor.Text;
            GExtra.DataSource = consulta.Atributos;
            GExtra.DataBind();

            TETitulo.Focus();
        }
        BCancelarE_Click(sender, e);
    }

    protected void BCancelarE_Click(object sender, EventArgs e)
    {
        BAgregar.Text = "Agregar";
        TTitulo.Text = "";
        DTipoA.SelectedIndex = 0;
        CVisible.Checked = true;
        CEncode.Checked = true;
        CVisiblePrint.Checked = false;
        TValor.Text = "";
        GColumnas.SelectedIndex = -1;
        TNumero.Text = "";

        GExtra.SelectedIndex = -1;
        TETitulo.Text = "";
        TEValor.Text = "";

        ViewState["i"] = null;

        PColumnas.Visible = RCampo.Checked;
        PExtra.Visible = RExtra.Checked;
    }

    protected void RCampo_CheckedChanged(object sender, EventArgs e)
    {
        RExtra.Checked = !RCampo.Checked;
        BCancelarE_Click(sender, e);
    }

    protected void RExtra_CheckedChanged(object sender, EventArgs e)
    {
        RCampo.Checked = !RExtra.Checked;
        BCancelarE_Click(sender, e);
    }

    public static string SerializeXML(object objeto)
    {
        if (objeto == null)
            return null;
        StringBuilder builder = new StringBuilder();
        XmlSerializer s = new XmlSerializer(objeto.GetType());
        using (StringWriter writer = new StringWriter(builder))
        {
            s.Serialize(writer, objeto);
        }
        return builder.ToString();
    }

    protected void BDescargar_Click(object sender, EventArgs e)
    {
        // Descargarmos la consulta actual
        Consulta consulta = (Consulta)ViewState["consulta"];
        Response.Clear();
        Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(consulta.Nombre) + ".xml");
        Response.ContentType = "text/xml";
        Response.Write(Serializar.SerializeXML(consulta, false, false, false));
        Response.End();
    }

    protected void BUpload_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using (StreamReader reader = new StreamReader(FUpload.FileContent, true)) 
            SelectQuery(Serializar.DesSerializeXML<Consulta>(reader.ReadToEnd(), false, false));
    }

    protected void BDelete_Click(object sender, EventArgs e)
    {
        Consulta consulta = (Consulta)ViewState["consulta"];

        using (CConector conector = new CConector())
        {
            Query query = new Query("shared");

            if (conector.QueryMod(query.GetDelete("id=" + Query.GetValor(consulta.Id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }
        }
        Consulta.CleanConsultas();
        BCancelar_Click(sender, e);
    }

    protected void GColumnas_SelectedIndexChanged(object sender, EventArgs e)
    {
        Consulta consulta = (Consulta)ViewState["consulta"];

        int index= GColumnas.SelectedIndex;
        BCancelarE_Click(sender, e);
        GColumnas.SelectedIndex = index;

        ViewState["i"] = index.ToString();
        
        Consulta.Columna columna = consulta.Columnas[index];

        TNumero.Text = (index+1).ToString();
        TTitulo.Text= columna.Titulo;
        DTipoA.SelectedValue = (columna.Tipo & ~Consulta.Columna.Tipos.NoHtmlEncode).ToString();
        TValor.Text= columna.Valor;
        CEncode.Checked = !columna.Tipo.HasFlag(Consulta.Columna.Tipos.NoHtmlEncode);
        TCssClass.Text= columna.CssClass;
        CVisible.Checked= columna.Visible;
        columna.DisplayOnPrint = CVisiblePrint.Checked;

        TTitulo.Focus();
    }

    protected void GColumnas_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        Consulta consulta = (Consulta)ViewState["consulta"];
        consulta.Columnas.RemoveAt(e.RowIndex);
        GColumnas.DataSource = consulta.Columnas;
        GColumnas.DataBind();
        TTitulo.Focus();

        BCancelarE_Click(sender, e);
    }

    protected void GExtra_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        Consulta consulta = (Consulta)ViewState["consulta"];
        consulta.Atributos.Remove(e.Keys[0].ToString());
        GExtra.DataSource = consulta.Atributos;
        GExtra.DataBind();
        TETitulo.Focus();

        BCancelarE_Click(sender, e);
    }

    protected void GExtra_SelectedIndexChanged(object sender, EventArgs e)
    {
        Consulta consulta = (Consulta)ViewState["consulta"];

        int index = GExtra.SelectedIndex;
        BCancelarE_Click(sender, e);
        GExtra.SelectedIndex = index;

        TETitulo.Text = GExtra.DataKeys[index].Value.ToString();
        ViewState["i"] = TEValor.Text;
        TEValor.Text = consulta.Atributos[TETitulo.Text];

        TETitulo.Focus();
    }

    public bool Migrate(Consulta.Tipo tipo) {
        List<Consulta> consultas= Consulta.GetOldConsultas(tipo);
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            foreach (Consulta consulta in consultas)
            {
                Query query = new Query("shared");

                query["nombre"] = consulta.Nombre;
                query["descripcion"] = Serializar.SerializeXML(consulta, false, false);
                query["parametro1"] = (int)tipo;
                query["nReservado"] = (int)Shared.Tipos.Consultas;

                if (conector.QueryMod(query.GetInsert()) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return false;
                }
            }
            conector.Commit();
        }
        return true;
    }

    protected void BMigrate_Click(object sender, EventArgs e)
    {
        if (Migrate(Consulta.Tipo.Planilla) && Migrate(Consulta.Tipo.Claim) && Migrate(Consulta.Tipo.Fabricante)) {
            Consulta.CleanConsultas();
            BCancelar_Click(sender, e);
        }
    }
}