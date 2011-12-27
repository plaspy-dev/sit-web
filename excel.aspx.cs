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
        Response.AddHeader("Content-Disposition", "inline;filename=Informe.xls");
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
                if(j==6 || j==9)
                    Response.Write(CConector.GetDateFormat(tabla.Rows[i][j].ToString()));
                else if(j==2) {
                    int garantia = 0;
                    try
                    {
                        garantia = Convert.ToInt32(tabla.Rows[i][j]);
                    }
                    catch (System.FormatException ex)
                    {
                        garantia = 0;
                    }
                    String salida = "";
                    if ((garantia & 1) == 1)
                    {
                        salida += "Fuera de garantía";
                    }
                    else if ((garantia & 2) == 2)
                    {
                        salida += "En periodo de garantía";
                    }
                    if ((garantia & 8) == 8)
                    {
                        if (salida.Length != 0)
                            salida += ",";
                        salida+= "DOA";
                    }
                    Response.Write(salida);
                }
                else Response.Write(tabla.Rows[i][j]);
                Response.Write("</td>");
            }
            Response.Write("</tr>\n");
        }
        Response.Write("</body></html>\n");
    }
}
