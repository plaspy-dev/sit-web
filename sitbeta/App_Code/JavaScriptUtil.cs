using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Descripción breve de JavaScriptUtil
/// </summary>
public class JavaScriptUtil
{
    public static void RegisterStartUpBlock(Page pagina)
    {

        List<Miscelaneos> lista = (List<Miscelaneos>)Utilidades.GetViewState()["jsc"];
        string scripts = "";
        if (lista != null)
        {
            foreach (Miscelaneos info in lista) {

                scripts += info.Nombre;
            }
        }
        pagina.ClientScript.RegisterClientScriptBlock(typeof(string), "startupscript", scripts, true);
    }

    public static bool RegisterScriptBlock(Control control, string id) {
        
        List<Miscelaneos> lista = (List<Miscelaneos>)Utilidades.GetViewState()["jsc"];
        if (lista == null)
            return false;
        Miscelaneos info = lista.Find(x => x.Id == id);
        if (info == null || string.IsNullOrEmpty(info.Nombre))
        {
            return false;
        }
        ScriptManager.RegisterClientScriptBlock(control, control.GetType(), id, info.Nombre, true);
        return true;
    }
    
    public static void RegisterScriptBlock(Control control, string id, string script)
    {
        List<Miscelaneos> lista = (List<Miscelaneos>)Utilidades.GetViewState()["jsc"];
        if (lista == null)
            lista = new List<Miscelaneos>();
        Miscelaneos info = lista.Find(x => x.Id == id);
        if (info == null)
        {
            if (string.IsNullOrEmpty(script))
                return;
            info = new Miscelaneos(id, script);
            lista.Add(info);
        }
        else
        {
            if (string.IsNullOrEmpty(script))
            {
                lista.Remove(info);
            }
        }
        info.Nombre = script;
        ScriptManager.RegisterClientScriptBlock(control, control.GetType(), id, script, true);
        Utilidades.GetViewState()["jsc"] = lista;
    }

    /*public static string GetJavaScriptInputMask(TextBox text, string mascara, bool clearOnKillFocus)
    {
        bool estatico = true;
        for (int i = 0; i < mascara.Length; i += 3)
        { // cada 3 hay una letra
            if (mascara[i] != '\\')
            {
                estatico = false;
                break;
            }
        }
        text.Attributes["title"] = " ";
        if (estatico)
        {
            text.Text = mascara.Replace("\\", "");
            text.ReadOnly = true;
            return "setTimeout(function() { $('#"
                + text.ClientID
                + "').inputmask('remove'); },100);";
        }
        else
        {
            text.ReadOnly = false;
            return "setTimeout(function() { $('#"
                + text.ClientID
                + "').inputmask('"
                + mascara
                + "', {"
                + (clearOnKillFocus ? "" : "clearMaskOnLostFocus:false,")
                + (CUsuario.GetInstance().CanUpdate() ? "" : "onBeforePaste: function (pastedValue) { return false; },")
                + "onKeyValidation: function (result) { onChangeMask('#"
                + text.ClientID
                + "', '"
                + mascara.Replace("\\", "")
                + @"',result.pos); } })
                .tooltip()
                .focus(function() {
                    var pos= $(this).inputmask('getemptymask').indexOf('_');
                    if(pos!=-1)
                        onChangeMask('#'+$(this).attr('id'), '" + mascara.Replace("\\", "") + @"', pos-1);
                })
                .focusout(function() {
                    $('.ui-tooltip').hide();
                    $(this).tooltip('option', 'content',$(this).inputmask('getemptymask')).tooltip('close');
                }).focusout();
                }, 100);";
        }
    }*/

    public static string GetJavaScriptInputMask(string selector, string selectorname, string mascara, bool clearOnKillFocus)
    {
        bool estatico = true;
        for (int i = 0; i < mascara.Length; i++)
        {
            if (mascara[i] == '[')
            {
                estatico = false;
                break;
            }
        }

        if (estatico)
        {
            return "setTimeout(function() { $('"
                + selector
                + "').inputmask('remove'); },100);";
        }
        else
        {

            bool dentro = false;
            string value = "";
            string jsmask = "";
            string regex = "";

            for (int i = 0; i < mascara.Length; i++)
            {
                if (mascara[i] == '[')
                {
                    value = "";
                    dentro = true;
                }
                else if (dentro && mascara[i] == ']')
                {
                    dentro = false;
                    jsmask += "[s]";
                    regex += ",'[" + value + "]'";
                    value = "";
                }
                else if (!dentro)
                {
                    jsmask += mascara[i].ToString();
                    regex += ",'" + mascara[i] + "'";
                }
                else value += mascara[i];
            }
            if (regex.StartsWith(","))
                regex = regex.Substring(1);

            string jsextend = @"Inputmask.extendAliases({
                " + selectorname + @": {
                    mask: '" + jsmask + @"',
                    regex: [" + regex + @"],
                    definitions:
                    {
                        s:
                        {
                            validator: function(chrs, maskset, pos, strict, opts) {
                                return new RegExp(opts.regex[pos], 'i').test(chrs);
                            },
                            cardinality: 1,
                            casing: 'upper'
                        }
                    },        
                    onKeyValidation: function(chrs, result, opts) {
                    onChangeMaskInput(this, result.pos, opts);
                }
                }
            });";
            return jsextend + "setTimeout(function() { var value= $('" + selector + "').val(); $('"
                + selector
                + "').inputmask('"
                + selectorname
                + "', {"
                + (clearOnKillFocus ? "" : "clearMaskOnLostFocus:false,")
                + (CUsuario.GetInstance().CanUpdate() ? "" : "onBeforePaste: function (pastedValue) { return false; }")
                + @" })
                .tooltip()
                .focusout(function() {
                    $(this).attr('data-original-title',$(this).inputmask('getemptymask')).tooltip('hide');
                    /*$('.ui-tooltip').hide();
                    $(this).tooltip('option', 'content',$(this).inputmask('getemptymask')).tooltip('close');*/
                }).focusout().val(value);
                }, 100);";
        }
    }

    public static string GetJavaScriptInputMask(TextBox text, string mascara, bool clearOnKillFocus) {
        bool estatico = true;
        for (int i = 0; i < mascara.Length; i++) {
            if (mascara[i] == '[') {
                estatico = false;
                break;
            }
        }
        text.Attributes["title"] = " ";
        if (estatico)
        {
            text.Text = mascara;
            text.ReadOnly = true;
            return "setTimeout(function() { $('#"
                + text.ClientID
                + "').inputmask('remove'); },100);";
        } else {

            bool dentro = false;
            string value = "";
            string jsmask = "";
            string regex = "";

            for (int i = 0; i < mascara.Length; i++)
            {
                if (mascara[i] == '[') {
                    value = "";
                    dentro = true;
                } else if (dentro && mascara[i] == ']') {
                    dentro = false;
                    jsmask += "[s]";
                    regex += ",'[" + value + "]'";
                    value = "";
                } else if (!dentro) {
                    jsmask += mascara[i].ToString();
                    regex += ",'" + mascara[i] + "'";
                } else value += mascara[i];
            }
            if (regex.StartsWith(","))
                regex = regex.Substring(1);

            text.ReadOnly = false;
            string jsextend = @"Inputmask.extendAliases({
                " + text.ID + @": {
                    mask: '" + jsmask + @"',
                    regex: [" + regex + @"],
                    definitions:
                    {
                        s:
                        {
                            validator: function(chrs, maskset, pos, strict, opts) {
                                return new RegExp(opts.regex[pos], 'i').test(chrs);
                            },
                            cardinality: 1,
                            casing: 'upper'
                        }
                    },
                    onKeyValidation: function(chrs, result, opts) {
                    onChangeMaskInput(this, result.pos, opts);
                    }
                }
            });";
            return jsextend+ "setTimeout(function() { var value=$('#"
                + text.ClientID
                + "').val(); $('#"
                + text.ClientID
                + "').inputmask('"
                + text.ID
                + "', {"
                + (clearOnKillFocus ? "" : "clearMaskOnLostFocus:false,")
                + (CUsuario.GetInstance().CanUpdate() ? "" : "onBeforePaste: function (pastedValue) { return false; }")
                + @" })
                .tooltip()
                .focusout(function() {
                    $(this).attr('data-original-title',$(this).inputmask('getemptymask')).tooltip('hide');
                    /*$('.ui-tooltip').hide();
                    $(this).tooltip('option', 'content',$(this).inputmask('getemptymask')).tooltip('close');*/
                }).focusout().val(value);
                }, 100);";
        }
    }

    public static string GetRegularExpression(string configuracion)
    {

        string resultado = "";
        string[] valores = configuracion.Split(',');
        for (int i = 0; i < valores.Length; i++)
        {
            if (valores[i] == "0")
                continue;
            if (resultado.Length != 0)
                resultado += "|";
            resultado += "^([a-zA-Z0-9]{" + valores[i].Replace("-", ",") + "})$";
        }
        return resultado;
    }

    /*public static string ReplaceMask(string mascara, ref List<string> mascaras)
    {
        if (string.IsNullOrEmpty(mascara))
            return "";
        // vamos a agregar sentencias de escape a toda la palabra
        bool dentro = false;
        for (int i = 0; i < mascara.Length; i++)
        {
            if (mascara[i] == '[')
                dentro = true;
            else if (dentro && mascara[i] == ']')
                dentro = false;
            else if (!dentro)
            {
                mascara = mascara.Insert(i, "\\\\");
                i += 2;
            }
        }

        mascara = mascara.Replace("[0-9]", "9")
                    .Replace("[A-Z]", "A")
                    .Replace("[0-9A-Z]", "#")
                    .Replace("[A-Z0-9]", "#")
                    .Replace("[A-Z-0-9]", "#")
                    .Replace("[0-9-A-Z]", "#");

        for (int i = 0; i < mascaras.Count; i++)
            mascara = mascara.Replace(mascaras[i], Convert.ToChar(i + 97).ToString());

        int inicio;
        while ((inicio = mascara.IndexOf("[")) != -1)
        {
            int final = mascara.IndexOf("]");
            if (final == -1)
                break;
            string valor = mascara.Substring(inicio, final - inicio + 1);
            string mask = valor.Trim();
            mask = mask.Substring(1, mask.Length - 2);
            mascaras.Add("[" + mask.ToLower() + mask.ToUpper() + "]");
            mascara = mascara.Replace(valor, Convert.ToChar(mascaras.Count - 1 + 97).ToString());
        }
        return mascara;
    }*/
}
