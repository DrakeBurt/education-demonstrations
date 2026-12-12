/* Authentication And Authorization
 *
 * Purpose: Will be in charge of displaying data into the table that will contain
 *          the users, with their IDs, hashed passwords, usernames, and roles.
 *          Users of higer status will be able to delete or edit roles of users who are less than them.
 *          They can also add a user , giving a role thats less than theirs.
 *
 * Date: 2025/10/29
 */

$(document).ready(function () 
{
  //Upon page load, will load the users in the db into the table
  ajaxFunc("../BackendServices/usermanagement.php","POST","json",{},LoadUsers,ajaxError);

  //Click handler for when the user clicks the AddUser Button
  $("#addUserBtn").click(function () 
  {
    //Gettinf the input data
    const user = $("#newUsername").val();
    const pass = $("#newPassword").val();
    const roleID = $("#newRole").val();

    //Checking if the input data is empty
    if (!user || !pass || !roleID) 
      {
      alert("Please fill in all fields before adding a user.");
      return;
    }

    //Sending data to the php page via AJAX
    ajaxFunc("../BackendServices/usermanagement.php","POST","json",{ user, pass, roleID },LoadUsers,ajaxError);

    //Clearing the tbx data
    $("#newUsername").val("");
    $("#newPassword").val("");
    $("#newRole").val($("#newRole option:first").val());
  });



  //Click handler for when the user clicks the DeleteUser Button
  $(document).on("click", ".deleteUser", function () 
  {
    const deleteUserID = $(this).data("id");
    ajaxFunc("../BackendServices/usermanagement.php","POST","json",{ deleteUserID },LoadUsers,ajaxError);
  });



  //A handler for when the user changes the role of another user.
  $(document).on("change", ".changeRole", function () 
  {
    const changeUserID = $(this).data("id");
    const newRoleID = $(this).val();
    ajaxFunc("../BackendServices/usermanagement.php","POST","json",{ changeUserID, newRoleID },LoadUsers,ajaxError);
  });
});


//LoadUsers is called when a succesful ajax call has been made. It is 
//in charge of updating the UI so it live updates as the user makes changes.
//Its also in charge of booting the user if the php finds the user to be here illigally. 
function LoadUsers(responseData) 
{
  if (responseData.status === "redirect") 
  {
    window.location.href = responseData.location;
    return;
  }

  if (responseData.status !== "success") 
  {
    alert(responseData.message);
    return;
  }

  $("#newRole").html(responseData.roleOptions);

  const rows = responseData.users.map(
    (user) => `
  <tr>
    <td>
      ${
        user.canManage
          ? `<button class="deleteUser" data-id="${user.UserID}">Delete</button>`
          : ""
      }
    </td>
    <td>${user.UserID}</td>
    <td>${user.username}</td>
    <td>${user.password}</td>
    <td>
      ${
        user.canManage
          ? `<select class="changeRole" data-id="${user.UserID}">${user.roleDropdown}</select>`
          : user.RoleName
      }
    </td>
  </tr>
`
  );

  $("#userTable tbody").html(rows.join(""));
  $("#recordCount").text(
    `Retrieved: ${responseData.users.length} user records`
  );


  if(responseData.message)
  {
    $("#outputDiv").html(responseData.message);
  }
}


//AjaxError logs the error if AJAX were to go wrong.
function ajaxError(req, status, err)
{
  console.log(`AJAX Error: ${status} - ${err}`);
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
