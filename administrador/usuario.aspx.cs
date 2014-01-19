using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Configuration;

public partial class administrador_usuario : System.Web.UI.Page
{
    [Serializable]
    public class Horario
    {
        public int Dia { get; set; }
        public string Desde { get; set; }
        public string Hasta { get; set; }
        public bool Activo { get; set; }
        public string NombreDia
        {
            get
            {
                return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(CultureInfo.CurrentCulture.DateTimeFormat.DayNames[Dia]);
            }
        }

        public Horario(int dia)
        {
            Dia = dia;
            Activo = true;
            Desde = "00:00";
            Hasta = "23:59";
        }

        public Horario(int dia, string desde, string hasta)
        {

            Dia = dia;
            Desde = desde;
            Hasta = hasta;
            Activo = true;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack) {
            TNombres.Focus();
            CUsuario usuario = (CUsuario) Usuario.GetUsuario();

            BAceptar.Enabled = usuario.CanInsert();
            GUsuarios.Columns[1].Visible = usuario.CanDelete();
            GUsuarios.Columns[0].Visible = usuario.CanUpdate();

            TExpira.Text = DateTime.Now.AddDays(90).ToShortDateString();

            List<Horario> horario = new List<Horario>();
            for (int i = 0; i < 7; i++)
                horario.Add(new Horario(i));

            RHorario.DataSource = horario;
            RHorario.DataBind();
        }
    }
    protected void GUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        RContrasena.Enabled = false;
        ViewState["id"]= GUsuarios.SelectedDataKey.Value.ToString();
        CConector.SelectInComboText(DGrupos, Utilidades.GetGridCellText(GUsuarios, "Grupo", GUsuarios.SelectedIndex));
        CConector.SelectInComboText(DCAC, Utilidades.GetGridCellText(GUsuarios, "CAC", GUsuarios.SelectedIndex));
        TNombres.Text = Utilidades.GetGridCellText(GUsuarios, "Nombres", GUsuarios.SelectedIndex);
        TUsuario.Text = Utilidades.GetGridCellText(GUsuarios, "Usuario", GUsuarios.SelectedIndex);
        TExpira.Text = Utilidades.GetGridCellText(GUsuarios, "Expira", GUsuarios.SelectedIndex);
        CCambiar.Checked = Utilidades.GetGridCellText(GUsuarios, "Cambio contraseña", GUsuarios.SelectedIndex).Length==0;

        using (CConector conector = new CConector()) {

            Query query = new Query("usuarios");
            
            query += "documento";
            query += "expira";
            query += "archivo";
            query += "nuevo_computador";
            query += "descripcion";

            MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ViewState["id"].ToString())));
            if (reader != null && reader.Read()) {

                TDocumento.Text = reader["documento"].ToString();
                TDiasExpiracion.Text = reader["expira"].ToString();
                CExpira.Checked = TDiasExpiracion.Text.Length > 0 && TDiasExpiracion.Text != "0";
                CArchivo.Checked = reader["archivo"].ToString() == "1";
                CEquipo.Checked= reader["nuevo_computador"].ToString() == "1";
                foreach (string cac in reader["descripcion"].ToString().Split(',')) {
                    if (cac != DCAC.SelectedValue)
                    {
                        if (TCACs.Text.Length > 0)
                            TCACs.Text += ",";
                        TCACs.Text += Shared.Get(cac).Nombre;
                    }
                }
            }
            GCACs.DataBind();

            List<Horario> horario = new List<Horario>();
            for (int i = 0; i < 7; i++)
            {
                Horario info = new Horario(i);
                info.Activo = false;
                horario.Add(info);
            }

            CTodosLosDias.Checked = true;


            query = new Query("usuariosh");
            
            query += "dia";
            query += "entrada";
            query += "salida";

            reader = conector.Query(query.GetSelect("usuario=" + Query.GetValor(ViewState["id"].ToString())));
            if (reader != null) {
                while (reader.Read()) {
                    
                    CTodosLosDias.Checked = false;
                    Horario info = horario[Convert.ToInt32(reader["dia"])];
                    info.Activo = true;
                    info.Desde = reader["entrada"].ToString().PadLeft(2,'0') + ":00";
                    info.Hasta = reader["salida"].ToString().PadLeft(2, '0') + ":00";
                }
            }

            if (CTodosLosDias.Checked)
            {
                for (int i = 0; i < 7; i++)
                    horario[i].Activo = true;
            }

            RHorario.DataSource = horario;
            RHorario.DataBind();
        }

        ((ing)Master).SetModificacion(ViewState["id"].ToString());
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        Query query = new Query("usuarios");
        using (CConector conector = new CConector())
        {
            string id = (string)ViewState["id"];
            string szQuery;
            string mensaje;
            conector.StartTransaction();

            // los cacs adicionales
            string cacs = DCAC.SelectedValue;
            foreach (GridViewRow row in GCACs.Rows)
            {
                CheckBox check = (CheckBox)row.FindControl("CR");
                if (check.Checked)
                {
                    if (cacs.Length > 0)
                        cacs += ",";
                    cacs += GCACs.DataKeys[row.RowIndex].Value.ToString();
                }
            }

            query["nombre"] = TNombres.Text;
            query["login"] = TUsuario.Text;
            query["grupo"] = DGrupos.SelectedValue;
            query["documento"] = TDocumento.Text;
            query["expira"] = CExpira.Checked ? TDiasExpiracion.Text : "";
            query["archivo"] = CArchivo.Checked ? "1" : "";
            query["nuevo_computador"] = CEquipo.Checked ? "1" : "";
            query["descripcion"]= cacs;
            if (CCambiar.Checked)
                query["ucambio"] = "";

            if (TContrasena.Text.Length > 0)
                query.AddCampo("contrasena", "PASSWORD(" + Query.GetValor(TContrasena.Text) + ")", false);

            if (string.IsNullOrEmpty(id))
            {
                szQuery = query.GetInsert();
                mensaje = TNombres.Text + " ingresado";
            }
            else
            {
                szQuery = query.GetUpdate("id=" + Query.GetValor(id));
                mensaje = TNombres.Text + " editado";
            }
            int res = conector.QueryMod(szQuery, true);
            if (res == -1)
                return;
            if (string.IsNullOrEmpty(id))
                id = res.ToString();
            if (conector.InsertModificacionWeb(id) == -1)
                return;


            // agregamos los horarios
            if (conector.QueryMod("DELETE FROM usuariosh WHERE usuario=" + Query.GetValor(id)) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return;
            }
            if (!CTodosLosDias.Checked)
            {
                Query horario = new Query("usuariosh");
                horario["usuario"] = id;
                for (int i = 0; i < RHorario.Items.Count; i++)
                {
                    CheckBox check = (CheckBox)RHorario.Items[i].FindControl("CDia");
                    if (check.Checked)
                    {
                        TextBox desde = (TextBox)RHorario.Items[i].FindControl("TDesde");
                        TextBox hasta = (TextBox)RHorario.Items[i].FindControl("THasta");

                        horario["dia"] = i.ToString();
                        horario["entrada"] = desde.Text.Split(':')[0];
                        horario["salida"] = hasta.Text.Split(':')[0];

                        if (conector.QueryMod(horario.GetInsert()) == -1)
                        {
                            LMensaje.Text = conector.GetLastError();
                            return;
                        }
                    }
                }
            }


            conector.Commit();
            CUsuario.RemoveNombre(id);
            ((ing)Master).SetResultado(mensaje);
        }
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void GCACs_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1)
        {
            string[] valores = TCACs.Text.Split(',');
            for (int i = 0; i < valores.Length; i++)
            {
                CheckBox check = (CheckBox)e.Row.FindControl("CR");
                if (check.Text == valores[i])
                {
                    check.Checked = true;
                }
            }
        }
    }
}
