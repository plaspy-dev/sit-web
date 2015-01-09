using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.IO;
using System.Configuration;

public partial class fabricante_almacen : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)Usuario.GetUsuario();

            // damos acceso al archivo actual
            if (!string.IsNullOrEmpty(Request.QueryString["marca"])) {

                if (usuario.CanAccessMark(Request.QueryString["marca"])) {

                    Shared marca = Shared.Get(Request.QueryString["marca"]);
                    string archivo = Path.Combine(ConfigurationManager.AppSettings["archivosAlmacen"], marca.Nombre + ".xls");
                    if (File.Exists(archivo)) {
                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + marca.Nombre + ".xls");
                        Response.Flush();
                        Response.WriteFile(archivo);
                        Response.End();
                    }
                }
                System.Threading.Thread.Sleep(3000);
                throw new HttpException(404, "No se encontro el archivo");
            }

            List<Shared> marcas = Shared.Get(Shared.Tipos.Marcas);
            List<Shared> usuario_marcas = new List<Shared>();
            foreach (Shared marca in marcas) {
                if (usuario.CanAccessMark(marca.Id))
                {
                    if (File.Exists(Path.Combine(ConfigurationManager.AppSettings["archivosAlmacen"], marca.Nombre + ".xls"))) 
                        usuario_marcas.Add(marca);
                }
            }
            if (usuario_marcas.Count == 1)
            {
                Response.Redirect("~/fabricante/almacen.aspx?marca=" + usuario_marcas[0].Id);
            }

            GMarcas.DataSource = usuario_marcas;
            GMarcas.DataBind();
        }
    }
}
