<?php
/* Authentication And Authorization
*
* Purpose: The index.php page is the first page the user will see upon logging in or registering. The page is fairly simple
*          with just a few buttons, and the display of the user role and username. A member or lower would only see
*          a view profile button, which does nothing, but if the role is of higher status, they can see a user and role management btn.
*          These buttons will be displayed via roleHTML if they meet requirements.
*
* Date: 2025/10/28
*/

session_start();
require 'db.php';
require_once 'cleanData.php';
$output = array(); // Output array for response

//Checking if the user signed in has a UserID or username (logged in), if not will then send back
//the re-direct status and a link back to the home page, asking the user to sign in.
if (!isset($_SESSION["user_id"]) || !isset($_SESSION["username"])) 
{
  $output = ["status" => "redirect", "location" => "../frontEnd/login.html?reason=login_required"];
}

//If the output is empty (A user ID and name was found), will then set the session variables
//to more local variables and get the role that the user has assigned to them for display. Will then return
//the success status, username, and the role html for display.
if(empty($output))
{
  $user_id = $_SESSION["user_id"];
  $username = $_SESSION["username"];

  $roleHTML = GetRole($user_id);

  $output = ["status" => "success","username" => $username,"html" => $roleHTML];
}

//Echo the output variable
error_log(json_encode($output));
echo json_encode($output);
die();


//////////////////////FUNCTIONS///////////////////////////

//GetRole will take the ID of the user and find their role and permission level.
//Based on the permission level found, will display different options to the user signed in.
function GetRole($user_id)
{
  // Fetch roles dynamically from database
  $roleQuery = "SELECT R.RoleName, R.PermissionLevel FROM Roles R JOIN UserRoles UR ON R.RoleID = UR.role_id WHERE UR.user_id = $user_id";

  $roleResult = mysqlQuery($roleQuery);
  $roleContent = "";

  //if at least 1 role was found, will store some values
  if ($roleResult && $roleResult->num_rows > 0) 
  {
    while ($row = $roleResult->fetch_assoc()) 
    {
      $roleName = $row["RoleName"];
      $level = $row["PermissionLevel"];

      $roleContent .= "<div class='card'>";
      $roleContent .= "<p>Role: <strong>$roleName</strong> (Permission Level: $level)</p>";

    
      //If permission level is 3 or higher, will display the buttons for the roleManagement and userManagement
      if ($level <= 3)
      {
        $roleContent .= "<button id='userManagement'>User Management</button><button id='roleManagement'>Role Management</button>";
      }
    
      $roleContent .= "<button id='viewProfile'>View Profile</button>";
    
      $roleContent .= "</div>";
    }
  } 
  else 
  {
    $roleContent = "<p>No roles assigned. Please contact an administrator.</p>";
  }

  return $roleContent;
}

