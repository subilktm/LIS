// CREATE BY    : SUBIL UMMER
// CREATED ON   : 26 MARCH 2012
//---------------------------------------------------------

function doAjax(postUrl, callbackFunc) {
    var xmlHttp;
    if (window.XMLHttpRequest) {
        xmlHttp = new XMLHttpRequest();
    }
    else if (window.ActiveXObject) {
        try {
            xmlHttp = new ActiveXObject('Microsoft.XMLHTTP');
        }
        catch (e) {
            xmlHttp = new ActiveXObject('msxml2.XMLHTTP');
        }
    }
    else {
        alert('Sorry your browser doesnt support Ajax')
    }
    xmlHttp.onreadystatechange = function () {
        if (xmlHttp.readyState == 4 && xmlHttp.status == 200) {
            eval(callbackFunc)(xmlHttp);
        }
    }
    xmlHttp.open("GET", postUrl, true);
    xmlHttp.send();
}