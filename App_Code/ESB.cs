using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Reflection;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Xml.Serialization;

/// <summary>
/// Descripción breve de ESB
/// </summary>
public class ESB
{
    public enum NombreWebService {

        ConsultarArchivo=0,
        AmdocsUpdateCase=1,
        AmdocsAddNotesToCase=2,
    }

	public ESB() {}
    public bool InsertMessage(Conector conector, string ods, object objeto, NombreWebService tipo) {

        Query query=new Query("webservices_bus");

        query["ods"]= ods;
        query["contenido"]=Serializar.SerializeXML(objeto);
        query["tipo"] = ((int)tipo).ToString();
        
        if(conector.QueryMod(query.GetInsert())==-1)
            return false;

        return true;
    }

    public static object ConsumeMessage(Conector conector, string id) {

        Query query = new Query("webservices_bus");

        object resultado = null;

        query += "ods";
        query += "contenido";
        query+="tipo";

        MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
        if (reader != null && reader.Read()) {
            
            query = new Query("webservices_bus");
            query["recepcion"] = "SYSDATE()";

            string ods= reader["ods"].ToString();
            string contenido = reader["contenido"].ToString();

            NombreWebService tipo = (NombreWebService)Convert.ToInt32(reader["tipo"]);
            try {            
            switch (tipo) { 
                case NombreWebService.AmdocsUpdateCase:
                    Amdocs.UpdateCase.UpdateCaseService updatecase = new Amdocs.UpdateCase.UpdateCaseService();
                    updatecase.Url = ConfigurationManager.AppSettings["Amdocs.UpdateCase"];
                    
                    Amdocs.UpdateCase.UpdateCaseRequest request = Serializar.DesSerializeXML<Amdocs.UpdateCase.UpdateCaseRequest>(contenido, false, false);

                    Amdocs.UpdateCase.UpdateCaseResponse respuesta = updatecase.UpdateCase(request);
                    resultado = respuesta.status;
                    query["resultado"]= Serializar.SerializeXML(respuesta, false, false);
                    // devuelve 0 en la respueta respuesta.status=="0"
                    break;
                case NombreWebService.AmdocsAddNotesToCase:
                    // Actualizacion del caso de amdocs
                    Amdocs.UpdateCaseNotes.UpdateCaseNotesService addnotes = new Amdocs.UpdateCaseNotes.UpdateCaseNotesService();
                    addnotes.Url = ConfigurationManager.AppSettings["Amdocs.UpdateCaseNotes"];


                    Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest requestNotes = Serializar.DesSerializeXML<Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest>(contenido, false, false);
                    Amdocs.UpdateCaseNotes.UpdateCaseNotesResponse respuestaNotes = addnotes.UpdateCaseNotes(requestNotes);
                    resultado = respuestaNotes.status;
                    query["resultado"] = Serializar.SerializeXML(respuestaNotes, false, false);

                    break;
                case NombreWebService.ConsultarArchivo:
                    Digitalizacion.SIT archivos = new Digitalizacion.SIT();
                    archivos.Url = ConfigurationManager.AppSettings["Digitalizacion.SIT"];
                    query["resultado"]= archivos.getODS(ods);
                    break;
                default:
                    return null;
                }
            } catch (Exception ex) {
                resultado = ex.ToString();
                query["error"] = ex.ToString();
            }

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                return null;
            return resultado;
        }
        return resultado;
    }

    public static bool InsertWebService(Conector conector, string ods, string contenido, NombreWebService webService) {

        Query query = new Query("webservices_bus");

        query["ods"] = ods;
        query["contenido"] = contenido;
        query["tipo"] = ((int)webService).ToString();
        query["creacion"]="SYSDATE()";

        return conector.QueryMod(query.GetInsert()) != -1;
    }

    public static bool UpdateCaseAmdocs(Conector conectorAmdocs, string idAmdocs, string ods, AmdocsStatus.Estado eEstado, List<Amdocs.UpdateCase.FlexibleAttributeVO> atributosFlexibles = null) {

        return UpdateCaseAmdocs(conectorAmdocs, idAmdocs, ods, null, eEstado, atributosFlexibles);
    }

    public static bool UpdateCaseAmdocs(Conector conectorAmdocs, string idAmdocs, string ods, string oldStatus, AmdocsStatus.Estado eEstado, List<Amdocs.UpdateCase.FlexibleAttributeVO> atributosFlexibles = null)
    {
        string estado = oldStatus; 
        if(string.IsNullOrEmpty(estado))
            estado= conectorAmdocs.QueryString("SELECT estado FROM amdocs_case WHERE id=" + Query.GetValor(idAmdocs));

        if (estado == AmdocsStatus.GetNombreStatus(eEstado))
            return true; // es el mismo estado

        Amdocs.UpdateCase.UpdateCaseRequest request = new Amdocs.UpdateCase.UpdateCaseRequest();

        request.externalTicketId = idAmdocs;
        request.caseID = idAmdocs;
        request.oldStatus = estado;
        request.newStatus = AmdocsStatus.GetNombreStatus(eEstado);
        request.sourceSystem = "SIT";
        request.updateDate = DateTime.Now;
        if (atributosFlexibles!=null)
            request.flexibleAttribute = atributosFlexibles.ToArray();

        /*if(fecha!=null)
            request.receivedDate = fecha.Value;*/

        if(!InsertWebService(conectorAmdocs, ods, Serializar.SerializeXML(request, false, false), NombreWebService.AmdocsUpdateCase))
            return false;
        
        Query query = new Query("amdocs_case");

        query["estado"] = AmdocsStatus.GetNombreStatus(eEstado);
        query["ods"] = ods;
        
        return conectorAmdocs.QueryMod(query.GetUpdate("id=" + Query.GetValor(idAmdocs))) != -1;
    }

    public static bool AmdocsAddNotesToCase(Conector conectorAmdocs, string idAmdocs, string ods, string notas) {

        Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest requestNotes = new Amdocs.UpdateCaseNotes.UpdateCaseNotesRequest();

        requestNotes.caseID = idAmdocs;
        requestNotes.sourceSystem = "SIT";
        requestNotes.notes = notas;

        return InsertWebService(conectorAmdocs, ods, Serializar.SerializeXML(requestNotes, false, false), NombreWebService.AmdocsAddNotesToCase);
    } 

    public static bool GetArchivo(Conector conector, string ods) {

        return InsertWebService(conector, ods, ods, NombreWebService.ConsultarArchivo);
    }
}
