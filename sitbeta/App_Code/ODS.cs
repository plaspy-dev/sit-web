using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SDG.Componentes;

public class ODS
{
    public static bool Update(CConector conector, string ods)
    {
        return UpdateDomicilio(conector, ods) && UpdateGarantia(conector, ods) && UpdateReparacion(conector, ods);
    }

    public static bool UpdateDomicilio(CConector conector, string ods) {
        string query = "DELETE FROM ods_domicilio";
        if (!string.IsNullOrEmpty(ods)) // limpiamos solo la ODS
            query += " WHERE ods=" + Query.GetValor(ods);
        if (conector.QueryMod(query) == -1)
            return false;
        if (conector.QueryMod(@"INSERT INTO ods_domicilio (ods,ingreso,cac,modelo,marca,estado_intermedio,estado_final) 
                    SELECT fechas.id,fechas.ingreso,empleados.sucursal,telefono.modelo,modelo.parametro1,descripcion.estado,SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)
			        FROM fechas
			        LEFT JOIN empleados ON (empleados.id=fechas.id)
			        LEFT JOIN descripcion ON (descripcion.id=fechas.id)
			        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
			        LEFT JOIN movimiento ON (movimiento.id=fechas.id)
			        LEFT JOIN telefono ON (telefono.id=fechas.id)
			        LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
			        WHERE "
                    + (string.IsNullOrEmpty(ods) ? "" : ("fechas.id=" + Query.GetValor(ods) + " AND "))
			        + @"fechas.salidafinal IS NULL -- no se ha entregado
			        AND fechas.ingreso>'2013-08-01 00:00:00'
			        AND (
				        (fechas.reparacion IS NOT NULL -- se ha reparado
				            AND (movimiento.id IS NULL OR (movimiento.envio IS NOT NULL AND movimiento.llegada IS NOT NULL))) -- esta en la ciudad de original
				        OR (fechas.reparacion IS NULL -- no se ha reparado
				            AND fechas.reparacion IS NULL AND descripcion.PropiedadesEx IS NULL AND descripcion.estado=4296) -- es un presupuesto
					)
					AND cac.szReservado IS NOT NULL AND cac.szReservado!=-1 -- solo los cacs") == -1)
            return false;
        return true;
    }

    public static bool UpdateReparacion(CConector conector, string ods)
    {
        return true;
        // esta opcion es para agregar un retrazo a las reparaciones
        string query = string.Format(@"UPDATE fechas 
LEFT JOIN telefono ON (telefono.id=fechas.id)
LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
LEFT JOIN movimiento ON (movimiento.id=fechas.id)
SET fechas.reparacionv=IF(modelo.parametro1!={0},fechas.reparacion, 
IF(movimiento.envio IS NULL, fechas.reparacion,
IF(fechas.calidad>fechas.reparacion AND fechas.calidad<fechas.reparacion+interval 3 hour,fechas.calidad,
IF(fechas.reparacion+interval 3 hour<sysdate(), fechas.reparacion+interval 3 hour, 
NULL
))))
WHERE ", SDG.EBUS.Samsung.SamsungUtils.IdMarcaSamsung);
        if (!string.IsNullOrEmpty(ods)) // limpiamos solo la ODS
            query += "fechas.id=" + Query.GetValor(ods);
        else query += "fechas.reparacionv IS NULL AND fechas.reparacion IS NOT NULL";
        if (conector.QueryMod(query) == -1)
            return false;
        return true;
    }

    public static bool RebuildTableDomicilios(CConector conector)
    {
        return UpdateDomicilio(conector, null);
    }

    public static bool UpdateGarantia(CConector conector, string ods)
    {
        /*
         * codigos de reparacion que implican cambio de servicio completo.
         Marca	Codigo 
        Nokia	280
        Apple	CUG
        LG 	P05
        zte	004
        Huawei	118A
        Alcatel	TUV
        Samsung	PX04
        Motorola	R0034
        Sony	11
        B-mobile	H
        Brightsar	SWP01
        lanix	CS00009
        blackberry	3
         */
        string query = "DELETE FROM extension_garantia";
        if (!string.IsNullOrEmpty(ods)) // limpiamos solo la ODS
            query += " WHERE ods=" + Query.GetValor(ods);
        if (conector.QueryMod(query) == -1)
            return false;
        if (conector.QueryMod(@"INSERT INTO extension_garantia (ods,estado_final,imei,reparacion,compra,cambio_equipo,modelo)
                    SELECT descripcion.id,SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)
                    ,LEFT(TRIM(SUBSTRING_INDEX(SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1),'IMEI:', -1)),15)
                    ,fechas.reparacion,telefono.compra
                    ,IF(SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)=4940,1,(
                    SELECT 1
                    FROM partes 
                    LEFT JOIN shared ON (shared.id=partes.creparacion)
                    WHERE 
                    partes.ods=descripcion.id
                    AND shared.nombre IN (
                    '280'
                    ,'CUG'
                    ,'P05'
                    ,'004'
                    ,'118A'
                    ,'TUV'
                    ,'PX04'
                    ,'R0034'
                    ,'11'
                    ,'H'
                    ,'SWP01'
                    ,'CS00009'
                    ,'3') LIMIT 1
                    ))
                    ,IFNULL(descripcion.nuevo_modelo,telefono.modelo)
                    FROM descripcion 
                    LEFT JOIN fechas ON (fechas.id=descripcion.id)
                    LEFT JOIN telefono ON (telefono.id=descripcion.id)
                    WHERE "
                    + (string.IsNullOrEmpty(ods) ? "" : ("descripcion.id=" + Query.GetValor(ods) + " AND "))
                    + @"SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (4940,690)
                    AND LOCATE('IMEI',descripcion.PropiedadesEx)!=0;") == -1)
            return false;
        return true;
    }

    public static bool RebuildTableGarantias(CConector conector)
    {
        return UpdateGarantia(conector, null);
    }
}
