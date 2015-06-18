using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;

/// <summary>
/// Summary description for ESB
/// </summary>
public partial class ESB
{
    public static bool UpdateCaseAmdocs(Conector conectorAmdocs, string idAmdocs, string ods, AmdocsStatus.Estado eEstado, List<Amdocs.UpdateCase.FlexibleAttributeVO> atributosFlexibles = null)
    {
        return UpdateCaseAmdocs(conectorAmdocs, idAmdocs, ods, null, eEstado, atributosFlexibles);
    }

    public static bool UpdateCaseAmdocs(Conector conectorAmdocs, string idAmdocs, string ods, string oldStatus, AmdocsStatus.Estado eEstado, List<Amdocs.UpdateCase.FlexibleAttributeVO> atributosFlexibles = null)
    {
        string estado = oldStatus;
        if (string.IsNullOrEmpty(estado))
            estado = conectorAmdocs.QueryString("SELECT estado FROM amdocs_case WHERE id=" + Query.GetValor(idAmdocs));

        if (estado == AmdocsStatus.GetNombreStatus(eEstado))
            return true; // es el mismo estado

        Amdocs.UpdateCase.UpdateCaseRequest request = new Amdocs.UpdateCase.UpdateCaseRequest();

        request.externalTicketId = idAmdocs;
        request.caseID = idAmdocs;
        request.oldStatus = estado;
        request.newStatus = AmdocsStatus.GetNombreStatus(eEstado);
        request.sourceSystem = "SIT";
        request.updateDate = DateTime.Now;
        if (atributosFlexibles != null)
            request.flexibleAttribute = atributosFlexibles.ToArray();

        /*if(fecha!=null)
            request.receivedDate = fecha.Value;*/

        if (!InsertWebService(conectorAmdocs, ods, Serializar.SerializeXML(request, false, false), NombreWebService.AmdocsUpdateCase))
            return false;

        Query query = new Query("amdocs_case");

        query["estado"] = AmdocsStatus.GetNombreStatus(eEstado);
        query["ods"] = ods;

        return conectorAmdocs.QueryMod(query.GetUpdate("id=" + Query.GetValor(idAmdocs))) != -1;
    }

    public static bool AmdocsAddNotesToCase(Conector conectorAmdocs, string idAmdocs, string ods, string notas)
    {

        Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest requestNotes = new Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest();

        requestNotes.caseID = idAmdocs;
        requestNotes.sourceSystem = "SIT";
        requestNotes.notes = notas;

        return InsertWebService(conectorAmdocs, ods, Serializar.SerializeXML(requestNotes, false, false), NombreWebService.AmdocsAddNotesToCase);
    } 
}