
/*
Password validation  scripts   
created by Muhammed thaha 

08-09-2013




*/

var emailregexp = /^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
var passwordregexpm = /^(?=.*[0-9])(?=.*[!@#$%^&*])(?=.*[a-z])(?=.*[A-Z])[a-zA-Z0-9!@#$%^&*]{7,16}$/;
var invalid = " "; // Invalid character is a space
var minLength = 7; // Minimum length


function ValidatePassword(pw0, pw1, pw2) {

    if (pw0.value == '') {
        alert('Please enter your current Password.');
        pw0.focus();
        return false;
    }
    if (pw1.value.length < minLength) {
        alert('Your password must be at least ' + minLength + ' characters long. Try again.');
        pw1.focus();
        return false;
    }

    if (pw1.value.indexOf(invalid) > -1) {
        alert("Sorry, spaces are not allowed in password.");
        pw1.focus();
        return false;
    }
    

    // check for a value in both fields.
    if (!passwordregexpm.test(pw1.value)) {
        alert('Password must contain atleast one lowercase letter  , one upper case letter , one  number and one special character !@#$%^&* ');
        pw1.focus();
        return false;
    }
    if (pw2.value == '') {
        alert('Please enter your new password twice.');
        pw2.focus();
        return false;
    }
    // check for minimum length

    // check for spaces


    if (pw1.value != pw2.value) {
        alert("Password Missmatch");
        pw1.focus();
        return false;
    }

   

    return true;
}

function validateEmployeeId(EmpCode) {

    if (isNaN(parseInt(EmpCode.value))) {

        alert("Enter Employee code Only number are allowed");
        EmpCode.focus();
        return false;
    }
    return true;

}

function validateEmailID(emailid)
 {
     if (!emailregexp.test(emailid.value))
     {
        alert("Enter Correct  Email  Id \n  Exg:   abc@gmail.com");
        emailid.focus();
        return false;
    }
    return true;
}

function NumberValidateTextBox(evt) {

  //debugger;
  var key = (evt.which) ? evt.which : evt.keyCode;
    var keyChar = String.fromCharCode(key);
    if (!evt.shiftKey && !evt.altKey && !evt.ctrlKey &&
    // numbers   
                        // key >= 40 && key <= 47 ||
                         key >= 48 && key <= 57 ||
    // Numeric keypad
                        // key >= 96 && key <= 105 ||
    // comma, period and minus, . on keypad
                      //  key == 190 || key == 188 || key == 109 || key == 110 ||
    // Backspace and Tab and Enter
                        key == 8 || key == 9 || key == 13 ||
    // Home and End
                        key == 35 || key == 36 ||
    // left and right arrows
                        key == 37 || key == 39 
    // Del and Ins
                        )
        return true;

    return false;
}

function NumberValidateWithHyphTextBox(evt) {

    //debugger;
    var key = (evt.which) ? evt.which : evt.keyCode;
    var keyChar = String.fromCharCode(key);
    if (!evt.shiftKey && !evt.altKey && !evt.ctrlKey &&
    // numbers   
    // key >= 40 && key <= 47 ||
                         key >= 48 && key <= 57 ||
    // Numeric keypad
    // key >= 96 && key <= 105 ||
    // comma, period and minus, . on keypad
    //  key == 190 || key == 188 || key == 109 || key == 110 ||
    // Backspace and Tab and Enter
                        key == 8 || key == 9 || key == 13 || key == 45 ||
    // Home and End
                        key == 35 || key == 36 ||
    // left and right arrows
                        key == 37 || key == 39
    // Del and Ins
                        )
        return true;

    return false;
}
   