/*var SIT= SIT || {};
SIT.ods= {
	'ODS': '810042',
	'ingreso': '01/01/2012',
	'cac': 'CENTRO DEMO',
	'documento': '1000000142',
	'nombre': 'Persona Ejemplo',
	'telefono': '3000000142',
	'direccion': 'Calle Ejemplo 100',
	'email': 'cliente@example.invalid',
	'modelo': 'MODELO-DEMO',
	'min': '3000000142',
	'imei': '000000000001024',
	'serial': 'SERIAL-DEMO-0142',
	'compra': '01/01/2012',
	'departamento': 'REGIÓN DEMO',
	'ciudad': 'CIUDAD DEMO',
    'key': 'DEMO-0142'
};*/

var Latinise={};Latinise.latin_map={"Á":"A","Ă":"A","Ắ":"A","Ặ":"A","Ằ":"A","Ẳ":"A","Ẵ":"A","Ǎ":"A","Â":"A","Ấ":"A","Ậ":"A","Ầ":"A","Ẩ":"A","Ẫ":"A","Ä":"A","Ǟ":"A","Ȧ":"A","Ǡ":"A","Ạ":"A","Ȁ":"A","À":"A","Ả":"A","Ȃ":"A","Ā":"A","Ą":"A","Å":"A","Ǻ":"A","Ḁ":"A","Ⱥ":"A","Ã":"A","Ꜳ":"AA","Æ":"AE","Ǽ":"AE","Ǣ":"AE","Ꜵ":"AO","Ꜷ":"AU","Ꜹ":"AV","Ꜻ":"AV","Ꜽ":"AY","Ḃ":"B","Ḅ":"B","Ɓ":"B","Ḇ":"B","Ƀ":"B","Ƃ":"B","Ć":"C","Č":"C","Ç":"C","Ḉ":"C","Ĉ":"C","Ċ":"C","Ƈ":"C","Ȼ":"C","Ď":"D","Ḑ":"D","Ḓ":"D","Ḋ":"D","Ḍ":"D","Ɗ":"D","Ḏ":"D","ǲ":"D","ǅ":"D","Đ":"D","Ƌ":"D","Ǳ":"DZ","Ǆ":"DZ","É":"E","Ĕ":"E","Ě":"E","Ȩ":"E","Ḝ":"E","Ê":"E","Ế":"E","Ệ":"E","Ề":"E","Ể":"E","Ễ":"E","Ḙ":"E","Ë":"E","Ė":"E","Ẹ":"E","Ȅ":"E","È":"E","Ẻ":"E","Ȇ":"E","Ē":"E","Ḗ":"E","Ḕ":"E","Ę":"E","Ɇ":"E","Ẽ":"E","Ḛ":"E","Ꝫ":"ET","Ḟ":"F","Ƒ":"F","Ǵ":"G","Ğ":"G","Ǧ":"G","Ģ":"G","Ĝ":"G","Ġ":"G","Ɠ":"G","Ḡ":"G","Ǥ":"G","Ḫ":"H","Ȟ":"H","Ḩ":"H","Ĥ":"H","Ⱨ":"H","Ḧ":"H","Ḣ":"H","Ḥ":"H","Ħ":"H","Í":"I","Ĭ":"I","Ǐ":"I","Î":"I","Ï":"I","Ḯ":"I","İ":"I","Ị":"I","Ȉ":"I","Ì":"I","Ỉ":"I","Ȋ":"I","Ī":"I","Į":"I","Ɨ":"I","Ĩ":"I","Ḭ":"I","Ꝺ":"D","Ꝼ":"F","Ᵹ":"G","Ꞃ":"R","Ꞅ":"S","Ꞇ":"T","Ꝭ":"IS","Ĵ":"J","Ɉ":"J","Ḱ":"K","Ǩ":"K","Ķ":"K","Ⱪ":"K","Ꝃ":"K","Ḳ":"K","Ƙ":"K","Ḵ":"K","Ꝁ":"K","Ꝅ":"K","Ĺ":"L","Ƚ":"L","Ľ":"L","Ļ":"L","Ḽ":"L","Ḷ":"L","Ḹ":"L","Ⱡ":"L","Ꝉ":"L","Ḻ":"L","Ŀ":"L","Ɫ":"L","ǈ":"L","Ł":"L","Ǉ":"LJ","Ḿ":"M","Ṁ":"M","Ṃ":"M","Ɱ":"M","Ń":"N","Ň":"N","Ņ":"N","Ṋ":"N","Ṅ":"N","Ṇ":"N","Ǹ":"N","Ɲ":"N","Ṉ":"N","Ƞ":"N","ǋ":"N","Ñ":"N","Ǌ":"NJ","Ó":"O","Ŏ":"O","Ǒ":"O","Ô":"O","Ố":"O","Ộ":"O","Ồ":"O","Ổ":"O","Ỗ":"O","Ö":"O","Ȫ":"O","Ȯ":"O","Ȱ":"O","Ọ":"O","Ő":"O","Ȍ":"O","Ò":"O","Ỏ":"O","Ơ":"O","Ớ":"O","Ợ":"O","Ờ":"O","Ở":"O","Ỡ":"O","Ȏ":"O","Ꝋ":"O","Ꝍ":"O","Ō":"O","Ṓ":"O","Ṑ":"O","Ɵ":"O","Ǫ":"O","Ǭ":"O","Ø":"O","Ǿ":"O","Õ":"O","Ṍ":"O","Ṏ":"O","Ȭ":"O","Ƣ":"OI","Ꝏ":"OO","Ɛ":"E","Ɔ":"O","Ȣ":"OU","Ṕ":"P","Ṗ":"P","Ꝓ":"P","Ƥ":"P","Ꝕ":"P","Ᵽ":"P","Ꝑ":"P","Ꝙ":"Q","Ꝗ":"Q","Ŕ":"R","Ř":"R","Ŗ":"R","Ṙ":"R","Ṛ":"R","Ṝ":"R","Ȑ":"R","Ȓ":"R","Ṟ":"R","Ɍ":"R","Ɽ":"R","Ꜿ":"C","Ǝ":"E","Ś":"S","Ṥ":"S","Š":"S","Ṧ":"S","Ş":"S","Ŝ":"S","Ș":"S","Ṡ":"S","Ṣ":"S","Ṩ":"S","Ť":"T","Ţ":"T","Ṱ":"T","Ț":"T","Ⱦ":"T","Ṫ":"T","Ṭ":"T","Ƭ":"T","Ṯ":"T","Ʈ":"T","Ŧ":"T","Ɐ":"A","Ꞁ":"L","Ɯ":"M","Ʌ":"V","Ꜩ":"TZ","Ú":"U","Ŭ":"U","Ǔ":"U","Û":"U","Ṷ":"U","Ü":"U","Ǘ":"U","Ǚ":"U","Ǜ":"U","Ǖ":"U","Ṳ":"U","Ụ":"U","Ű":"U","Ȕ":"U","Ù":"U","Ủ":"U","Ư":"U","Ứ":"U","Ự":"U","Ừ":"U","Ử":"U","Ữ":"U","Ȗ":"U","Ū":"U","Ṻ":"U","Ų":"U","Ů":"U","Ũ":"U","Ṹ":"U","Ṵ":"U","Ꝟ":"V","Ṿ":"V","Ʋ":"V","Ṽ":"V","Ꝡ":"VY","Ẃ":"W","Ŵ":"W","Ẅ":"W","Ẇ":"W","Ẉ":"W","Ẁ":"W","Ⱳ":"W","Ẍ":"X","Ẋ":"X","Ý":"Y","Ŷ":"Y","Ÿ":"Y","Ẏ":"Y","Ỵ":"Y","Ỳ":"Y","Ƴ":"Y","Ỷ":"Y","Ỿ":"Y","Ȳ":"Y","Ɏ":"Y","Ỹ":"Y","Ź":"Z","Ž":"Z","Ẑ":"Z","Ⱬ":"Z","Ż":"Z","Ẓ":"Z","Ȥ":"Z","Ẕ":"Z","Ƶ":"Z","Ĳ":"IJ","Œ":"OE","ᴀ":"A","ᴁ":"AE","ʙ":"B","ᴃ":"B","ᴄ":"C","ᴅ":"D","ᴇ":"E","ꜰ":"F","ɢ":"G","ʛ":"G","ʜ":"H","ɪ":"I","ʁ":"R","ᴊ":"J","ᴋ":"K","ʟ":"L","ᴌ":"L","ᴍ":"M","ɴ":"N","ᴏ":"O","ɶ":"OE","ᴐ":"O","ᴕ":"OU","ᴘ":"P","ʀ":"R","ᴎ":"N","ᴙ":"R","ꜱ":"S","ᴛ":"T","ⱻ":"E","ᴚ":"R","ᴜ":"U","ᴠ":"V","ᴡ":"W","ʏ":"Y","ᴢ":"Z","á":"a","ă":"a","ắ":"a","ặ":"a","ằ":"a","ẳ":"a","ẵ":"a","ǎ":"a","â":"a","ấ":"a","ậ":"a","ầ":"a","ẩ":"a","ẫ":"a","ä":"a","ǟ":"a","ȧ":"a","ǡ":"a","ạ":"a","ȁ":"a","à":"a","ả":"a","ȃ":"a","ā":"a","ą":"a","ᶏ":"a","ẚ":"a","å":"a","ǻ":"a","ḁ":"a","ⱥ":"a","ã":"a","ꜳ":"aa","æ":"ae","ǽ":"ae","ǣ":"ae","ꜵ":"ao","ꜷ":"au","ꜹ":"av","ꜻ":"av","ꜽ":"ay","ḃ":"b","ḅ":"b","ɓ":"b","ḇ":"b","ᵬ":"b","ᶀ":"b","ƀ":"b","ƃ":"b","ɵ":"o","ć":"c","č":"c","ç":"c","ḉ":"c","ĉ":"c","ɕ":"c","ċ":"c","ƈ":"c","ȼ":"c","ď":"d","ḑ":"d","ḓ":"d","ȡ":"d","ḋ":"d","ḍ":"d","ɗ":"d","ᶑ":"d","ḏ":"d","ᵭ":"d","ᶁ":"d","đ":"d","ɖ":"d","ƌ":"d","ı":"i","ȷ":"j","ɟ":"j","ʄ":"j","ǳ":"dz","ǆ":"dz","é":"e","ĕ":"e","ě":"e","ȩ":"e","ḝ":"e","ê":"e","ế":"e","ệ":"e","ề":"e","ể":"e","ễ":"e","ḙ":"e","ë":"e","ė":"e","ẹ":"e","ȅ":"e","è":"e","ẻ":"e","ȇ":"e","ē":"e","ḗ":"e","ḕ":"e","ⱸ":"e","ę":"e","ᶒ":"e","ɇ":"e","ẽ":"e","ḛ":"e","ꝫ":"et","ḟ":"f","ƒ":"f","ᵮ":"f","ᶂ":"f","ǵ":"g","ğ":"g","ǧ":"g","ģ":"g","ĝ":"g","ġ":"g","ɠ":"g","ḡ":"g","ᶃ":"g","ǥ":"g","ḫ":"h","ȟ":"h","ḩ":"h","ĥ":"h","ⱨ":"h","ḧ":"h","ḣ":"h","ḥ":"h","ɦ":"h","ẖ":"h","ħ":"h","ƕ":"hv","í":"i","ĭ":"i","ǐ":"i","î":"i","ï":"i","ḯ":"i","ị":"i","ȉ":"i","ì":"i","ỉ":"i","ȋ":"i","ī":"i","į":"i","ᶖ":"i","ɨ":"i","ĩ":"i","ḭ":"i","ꝺ":"d","ꝼ":"f","ᵹ":"g","ꞃ":"r","ꞅ":"s","ꞇ":"t","ꝭ":"is","ǰ":"j","ĵ":"j","ʝ":"j","ɉ":"j","ḱ":"k","ǩ":"k","ķ":"k","ⱪ":"k","ꝃ":"k","ḳ":"k","ƙ":"k","ḵ":"k","ᶄ":"k","ꝁ":"k","ꝅ":"k","ĺ":"l","ƚ":"l","ɬ":"l","ľ":"l","ļ":"l","ḽ":"l","ȴ":"l","ḷ":"l","ḹ":"l","ⱡ":"l","ꝉ":"l","ḻ":"l","ŀ":"l","ɫ":"l","ᶅ":"l","ɭ":"l","ł":"l","ǉ":"lj","ſ":"s","ẜ":"s","ẛ":"s","ẝ":"s","ḿ":"m","ṁ":"m","ṃ":"m","ɱ":"m","ᵯ":"m","ᶆ":"m","ń":"n","ň":"n","ņ":"n","ṋ":"n","ȵ":"n","ṅ":"n","ṇ":"n","ǹ":"n","ɲ":"n","ṉ":"n","ƞ":"n","ᵰ":"n","ᶇ":"n","ɳ":"n","ñ":"n","ǌ":"nj","ó":"o","ŏ":"o","ǒ":"o","ô":"o","ố":"o","ộ":"o","ồ":"o","ổ":"o","ỗ":"o","ö":"o","ȫ":"o","ȯ":"o","ȱ":"o","ọ":"o","ő":"o","ȍ":"o","ò":"o","ỏ":"o","ơ":"o","ớ":"o","ợ":"o","ờ":"o","ở":"o","ỡ":"o","ȏ":"o","ꝋ":"o","ꝍ":"o","ⱺ":"o","ō":"o","ṓ":"o","ṑ":"o","ǫ":"o","ǭ":"o","ø":"o","ǿ":"o","õ":"o","ṍ":"o","ṏ":"o","ȭ":"o","ƣ":"oi","ꝏ":"oo","ɛ":"e","ᶓ":"e","ɔ":"o","ᶗ":"o","ȣ":"ou","ṕ":"p","ṗ":"p","ꝓ":"p","ƥ":"p","ᵱ":"p","ᶈ":"p","ꝕ":"p","ᵽ":"p","ꝑ":"p","ꝙ":"q","ʠ":"q","ɋ":"q","ꝗ":"q","ŕ":"r","ř":"r","ŗ":"r","ṙ":"r","ṛ":"r","ṝ":"r","ȑ":"r","ɾ":"r","ᵳ":"r","ȓ":"r","ṟ":"r","ɼ":"r","ᵲ":"r","ᶉ":"r","ɍ":"r","ɽ":"r","ↄ":"c","ꜿ":"c","ɘ":"e","ɿ":"r","ś":"s","ṥ":"s","š":"s","ṧ":"s","ş":"s","ŝ":"s","ș":"s","ṡ":"s","ṣ":"s","ṩ":"s","ʂ":"s","ᵴ":"s","ᶊ":"s","ȿ":"s","ɡ":"g","ᴑ":"o","ᴓ":"o","ᴝ":"u","ť":"t","ţ":"t","ṱ":"t","ț":"t","ȶ":"t","ẗ":"t","ⱦ":"t","ṫ":"t","ṭ":"t","ƭ":"t","ṯ":"t","ᵵ":"t","ƫ":"t","ʈ":"t","ŧ":"t","ᵺ":"th","ɐ":"a","ᴂ":"ae","ǝ":"e","ᵷ":"g","ɥ":"h","ʮ":"h","ʯ":"h","ᴉ":"i","ʞ":"k","ꞁ":"l","ɯ":"m","ɰ":"m","ᴔ":"oe","ɹ":"r","ɻ":"r","ɺ":"r","ⱹ":"r","ʇ":"t","ʌ":"v","ʍ":"w","ʎ":"y","ꜩ":"tz","ú":"u","ŭ":"u","ǔ":"u","û":"u","ṷ":"u","ü":"u","ǘ":"u","ǚ":"u","ǜ":"u","ǖ":"u","ṳ":"u","ụ":"u","ű":"u","ȕ":"u","ù":"u","ủ":"u","ư":"u","ứ":"u","ự":"u","ừ":"u","ử":"u","ữ":"u","ȗ":"u","ū":"u","ṻ":"u","ų":"u","ᶙ":"u","ů":"u","ũ":"u","ṹ":"u","ṵ":"u","ᵫ":"ue","ꝸ":"um","ⱴ":"v","ꝟ":"v","ṿ":"v","ʋ":"v","ᶌ":"v","ⱱ":"v","ṽ":"v","ꝡ":"vy","ẃ":"w","ŵ":"w","ẅ":"w","ẇ":"w","ẉ":"w","ẁ":"w","ⱳ":"w","ẘ":"w","ẍ":"x","ẋ":"x","ᶍ":"x","ý":"y","ŷ":"y","ÿ":"y","ẏ":"y","ỵ":"y","ỳ":"y","ƴ":"y","ỷ":"y","ỿ":"y","ȳ":"y","ẙ":"y","ɏ":"y","ỹ":"y","ź":"z","ž":"z","ẑ":"z","ʑ":"z","ⱬ":"z","ż":"z","ẓ":"z","ȥ":"z","ẕ":"z","ᵶ":"z","ᶎ":"z","ʐ":"z","ƶ":"z","ɀ":"z","ﬀ":"ff","ﬃ":"ffi","ﬄ":"ffl","ﬁ":"fi","ﬂ":"fl","ĳ":"ij","œ":"oe","ﬆ":"st","ₐ":"a","ₑ":"e","ᵢ":"i","ⱼ":"j","ₒ":"o","ᵣ":"r","ᵤ":"u","ᵥ":"v","ₓ":"x"};
String.prototype.latinise=function(){return this.replace(/[^A-Za-z0-9\[\] ]/g,function(a){return Latinise.latin_map[a]||a})};
String.prototype.latinize=String.prototype.latinise;

(function() {
var $ = window.jQuery.noConflict();

function pad2(number) {
	if(number<10)
		return "0" + number;
	return number;
}

// console.log(document.location.href);
/*if(document.location.href=="http://gspn3.samsungcsportal.com/index.jsp") {
	$("input[name='LOGIN_ID']").val("portal-demo-user");
	$("input[name='LOGIN_PWD']").val("PortalOnly_Demo_2026!");
	$(".login_btn").click();
} else*/ if(document.location.href=="http://gspn3.samsungcsportal.com/basis/common/topMenu.jsp") {
	if(!sessionStorage["SIT_negocios"]) {
		$("#MAIN_04").children().click();
		sessionStorage["SIT_negocios"]=1;
	}
} else if (document.location.href == "http://biz3.samsungcsportal.com/B2BLeftMenuScroll.jsp") {
    SIT.reload = function (param) {
		if(typeof(param)!="undefined" && param=='search')
			$("td[id='Service Tracking']").find("td:contains('Service Order Management Light')").click();
        else $("td[id='Service Tracking']").find("td:contains('Crear')").click();
    };
    if (!sessionStorage["SIT_create"]) {
        SIT.reload();
        sessionStorage["SIT_create"] = 1;
    }
} else if(document.location.href.startsWith("http://biz3.samsungcsportal.com/svctracking/svcorder/ServiceOrderCreate.jsp")) {
	
    $("#ASC_JOB_NO").val(SIT.ods.ods);
	function getCleanCAC(cac) {
		return cac.toLowerCase().replace("cac", "").replace(/[^A-Z]/gi, '');
	}
	
	var cac = getCleanCAC(SIT.ods.cac);
	// Se selecciona interno por defecto
	$("#CC_CODE").val("6382004798").find("option").each(function() {
		if(getCleanCAC($(this).text()).indexOf(cac)!=-1) {
			$(this).attr("selected", "selected");
			return true;
		}
	});
	
	var nombrearray = SIT.ods.nombre.split(" ");
	var nombres;
	var apellidos;
	
	if(nombrearray.length>3) {
		nombres= nombrearray[0] + " " + nombrearray[1];
		apellidos= nombrearray.slice(2).join(" ");
	} else {
		nombres= nombrearray[0];
		apellidos= nombrearray.slice(1).join(" ");
	}
	
	$("#D_NAME_LAST").val(apellidos);
	$("#TEL").val(SIT.ods.telefono);
	$("#CARRIER").val("102");
	
	localStorage.removeItem("SIT_model");
	eval($("#MODEL").val(SIT.ods.modelo).change().parent().find("a").attr("href"));
	
	var currentDate= new Date();
	var ingresodate = pad2(currentDate.getDate()) + "/" + pad2(currentDate.getMonth() + 1) + "/" + currentDate.getFullYear(); // SIT.ods.ingreso.split(" ")[0];
	var ingresotime = pad2(currentDate.getHours()) + ":" + pad2(currentDate.getMinutes()) + ":" + pad2(currentDate.getHours());// SIT.ods.ingreso.split(" ")[1];
	
	// Esto es para el captcha
	/*currentDate.setMinutes(currentDate.getMinutes()-5);
	var timeString = timeToString(currentDate);
	$("#enterCreationDateTime").val(timeString);*/


	$("#FIRST_APP_DATE,#REQUEST_DATE,#UNIT_RECV_DATE").val(ingresodate);
	$("#FIRST_APP_TIME,#REQUEST_TIME,#UNIT_RECV_TIME").val(ingresotime);

	function saveAll() {
	    if(localStorage["SIT_client"]) {
			window.alert= function(msg) {
			    if (msg.toLowerCase().indexOf("created") != -1) {
					var samsungCase= msg.replace(/[^0-9]/gi, '');
					console.log("alert: " + msg);
					localStorage.removeItem("SIT_enginer");
					try { chrome.runtime.sendMessage(SIT.extensionId, { text: "sit.samsung.reload", param: 'search' }); } catch (e) { }
					// eval($("a:contains('S/O Update')").attr("href"));
				} else if(msg=="Por razones de seguridad es necesaria la certificación del CAPTCHA.") {
					console.log("alert: " + msg);
					$("#recaptcha_response_field").focus();
				} else { window._alert(msg); }
			}
			eval($("a:contains('Guardar')").attr("href"));
		} else setTimeout(saveAll, 500);
	}
	
	function selectSymptom3() {
		if($("#SYMPTOM_CAT3").find("option[value='01']").length>0) {
		    $("#SYMPTOM_CAT3").val("01").change();
		    if (!SIT.ods.garantia)
		        $("#WTY_EXCEPTION").val("VOID1");
			saveAll();
		} else setTimeout(selectSymptom3, 500);
	}
	
	function selectSymptom2() {
		if($("#SYMPTOM_CAT2").find("option[value='01']").length>0) {
			$("#SYMPTOM_CAT2").val("01").change();
			selectSymptom3();
		} else setTimeout(selectSymptom2, 500);
	}
	
	function setServiceType() {
		if($("#PRODUCT_DATE").val().length>0) {
			$("#SERVICE_TYPE").val("PS").change();
			localStorage.removeItem("SIT_client");
			eval($("#D_NAME_FIRST").val(nombres).closest("table").find("a:contains('Search')").attr("href"));
			// pendiente validar estos
			$("#SYMPTOM_CAT1").val("LD").change();
			selectSymptom2();
		} else setTimeout(setServiceType, 1000);
	}
	
	function setPurchaseDate() {
		if($("#UN_IO").val().length>0) {
		    eval($("#PURCHASE_DATE").val(SIT.ods.compra).closest("table").find("a:contains('Check')").attr("href"));
			setServiceType();
		} else setTimeout(setPurchaseDate, 1000);
	}
	
	function setSerialIMEI() {
		if(localStorage["SIT_model"]) {
			$("#SERVICE_TYPE").val("PS").change();
			$("#SERIAL_NO").val(SIT.ods.serial);
			$("#IMEI").val(SIT.ods.imei).change();
			setPurchaseDate();
		} else setTimeout(setSerialIMEI, 1000);
	}
	setSerialIMEI();
} else if(document.location.href=="http://biz3.samsungcsportal.com/svctracking/common/SVCPopCustomerSearch.jsp") {

	createNew(0,0);
	var $div= $("#divcustomercreate");
	
	$div.find("#HOME_PHONE").val(SIT.ods.telefono);
	$div.find("#MOBILE_PHONE").val(SIT.ods.min);
	$div.find("#EMAIL").val(SIT.ods.email);
	$div.find("#CITY").val(SIT.ods.ciudad);
	$div.find("#STREET1").val(SIT.ods.direccion);
	$div.find("#GENDER").val("M");
	
	var departamento = SIT.ods.departamento.toLowerCase().latinise();
	
	function confirmSave() {
		var $a= $("#divbuttonchange").find("a:contains('Confirm'):visible");
		if($a.length==0) {
			setTimeout(confirmSave, 1000);
		} else {
		    window.alert = function (msg) {
		        if (msg.toLowerCase().indexOf("success") != -1) {
		            console.log("alert: " + msg);
		        } else { window._alert(msg); }
		    }
			localStorage["SIT_client"]=1;
			eval($a.attr("href"));
		}
	}
	
	function isVisible() {
		var $a= $("#searchContentTableBody tr td a");
		if($a.length!=0) 
			eval($a.attr("href"));
		
		$a= $("#divbuttonchange").find("a:contains('Confirm'):visible");
		if($a.length==0) {
			if($div.is(":visible")) {
				$div.find("#REGION_CODE").find("option").each(function() {
					if($(this).text().toLowerCase().latinise()==departamento) {
						$(this).attr("selected", "selected");
						return true;
					}
				});
				eval($("#divbuttonsave").find("a").attr("href"));
				setTimeout(confirmSave, 1000);
			} else {
				createNew(0,0);
				setTimeout(isVisible, 1000);
			}
		} else {
			localStorage["SIT_client"]=1;
			eval($a.attr("href"));
		}
	}
	setTimeout(isVisible, 1000);
} else if(document.location.href=="http://biz3.samsungcsportal.com/svctracking/common/SVCPopModelSearch.jsp") {
	function selectModel() {
		var $a= $("#searchContentTableBody tr td:first a");
		if($a.length>0) {
			localStorage["SIT_model"]=1;
			$a.click();	
		} else setTimeout(selectModel, 1000);
	}
	selectModel();
} else if(document.location.href.startsWith("http://biz3.samsungcsportal.com/svctracking/lite/ServiceOrderListLite.jsp")) {
	
	function selectODS() {
		if(jQuery("a:contains('Edit')").length>0) {
			eval(jQuery("a:contains('Edit')").attr("href"));
		} else setTimeout(selectODS, 1000);
	}
	
	jQuery("#asc_job_no").val(SIT.ods.ods);
	eval(jQuery("a:contains('Busqueda rapida')").attr("href"));
	selectODS();
} else if(document.location.href.startsWith("http://biz3.samsungcsportal.com/gspn/operate.do")) {
	// asignando ingeniero
	function onSaved(samsungCase) {

	    var url = "https://org-21.example.test/sitbeta/samsung/extension/";
	    $.ajax({
	        url: url + "uo",
	        dataType: "jsonp",
	        success: function (response) {
	            var object = response;
	            if (object.code == 200) { // OK
	                try { chrome.runtime.sendMessage(SIT.extensionId, { text: "sit.samsung.ods", ods: SIT.ods.ods, key: SIT.ods.key, ticketId: samsungCase }); } catch (e) { }
	            } else { // response redirect
	                alert(JSON.stringify(response));
	            }
	            console.log(response);
	        },
	        data: { ods: SIT.ods.ods, k: SIT.ods.key, t: samsungCase }
	    });
	}
	
	window.alert= function(msg) {
		if (msg.toLowerCase().indexOf("success") != -1) {
			console.log("alert: " + msg);
			
			var samsungCase= $("#objectID").val();
			onSaved(samsungCase);
		} else { window._alert(msg); }
	}
	
	if(localStorage["SIT_enginer"])
		return;
	
	var currentDate= new Date();
	var ingresodate = pad2(currentDate.getDate()) + "/" + pad2(currentDate.getMonth() + 1) + "/" + currentDate.getFullYear(); // SIT.ods.ingreso.split(" ")[0];
	var ingresotime = pad2(currentDate.getHours()) + ":" + pad2(currentDate.getMinutes()) + ":" + pad2(currentDate.getHours());// SIT.ods.ingreso.split(" ")[1];

	function selectReason() {
			
		if(jQuery("#REASON").find('option[value="HE005"]').length>0) {
			
			jQuery("#sENGINEER").find("option:eq(1)").attr("selected", "selected").change();
			
			jQuery("#REASON").val("HE005").change();
			jQuery("#SERVICE_DATE").val(ingresodate).change();
			jQuery("#SERVICE_TIME").val(ingresotime).change();
			localStorage["SIT_enginer"]=1;
			jQuery("#btnSave").click();
		} else setTimeout(selectReason, 1000);
	}
	
	jQuery("#ENGINEER").click();	
	jQuery("#STATUS").val("ST025").change();
	
	selectReason();	
}


})();