/* Authentication And Authorization
*
* Purpose: Will take the username and password text in the text boxes and checks if they have any data. If data has populated the
*          boxes, will send the data to the AJAX for processing. If returns with all the good checks, will re-route the user that
*          signed in to the Index page.
*
* Date: 2025/10/28
*/
$(document).ready(function()
{
    //Checking the GET for an error message, the error message will display for the user if one exists.
    const params = new URLSearchParams(window.location.search);
    const reason = params.get("reason");

    if (reason == "login_required") 
    {
      $("#loginMessage").text("Please login first.");
    }
    else if(reason == "NoPermissions")
    {
        $("#loginMessage").text("You do not have permission to be there");
    }

    //Button Handlers
    $("#loginBtn").click(function () {sendAuth("LOGIN"); });
    $("#registerBtn").click(function () {sendAuth("REGISTER");});
});

function sendAuth(action)
{
    //Getting the values of username and password
    const username = $('#username').val().trim();
    const password = $('#password').val().trim();

    //Error if empty
    if (!username || !password)
    {
        $('#responseMessage').text("Please enter both username and password.");
        return;
    }

    //Sending the user and pass via AJAX
    ajaxFunc("../BackendServices/auth.php", "POST", "json", {"action": action, "username": username, "password": password}, Success, ajaxError);

}

//Success runs after a successful AJAX call, and if the login was a success, will 
//re-direct the user to the address returned from the php, if failed, will display
//the error message from the php page.
function Success(responseData)
{
    console.log(responseData);

    if(responseData.status == "success" && responseData.redirect)
    {
        window.location.href = responseData.redirect;
    }
    else
    {
        $("#responseMessage").text(responseData.message || "Unknown error.").css("color", "red");
    }
}

//When AJAX has an error, will come to this function and log the error in the console
function ajaxError(ajaxRequest, textStatus, errorThrown) 
{
    console.log(`ERROR!! AJAX Failed:  ${textStatus}: ${errorThrown}`)
}

//The ajax function that can be given all the data needed for an AJAX call so that I don't have to 
//re-use all the variables for each different call I make.
function ajaxFunc(url, type, dataType, data, success, error) 
{
    let ajaxOptions = {};
    ajaxOptions['url'] = url;
    ajaxOptions['type'] = type;
    ajaxOptions['dataType'] = dataType;
    ajaxOptions['data'] = data;
    //ajaxOptions['success'] = success;
    //ajaxOptions['error'] = error;

    return $.ajax(ajaxOptions).done(success).fail(error);
}