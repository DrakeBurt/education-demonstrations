<?php

//A function that takes data send form the js file and cleans it.
function CleanData($inputData)
{
    global $mysql_connection;

    $cleanData = array();

    foreach ($inputData as $key => $value) 
    {
        $cleanKey = trim($mysql_connection->real_escape_string(strip_tags($key)));

        if (is_array($value)) 
        {
            // Clean each item in the array
            $cleanArray = array();
            foreach ($value as $item) 
            {
                $cleanArray[] = trim($mysql_connection->real_escape_string(strip_tags($item)));
            }
            $cleanData[$cleanKey] = $cleanArray;
        } 
        else 
        {
            $cleanData[$cleanKey] = trim($mysql_connection->real_escape_string(strip_tags($value)));
        }
    }

    return $cleanData;
}