using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using SDG.Componentes;

public partial class archivos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["marca"]))
        {
            string archivo = System.Configuration.ConfigurationManager.AppSettings["archivosAlmacen"] + Request.QueryString["marca"] + ".xls";
            CUsuario usuario = (CUsuario)Usuario.GetUsuario();
            if (usuario.CanAccess(Request.QueryString["marca"])
                && File.Exists(archivo))
            {
                try
                {
                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + Request.QueryString["marca"] + ".xls");
                    Response.Flush();
                    Response.WriteFile(archivo);
                    Response.End();
                    return;
                }
                catch
                {

                }
            }
        }
        throw new HttpException(404, "No se encontro el archivo");
    }
}
