<?php
/* Authentication And Authorization
 *
 * Purpose: The usermanagement page is in charge of handling the changes to user data. When the current user decides to 
 *          Add a user, change their role, or delete, this is where all of the checks and handling occure. Is also in charge of retrieveing all 
 *          user data for the front end to display to the user.
 *
 * Date: 2025/10/29
 */


session_start();
require 'db.php';
require_once 'cleanData.php';

$output = [];
$clean = CleanData($_POST);

if (!isset($_SESSION["user_id"]) || !isset($_SESSION["username"])) 
{
  $output = ["status" => "redirect", "location" => "../frontEnd/login.html?reason=login_required"];
}

if (empty($output)) 
{
  $roleData = getRoleData();

  $currentPermissionLevel = getCurrentPermissionLevel($_SESSION["user_id"], $roleData["rolePermissionLevel"]);

  if ($currentPermissionLevel >= 4 || $currentPermissionLevel <= 0) 
  {
    $output = ["status" => "redirect", "location" => "../frontEnd/login.html?reason=NoPermissions"];
  }
}

if (empty($output) && isset($clean["user"], $clean["pass"], $clean["roleID"]))
{
  handleAddUser($clean, $roleData, $currentPermissionLevel, $output);
}
if (empty($output) && isset($clean["deleteUserID"]))
{
  handleDeleteUser($clean, $roleData, $currentPermissionLevel, $output);
}
if (empty($output) && isset($clean["changeUserID"], $clean["newRoleID"]))
{
  handleRoleChange($clean, $roleData, $currentPermissionLevel, $output);
}
if (empty($output))
{
  $output = fetchUserData($roleData, $currentPermissionLevel, "Successfully Loaded");
} 


//Return Data
echo json_encode($output);
die();



/////////////////////FUNCTIONS///////////////////////////////


//GetRoleData will run a select statement to get the permission level of the user
//and return the role name and permission level
function getRoleData() 
{
  //Creating empty arrays
  $roleMap = [];
  $rolePermissionLevel = [];

  //Getting the role data from roles
  $result = mysqlQuery("SELECT RoleID, RoleName, PermissionLevel FROM Roles ORDER BY PermissionLevel ASC");

  //Getting the role that the user has, and the ID/permission level
  while ($row = $result->fetch_assoc()) 
  {
    $roleMap[$row['RoleID']] = $row['RoleName'];
    $rolePermissionLevel[$row['RoleID']] = $row['PermissionLevel'];
  }

  //Returning the data
  return ["roleMap" => $roleMap, "rolePermissionLevel" => $rolePermissionLevel];
}


//Returns the permission level of the current user
function getCurrentPermissionLevel($userID, $rolePermissionLevel) 
{
  $roleID = mysqlQuery("SELECT role_id FROM UserRoles WHERE user_id = $userID")->fetch_assoc()["role_id"];
  return $rolePermissionLevel[$roleID];
}


//handleAddUser is called, will check if the inputs are empty, if they have the permission level, and if the username already exists.
//If any are true, will populate output with the respective errors. If they get past the checks, will hash the password and insert the created user into the 
//database.
function handleAddUser($clean, $roleData, $currentPermissionLevel, &$output) 
{
  $user = $clean["user"];
  $pass = $clean["pass"];
  $roleID = $clean["roleID"];

  //Checking that all variables have data
  if (empty($user) || empty($pass) || empty($roleID)) 
  {
    $output = ["status" => "error", "message" => "All fields are required."];
    return;
  }

  //Checking that the user has the correct permission level to add this level of user
  if ($roleData["rolePermissionLevel"][$roleID] <= $currentPermissionLevel) 
  {
    $output = ["status" => "error", "message" => "Cannot assign role equal or higher than your own."];
    return;
  }

  //Checking that the username doesnt already exist
  if (mysqlQuery("SELECT UserID FROM Users WHERE username = '$user'")->num_rows > 0) 
  {
    $output = ["status" => "error", "message" => "Username already exists."];
    return;
  }

  //Hashing password and putting data into the database
  $hashed = password_hash($pass, PASSWORD_DEFAULT);
  $insertResult = mysqlNonQuery("INSERT INTO Users (username, password) VALUES ('$user', '$hashed')");

  //If successfully added user, will add the role and user to UserRoles
  if ($insertResult > 0) 
  {
    $userID = $GLOBALS["mysql_connection"]->insert_id;
    mysqlNonQuery("INSERT INTO UserRoles (user_id, role_id) VALUES ($userID, $roleID)");
  }

  $messageVar =  "Successfully Added User With Name: $user ID: $userID";
  $output = fetchUserData($roleData, $currentPermissionLevel, $messageVar);
}


//handleDeleteUser is called when the user chooses to delete a user. retrieve the user
//being deleted from the db and check its permission level, compare it to the User deleting them,
//and decide if its a legal move. If all returns fine then the user is deleted from the database.
function handleDeleteUser($clean, $roleData, $currentPermissionLevel, &$output) 
{
  //Getting the ID of the user getting deleted, finding the user, and getting their permission level.
  $userID = $clean["deleteUserID"];
  $targetRoleID = mysqlQuery("SELECT role_id FROM UserRoles WHERE user_id = $userID")->fetch_assoc()["role_id"];
  $targetPermissionLevel = $roleData["rolePermissionLevel"][$targetRoleID];

  //Checking ig the current user can delete a user of their level.
  if ($targetPermissionLevel <= $currentPermissionLevel) {
    $output = ["status" => "error", "message" => "Cannot delete user with equal or higher role."];
    return;
  }

  //Deleting user from database
  mysqlNonQuery("DELETE FROM UserRoles WHERE user_id = $userID");
  mysqlNonQuery("DELETE FROM Users WHERE UserID = $userID");

  $messageVar =  "Successfully Deleted User: $userID";
  $output = fetchUserData($roleData, $currentPermissionLevel, $messageVar);
}


//handleRoleChange will take the ID of the user getting the role change, and the new role ID.
//Will then get the roleID and permission level along side of it and see if the current user has the permissions to change a user to 
//this role. If all is good, will update role.
function handleRoleChange($clean, $roleData, $currentPermissionLevel, &$output) 
{
  //Getting the changedUserID and new role ID
  $userID = $clean["changeUserID"];
  $roleID = $clean["newRoleID"];

  //Finding the details on the target role and getting permission level with it.
  $targetRoleID = mysqlQuery("SELECT role_id FROM UserRoles WHERE user_id = $userID")->fetch_assoc()["role_id"];
  $targetPermissionLevel = $roleData["rolePermissionLevel"][$targetRoleID];

  //Checking if current user can change another to the new permission level.
  if ($targetPermissionLevel <= $currentPermissionLevel || $roleData["rolePermissionLevel"][$roleID] <= $currentPermissionLevel) 
  {
    $output = ["status" => "error", "message" => "Cannot change role to or from equal/higher PermissionLevel."];
    return;
  }
//Updating the role.
  mysqlNonQuery("UPDATE UserRoles SET role_id = $roleID WHERE user_id = $userID");

  $messageVar =  "Successfully changed User: $userID to Role: $roleID";
  $output = fetchUserData($roleData, $currentPermissionLevel, $messageVar);
}


//FetchUserData gets the data of the user using their roleData and permission level.
//Will query for all user data and roleIDs with them. Will create rows of them to send back to the js page for display.
function fetchUserData($roleData, $currentPermissionLevel, $message) 
{
  $userResult = mysqlQuery("SELECT U.UserID, U.username, U.password, UR.role_id FROM Users U JOIN UserRoles UR ON U.UserID = UR.user_id");

  $users = [];
  while ($row = $userResult->fetch_assoc()) 
  {
    $targetPermissionLevel = $roleData["rolePermissionLevel"][$row["role_id"]];
    $canManage = ($targetPermissionLevel > $currentPermissionLevel);

    $roleOptionsHTML = "";
    foreach ($roleData["roleMap"] as $rID => $rName) 
    {
      if ($roleData["rolePermissionLevel"][$rID] > $currentPermissionLevel) 
      {
        $selected = ($rID == $row["role_id"]) ? "selected" : "";
        $roleOptionsHTML .= "<option value='$rID' $selected>$rName</option>";
      }
    }

    $users[] = ["UserID" => $row["UserID"],"username" => $row["username"],"password" => $row["password"],"RoleID" => $row["role_id"],
                "RoleName" => $roleData["roleMap"][$row["role_id"]],"roleDropdown" => $roleOptionsHTML,"canManage" => $canManage];
  }

  $roleOptions = "";
  foreach ($roleData["roleMap"] as $rID => $rName) 
  {
    if ($roleData["rolePermissionLevel"][$rID] > $currentPermissionLevel) 
    {
      $roleOptions .= "<option value='$rID'>$rName</option>";
    }
  }

  return ["status" => "success", "users" => $users, "roleOptions" => $roleOptions, "message" => $message];
}