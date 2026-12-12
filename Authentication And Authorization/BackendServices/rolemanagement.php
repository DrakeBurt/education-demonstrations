<?php
/* Authentication And Authorization
 *
 * Purpose: The rolemanagement.php page is similar to the usermanagement page, however it works with roles.
 *          The php page is in charge of finding available roles and sending the data to the js page for display.
 *          It is also in charge of handling name changes, permission level changes, deleting and adding roles.
 *          Will also verify if the user making said changes is allowed to do so or not.
 *
 * Date: 2025/10/29
 */
session_start();
require 'db.php';
require_once 'cleanData.php';

//Cleaning POST data
$output = array();
$clean = CleanData($_POST);

error_log("Incoming POST: " . json_encode($_POST));


$actionAttempted = false;

//Checking if the user exists and is supposed to be here
if (!isset($_SESSION["user_id"]) || !isset($_SESSION["username"])) 
{
  $output = ["status" => "redirect", "location" => "../frontEnd/login.html?reason=login_required"];
}


//If varified, will get role data and get permission level of user. If the user shouldn't be here, the page will remove them
if (empty($output)) 
{
  $roleData = getRoleData();
  $currentPermissionLevel = getCurrentPermissionLevel($_SESSION["user_id"], $roleData["rolePermissionLevel"]);

  if ($currentPermissionLevel >= 4 || $currentPermissionLevel <= 0) 
  {
    $output = ["status" => "redirect", "location" => "../frontEnd/login.html?reason=NoPermissions"];
  }
}


if (empty($output) && isset($clean["newRoleName"], $clean["newPermissionLevel"]))
{
  error_log("Before fallback, ADD: " . json_encode($output));

  $actionAttempted = true;
  //Handles adding a role
  $output = handleAddRole($clean, $roleData, $currentPermissionLevel);
  error_log("Action attempted: " . ($actionAttempted ? "true" : "false"));
}

if (empty($output) && isset($clean["renameRoleID"], $clean["newName"]))
{
  error_log("Before fallback, RENAME: " . json_encode($output));
  $actionAttempted = true;
  //Will handle renaming a role
  $output = handleRenameRole($clean, $roleData, $currentPermissionLevel);
} 
if (empty($output) && isset($clean["changeRoleID"], $clean["newLevel"]))
{
  error_log("Before fallback, CHANGE: " . json_encode($output));
  $actionAttempted = true;
  //Will handle the changing of a permission level of a role
  $output = handleChangePermission($clean, $roleData, $currentPermissionLevel);
} 
if (empty($output) && isset($clean["deleteRoleID"]))
{
  error_log("Before fallback, DELETE: " . json_encode($output));
  $actionAttempted = true;
  //Will handle the deletion of a role
  $output = handleDeleteRole($clean, $roleData, $currentPermissionLevel);
} 


if (!isset($output["status"]) && !$actionAttempted)
{
  //Fetching the role data that will be displayed
  $output = fetchRoles($roleData, $currentPermissionLevel, "Roles Loaded");
} 


error_log("FINAL" . json_encode($output));
//Return the output
echo json_encode($output);
die();



//////////////////FUNCTIONS////////////////////////////

//getRoleData is in charge of getting all the roles and data associated with them, like their ID, name, and permission level.
function getRoleData() 
{
  $roleMap = [];
  $rolePermissionLevel = [];

  $result = mysqlQuery("SELECT RoleID, RoleName, PermissionLevel FROM Roles ORDER BY PermissionLevel ASC");
  while ($row = $result->fetch_assoc()) 
  {
    $roleMap[$row['RoleID']] = $row['RoleName'];
    $rolePermissionLevel[$row['RoleID']] = $row['PermissionLevel'];
  }

  return ["roleMap" => $roleMap, "rolePermissionLevel" => $rolePermissionLevel];
}



//getCurrentPermission level will get the permission level of the user
function getCurrentPermissionLevel($userID, $rolePermissionLevel) 
{
  $roleID = mysqlQuery("SELECT role_id FROM UserRoles WHERE user_id = $userID")->fetch_assoc()["role_id"];
  return $rolePermissionLevel[$roleID];
}



//handleAddRole will take the name and level of the new role, and check if the name is valid, and check
//if the current user has the permission to add a role of the current role. if all is good then will add the role to the database.
function handleAddRole($clean, $roleData, $currentPermissionLevel) 
{
  $name = $clean["newRoleName"];
  $level = (int)$clean["newPermissionLevel"];

  if (empty($name) || $level <= $currentPermissionLevel) 
  {
    return ["status" => "error", "message" => "Invalid role name or permission level."];
  }

  //Checking for duplicate names in the database
  $result = mysqlQuery("SELECT COUNT(*) as total FROM Roles WHERE RoleName = '$name'");
  $exists = $result->fetch_assoc()["total"];

  if ($exists > 0)
  {
    return ["status" => "error", "message" => "Role name already exists. Please choose a unique name."];
  }

  mysqlNonQuery("INSERT INTO Roles (RoleName, PermissionLevel) VALUES ('$name', $level)");
  return fetchRoles($roleData, $currentPermissionLevel, "Role added successfully.");
}



//handleRenameRole will take a roleID, the new name, and the target level. If the user doesnt have permission to change the roles name
//then will return an error, else will update the role name.
function handleRenameRole($clean, $roleData, $currentPermissionLevel) 
{
  $roleID = $clean["renameRoleID"];
  $newName = $clean["newName"];
  $targetLevel = $roleData["rolePermissionLevel"][$roleID];

  if ($targetLevel <= $currentPermissionLevel) 
  {
    return ["status" => "error", "message" => "Cannot rename role equal or higher than your own."];
  }

  mysqlNonQuery("UPDATE Roles SET RoleName = '$newName' WHERE RoleID = $roleID");
  return fetchRoles($roleData, $currentPermissionLevel, "Role renamed successfully.");
}



//handleChangePermission will take the roleID, newLevel, and target level. Will check if the user has
//permission to change a role to this level. If not will return an error, else will change the permission level of the role.
function handleChangePermission($clean, $roleData, $currentPermissionLevel) 
{
  $roleID = $clean["changeRoleID"];
  $newLevel = $clean["newLevel"];
  $targetLevel = $roleData["rolePermissionLevel"][$roleID];

  if ($targetLevel <= $currentPermissionLevel || $newLevel <= $currentPermissionLevel) 
  {
    return ["status" => "error", "message" => "Cannot change to or from equal/higher level."];
  }

  mysqlNonQuery("UPDATE Roles SET PermissionLevel = $newLevel WHERE RoleID = $roleID");
  return fetchRoles($roleData, $currentPermissionLevel, "Permission level updated.");
}



//handleDeleteRole will take the id of the deleted role and the users level. Will check if the user
//has the permission to delete this role, and return if not. Will then check if a user currently has the role.
//Will return if so since you must remove all users from the role if you want to delet the role. If all is good
//will delete the role.
function handleDeleteRole($clean, $roleData, $currentPermissionLevel) 
{
  $roleID = $clean["deleteRoleID"];
  $targetLevel = $roleData["rolePermissionLevel"][$roleID];

  if ($targetLevel <= $currentPermissionLevel) 
  {
    return ["status" => "error", "message" => "Cannot delete role equal or higher than your own."];
  }

  $userCount = mysqlQuery("SELECT COUNT(*) as total FROM UserRoles WHERE role_id = $roleID")->fetch_assoc()["total"];
  if ($userCount > 0) 
  {
    return ["status" => "error", "message" => "Cannot delete role with assigned users."];
  }

  mysqlNonQuery("DELETE FROM Roles WHERE RoleID = $roleID");
  return fetchRoles($roleData, $currentPermissionLevel, "Role deleted successfully.");
}



//fetchRoles is in charge of getting all availabel roles and returning who can manage who. this determines where everyone is
//on the heiarchy to use in other locations of the program.
function fetchRoles($roleData, $currentPermissionLevel, $message) 
{
  $result = mysqlQuery("SELECT RoleID, RoleName, PermissionLevel FROM Roles ORDER BY PermissionLevel ASC");
  $roles = [];

  while ($row = $result->fetch_assoc()) 
  {
    $canManage = ($row["PermissionLevel"] > $currentPermissionLevel);
    $roles[] = ["RoleID" => $row["RoleID"],"RoleName" => $row["RoleName"],"PermissionLevel" => $row["PermissionLevel"],"canManage" => $canManage];
  }

  $validLevels = [];
  foreach ($roleData["rolePermissionLevel"] as $rID => $level) 
  {
    if ($level > $currentPermissionLevel && !in_array($level, $validLevels)) 
    {
      $validLevels[] = $level;
    }
  }

  return ["status" => "success", "message" => $message,"roles" => $roles,"validLevels" => $validLevels];
}