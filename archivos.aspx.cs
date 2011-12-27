using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class archivos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        CUsuario usuario = CUsuario.GetUsuario();
        if (usuario.CanAccess(Request.QueryString["marca"]))
        {
            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + Request.QueryString["marca"] + ".xls");
            Response.Flush();
            Response.WriteFile("/var/www/htdocs/sit/almacen/" + Request.QueryString["marca"] + ".xls");
            Response.End();
        }
    }
}
