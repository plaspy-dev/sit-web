using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class movil_MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            LTitulo.Text = Page.Title;
            RM.DataSource= GetMenu(usuario.GetFullMenu().Where(x=> x.Visible && usuario.GetPermisosRaiz(x.URL)>0 && x.Parent!="__no__").ToList());
            RM.DataBind();
            // solo hacemos visible las opciones si tiene algun contenido
            m.Visible = O.Visible = m.Controls.Count > 1;
        }
        Session["parametros"] = null;
    }

    public string GetURL(object url) {

        string finalurl = (string)url;
        if (string.IsNullOrEmpty(finalurl))
            return finalurl;
        HttpContextWrapper wrapper = new HttpContextWrapper(HttpContext.Current);
        System.Web.Routing.RequestContext requestContext = new System.Web.Routing.RequestContext(wrapper, new RouteData());

        bool seleccionado= ((Page)HttpContext.Current.Handler).AppRelativeVirtualPath==finalurl;
        try { finalurl = RouteTable.Routes.GetVirtualPath(requestContext, finalurl, null).VirtualPath; } catch { } // tratamos de encontrar la ruta virtual 
        if (finalurl.Length > 0 && finalurl != "~" && !finalurl.Contains("?"))
            finalurl += Session["parametros"] == null ? "" : Session["parametros"].ToString();
        return finalurl;
    }

    public List<CURLs> GetMenu(List<CURLs> lista) {

        List<CURLs> newlista = new List<CURLs>();
        newlista.AddRange(lista.Where(x=>x.Visible));
        lista = newlista;
        string currentParent="";
        for (int i = 0; i < lista.Count; i++) {
            if (currentParent != lista[i].Parent) {
                currentParent = lista[i].Parent;
                lista.Insert(i, new CURLs(null, currentParent, null));
                i++;
            }
        }
        lista.Add(new CURLs(null, "", null));
        lista.Add(new CURLs("~/Contrasena", "Contraseña", null));
        lista.Add(new CURLs("~/Default.aspx?end=1", "Salir", null));
        return lista;
    }
}
