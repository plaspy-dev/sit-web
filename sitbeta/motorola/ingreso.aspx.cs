using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.EBUS.Motorola;
using SDG.Componentes;

public partial class motorola_ingreso : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance(false);
            if (string.IsNullOrEmpty(Request.QueryString["ods"]) || usuario==null)
                throw new HttpException(404, "Page not found");
            if ((usuario.GetPermisosRaiz("~/sit/ingreso.aspx") & (int)CUsuario.Permisos.Insert) != (int)CUsuario.Permisos.Insert)
                throw new HttpException(403, "Forbidden");
            using (CConector conector = new CConector())
            {
                CreateData.Value = MotorolaUtil.CreateODSMotorola(conector, Request.QueryString["ods"]).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
                // motorola no acepta el HttpUtility.HtmlEncode();
            }
        }
    }
}