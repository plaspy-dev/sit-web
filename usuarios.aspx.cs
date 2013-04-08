using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Odbc;
using System.Data;
using System.Collections;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class usuarios : System.Web.UI.Page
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
            set {
                _marca = value;
            }
        }

        public bool enable
        {
            get
            {
                return _enable;
            }
            set {
                _enable = value;
            }
        }
    }

    protected CUsuario usuario;
    protected ArrayList pMarcas;

    protected void Page_Load(object sender, EventArgs e)
    {
        usuario = (CUsuario)Usuario.GetUsuario();
        pMarcas = (ArrayList)Session["pmarcas"];
        if (usuario.GetGrupo() != 1)
        {
            usuario.Redirect();
        }
        if (!IsPostBack)
        {
            pMarcas= new ArrayList();
            CConector conector = new CConector();
            MySqlDataReader reader = conector.Query("SELECT nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre;");
            if(reader!=null) {
                while(reader.Read()) 
                    pMarcas.Add(new Marcas(reader["nombre"].ToString()));
                pMarcas.Add(new Marcas("Informes"));
            }
            Session["pmarcas"] = pMarcas;
            GMarcas.DataSource = pMarcas;
            GMarcas.DataBind();
        } 
        
        Query query = new Query("usuariosweb");
        
        query+="id";
        query+= "nombre";
        query+= "usuario";
        query+= "grupo";
        query += "ingreso";
        query+= "marcas";

        SqlDataSource1.SelectCommand = query.GetSelect("(estado IS NULL OR estado!=-1) ORDER BY usuario");
    }
    protected int ColumnID(string HeaderText)
    {
        foreach (DataControlFieldHeaderCell cell in GridView1.HeaderRow.Cells)
        {
            if (cell.ContainingField.HeaderText == HeaderText)
                return GridView1.HeaderRow.Cells.GetCellIndex(cell);
        }

        return -1;
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (GridView1.SelectedIndex!=-1)
        {
            m_BCancelar_Click(sender, e);

            m_BInsertar.Text = "Editar";
            m_BEliminar.Visible = true;

            m_HId.Value = GridView1.SelectedDataKey.Value.ToString();
            m_ENombre.Text = HttpUtility.HtmlDecode(GridView1.SelectedRow.Cells[ColumnID("Nombre")].Text);
            m_EUsuario.Text = HttpUtility.HtmlDecode(GridView1.SelectedRow.Cells[ColumnID("Usuario")].Text);
            CConector.SelectInComboText(m_CBGrupo, GridView1.SelectedRow.Cells[ColumnID("Grupo")].Text);
            RequiredFieldValidator3.Enabled = false;

            for (int j = 0; j < pMarcas.Count; j++)
            {
                Marcas info = (Marcas)pMarcas[j];
                info.enable = false;
            }

            string marca = GridView1.SelectedRow.Cells[ColumnID("Marcas")].Text;
            if(marca.Length>0) {
                string []todas=marca.Split(',');
                for(int i=0; i<todas.Length; i++) {
                    for(int j=0; j<pMarcas.Count; j++) {
                        Marcas info= (Marcas) pMarcas[j];
                        if(todas[i]==info.marca) {
                            info.enable = true;
                            break;
                        }
                    }
                }
            }
            GMarcas.DataSource = pMarcas;
            GMarcas.DataBind();
        }
    }

    protected void m_BInsertar_Click(object sender, EventArgs e)
    {
        string consulta;
        string todas = "";
        string mensaje = "Usuario " + m_ENombre.Text;

        Query query = new Query("usuariosweb");
        query["nombre"] = m_ENombre.Text;
        query["usuario"] = m_EUsuario.Text;
        if (m_EContrasena.Text.Length > 0)
            query["contrasena"] = m_EContrasena.Text;
        query["grupo"] = m_CBGrupo.SelectedValue;
        
        for (int i = 0; i < GMarcas.Rows.Count; i++ ) {
            if(((CheckBox)GMarcas.Rows[i].Cells[0].FindControl("Enabled")).Checked) {
                if (todas.Length > 0)
                    todas += ",";
                todas+= GMarcas.Rows[i].Cells[1].Text;
            }
        }
        query["marcas"] = todas;

        if (m_BInsertar.Text == "Nuevo")
        {
            consulta = query.GetInsert();
            mensaje += " ingresado.";
        }
        else
        {
            consulta = query.GetUpdate("id=" + m_HId.Value);
            mensaje += " editado.";
        }
        CConector conector = new CConector();
        if (conector.QueryMod(consulta) == -1)
        {
            m_SMensaje.Text = conector.GetLastError();
        }
        else
        {
            m_BCancelar_Click(sender, e);
            m_SMensaje.Text = mensaje;
        }
    }

    protected void m_BCancelar_Click(object sender, EventArgs e)
    {
        m_ENombre.Text = "";
        m_EContrasena.Text = "";
        m_EConfirmar.Text = "";
        m_EUsuario.Text = "";
        m_HId.Value = "";
        m_CBGrupo.SelectedIndex = 0;
        m_BInsertar.Text = "Nuevo";
        for (int j = 0; j < pMarcas.Count; j++)
        {
            Marcas info = (Marcas)pMarcas[j];
            info.enable = false;
        }
        GMarcas.DataSource = pMarcas;
        GMarcas.DataBind();

        if (sender != GridView1)
        {
            GridView1.SelectedIndex = -1;
            GridView1.DataBind();
        }
        m_SMensaje.Text = "";
        m_BEliminar.Visible = false;
        RequiredFieldValidator3.Enabled = true;
    }

    protected void m_BEliminar_Click(object sender, EventArgs e)
    {
        Query query = new Query("usuariosweb");
        query["estado"] = "-1";
        CConector conector = new CConector();
        if (conector.QueryMod(query.GetUpdate("id=" + GridView1.SelectedDataKey.Value)) == -1)
        {
            m_SMensaje.Text = conector.GetLastError();
        }
        else
        {
            m_BCancelar_Click(sender, e);
            m_SMensaje.Text = "Usuario " + m_ENombre.Text + " eliminado.";
        }
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1) { 
            switch(e.Row.Cells[3].Text) {
                case "1":
                    e.Row.Cells[3].Text = "Administradores";
                    break;
                case "2":
                    e.Row.Cells[3].Text = "Usuarios Estandar";
                    break;
                case "3":
                    e.Row.Cells[3].Text = "Consulta ODS";
                    break;
            }
        }
    }
}

