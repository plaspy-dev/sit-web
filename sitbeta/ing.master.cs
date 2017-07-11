using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.IO.Compression;
using SDG.Componentes;

public partial class ing : System.Web.UI.MasterPage
{
    public event EventHandler _ImprimirClicked = null;
    public event EventHandler _ExcelClicked = null;
    public int messageCount = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        // CUsuario.CheckVariables();
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        usuario.CheckVersion(Page);
        if (usuario.EquipoRegistrado() && !UsuarioEquipo.IsIE8orLower(Request.UserAgent))
        {
            if (usuario.GetForceURL().Length != 0)
            {
                CURLs url = new CURLs(usuario.GetForceURL().ToLower(), "", "");
                if (Request.Url.ToString().ToLower().IndexOf(HttpUtility.UrlDecode(url.FullURL).Replace(" ", "+")) == -1)
                {// es la misma
                    Response.Redirect(usuario.GetForceURL());
                    return;
                }
            }
        }

        if (Session["szMensaje"] != null)
        {
            LPagina.Text += " " + Session["szMensaje"].ToString();
            ShowMessage(Session["szMensaje"].ToString());
            Session["szMensaje"] = null;
        }
        else
        {
            LPagina.Text = Page.Title;
        }
        if (Session["szAlerta"] != null)
        {
            LAlerta.Text = Session["szAlerta"].ToString();
            Session["szAlerta"] = null;
        }
        else
        {
            LAlerta.Text = "";
        }

        if (!IsPostBack)
        {
            Type t = Type.GetType("Mono.Runtime");
            if (t != null) // se esta ejecutando en mono
                LMonoFix.Text = string.Format("<script type='text/javascript' src='{0}'></script>", HtmlUtil.GetAbsoluteURLVersion("mono.js"));

            if (SITVersion.IsDebug) {
                LMonoFix.Text += string.Format("<style>.dnombre {{ background-color: yellow; }}</style>");
            }

            LVersion.Text = SITVersion.Number;
            LUsuario.Text = usuario.GetNombre();

            Usuario.Permisos permisos = (Usuario.Permisos)usuario.GetPermisosRaiz("~/almacen/ods.aspx");
            if (permisos != 0)
            {
                List<CUsuario.Devoluciones> lista = usuario.GetDevolucion();
                if (lista.Count > 0)
                {
                    if (permisos.HasFlag(Usuario.Permisos.Insert) && !permisos.HasFlag(Usuario.Permisos.Update)) // verificamos que no tenga nada expirado
                    {
                        CUsuario.Devoluciones info = lista[0];
                        if (info.Solicitud < DateTime.Now.AddMinutes(-CUsuario.MaxMinutesToReturnBackItem))
                        { // el usuario tiene un grupo expirado
                            string url = "~/Almacen/ODS?ods=" + info.ODS;
                            if (Request.Url.AbsolutePath + Request.Url.Query != ResolveUrl(url))
                            {
                                Response.Redirect(url);
                                return;
                            }
                        } else if (info.Solicitud < DateTime.Now.AddMinutes(-CUsuario.MaxMinutesToReturnBackItem / 2)) {
                            LMensaje.Text = "Repuesto pendiente devolución <a href='" + ResolveClientUrl("~/Almacen/ODS") + "?ods=" + info.ODS + "'>" + info.NombreRepuesto + "</a>";
                        }
                    }

                    HDevol.Visible = true;
                    HDevol.Text = string.Format("{0} Devoluci{1}", lista.Count, lista.Count == 1 ? "ón" : "ones");
                    if (lista.Count == 1)
                    {
                        HDevol.NavigateUrl = "~/Almacen/ODS?ods=" + lista[0].ODS;
                    }
                    else {
                        RDevol.Visible = true;
                        RDevol.DataSource = lista;
                        RDevol.DataBind();
                    }
                }
            }

            if (!string.IsNullOrEmpty((string)ViewState["printfile"]) && usuario.CanPrint()) {

                if (Request.QueryString["p"] == "1") {
                    LImprimir_Click(sender, e);
                } else if (Request.QueryString["e"] == "1") {
                    LGuardar_Click(sender, e);
                }
            }
        }
        usuario.CreateMenu(TMenu, Session["parametros"] == null ? "" : Session["parametros"].ToString());
        bool expandido = false;
        foreach (TreeNode nodo in TMenu.Nodes) {
            if (nodo.Expanded.Value) {
                expandido = true;
                break;
            }
        }
        if (!expandido && TMenu.Nodes.Count>0) 
            TMenu.Nodes[0].Expand();
        Session["parametros"] = null;
    }

    public void SetPrintFile(string archivo)
    {
        SetPrintFile(archivo, false);
    }

    public void SetParametros(string parametro) {

        Session["parametros"] = parametro;
    }

    public bool RestoreState() {
        try
        {
            if (!string.IsNullOrEmpty(Request.QueryString["ss"]))
                return Utilidades.RestoreState(c.Controls, Crypt.DesencriptarDES(Request.QueryString["ss"], System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY_2")));
        } catch {}
        return false;
    }

    public void SetSaveFile(bool save) {
        HGuardar.Visible = false;
    }

    public void SetPrintFile(string archivo, bool savestate) {

        HGuardar.NavigateUrl = HImprimir.NavigateUrl = Request.Url.AbsolutePath + Request.Url.Query;
        HImprimir.NavigateUrl += Request.Url.Query.Length == 0 ? "?p=1" : "&p=1";
        HGuardar.NavigateUrl += Request.Url.Query.Length == 0 ? "?e=1" : "&e=1";

        if(savestate) {
            HImprimir.NavigateUrl += "&ss=" + HttpUtility.UrlEncode(Crypt.EncriptarDES(Utilidades.SaveState(c.Controls), System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY_2")));
            HGuardar.NavigateUrl += "&ss=" + HttpUtility.UrlEncode(Crypt.EncriptarDES(Utilidades.SaveState(c.Controls), System.Environment.GetEnvironmentVariable("SIT_WEB_SESSION_KEY_2")));
        }

        ViewState["printfile"] = archivo;
        HGuardar.Visible = HImprimir.Visible = !string.IsNullOrEmpty((string)ViewState["printfile"]) && CUsuario.GetUsuario().CanPrint();
    }

    public void SetPrintFilePost(string archivo) {
        SetPrintFilePost(archivo, true);
    }

    public void SaveFile(GridView grid) {
        ViewState["savegrid"] = grid == null ? null : grid.ID;
        LGuardar.Visible = grid != null && CUsuario.GetInstance().CanPrint();
    }

    public void SetPrintFilePost(string archivo, bool clases)
    {
        ViewState["printfile"] = archivo;
        ViewState["printfile_class"] = clases ? null : "1";
        LGuardar.Visible = LImprimir.Visible = !string.IsNullOrEmpty((string)ViewState["printfile"]) && CUsuario.GetUsuario().CanPrint();
    }

    public void SetODS(string ods, bool express=false) {

        PPropiedades.Visible = 
        UCModSIT.Visible = !string.IsNullOrEmpty(ods);
        HImprimir.NavigateUrl = "~/ODS/Imprimir/" + ods;
        if (express)
            HImprimir.NavigateUrl += "?e=1";
        HImprimir.Visible = Usuario.GetInstance().CanPrint();
        SetParametros("?ods=" + ods);
    }
    public void SetModificacion(string idModificaciones)
    {
        PPropiedades.Visible = 
        MModificaciones.Visible = !string.IsNullOrEmpty(idModificaciones);
        MModificaciones.IdModificacion = idModificaciones;
    }
    public void SetAlerta(string mensaje) {
        if (!ScriptManager.GetCurrent(Page).IsInAsyncPostBack)
            LAlerta.Text = mensaje;
        else Session["szAlerta"] = mensaje;
    }

    public void SetResultado(String titulo, string url=null)
    {
        Session["szMensaje"] = titulo;
        if (string.IsNullOrEmpty(url))
            url = Request.Url.AbsolutePath;
        Response.Redirect(url);
    }

    protected void OnAlerta_Click(object sender, EventArgs e) {
        
        /*LinkButton link = (LinkButton)sender;

        SAlertas.SelectCommand = string.Format(link.CommandName, GetAlmacen());
        ((HyperLinkField)GAlertas.Columns[0]).DataNavigateUrlFormatString = link.CommandArgument;
        GAlertas.DataBind();
        /*if (GAlertas.Rows.Count==1) {
            Response.Redirect(string.Format(link.CommandArgument, GAlertas.DataKeys[0].Value.ToString()));
        } else {
            PAlertas.Visible = true;
        }*/
        // PAlertas.Visible = true;
    }

    protected void LImprimir_Click(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT * 5;
        PrintEventArgs evento = new PrintEventArgs();
        string archivo = (string)ViewState["printfile"];
        if (string.IsNullOrEmpty(archivo))
            return;
        if (!archivo.StartsWith("~/"))
            archivo = Path.Combine(Path.GetDirectoryName(Server.MapPath(Page.AppRelativeVirtualPath)), archivo);
        else archivo = Server.MapPath(archivo);
        using (StreamReader reader = new StreamReader(archivo))
        {
            evento.Contenido = reader.ReadToEnd();
            reader.Close();
        }

        // llamamos a la pagina cliente
        if (_ImprimirClicked != null)
        {
            _ImprimirClicked(this, evento);
            if (evento.Cancel)
                return;
        }
        
        evento.Contenido = evento.Contenido.Replace("../css/",  ResolveClientUrl("~/css/"))
                        .Replace("../js/", ResolveClientUrl("~/js/"));

#if DEBUG
//        evento.Contenido= evento.Contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () {}</script></body>");
#else
        // evento.Contenido = evento.Contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () {if(window.print) {window.print();}window.close();}</script></body>");
        evento.Contenido = evento.Contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () { if (window.print) { window.print(); setTimeout(function () { window.close(); }, 1); } }</script></body>");
#endif

        // evento.Contenido = Utilidades.ReplaceContenido(Page.Controls, evento.Contenido, ViewState["printfile_class"]==null);
        // agregamos el script para imprimir

        Response.ContentType = "text/html"; // buscamos el logo jpg
        RenderPage.Render(Response, Page.Controls, evento.Contenido.ToString(), ViewState["printfile_class"] == null, false);

        /*Response.Clear();
        Response.Write(evento.Contenido);
        Response.End();*/
    }

    protected void LGuardar_Click(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT*10;
        PrintEventArgs evento = new PrintEventArgs();
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();

        if (!string.IsNullOrEmpty((string)ViewState["savegrid"]))
        {
            if (_ExcelClicked != null)
            {
                _ExcelClicked(this, evento);
            }
            if(usuario.GetPermisosRaiz("~/App_Code/Excel2013.cs") > 0)
                GridUtils.ExportExcelXLSX(Response, (GridView)Utilidades.FindControlForId(Controls, ViewState["savegrid"].ToString()), Server.MapPath("~/xlsx/"), Page.Title, "Vida"); 
            else GridUtils.ExportExcelXML(Response, (GridView)Utilidades.FindControlForId(Controls, ViewState["savegrid"].ToString()), Page.Title, "Vida");
        } else {
            string archivo = (string)ViewState["printfile"];
            if (string.IsNullOrEmpty(archivo))
                return;
            if (!archivo.StartsWith("~/"))
                archivo = Path.Combine(Path.GetDirectoryName(Server.MapPath(Page.AppRelativeVirtualPath)), archivo);
            else archivo = Server.MapPath(archivo);

            bool xml = false;
            bool xlsx = false;
            if (usuario.GetPermisosRaiz("~/App_Code/Excel2013.cs") > 0 && File.Exists(archivo.Replace(".html", ".xlsx.xml")))
            {
                xlsx = true;
                archivo = archivo.Replace(".html", ".xlsx.xml");
            }
            else if (usuario.GetPermisosRaiz("~/App_Code/Excel2013.cs") > 0 && File.Exists(archivo.Replace(".html", ".xml")))
            {
                xml = true;
                archivo = archivo.Replace(".html", ".xml");
            }

            using (StreamReader reader = new StreamReader(archivo))
            {
                evento.Contenido = reader.ReadToEnd();
                reader.Close();
            }

            if (_ImprimirClicked != null)
            {
                _ImprimirClicked(this, evento);
                if (evento.Cancel)
                    return;
            }

            evento.Contenido = evento.Contenido.Replace("../css/", Utilidades.GetURLFullPath(Page, ResolveClientUrl("~/css/")))
                .Replace("../js/", Utilidades.GetURLFullPath(Page, ResolveClientUrl("~/js/")))
                ;
            evento.Contenido = evento.Contenido.Replace("../img/", Utilidades.GetURLFullPath(Page, "~/img/"));
            // evento.Contenido = Utilidades.ReplaceContenido(Page.Controls, evento.Contenido, ViewState["printfile_class"] == null);

            Response.Clear();

            Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(Page.Title) + ".xls" + (xlsx ? "x" : ""));
            Response.ContentType = xlsx ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" : "application/vnd.ms-excel";
            Response.ContentEncoding = Encoding.GetEncoding("utf-8");

            if (xlsx)
                RenderPage.RenderXLSX(Response, Page.Controls, Server.MapPath("~/xlsx/"), evento.Contenido.ToString(), Page.Title, usuario.Nombre);
            else if (xml)
                RenderPage.RenderXML(Response, Page.Controls, evento.Contenido.ToString());
            else RenderPage.Render(Response, Page.Controls, evento.Contenido.ToString(), ViewState["printfile_class"] == null, false);
            // RenderPage.Render(Response, Page.Controls, evento.Contenido.ToString(), ViewState["printfile_class"] == null, true);

            /*Response.Write(evento.Contenido);
            Response.End();*/
        }
    }

    public void ShowMessage(string message, SITVersion.MessageType type = SITVersion.MessageType.info)
    {
        ScriptManager.RegisterClientScriptBlock(UM, UM.GetType(), "toast" + messageCount++, string.Format("toastr.{0}({1});", type, Query.GetValor(message)), true);
    }
}
