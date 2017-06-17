using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection;
using SDG.Componentes;
using System.Text;

/// <summary>
/// Descripción breve de PageState
/// </summary>
public class PageState
{
    public enum TipoDigitacion{
        Ingreso=1,
        Reparacion=2,
        Envio=3
    }

    protected static bool RestoreState(ControlCollection controles, string parent, Dictionary<string, string> valores)
    {
        string valor;
        foreach (Control c in controles)
        {
            valor = "";
            if (c.HasControls())
            {
                if (c is CheckBoxList)
                {
                    foreach (ListItem item in ((CheckBoxList)c).Items)
                    {
                        try
                        {
                            valor = HttpUtility.UrlDecode(valores[parent + c.ID + "_" + item.Value]);
                            item.Selected = valor == "1";
                        } catch { }
                    }
                }
                else RestoreState(c.Controls, parent + c.ID + "_", valores);
            }
            else
            {
                valor = parent + c.ID;
            }
            if (c.Parent is DataListItem)
                valor += "_" + ((DataListItem)c.Parent).ItemIndex.ToString();
            else if (c.Parent is RepeaterItem)
                valor += "_" + ((RepeaterItem)c.Parent).ItemIndex.ToString();
            else if (c.Parent is GridViewRow)
                valor += "_" + ((GridViewRow)c.Parent).RowIndex.ToString();
            else if (c.Parent!=null && c.Parent.Parent is GridViewRow)
                valor += "_" + ((GridViewRow)c.Parent.Parent).RowIndex.ToString();
            string currentID = valor;
            try
            {
                valor = HttpUtility.UrlDecode(valores[valor]);
            } catch {
                continue; // no existe
            }
            if (c is TextBox)
            {
                ((TextBox)c).Text = valor;
            }
            else if (c is DropDownList)
            {
                string nombre="";
                try
                {
                    nombre = HttpUtility.UrlDecode(valores[currentID + "_t"]);
                } catch {}
                Utilidades.SelectInDropDown((DropDownList)c, valor, nombre);
                MethodInfo clickMethodInfo = typeof(DropDownList).GetMethod("OnSelectedIndexChanged", BindingFlags.NonPublic | BindingFlags.Instance);
                clickMethodInfo.Invoke(c, new object[] { EventArgs.Empty });
            }
            else if (c is CheckBox)
            {
                ((CheckBox)c).Checked = valor == "1";
            } else if (c is HiddenField) {
                ((HiddenField)c).Value = valor;
            } else if (c is Label) {
                ((Label)c).Text = valor;
            }
        }
        return true;
    }

    public static bool RestoreState(ControlCollection controles, string parent, string valores)
    {
        if (string.IsNullOrEmpty(valores))
            return false;
        string[] campos = valores.Split(';');
        Dictionary<string, string> diccionario = new Dictionary<string, string>();
        for (int i = 0; i < campos.Length; i++)
        {
            string[] idvalor = campos[i].Split('=');
            if (idvalor.Length > 1)
                diccionario[idvalor[0]] = idvalor[1];
        }
        return RestoreState(controles, parent, diccionario);
    }

    public static string SaveState(ControlCollection controles, string parent, params string []controlesAdicionales)
    {
        string resultado = "";
        string valor;
        string CurrentId;
        foreach (Control c in controles)
        {
            valor = "";
            CurrentId = "";
            if (c.HasControls())
            {
                if (c.Visible)
                {
                    if (c is CheckBoxList)
                    {

                        foreach (ListItem item in ((CheckBoxList)c).Items)
                        {
                            if (item.Selected)
                            {
                                if (valor.Length > 0)
                                    valor += ";";
                                valor += parent + c.ID + "_" + item.Value + "=1";
                            }
                        }
                    }
                    else valor = SaveState(c.Controls, parent + c.ID + "_", controlesAdicionales);
                }
            } else {
                valor = parent + c.ID;
                if (c.Parent is DataListItem)
                    valor += "_" + ((DataListItem)c.Parent).ItemIndex.ToString();
                else if (c.Parent is RepeaterItem)
                    valor += "_" + ((RepeaterItem)c.Parent).ItemIndex.ToString();
                else if(c.Parent is GridViewRow)
                    valor += "_" + ((GridViewRow)c.Parent).RowIndex.ToString();
                else if (c.Parent.Parent is GridViewRow)
                    valor += "_" + ((GridViewRow)c.Parent.Parent).RowIndex.ToString();
                CurrentId = valor + "=";
                if (c is TextBox)
                {
                    valor += "=" + HttpUtility.UrlEncode(((TextBox)c).Text);
                }
                else if (c is DropDownList)
                {
                    DropDownList drop= (DropDownList)c;
                    if (drop.SelectedIndex!=-1 && !string.IsNullOrEmpty(drop.SelectedValue))
                        valor = string.Format("{0}={1};{0}_t={2}", valor, HttpUtility.UrlEncode(drop.SelectedValue), HttpUtility.UrlEncode(drop.SelectedItem.Text));
                }
                else if (c is CheckBox)
                {
                    if (((CheckBox)c).Checked)
                        valor += "=1";
                } else if (c is HiddenField) {
                    valor += "=" + HttpUtility.UrlEncode(((HiddenField)c).Value);
                }
                else
                {
                    bool empty = true;
                    if (controlesAdicionales != null && controlesAdicionales.Contains(c.ID))
                    {
                        if (c is Label)
                        {
                            valor+= "=" + ((Label)c).Text;
                            empty = false;
                        }
                    }
                    if(empty)
                        valor = "";
                }
            }
            if (valor.Length > 0 && CurrentId != valor && valor.Contains("="))
            {
                if (resultado.Length > 0)
                    resultado += ";";
                resultado += valor;
            }
        }
        return resultado;
    }

    public static string GetValue(byte[] original, string fieldId) {

        if (original==null)
            return null;
        string valores = UTF8Encoding.UTF8.GetString(Serializar.Decompress(original));
        string[] campos = valores.Split(';');
        string campo= campos.FirstOrDefault(x => x.Contains("_" + fieldId + "="));
        if (!string.IsNullOrEmpty(campo)) 
            return HttpUtility.UrlDecode(campo.Split('=')[1]);
        return null;
    }

    public static bool SaveODS(CConector conector, string ods, string idUser, TipoDigitacion tipo, byte[] original)
    {
        if (SITVersion.NewPrivileges)
        {
            if (string.IsNullOrEmpty(ods))
                return true;
            Query query = new Query("digitacion");

            query["ods"] = ods;
            query["digitadori"] = idUser;
            query["fecha"] = "NOW()";
            query["tipo"] = (int)tipo;

            if (original != null)
                query.AddCampo("contenido", string.Format("COMPRESS({0})", Query.GetValor(UTF8Encoding.UTF8.GetString(Serializar.Decompress(original)))), false);

            return conector.QueryMod(query.GetInsert()) != -1;
            // return conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor(ods) + " AND tipo=" + ((int)tipo).ToString() + " ORDER BY fecha DESC LIMIT 1")) != -1;
        } else {
            if (original == null || string.IsNullOrEmpty(ods))
                return true;
            Query query = new Query("digitacion");
            query.AddCampo("contenido", string.Format("COMPRESS({0})", Query.GetValor(UTF8Encoding.UTF8.GetString(Serializar.Decompress(original)))), false);

            return conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor(ods) + " AND tipo=" + ((int)tipo).ToString() + " ORDER BY fecha DESC LIMIT 1")) != -1;
        }
    }
}
