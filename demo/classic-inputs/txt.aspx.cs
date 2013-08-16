using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class txt : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.AddHeader("Content-Disposition", "attachment;filename=Informe.txt");
        Response.ContentType = "text/plain";
        // Response.ContentEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
        
        CTablaSQL pTabla = new CTablaSQL();
        DataTable tabla = pTabla.GetTabla();
        if (tabla == null)
            return;
        for (int i = 0; i < tabla.Columns.Count; i++) {

            Response.Write(tabla.Columns[i].Caption);
            Response.Write("\t");
        }
        Response.Write("\r\n");

        for (int i = 0; i < tabla.Rows.Count; i++ ) {
            for (int j = 0; j < tabla.Columns.Count; j++) {
                Response.Write(tabla.Rows[i][j]);
                Response.Write("\t");
            }
            Response.Write("\r\n");
        }
    }
}
