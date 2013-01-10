using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.text.xml;
using iTextSharp.tool.xml;

public partial class vacia : System.Web.UI.MasterPage
{
    public event EventHandler _ImprimirClicked = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if(Request.QueryString["print"]=="1") {
            OnImprimir();
        } else if(Request.QueryString["pdf"]=="1") {
            OnPDF();
        }
    }

    public void SetPrintFile(string archivo, EventHandler evento) {
        ViewState["printfile"] = archivo;
        _ImprimirClicked= evento;
    }

    public void OnImprimir() {
        if (ViewState["printfile"] != null)
        {
            PrintEventArgs evento = new PrintEventArgs();
            StreamReader reader = new StreamReader(Server.MapPath(ViewState["printfile"].ToString()));
            evento.Contenido = reader.ReadToEnd();
            reader.Close();

            evento.Contenido = Utilidades.ReplaceContenido(Controls, evento.Contenido);
            // agregamos el script para imprimir
#if DEBUG
            evento.Contenido= evento.Contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () {}</script></body>");
            // contenido= contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () {if(window.name=='popup')return;var venImp = window.open('../imp.htm', 'popup');venImp.document.write(document.documentElement.innerHTML);venImp.document.close();if(venImp.print) {venImp.print();}window.history.back();}</script></body>");
#else
            evento.Contenido = evento.Contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () {if(window.print) {window.print();}window.close();}</script></body>");
            // contenido = contenido.Replace("</body>", "<script type='text/javascript'>window.onload = function () {if(window.name=='popup')return;var venImp = window.open('../imp.htm', 'popup');venImp.document.write(document.documentElement.innerHTML);venImp.document.close();if(venImp.print) {venImp.print();venImp.close();}window.history.back();}</script></body>");
#endif
            // llamamos a la pagina cliente
            if (_ImprimirClicked != null)
            {
                _ImprimirClicked(this, evento);
            }
            Response.Clear();
            Response.Write(evento.Contenido);
            Response.End();
        }
    }

    protected void OnPDF()
    {
        if (ViewState["printfile"]==null)
            return;

        PrintEventArgs evento = new PrintEventArgs(true);
        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.AddHeader("content-disposition", "attachment;filename=" + Page.Title + ".pdf");

        StreamReader reader = new StreamReader(Server.MapPath(ViewState["printfile"].ToString()));
        evento.Contenido = reader.ReadToEnd();
        reader.Close();

        int pos = evento.Contenido.IndexOf("<head>");
        if (pos != -1)
        {

            int posf = evento.Contenido.IndexOf("</head>");
            evento.Contenido = evento.Contenido.Substring(0, pos) + evento.Contenido.Substring(posf + "</head>".Length);
            pos = posf;
        }

        evento.Contenido = Utilidades.ReplaceContenido(Controls, evento.Contenido);

        if (_ImprimirClicked != null)
        {
            _ImprimirClicked(this, evento);
        }
        Directory.SetCurrentDirectory(Server.MapPath(""));

        Document document = new Document(PageSize.LETTER, 10, 10, 10, 10);
        PdfWriter writer = PdfWriter.GetInstance(document, Response.OutputStream);

        document.AddTitle(Page.Title);
        document.AddSubject(Request.Url.ToString());
        document.AddCreator("SIT");
        document.AddAuthor(Usuario.GetUsuario().GetNombre());

        // HTMLWorker htmlparser = new HTMLWorker(document);

        document.Open();

        /*IDictionary<string, object> providers = new Dictionary<string, object>();
        providers.Add(HTMLWorker.FONT_PROVIDER, new DefaultFontProvider("Arial"));
        htmlparser.SetProviders(providers);*/

        StringReader sr = new StringReader(evento.Contenido);
        // htmlparser.Parse(sr);
        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
        document.Close();

        // step 3: we parse the document
        document.Close();
        Response.End();
    }
}
