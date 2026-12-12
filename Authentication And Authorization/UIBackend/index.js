/* Authentication And Authorization
*
* Purpose: The index page will be the main page for users. For members or other low permitioned users
*          there will only be a view profile button and logout button. However for higher roles of importance users, 
*          they will be able to see a User Management and Role Management button. This js script will handle the clicks of these
*          buttons and send calls to ajax when the page loads to see what level of permitions the user has.
*
* Date: 2025/10/28
*/


$(document).ready(function () 
{
  // When the page loads, fetch user info and role content
  ajaxFunc("../BackendServices/index.php", "POST", "json", {}, SuccessLoad, ajaxError);

  //Event handler for the logout button
  $("#logoutBtn").click(function () 
  {
    ajaxFunc("../BackendServices/logout.php", "POST", "text", {}, LogoutSuccess, ajaxError);
  });
});

//If the page successfully loads, will check the response data that was returned.
//If the status was returned as "redirect", will indicate that the user navigated to
//the page without logging in and kicks the user back to the login page with a error message.
//If page sucessfully loads, 
function SuccessLoad(responseData) 
{
  console.log(responseData);

  if (responseData.status === "redirect") 
  {
    window.location.href = responseData.location;
    return;
  }

  if (responseData.status === "success") 
  {
    $("#roleContent").html(`<h2>Welcome, <em>${responseData.username}</em>!</h2>${responseData.html}`);

    $(document).on("click", "#userManagement", UserManagement);
    $(document).on("click", "#roleManagement", RoleManagement);
    $(document).on("click", "#viewProfile", ViewProf);

  } 
  else 
  {
    $("#roleContent").html(`<p>${responseData.message}</p>`).css("color", "red");
  }
}

//If userManagement is clicked, will take user to the usermanagement page
function UserManagement()
{
  window.location.href = "usermanagement.html";
}
//If rolemanagement is clicked, will take user to the rolemanagement page
function RoleManagement()
{
  window.location.href = "rolemanagement.html";
}

//View profile button will change text for 2 seconds and revert back (for the funny)
function ViewProf()
{
    $("#viewProfile").text("This is your profile, DUH");

    setTimeout(() => {
        $("#viewProfile").text("View Profile"); }, 2000);
}

//If successfully logout, will wipe all data on the server and take user back to the login page
function LogoutSuccess() 
{
  window.location.href = "../frontEnd/login.html";
}

//When AJAX has an error, will come to this function and log the error in the console
function ajaxError(ajaxRequest, textStatus, errorThrown) 
{
  console.log(`ERROR!! AJAX Failed:  ${textStatus}: ${errorThrown}`);
}

//The ajax function that can be given all the data needed for an AJAX call so that I don't have to
//re-use all the variables for each different call I make.
function ajaxFunc(url, type, dataType, data, success, error) 
{
  let ajaxOptions = {};
  ajaxOptions["url"] = url;
  ajaxOptions["type"] = type;
  ajaxOptions["dataType"] = dataType;
  ajaxOptions["data"] = data;
  //ajaxOptions['success'] = success;
  //ajaxOptions['error'] = error;

  return $.ajax(ajaxOptions).done(success).fail(error);
}
