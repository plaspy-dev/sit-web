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
    public ArrayList m_saTablas;
    public ArrayList m_saFinal;
    public ArrayList m_naLimites;


	public TablasH()
	{
        m_saTablas = new ArrayList();
        m_saFinal = new ArrayList();
        m_naLimites = new ArrayList();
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
	public TablasH(CConector conector)
	{
        m_saTablas= new ArrayList();
        m_saFinal = new ArrayList();
        m_naLimites = new ArrayList();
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
        Add("1", Convert.ToInt32(conector.QueryString("SELECT nombre FROM shared WHERE nReservado=22;")));
	}

    public void Add(string final, int limite) {

	    m_saFinal.Add(final);
	    m_naLimites.Add(limite);
    }

    public string ReplaceInicio(string expresion, string tabla, string final, string separador) {
	    return expresion.Replace(separador+tabla + " ", separador+tabla+final + " ");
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
		    if(ods<(int)m_naLimites[i]) {
			    fin= m_saFinal[i].ToString();
		    }
	    }
	    if(fin.Length>0) {
		    for( int i=0; i<m_saTablas.Count; i++) {
			    // reemplazar todo lo que tiene punto
			    query= ReplaceFin(query, m_saTablas[i].ToString(), fin, ".");
			    query= ReplaceInicio(query, m_saTablas[i].ToString(), fin, " LEFT JOIN ");
			    query= ReplaceInicio(query, m_saTablas[i].ToString(), fin, " FROM ");
			    query= ReplaceInicio(query, m_saTablas[i].ToString(), fin, " INTO ");
			    query= ReplaceInicio(query, m_saTablas[i].ToString(), fin, "UPDATE ");
		    }
	    }
	    return query;
    }

    public string ParseQuery(string query, string ods) {

	    if(ods.Length==0)
		    return query;
	    return ParseQuery(query, Convert.ToInt32(ods));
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
		    final+=ParseQuery(query, ((int)m_naLimites[i])-1);
	    }
	    if(query[0]!='(')
		    final+= " )";
	    return final;
    }

}
