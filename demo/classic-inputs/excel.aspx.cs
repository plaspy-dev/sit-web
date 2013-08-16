using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class excel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.AddHeader("Content-Disposition", "attachment;filename=Informe.xls");
        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
        
        CTablaSQL pTabla = new CTablaSQL();
        DataTable tabla = pTabla.GetTabla();
        if (tabla == null)
            return;
        Response.Write("<html><body>\n");

        Response.Write("<table border='0'>\n");
        Response.Write("<tr>\n");
        for (int i = 0; i < tabla.Columns.Count; i++) {

            Response.Write("<td><strong>");
            Response.Write(tabla.Columns[i].Caption);
            Response.Write("</strong></td>");
        }
        Response.Write("</tr>\n");

        for (int i = 0; i < tabla.Rows.Count; i++ ) {
            Response.Write("<tr>\n");
            for (int j = 0; j < tabla.Columns.Count; j++) {
                Response.Write("<td>");
                Response.Write(tabla.Rows[i][j]);
                Response.Write("</td>");
            }
            Response.Write("</tr>\n");
        }
        Response.Write("</body></html>\n");
    }
}
