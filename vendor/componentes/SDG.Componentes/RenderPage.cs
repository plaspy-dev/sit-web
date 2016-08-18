using System.Web;

using System.Web.UI;

using System.Web.UI.WebControls;



namespace SDG.Componentes

{

	public class RenderPage

	{

		public static bool AreParentsVisible(Control control)

		{

			while (control.Parent != null)

			{

				if (!control.Visible)

				{

					return false;

				}

				control = control.Parent;

			}

			return control.Visible;

		}



		public static string GetXMLString(string valor)

		{

			if (string.IsNullOrEmpty(valor))

			{

				return "";

			}

			try

			{

				valor = HttpUtility.HtmlDecode(valor);

			}

			catch

			{

			}

			return valor.Replace("<br/>", "&#10;").Replace("<br />", "&#10;").Replace("\r\n", "&#10;")

				.Replace("\n", "&#10;")

				.Replace("\r", "&#10;")

				.Replace("\"", "&quot;")

				.Replace("&", "&amp;")

				.Replace("'", "&apos;")

				.Replace("<", "&lt;")

				.Replace(">", "&gt;");

		}



		public static bool RenderControl(HttpResponse Response, ControlCollection controles, string ID, bool clases, bool xml)

		{

			for (int i = 0; i < ID.Length; i++)

			{

				if (!char.IsLetterOrDigit(ID[i]))

				{

					return false;

				}

			}

			Control control = Utilidades.FindControlForId(controles, ID);

			if (control == null)

			{

				return false;

			}

			if (AreParentsVisible(control))

			{

				if (control.GetType() == typeof(TextBox))

				{

					Response.Write(xml ? GetXMLString(((TextBox)control).Text) : HttpUtility.HtmlEncode(((TextBox)control).Text));

				}

				else if (control.GetType() == typeof(CheckBox))

				{

					Response.Write(((CheckBox)control).Checked ? "X" : "_");

				}

				else if (control.GetType() == typeof(Label))

				{

					Response.Write(xml ? GetXMLString(((Label)control).Text) : HttpUtility.HtmlEncode(((Label)control).Text));

				}

				else if (control.GetType() == typeof(Literal))

				{

					Response.Write(xml ? GetXMLString(((Literal)control).Text) : ((Literal)control).Text);

				}

				else if (control.GetType() == typeof(DropDownList))

				{

					try

					{

						if (((DropDownList)control).SelectedItem == null)

						{

							((DropDownList)control).DataBind();

						}

					}

					catch

					{

					}

					if (((DropDownList)control).SelectedItem != null)

					{

						Response.Write(xml ? GetXMLString(((DropDownList)control).SelectedItem.Text) : HttpUtility.HtmlEncode(((DropDownList)control).SelectedItem.Text));

					}

				}

				else if (control.GetType() == typeof(HiddenField))

				{

					Response.Write(xml ? GetXMLString(((HiddenField)control).Value) : ((HiddenField)control).Value);

				}

				else if (control.GetType() == typeof(GridView))

				{

					GridView gridView = (GridView)control;

					try

					{

						if (!string.IsNullOrEmpty(gridView.DataSourceID))

						{

							Control control2 = Utilidades.FindControlForId(controles, gridView.DataSourceID);

							if (control2 != null && control2 is SqlDataSource)

							{

								if (xml)

								{

									GridUtils.RenderGridXML(Response, gridView, (SqlDataSource)control2);

								}

								else

								{

									GridUtils.RenderGrid(Response, gridView, (SqlDataSource)control2, clases);

								}

								gridView = null;

							}

						}

					}

					catch

					{

					}

					if (gridView != null)

					{

						if (xml)

						{

							GridUtils.RenderGridXML(Response, gridView);

						}

						else

						{

							GridUtils.RenderGrid(Response, gridView, "", clases);

						}

					}

				}

				else if (control.GetType() == typeof(CheckBoxList))

				{

					Response.Write(Utilidades.RenderCheckBoxList((CheckBoxList)control));

				}

				else if (control.GetType() == typeof(ListBox))

				{

					string text = "";

					ListBox listBox = (ListBox)control;

					for (int j = 0; j < listBox.Items.Count; j++)

					{

						if (listBox.Items[j].Selected)

						{

							if (text.Length > 0)

							{

								text += ", ";

							}

							text += HttpUtility.HtmlEncode(listBox.Items[j].Text);

						}

					}

					Response.Write(xml ? GetXMLString(text) : text);

				}

				else if (control.GetType() == typeof(RadioButtonList))

				{

					RadioButtonList radioButtonList = (RadioButtonList)control;

					if (radioButtonList.SelectedItem != null)

					{

						Response.Write(xml ? GetXMLString(radioButtonList.SelectedItem.Text) : HttpUtility.HtmlEncode(radioButtonList.SelectedItem.Text));

					}

				}

			}

			return true;

		}



		public static void RenderXML(HttpResponse Response, ControlCollection controles, string contenido)

		{

			Render(Response, controles, contenido, true, true);

		}



		public static void Render(HttpResponse Response, ControlCollection controles, string contenido)

		{

			Render(Response, controles, contenido, true, false);

		}



		public static void Render(HttpResponse Response, ControlCollection controles, string contenido, bool clases, bool xml)

		{

			Response.Clear();

			Response.Buffer = false;

			Response.BufferOutput = false;

			int num = -1;

			int num2 = 0;

			bool flag = false;

			while ((num = contenido.IndexOf("$", ++num)) != -1)

			{

				Response.Write(contenido.Substring(num2, num - num2));

				Response.Flush();

				if (!Response.IsClientConnected)

				{

					Response.End();

					return;

				}

				num2 = ++num;

				num = contenido.IndexOf("$", num);

				if (num == -1)

				{

					break;

				}

				flag = false;

				string text = contenido.Substring(num2, num - num2);

				num2 = num + 1;

				if (!RenderControl(Response, controles, text, clases, xml))

				{

					flag = true;

					num--;

					num2--;

					Response.Write("$");

					Response.Write(text);

				}

				Response.Flush();

				if (!Response.IsClientConnected)

				{

					Response.End();

					return;

				}

			}

			if (flag)

			{

				Response.Write("$");

			}

			Response.Write(contenido.Substring(num2));

			Response.Flush();

			Response.End();

		}

	}

}

