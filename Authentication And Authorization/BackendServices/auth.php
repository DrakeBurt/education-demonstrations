<?php
/* Authentication And Authorization
*
* Purpose: When sent a username and Password, auth.php will clean the incoming data and checking if the user
*          and password have content. If not will return an error to the login page. Else will detect if 
*          a login or register request has been sent. If login, will check if a username and password match an
*          account in the database, if so then will login the user. Will also check the password entered with the hashed password in the database.
*          If register called, will hash the password and check if the username already exists in the database. If not
*          then will enter the hashed pass and username into the database and login the new user. New users have a member role by default.
*
* Date: 2025/10/28
*/

session_start(); //Starts or resumes the session
require 'db.php';
require_once 'cleanData.php';

error_log(json_encode($_POST)); //Check that the data received on the server is what was expected from the client

$clean = CleanData($_POST); //Creating a clean data variable and making it equal to the function that will clean the data
$action = $clean["action"];
$username = $clean["username"];
$password = $clean["password"];

$output = array(); //Creating an array for the output to store the returned data

error_log(json_encode($clean)); //Make sure the data is still as we expect

//Checking if any data is withing the user and password. Will return error.
if(empty($username) || empty($password))
{
    $output = ["status" => "error", "message" => "Missing username or password."];
}

//Checking the action, REGISTER or LOGIN. Will return error if neither is picked.
if(isset($action) && empty($output))
{
    
    if ($action == 'REGISTER') 
    {
      $output = HandleRegister($username, $password);
    }
    elseif ($action == 'LOGIN') 
    {
      $output = HandleLogin($username, $password);
    }
    else
    {
        $output = ["status" => "error", "message" => "Unknown action."];
    }
}


error_log(json_encode($output));
echo json_encode($output);
die();  // Stop execution of the PHP page here. Everything below this point should be objects and functions for 
        // supporting the program flow above.


//A function that handles the register process. Will query for the username trying to register.
//If rows come back more than 0, means that a user with that username already exists and will cancel the register process.
//If no rows found, will hash the password and store it in a variable. Will then instert the username and hashed password
//into the database. Will then store the username, user id, and role into the server for later use. Returns
//the link to take the user to the index page.
function HandleRegister($user, $pass)
{
    global $mysql_response, $mysql_connection;

    $checkQuery = "SELECT UserID FROM Users WHERE username = '$user'";
    $checkResult = mysqlQuery($checkQuery);

    if ($checkResult && $checkResult->num_rows > 0) 
    {
        return ["status" => "error", "message" => "Username already exists."];
    }

    //Hashing the password
    $hashed = password_hash($pass, PASSWORD_DEFAULT);
    $insertUser = "INSERT INTO Users (username, password) VALUES ('$user', '$hashed')";
    $insertResult = mysqlNonQuery($insertUser);

    //Checking if results are greater than 0
    if ($insertResult > 0) 
    {
        $user_id = $mysql_connection -> insert_id;

        //Assigning the Member role as a default to new users (RoleId = 4)
        $assignRole = "INSERT INTO UserRoles (user_id, role_id) VALUES ($user_id, 4)";
        mysqlNonQuery($assignRole);

        $_SESSION["user_id"] = $user_id;
        $_SESSION["roles"] = ["User"];
        $_SESSION["username"] = $user;

        return ["status" => "success", "redirect" => "../frontEnd/index.html"];
    }

    return ["status" => "error", "message" => "Registration failed."];
}


//Handles the login process. Will get the userID and hashed password by username by query.
//Will then compare the input password with the hashed password from the database. If the same, will
//return true and allow the userID to be stored, and grab the role the user has assigned to them.
//Will put the ID, username, and roles to the server and return the link for the user to transfer to the next page.
function HandleLogin($user, $pass)
{
    global $mysql_response;

    $query = "SELECT UserID, password FROM Users WHERE username = '$user'";
    $result = mysqlQuery($query);

    if ($result && $row = $result->fetch_assoc()) 
    {
        //Verifying the password with the hashed password
        if (password_verify($pass, $row['password'])) 
        {
           
            $user_id = $row['UserID'];

            //Fetching the role name
            $roleQuery = "SELECT R.RoleName FROM Roles R JOIN UserRoles UR ON R.RoleID = R.RoleID WHERE UR.user_id = $user_id";
            $roleResult = mysqlQuery($roleQuery);

            $roles = [];
            while ($roleRow = $roleResult->fetch_assoc()) 
            {
                $roles[] = $roleRow['RoleName'];
            }


            //Storing session variables
            $_SESSION["user_id"] = $user_id;
            $_SESSION["username"] = $user;
            $_SESSION["roles"] = $roles;


            return ["status" => "success", "redirect" => "../frontEnd/index.html"];
        }
    }

    return ["status" => "error", "message" => "Invalid login credentials."];
}
