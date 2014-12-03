using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using SDG.Componentes;

/// <summary>
/// Descripción breve de CompressedPage
/// </summary>
public class CompressedPage : System.Web.UI.Page
{
    protected override object LoadPageStateFromPersistenceMedium()
    {
        return Serializar.DesSerializeBinary<object>(Request.Form["__VC"]);
    }
    protected override void SavePageStateToPersistenceMedium(object state)
    {
        ClientScript.RegisterHiddenField("__VC", Serializar.SerializeBinary(state));
    }
}