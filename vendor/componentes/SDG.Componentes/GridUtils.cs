using System;

using System.Data;

using System.Globalization;

using System.Text;

using System.Web;

using System.Web.UI;

using System.Web.UI.WebControls;



namespace SDG.Componentes

{

	public class GridUtils

	{

		public static string GetGridRowCellHTML(DataControlField dataColumn, DataRow row, int columna, bool clases)

		{

			string arg = " class='c" + columna + "'";

			if (!clases)

			{

				arg = "";

			}

			StringBuilder stringBuilder = new StringBuilder();

			if (dataColumn.ItemStyle.HorizontalAlign == HorizontalAlign.Right)

			{

				stringBuilder.AppendFormat("<td align=right{0}{1}>", arg, clases ? " style='text-align: right'" : "");

			}

			else if (dataColumn.ItemStyle.HorizontalAlign == HorizontalAlign.Center)

			{

				stringBuilder.AppendFormat("<td align=center{0}{1}>", arg, clases ? " style='text-align: center'" : "");

			}

			else

			{

				stringBuilder.AppendFormat("<td{0}>", arg);

			}

			if (dataColumn.ItemStyle.Font.Bold)

			{

				stringBuilder.Append("<b>");

			}

			string value = "";

			if (dataColumn is BoundField)

			{

				BoundField boundField = (BoundField)dataColumn;

				if (!string.IsNullOrEmpty(boundField.DataField))

				{

					value = ((!string.IsNullOrEmpty(boundField.DataFormatString)) ? string.Format(boundField.DataFormatString, row[boundField.DataField]) : row[boundField.DataField].ToString());

				}

			}

			else if (dataColumn is HyperLinkField)

			{

				HyperLinkField hyperLinkField = (HyperLinkField)dataColumn;

				value = ((!string.IsNullOrEmpty(hyperLinkField.DataTextFormatString)) ? string.Format(hyperLinkField.DataTextFormatString, row[hyperLinkField.DataTextField]) : row[hyperLinkField.DataTextField].ToString());

			}

			else if (dataColumn is TemplateField)

			{

				TemplateField templateField = (TemplateField)dataColumn;

				if (!string.IsNullOrEmpty(templateField.SortExpression))

				{

					value = row[templateField.SortExpression].ToString();

				}

			}

			stringBuilder.Append(value);

			if (dataColumn.ItemStyle.Font.Bold)

			{

				stringBuilder.Append("</b>");

			}

			stringBuilder.Append("</td>");

			return stringBuilder.ToString();

		}



		public static string RenderGrid(GridView gridView, SqlDataSource sql, bool clases)

		{

			StringBuilder stringBuilder = new StringBuilder();

			DataTable table = ((DataView)sql.Select(DataSourceSelectArguments.Empty)).Table;

			if (table.Rows.Count == 0)

			{

				return gridView.EmptyDataText;

			}

			stringBuilder.AppendFormat("<table id='{0}' class='tgrid'>", gridView.ID);

			if (gridView.ShowHeader)

			{

				stringBuilder.Append("<tr class='gh'>");

				for (int i = 0; i < gridView.Columns.Count; i++)

				{

					if (gridView.Columns[i].Visible)

					{

						stringBuilder.AppendFormat("<th class='h{0}' bgcolor='#EEEEEE'><b>{1}</b></th>", i, gridView.Columns[i].HeaderText);

					}

				}

				stringBuilder.Append("</tr>");

			}

			bool flag = true;

			for (int j = 0; j < table.Rows.Count; j++)

			{

				DataRow row = table.Rows[j];

				flag = !flag;

				if (clases)

				{

					stringBuilder.Append(flag ? "<tr class='ga'>" : "<tr class='gr'>");

				}

				else

				{

					stringBuilder.Append("<tr>");

				}

				for (int k = 0; k < gridView.Columns.Count; k++)

				{

					if (gridView.Columns[k].Visible)

					{

						stringBuilder.Append(GetGridRowCellHTML(gridView.Columns[k], row, k, clases));

					}

				}

				stringBuilder.Append("</tr>");

			}

			if (gridView.ShowFooter && gridView.FooterRow != null)

			{

				stringBuilder.Append("<tr class='gf'>");

				for (int l = 0; l < gridView.Columns.Count; l++)

				{

					if (gridView.Columns[l].Visible)

					{

						if (gridView.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Right)

						{

							stringBuilder.AppendFormat("<td align=right class='f{0}' style='text-align: right'>", l);

						}

						else if (gridView.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Center)

						{

							stringBuilder.AppendFormat("<td align=center class='f{0}' style='text-align: center'>", l);

						}

						else

						{

							stringBuilder.AppendFormat("<td class='f{0}'>", l);

						}

						stringBuilder.AppendFormat("<b>{0}</b></td>", gridView.FooterRow.Cells[l].Text);

					}

				}

				stringBuilder.Append("</tr>");

			}

			stringBuilder.Append("</table>");

			return stringBuilder.ToString();

		}



		public static string RenderGrid(GridView grid)

		{

			return RenderGrid(grid, "width=100%");

		}



		public static string RenderGrid(GridView grid, string parametrostabla)

		{

			return RenderGrid(grid, parametrostabla, true);

		}



		public static string RenderGrid(GridView grid, string parametrostabla, bool clases)

		{

			if (grid.Rows.Count == 0)

			{

				return grid.EmptyDataText;

			}

			bool allowPaging = grid.AllowPaging;

			if (allowPaging)

			{

				grid.AllowPaging = false;

				grid.DataBind();

			}

			StringBuilder stringBuilder = new StringBuilder();

			stringBuilder.AppendFormat("<table {0} id='{1}' class='tgrid'>", parametrostabla, grid.ID);

			if (grid.ShowHeader)

			{

				stringBuilder.Append("<tr class='gh'>");

				for (int i = 0; i < grid.Columns.Count; i++)

				{

					if (grid.Columns[i].Visible)

					{

						stringBuilder.AppendFormat("<th class='h{0}' bgcolor='#EEEEEE'><b>{1}</b></th>", i, grid.Columns[i].HeaderText);

					}

				}

				stringBuilder.Append("</tr>");

			}

			bool flag = true;

			for (int j = 0; j < grid.Rows.Count; j++)

			{

				GridViewRow gridViewRow = grid.Rows[j];

				flag = !flag;

				if (clases)

				{

					stringBuilder.Append(flag ? "<tr class='ga'>" : "<tr class='gr'>");

				}

				else

				{

					stringBuilder.Append("<tr>");

				}

				for (int k = 0; k < gridViewRow.Cells.Count; k++)

				{

					if (grid.Columns[k].Visible)

					{

						stringBuilder.Append(GetGridRowCellHTML(grid, gridViewRow, k, clases));

					}

				}

				stringBuilder.Append("</tr>");

			}

			if (grid.ShowFooter && grid.FooterRow != null)

			{

				stringBuilder.Append("<tr class='gf'>");

				for (int l = 0; l < grid.Columns.Count; l++)

				{

					if (grid.Columns[l].Visible)

					{

						if (grid.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Right)

						{

							stringBuilder.AppendFormat("<td align=right class='f{0}' style='text-align: right'>", l);

						}

						else if (grid.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Center)

						{

							stringBuilder.AppendFormat("<td align=center class='f{0}' style='text-align: center'>", l);

						}

						else

						{

							stringBuilder.AppendFormat("<td class='f{0}'>", l);

						}

						stringBuilder.AppendFormat("<b>{0}</b></td>", grid.FooterRow.Cells[l].Text);

					}

				}

				stringBuilder.Append("</tr>");

			}

			stringBuilder.Append("</table>");

			if (allowPaging)

			{

				grid.AllowPaging = true;

			}

			return stringBuilder.ToString();

		}



		public static string GetGridRowCellHTML(GridView grid, GridViewRow row, int columna, bool clases)

		{

			string arg = " class='c" + columna + "'";

			if (!clases)

			{

				arg = "";

			}

			StringBuilder stringBuilder = new StringBuilder();

			if (grid.Columns[columna].ItemStyle.HorizontalAlign == HorizontalAlign.Right)

			{

				stringBuilder.AppendFormat("<td align=right{0}{1}>", arg, clases ? " style='text-align: right'" : "");

			}

			else if (grid.Columns[columna].ItemStyle.HorizontalAlign == HorizontalAlign.Center)

			{

				stringBuilder.AppendFormat("<td align=center{0}{1}>", arg, clases ? " style='text-align: center'" : "");

			}

			else

			{

				stringBuilder.AppendFormat("<td{0}>", arg);

			}

			if (grid.Columns[columna].ItemStyle.Font.Bold)

			{

				stringBuilder.Append("<b>");

			}

			if (row.Cells[columna].HasControls())

			{

				ControlCollection controls = row.Cells[columna].Controls;

				for (int i = 0; i < controls.Count; i++)

				{

					if (controls[i] is TextBox)

					{

						string text = ((TextBox)controls[i]).Text;

						if (text.Length == 0)

						{

							text = "&nbsp;";

						}

						stringBuilder.Append(text);

						break;

					}

					if (controls[i] is CheckBox)

					{

						if (((CheckBox)controls[i]).Checked)

						{

							stringBuilder.Append("X ");

						}

						else

						{

							stringBuilder.Append("_ ");

						}

						if (((CheckBox)controls[i]).Text.Length > 0)

						{

							stringBuilder.Append(((CheckBox)controls[i]).Text);

						}

						break;

					}

					if (controls[i] is LinkButton)

					{

						stringBuilder.Append(((LinkButton)controls[i]).Text);

					}

					else if (controls[i] is HyperLink)

					{

						stringBuilder.Append(((HyperLink)controls[i]).Text);

					}

					else if (controls[i] is Image)

					{

						Image image = (Image)controls[i];

						stringBuilder.AppendFormat("<img src='{0}' />", Utilidades.GetURLFullPath(image.ImageUrl));

					}

					else if (controls[i] is Label)

					{

						stringBuilder.Append(((Label)controls[i]).Text);

					}

				}

			}

			else

			{

				stringBuilder.Append(row.Cells[columna].Text);

			}

			if (grid.Columns[columna].ItemStyle.Font.Bold)

			{

				stringBuilder.Append("</b>");

			}

			stringBuilder.Append("</td>");

			return stringBuilder.ToString();

		}



		public static void ExportExcel(HttpResponse Response, GridView view, string titulo)

		{

			bool allowPaging = view.AllowPaging;

			if (allowPaging)

			{

				view.AllowPaging = false;

				view.DataBind();

			}

			Response.Clear();

			Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(titulo + ".xls"));

			Response.ContentType = "application/vnd.ms-excel";

			Response.ContentEncoding = Encoding.GetEncoding("ISO-8859-1");

			Response.Write("<html>");

			Response.Write("<body>\n");

			Response.Write("<table border='1'>\n");

			if (view.ShowHeader)

			{

				Response.Write("<tr>\n");

				for (int i = 0; i < view.Columns.Count; i++)

				{

					if (view.Columns[i].Visible)

					{

						Response.Write("<td><strong>");

						Response.Write(view.Columns[i].HeaderText);

						Response.Write("</strong></td>");

					}

				}

				Response.Write("</tr>\n");

			}

			for (int j = 0; j < view.Rows.Count; j++)

			{

				Response.Write("<tr>\n");

				for (int k = 0; k < view.Columns.Count; k++)

				{

					if (view.Columns[k].Visible)

					{

						Response.Write(GetGridRowCellHTML(view, view.Rows[j], k, false));

					}

				}

				Response.Write("</tr>\n");

			}

			Response.Write("</table></body></html>\n");

			Response.End();

			if (allowPaging)

			{

				view.AllowPaging = true;

			}

		}



		public static string GetLabelText(int total, string resultadoText = null, string resultadosText = null)

		{

			if (string.IsNullOrEmpty(resultadoText))

			{

				resultadoText = "Resultado";

			}

			if (string.IsNullOrEmpty(resultadosText))

			{

				resultadosText = "Resultados";

			}

			return string.Format("{0} {1}", total, (total == 1) ? resultadoText : resultadosText);

		}



		public static int GetRowsCount(GridView grid, Label label = null, string resultadoText = null, string resultadosText = null)

		{

			int num = 0;

			try

			{

				if (!string.IsNullOrEmpty(grid.DataSourceID))

				{

					foreach (Control control in grid.Parent.Controls)

					{

						if (control.ID == grid.DataSourceID && control is SqlDataSource)

						{

							SqlDataSource sqlDataSource = (sqlDataSource = (SqlDataSource)control);

							if (!sqlDataSource.EnableCaching)

							{

								sqlDataSource.CacheDuration = 1;

								sqlDataSource.EnableCaching = true;

							}

							num = ((DataView)sqlDataSource.Select(DataSourceSelectArguments.Empty)).Table.Rows.Count;

							if (label != null)

							{

								label.Text = GetLabelText(num, resultadoText, resultadosText);

							}

							return num;

						}

					}

				}

			}

			catch

			{

			}

			bool allowPaging = grid.AllowPaging;

			if (allowPaging)

			{

				grid.AllowPaging = false;

			}

			grid.DataBind();

			num = grid.Rows.Count;

			if (allowPaging)

			{

				grid.AllowPaging = true;

			}

			if (label != null)

			{

				label.Text = GetLabelText(num, resultadoText, resultadosText);

			}

			return num;

		}



		public static void RenderGrid(HttpResponse Response, GridView gridView, SqlDataSource sql, bool clases)

		{

			DataTable table = ((DataView)sql.Select(DataSourceSelectArguments.Empty)).Table;

			if (table.Rows.Count == 0)

			{

				Response.Write(gridView.EmptyDataText);

				Response.Flush();

				return;

			}

			Response.Write(string.Format("<table id='{0}' class='tgrid'>", gridView.ID));

			if (gridView.ShowHeader)

			{

				Response.Write("<tr class='gh'>");

				for (int i = 0; i < gridView.Columns.Count; i++)

				{

					if (gridView.Columns[i].Visible)

					{

						Response.Write(string.Format("<th class='h{0}' bgcolor='#EEEEEE'><b>{1}</b></th>", i, gridView.Columns[i].HeaderText));

					}

				}

				Response.Write("</tr>");

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			bool flag = true;

			for (int j = 0; j < table.Rows.Count; j++)

			{

				DataRow row = table.Rows[j];

				flag = !flag;

				if (clases)

				{

					Response.Write(flag ? "<tr class='ga'>" : "<tr class='gr'>");

				}

				else

				{

					Response.Write("<tr>");

				}

				for (int k = 0; k < gridView.Columns.Count; k++)

				{

					if (gridView.Columns[k].Visible)

					{

						Response.Write(GetGridRowCellHTML(gridView.Columns[k], row, k, clases));

					}

				}

				Response.Write("</tr>");

				if (!Response.IsClientConnected)

				{

					return;

				}

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			if (gridView.ShowFooter && gridView.FooterRow != null)

			{

				Response.Write("<tr class='gf'>");

				for (int l = 0; l < gridView.Columns.Count; l++)

				{

					if (gridView.Columns[l].Visible)

					{

						if (gridView.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Right)

						{

							Response.Write(string.Format("<td align=right class='f{0}' style='text-align: right'>", l));

						}

						else if (gridView.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Center)

						{

							Response.Write(string.Format("<td align=center class='f{0}' style='text-align: center'>", l));

						}

						else

						{

							Response.Write(string.Format("<td class='f{0}'>", l));

						}

						Response.Write(string.Format("<b>{0}</b></td>", gridView.FooterRow.Cells[l].Text));

					}

				}

				Response.Write("</tr>");

			}

			Response.Write("</table>");

		}



		public static void RenderGrid(HttpResponse Response, GridView grid)

		{

			RenderGrid(Response, grid, "width=100%");

		}



		public static void RenderGrid(HttpResponse Response, GridView grid, string parametrostabla)

		{

			RenderGrid(Response, grid, parametrostabla, true);

		}



		public static void RenderGrid(HttpResponse Response, GridView grid, string parametrostabla, bool clases)

		{

			if (grid.Rows.Count == 0)

			{

				Response.Write(grid.EmptyDataText);

				return;

			}

			bool allowPaging = grid.AllowPaging;

			if (allowPaging)

			{

				grid.AllowPaging = false;

				grid.DataBind();

			}

			Response.Write(string.Format("<table {0} id='{1}' class='tgrid'>", parametrostabla, grid.ID));

			if (grid.ShowHeader)

			{

				Response.Write("<tr class='gh'>");

				for (int i = 0; i < grid.Columns.Count; i++)

				{

					if (grid.Columns[i].Visible)

					{

						Response.Write(string.Format("<th class='h{0}' bgcolor='#EEEEEE'><b>{1}</b></th>", i, grid.Columns[i].HeaderText));

					}

				}

				Response.Write("</tr>");

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			bool flag = true;

			for (int j = 0; j < grid.Rows.Count; j++)

			{

				GridViewRow gridViewRow = grid.Rows[j];

				flag = !flag;

				if (clases)

				{

					Response.Write(flag ? "<tr class='ga'>" : "<tr class='gr'>");

				}

				else

				{

					Response.Write("<tr>");

				}

				for (int k = 0; k < gridViewRow.Cells.Count; k++)

				{

					if (grid.Columns[k].Visible)

					{

						Response.Write(GetGridRowCellHTML(grid, gridViewRow, k, clases));

					}

				}

				Response.Write("</tr>");

				if (!Response.IsClientConnected)

				{

					return;

				}

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			if (grid.ShowFooter && grid.FooterRow != null)

			{

				Response.Write("<tr class='gf'>");

				for (int l = 0; l < grid.Columns.Count; l++)

				{

					if (grid.Columns[l].Visible)

					{

						if (grid.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Right)

						{

							Response.Write(string.Format("<td align=right class='f{0}' style='text-align: right'>", l));

						}

						else if (grid.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Center)

						{

							Response.Write(string.Format("<td align=center class='f{0}' style='text-align: center'>", l));

						}

						else

						{

							Response.Write(string.Format("<td class='f{0}'>", l));

						}

						Response.Write(string.Format("<b>{0}</b></td>", grid.FooterRow.Cells[l].Text));

					}

				}

				Response.Write("</tr>");

			}

			Response.Write("</table>");

			if (allowPaging)

			{

				grid.AllowPaging = true;

			}

		}



		public static string GetGridRowCellXML(GridView grid, GridViewRow row, int columna)

		{

			StringBuilder stringBuilder = new StringBuilder();

			if (grid.Columns[columna].ItemStyle.HorizontalAlign == HorizontalAlign.Right)

			{

				stringBuilder.Append(string.Format("<Cell ss:StyleID=\"r{0}\">", grid.Columns[columna].ItemStyle.Font.Bold ? "b" : ""));

			}

			else if (grid.Columns[columna].ItemStyle.HorizontalAlign == HorizontalAlign.Center)

			{

				stringBuilder.Append(string.Format("<Cell ss:StyleID=\"c{0}\">", grid.Columns[columna].ItemStyle.Font.Bold ? "b" : ""));

			}

			else

			{

				stringBuilder.Append(string.Format("<Cell{0}>", grid.Columns[columna].ItemStyle.Font.Bold ? " ss:StyleID=\"b\"" : ""));

			}

			string valor = "";

			if (row.Cells[columna].HasControls())

			{

				ControlCollection controls = row.Cells[columna].Controls;

				for (int i = 0; i < controls.Count; i++)

				{

					if (controls[i] is TextBox)

					{

						valor = ((TextBox)controls[i]).Text;

						break;

					}

					if (controls[i] is CheckBox)

					{

						valor = ((!((CheckBox)controls[i]).Checked) ? "_ " : "X ");

						if (((CheckBox)controls[i]).Text.Length > 0)

						{

							valor += ((CheckBox)controls[i]).Text;

						}

						break;

					}

					if (controls[i] is LinkButton)

					{

						valor = ((LinkButton)controls[i]).Text;

					}

					else if (controls[i] is HyperLink)

					{

						valor = ((HyperLink)controls[i]).Text;

					}

					else if (controls[i] is Image)

					{

						Image image = (Image)controls[i];

						valor = string.Format("<img src='{0}' />", Utilidades.GetURLFullPath(image.ImageUrl));

					}

					else if (controls[i] is Label)

					{

						valor = ((Label)controls[i]).Text;

					}

				}

			}

			else

			{

				valor = row.Cells[columna].Text;

			}

			stringBuilder.AppendFormat("<Data ss:Type=\"{0}\">", GetTypeValue(ref valor));

			stringBuilder.Append(RenderPage.GetXMLString(valor));

			stringBuilder.Append("</Data></Cell>");

			return stringBuilder.ToString();

		}



		public static string GetTypeValue(ref string valor)

		{

			if (!valor.StartsWith("0"))

			{

				try

				{

					valor = Convert.ToInt64(valor).ToString();

					return "Number";

				}

				catch

				{

				}

				try

				{

					valor = Convert.ToDouble(valor).ToString(CultureInfo.InvariantCulture);

					return "Number";

				}

				catch

				{

				}

				try

				{

					valor = Convert.ToDouble(valor, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

					return "Number";

				}

				catch

				{

				}

			}

			return "String";

		}



		public static void ExportExcelXML(HttpResponse Response, GridView view, string titulo, string author)

		{

			bool allowPaging = view.AllowPaging;

			if (allowPaging)

			{

				view.AllowPaging = false;

				view.DataBind();

			}

			Response.Clear();

			Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(titulo + ".xls"));

			Response.ContentType = "application/vnd.ms-excel";

			Response.ContentEncoding = Encoding.UTF8;

			Response.Write(string.Format("<?xml version=\"1.0\"?>\r\n<?mso-application progid=\"Excel.Sheet\" ?>\r\n<Workbook\r\n   xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"\r\n   xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n   xmlns:x=\"urn:schemas-microsoft-com:office:excel\"\r\n   xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\"\r\n   xmlns:html=\"http://www.w3.org/TR/REC-html40\" >\r\n  <DocumentProperties xmlns=\"urn:schemas-microsoft-com:office:office\">\r\n    <Author>{0}</Author>\r\n    <Created>{1}</Created></DocumentProperties>\r\n  <Styles>  \r\n\t  <Style ss:ID=\"sd\"><NumberFormat ss:Format=\"Short Date\" /></Style>\r\n\t  <Style ss:ID=\"gd\"><NumberFormat ss:Format=\"General Date\" /></Style>\r\n\t  <Style ss:ID=\"c\"><Alignment ss:Horizontal=\"Center\" /></Style>\r\n\t  <Style ss:ID=\"r\"><Alignment ss:Horizontal=\"Right\" /></Style>\r\n\t  <Style ss:ID=\"b\"><Font ss:Bold=\"1\" /></Style>\r\n\t  <Style ss:ID=\"cb\"><Font ss:Bold=\"1\" /><Alignment ss:Horizontal=\"Center\" /></Style>\r\n\t  <Style ss:ID=\"rb\"><Font ss:Bold=\"1\" /><Alignment ss:Horizontal=\"Right\" /></Style>\r\n  </Styles>\r\n  <Worksheet ss:Name=\"{2}\">\r\n    <Table>", author, DateTime.Now.ToString("o"), titulo));

			if (view.ShowHeader)

			{

				Response.Write("<Row>\n");

				for (int i = 0; i < view.Columns.Count; i++)

				{

					if (view.Columns[i].Visible)

					{

						Response.Write(string.Format("<Cell ss:StyleID=\"cb\"><Data ss:Type=\"String\">{0}</Data></Cell>", view.Columns[i].HeaderText));

					}

				}

				Response.Write("</Row>\n");

			}

			for (int j = 0; j < view.Rows.Count; j++)

			{

				Response.Write("<Row>\n");

				for (int k = 0; k < view.Columns.Count; k++)

				{

					if (view.Columns[k].Visible)

					{

						Response.Write(GetGridRowCellXML(view, view.Rows[j], k));

					}

				}

				Response.Write("</Row>\n");

			}

			Response.Write("</Table>\r\n  </Worksheet>\r\n</Workbook>");

			Response.End();

			if (allowPaging)

			{

				view.AllowPaging = true;

			}

		}



		public static string GetGridRowCellXML(DataControlField dataColumn, DataRow row, int columna)

		{

			StringBuilder stringBuilder = new StringBuilder();

			if (dataColumn.ItemStyle.HorizontalAlign == HorizontalAlign.Right)

			{

				stringBuilder.Append(string.Format("<Cell ss:StyleID=\"r{0}\">", dataColumn.ItemStyle.Font.Bold ? "b" : ""));

			}

			else if (dataColumn.ItemStyle.HorizontalAlign == HorizontalAlign.Center)

			{

				stringBuilder.Append(string.Format("<Cell ss:StyleID=\"c{0}\">", dataColumn.ItemStyle.Font.Bold ? "b" : ""));

			}

			else

			{

				stringBuilder.Append("<Cell>");

			}

			string valor = "";

			if (dataColumn is BoundField)

			{

				BoundField boundField = (BoundField)dataColumn;

				if (!string.IsNullOrEmpty(boundField.DataField))

				{

					valor = ((!string.IsNullOrEmpty(boundField.DataFormatString)) ? string.Format(boundField.DataFormatString, row[boundField.DataField]) : row[boundField.DataField].ToString());

				}

			}

			else if (dataColumn is HyperLinkField)

			{

				HyperLinkField hyperLinkField = (HyperLinkField)dataColumn;

				valor = ((!string.IsNullOrEmpty(hyperLinkField.DataTextFormatString)) ? string.Format(hyperLinkField.DataTextFormatString, row[hyperLinkField.DataTextField]) : row[hyperLinkField.DataTextField].ToString());

			}

			else if (dataColumn is TemplateField)

			{

				TemplateField templateField = (TemplateField)dataColumn;

				if (!string.IsNullOrEmpty(templateField.SortExpression))

				{

					valor = row[templateField.SortExpression].ToString();

				}

			}

			stringBuilder.AppendFormat("<Data ss:Type=\"{0}\">", GetTypeValue(ref valor));

			stringBuilder.Append(RenderPage.GetXMLString(valor));

			stringBuilder.Append("</Data></Cell>");

			return stringBuilder.ToString();

		}



		public static void RenderGridXML(HttpResponse Response, GridView gridView, SqlDataSource sql)

		{

			DataTable table = ((DataView)sql.Select(DataSourceSelectArguments.Empty)).Table;

			if (table.Rows.Count == 0)

			{

				Response.Write(gridView.EmptyDataText);

				Response.Flush();

				return;

			}

			if (gridView.ShowHeader)

			{

				Response.Write("<Row>\n");

				for (int i = 0; i < gridView.Columns.Count; i++)

				{

					if (gridView.Columns[i].Visible)

					{

						Response.Write(string.Format("<Cell ss:StyleID=\"cb\"><Data ss:Type=\"String\">{0}</Data></Cell>", RenderPage.GetXMLString(gridView.Columns[i].HeaderText)));

					}

				}

				Response.Write("</Row>\n");

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			for (int j = 0; j < table.Rows.Count; j++)

			{

				DataRow row = table.Rows[j];

				Response.Write("<Row>\n");

				for (int k = 0; k < gridView.Columns.Count; k++)

				{

					if (gridView.Columns[k].Visible)

					{

						Response.Write(GetGridRowCellXML(gridView.Columns[k], row, k));

					}

				}

				Response.Write("</Row>\n");

				if (!Response.IsClientConnected)

				{

					return;

				}

			}

			if (!Response.IsClientConnected || !gridView.ShowFooter || gridView.FooterRow == null)

			{

				return;

			}

			Response.Write("<Row>\n");

			for (int l = 0; l < gridView.Columns.Count; l++)

			{

				if (gridView.Columns[l].Visible)

				{

					if (gridView.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Right)

					{

						Response.Write("<Cell ss:StyleID=\"rb\">");

					}

					else if (gridView.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Center)

					{

						Response.Write("<Cell ss:StyleID=\"cb\">");

					}

					else

					{

						Response.Write("<Cell ss:StyleID=\"b\">");

					}

					string valor = gridView.FooterRow.Cells[l].Text;

					Response.Write(string.Format("<Data ss:Type=\"{0}\">{1}</Data></Cell>", GetTypeValue(ref valor), RenderPage.GetXMLString(valor)));

				}

			}

			Response.Write("</Row>\n");

		}



		public static void RenderGridXML(HttpResponse Response, GridView grid)

		{

			if (grid.Rows.Count == 0)

			{

				Response.Write(grid.EmptyDataText);

				return;

			}

			bool allowPaging = grid.AllowPaging;

			if (allowPaging)

			{

				grid.AllowPaging = false;

				grid.DataBind();

			}

			if (grid.ShowHeader)

			{

				Response.Write("<Row>\n");

				for (int i = 0; i < grid.Columns.Count; i++)

				{

					if (grid.Columns[i].Visible)

					{

						Response.Write(string.Format("<Cell ss:StyleID=\"cb\"><Data ss:Type=\"String\">{0}</Data></Cell>", RenderPage.GetXMLString(grid.Columns[i].HeaderText)));

					}

				}

				Response.Write("</Row>\n");

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			for (int j = 0; j < grid.Rows.Count; j++)

			{

				GridViewRow gridViewRow = grid.Rows[j];

				Response.Write("<Row>\n");

				for (int k = 0; k < gridViewRow.Cells.Count; k++)

				{

					if (grid.Columns[k].Visible)

					{

						Response.Write(GetGridRowCellXML(grid, gridViewRow, k));

					}

				}

				Response.Write("</Row>\n");

				if (!Response.IsClientConnected)

				{

					return;

				}

			}

			if (!Response.IsClientConnected)

			{

				return;

			}

			if (grid.ShowFooter && grid.FooterRow != null)

			{

				Response.Write("<Row>\n");

				for (int l = 0; l < grid.Columns.Count; l++)

				{

					if (grid.Columns[l].Visible)

					{

						if (grid.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Right)

						{

							Response.Write("<Cell ss:StyleID=\"rb\">");

						}

						else if (grid.Columns[l].FooterStyle.HorizontalAlign == HorizontalAlign.Center)

						{

							Response.Write("<Cell ss:StyleID=\"cb\">");

						}

						else

						{

							Response.Write("<Cell ss:StyleID=\"b\">");

						}

						string valor = grid.FooterRow.Cells[l].Text;

						Response.Write(string.Format("<Data ss:Type=\"{0}\">{1}</Data></Cell>", GetTypeValue(ref valor), RenderPage.GetXMLString(valor)));

					}

				}

				Response.Write("</Row>\n");

			}

			if (allowPaging)

			{

				grid.AllowPaging = true;

			}

		}

	}

}

