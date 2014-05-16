using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using SDG.Componentes;

public partial class ingreso : System.Web.UI.MasterPage
{
    public class Menu
    {
        private string sURL;
        private string sTitulo;
        public Menu(string ruta, string titulo)
        {
            sURL = ruta;
            sTitulo = titulo;
        }
        public string url
        {
            get
            {
                return sURL;
            }
        }

        public string titulo
        {
            get
            {
                return sTitulo;
            }
        }
        public string clase {
            get {
                return HttpContext.Current.Request.Url.AbsolutePath == HttpContext.Current.Request.ApplicationPath + "/" + sURL.Substring(2) ? "ui-tabs-selected ui-state-active" : "";
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        // de gratis para todos los usuarios
        if (!IsPostBack)
        {
            ArrayList values = new ArrayList();
            values.Add(new Menu("~/ods.aspx", "ODS"));
            if (usuario.GetGrupo()!=3) 
                values.Add(new Menu("~/imei.aspx", "IMEI"));
            if(usuario.CanAccess("Informes")) 
                values.Add(new Menu("~/informes.aspx", "Informes"));
            if (usuario.GetGrupo() != 3) 
                values.Add(new Menu("~/almacen.aspx", "Almacén"));
            if(usuario.GetGrupo() == 1)
                values.Add(new Menu("~/usuarios.aspx", "Usuarios"));
            values.Add(new Menu("~/contrasena.aspx", "Contraseña"));

            RMenu.DataSource = values;
            RMenu.DataBind();

            LUsuario.Text = usuario.GetNombre();
        }
    }
    public void SetExcel(GridView grid) {
        if(grid!=null) {
            ViewState["excelview"] = grid.ClientID;
            HExcel.Visible = true;
        } else HExcel.Visible = false;
    }

    public void HExcel_Click(object sender, EventArgs e)
    {
        GridView grid = (GridView)Utilidades.FindControlForClientId(Controls, ViewState["excelview"].ToString());
        Utilidades.ExportExcel(Response, grid,Page.Title);
    }
}
