using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections;

/// <summary>
/// Descripción breve de TablasH
/// </summary>
public class TablasH
{
    public List<string> m_saTablas;
    public List<string> m_saFinal;
    public List<int> m_naLimites;

	public TablasH()
	{
        m_saTablas = new List<string>();
        m_saFinal = new List<string>();
        m_naLimites = new List<int>();
	    m_saTablas.Add("descripcion");
	    m_saTablas.Add("telefono");
	    m_saTablas.Add("empleados");
	    m_saTablas.Add("fechas");
	    m_saTablas.Add("movimiento");
	    m_saTablas.Add("partes");
	    m_saTablas.Add("usuario");
	    m_saTablas.Add("digitacion");
	    m_saTablas.Add("ods");
	    m_saTablas.Add("clienteods");
        Add("1", Convert.ToInt32(Shared.Get(Shared.Tipos.Historico)[0].Nombre));
	}

    public void Add(string final, int limite) {

	    m_saFinal.Add(final);
	    m_naLimites.Add(limite);
    }

    public string ReplaceInicio(string expresion, string tabla, string final, string separador) {
        return expresion.Replace(separador + tabla + " ", separador + tabla + final + " ")
            .Replace(separador + tabla + "\n", separador + tabla + final + "\n")
            .Replace(separador + tabla + "\r", separador + tabla + final + "\r");
    }

    public string ReplaceFin(string expresion, string tabla, string final, string separador) {
	    return expresion.Replace(tabla+separador, tabla+final+separador);
    }

    public string ParseQuery(string query, int ods) {
	
	    if( ods==0)
		    return query;
	    if(query.Length==0)
		    return query;
	    string fin="";
	    for( int i=0; i<m_naLimites.Count; i++) {
		    if(ods<m_naLimites[i]) {
			    fin= m_saFinal[i];
		    }
	    }
	    if(fin.Length>0) {
		    for( int i=0; i<m_saTablas.Count; i++) {
			    // reemplazar todo lo que tiene punto
                query = ReplaceFin(query, m_saTablas[i], fin, ".");
                query = ReplaceInicio(query, m_saTablas[i], fin, "LEFT JOIN ");
                query = ReplaceInicio(query, m_saTablas[i], fin, "FROM ");
                query = ReplaceInicio(query, m_saTablas[i], fin, "INTO ");
                query = ReplaceInicio(query, m_saTablas[i], fin, "UPDATE ");
		    }
	    }
	    return query;
    }

    public string ParseQuery(string query, string ods) {

	    if(string.IsNullOrEmpty(ods))
		    return query;
        try
        {
            return ParseQuery(query, Convert.ToInt32(ods));
        } catch { }
        return query;
    }

    public string BuildFullQuery(string query) {

	    if(query.Length==0)
		    return query;
	    string final="";
	    if(query[0]!='(')
		    final = "( ";
	    final+= query;
	    for( int i=0; i<m_naLimites.Count; i++) {
		    if(query[0]!='(')
			    final+=" ) ";
		    final+=" UNION ";
		    if(query[0]!='(')
			    final+=" ( ";
		    final+=ParseQuery(query, (m_naLimites[i])-1);
	    }
	    if(query[0]!='(')
		    final+= " )";
	    return final;
    }

}
