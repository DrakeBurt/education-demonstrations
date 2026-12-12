/* Authentication And Authorization
 *
 * Purpose: the rolemanagement.js is in charge of generating the table of rows for the user to see, and handling
 *          the AJAX calls to get the data or handle specific events, such as changing details or deleting/adding users.
 *
 * Date: 2025/10/29
 */

$(document).ready(function () 
{
  loadRoles();

  //On page load, setting up multiple on change or on click handlers for buttons and text boxes
  $(document).on("click", "#addRoleBtn", function () 
  {
    const newRoleName = $("#newRoleName").val().trim();
    const newPermissionLevel = $("#newPermissionLevel").val();

    const box = $("#responseMessage");
    box.text("");

    //Verifying that theres a permission level and name in the text boxes
    if (!newRoleName || !newPermissionLevel) 
    {
      showMessage("Please fill in both fields.");
      return;
    }

    //Loading the roles and displaying a response message
    sendRequest({ newRoleName, newPermissionLevel }, (response) => 
    {
      if (response.status == "success") 
      {
        loadRoles();
        showMessage(response.message);
      } 
      else 
      {
        showMessage(response.message);
      }
    });

    //Resetting text box and number select
    $("#newRoleName").val("");
    $("#newPermissionLevel").prop("selectedIndex", 0);
  });

  //Will run on text box change
  $(document).on("blur", ".editableName", function () 
  {
    const roleID = $(this).data("id");
    const newName = $(this).text().trim();

        const box = $("#responseMessage");
        box.text("");


    if (newName) {
      sendRequest({ renameRoleID: roleID, newName }, (response) => 
      {
        if (response.status == "success") 
        {
          loadRoles();
          showMessage(response.message);
        } 
        else 
        {
          showMessage(response.message);
        }
      });
    }
  });

  //change handler for changing permission level
  $(document).on("change", ".editableLevel", function () 
  {
    const roleID = $(this).data("id");
    const newLevel = $(this).val();

    const box = $("#responseMessage");
    box.text("");


    sendRequest({ changeRoleID: roleID, newLevel }, (response) => 
    {
      if (response.status == "success") 
      {
        loadRoles();
        showMessage(response.message);
      } 
      else 
      {
        showMessage(response.message);
      }
    });
  });

  //Click handker for the delete btn
  $(document).on("click", ".deleteRole", function () 
  {
    const roleID = $(this).data("id");

    const box = $("#responseMessage");
    box.text("");


    if (confirm("Are you sure you want to delete this role?")) 
    {
      sendRequest({ deleteRoleID: roleID }, (response) => 
      {
        if (response.status == "success") 
        {
          loadRoles();
          showMessage(response.message);
        } 
        else 
        {
          showMessage(response.message);
        }
      });
    }
  });
});

//Load roles will load the available roles and get the data to display them

function loadRoles() 
{
  sendRequest({}, renderRoles);
}

//Render roles takes the data and displays it in a table for the user to see and interact with
function renderRoles(response) 
{
  console.log(response);
  if (response.status == "redirect") 
  {
    window.location.href = response.location;
    return;
  }

  if (response.status != "success") 
  {
    showMessage(response.message);
    return;
  }

  if (response.message) 
  {
    showMessage(response.message,response.status == "success" ? "success" : "error");
  }

  const rows = response.roles.map((role) => 
  {
    const disabled = role.canManage ? "" : "disabled";

    const nameCell = role.canManage ? `<td contenteditable="true" class="editableName" data-id="${role.RoleID}">${role.RoleName}</td>`: `<td><em>${role.RoleName}</em></td>`;

    const levelCell = role.canManage ? `<td><select class="editableLevel" data-id="${role.RoleID}">${response.validLevels.map((level) => 
    {
      const selected = level === role.PermissionLevel ? "selected" : "";
      return `<option value="${level}" ${selected}>${level}</option>`;}).join("")}</select></td>` : `<td><em>${role.PermissionLevel}</em></td>`;
      return `
      <tr>
        <td><button class="deleteRole" data-id="${role.RoleID}" ${disabled}>Delete</button></td>
        <td>${role.RoleID}</td>
        ${nameCell}
        ${levelCell}
      </tr>
    `;
  });

  $("#rolesTable tbody").html(rows.join(""));
  $("#roleCount").text(`Retrieved: ${response.roles.length} roles`);

  if (response.validLevels.length === 0) 
  {
    $("#newPermissionLevel").html("<option disabled>No valid levels</option>").prop("disabled", true);
    $("#addRoleBtn").prop("disabled", true);
  } 
  else
  {
    const levelOptions = response.validLevels.map((level) => {
    return `<option value="${level}">${level}</option>`;}).join("");
    $("#newPermissionLevel").html(levelOptions).prop("disabled", false);
    $("#addRoleBtn").prop("disabled", false);
  }
}

//AJAX call function
function sendRequest(data, success) 
{
  $.ajax({
    url: "../BackendServices/rolemanagement.php",
    type: "POST",
    dataType: "json",
    data: data,
  })
    .done(success).fail(ajaxError);
}

//Error in ajax function
function ajaxError(req, status, err) 
{
  console.log(`AJAX Error: ${status} - ${err}`);
  showMessage("Something went wrong. Please try again.");
}

//Displays a message for the user to see
function showMessage(msg, type = "error") 
{
  const box = $("#responseMessage").removeClass("hidden success error").addClass(type);
  box.append(`${msg} <br>`);
}
