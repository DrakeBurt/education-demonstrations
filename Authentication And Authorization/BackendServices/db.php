<?php

$mysql_connection = null;
$mysql_response = "";
$mysql_status = "";

mysqlConnect();

function mysqlConnect()
{
    global $mysql_connection, $mysql_response;

    $mysql_connection = new mysqli("localhost", "dburton10t1242_DrakeB", "Firestone90!", "dburton10t1242_Lab2UserInfo");
 
    if ($mysql_connection->connect_error)
    {
        $mysql_response = "Connect Error (" . $mysql_connection->connect_errno . ") " . $mysql_connection->connect_error;
        echo json_encode($mysql_response);
        die();
    }
}

function mysqlQuery( $query )
{
    global $mysql_connection, $mysql_response;

    $result = false;

    if ($mysql_connection == null)
    {
        $mysql_response = "No database connection established!";
        return $result;
    }

    if (!($result = $mysql_connection->query( $query )))
    {
        $mysql_response = "Query Error : {$mysql_connection->errno} : {$mysql_connection->error}";
    }

    return $result;
}

function mysqlNonQuery ( $query )
{
    global $mysql_connection, $mysql_response;

    $result = 0;

    if ($mysql_connection == null)
    {
        $mysql_response = "No database connection established!";
        return $result;
    }

    if (!($result = $mysql_connection->query( $query )))
    {
        $mysql_response = "Query Error : {$mysql_connection->errno} : {$mysql_connection->error}";
        return -1;
    }

    return $mysql_connection->affected_rows;
}