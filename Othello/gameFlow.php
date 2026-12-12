<?php
session_start(); //Starts or resumes the session

error_log(json_encode($_POST)); //Check that the data received on the server is what was expected from the client

$clean = CleanData($_POST); //Creating a clean data variable and making it equal to the function that will clean the data
$output = array(); //Creating an array for the output to store the returned data

error_log(json_encode($clean)); //Make sure the data is still as we expect

//If the action from the sent call is NewGame, will let in the if statement and run the NewGameFunc function
if (isset($clean["action"]) && $clean["action"] == "NewGame")
{
    $output["gameData"] = NewGameFunc();  
}

//If the action from the sent call is MakeMove, will let in the if statement and run the handleMove function with the row and col and parameters.
if (isset($clean["action"]) && $clean["action"] == 'MakeMove') {
  $row = $clean['RowVal'];
  $col = $clean['ColumnVal'];
  $output['gameState'] = handleMove($row, $col);
}

//If the action is equal to QuitGame, will destroy the session.
if (isset($clean["action"]) && $clean["action"] == "QuitGame")
{
    session_destroy();
}

error_log(json_encode($output));// Take a look at the data we intend to send back to the client before sending
echo json_encode($output);  // Package and send data to the client.  Only do this a single time per AJAX request.
die();  // Stop execution of the PHP page here.  Everything below this point should be objects and functions for 
        // supporting the program flow above.


 /////////////////////////////////////////////////  Functions  ///////////////////////////////////////////////////////////////


//A function that takes data send form the js file and cleans it.
function CleanData($inputData)
{
    $cleanData = array();
    foreach($inputData as $key => $value)
        $cleanData[trim(strip_tags($key))] = trim(strip_tags($value));

    return $cleanData;
}

//Initializes a bunch of Session variables for later use, and takes the player names, and picks a random player to start.
function NewGameFunc()
{
    global $clean;

    //Checking if bothe players entered a name
    if (empty($clean["player1"]) || empty($clean["player2"])) 
    {
        return 
        [
            "statusMessage" => "Both player names must be provided.",
            "validMoves" => [],
            "board" => [],
            "score" => ['B' => 0, 'W' => 0]
        ];
    }

    //A variable that checks if the game has ended via win or tie so that the user may not input things sfter the game has ended.
    $_SESSION['WinCheck'] = false;

    //Putting the clean player names into variables for use
    $player1 = $clean["player1"];
    $player2 = $clean["player2"];

    //Keeping track of the player names session wide
    $_SESSION["player1"] = $player1;
    $_SESSION["player2"] = $player2;

    //Picking a random player to start the game
    $firstPlayer = rand(0,1) < 1 ? $player1 : $player2;
    $_SESSION["firstPlayer"] = $firstPlayer;
    //Assigns color based on who starts
    $startingColor = ($firstPlayer == $player1) ? 'W' : 'B';
    $_SESSION['startingColor'] = $startingColor;
    $_SESSION['secondColor'] = ($startingColor == 'W') ? 'B' : 'W';



    //Keeping track of the first player to play
    $_SESSION['currentTurn'] = $firstPlayer;

    //An array keepiong track of the state of the board. Keeping it an 8x8 board to 
    //match the Othello board.
    $boardArray = array(
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0),
        array(0, 0, 0, 0, 0, 0, 0, 0)
        
    );

    $boardArray[3][3] = 'W';
    $boardArray[3][4] = 'B';
    $boardArray[4][3] = 'B';
    $boardArray[4][4] = 'W';

    //Storing the board array in the Session
    $_SESSION["gameBoard"] = $boardArray;

   $score = countDiscs($boardArray);
    
    //Getting the valid moves from the initial state of the board 
    $validMoves = getValidMoves($boardArray, $startingColor);

    //A string that will be sent back to the js file to be displayed for the user telling them who goes first.
    $_SESSION["statusMessage"] = "Player $firstPlayer goes first";

    

    //An array returning the first plater, player names, and a string telling them who goes first.
    return array(
        "starter" => $firstPlayer,
        "player1" => $player1,
        "player2" => $player2,
        "statusMessage" => "$firstPlayer goes first with the " . ($startingColor == 'W' ? 'white' : 'black') . " tiles.",
        "board" => $boardArray,
        "validMoves" => $validMoves,
        "score" => $score
    );
}

//A function that handles the moves players make, like win conditions, whos turn it is,
//and where marks have been placed.
function handleMove($row, $col)
{
    //An if statement checking if the game has ended, will prevent more marks to be placed if the game has ended.
    if(!($_SESSION['WinCheck']))
    {
        $board = &$_SESSION['gameBoard']; //State of the board
        $currentPlayer = $_SESSION['currentTurn']; //Whos turn is it currently
        $mark = ($currentPlayer == $_SESSION['firstPlayer']) ? $_SESSION['startingColor'] : $_SESSION['secondColor']; //What mark the player has.

        //Check if current player has any valid moves at all. If not, end the game immediately.
        $validMoves = getValidMoves($board, $mark);
        if(count($validMoves) < 1)
        {
            $_SESSION['WinCheck'] = true;
            $score = countDiscs($board);

            if ($score['B'] > $score['W'])
            {
                $winnerColor = 'B';
                $winnerName = ($_SESSION['startingColor'] == 'B') ? $_SESSION['firstPlayer'] : ($_SESSION['firstPlayer'] == $_SESSION['player1'] ? $_SESSION['player2'] : $_SESSION['player1']);
                $statusMessage = "Game over! Winner: $winnerName with the black tiles.";
            }
            else if ($score['W'] > $score['B'])
            {
                $winnerColor = 'W';
                $winnerName = ($_SESSION['startingColor'] == 'W') ? $_SESSION['firstPlayer'] : ($_SESSION['firstPlayer'] == $_SESSION['player1'] ? $_SESSION['player2'] : $_SESSION['player1']);
                $statusMessage = "Game over! Winner: $winnerName with the white tiles.";
            }
            else
            {
                $statusMessage = "Game over! It's a tie.";
            }

            return [
                'statusMessage' => $statusMessage,
                'GameEndCheck' => true,
                'score' => $score,
                'board' => $board
            ];
        }

        //Checking if the spot clicked on has a mark already. If so then returns an error telling the user that this is the case.
        if(!($board[$row][$col] == 0))
        {
            $score = countDiscs($board);
            return [
                'statusMessage' => 'Spot already Taken',
                'GameEndCheck' => false,
                'board' => $board,
                'score' => $score,
                'validMoves' => $validMoves
            ];
        }

        //Flipping the discs that should be flipped and returning how many were flipped to detect if it was a valid spot or not
        $flippable = getFlipDisc($board, $row, $col, $mark);

        //If no discs can flip, it's not a valid move
        if(count($flippable) < 1)
        {
            $score = countDiscs($board);
            return [
                'statusMessage' => 'Invalid Move',
                'GameEndCheck' => false,
                'board' => $board,
                'score' => $score
            ];
        }

        //Apply the move
        $_SESSION['gameBoard'] = $board;
        $score = countDiscs($board);

        //Check if board is full
        if(CheckBoardFull($board))
        {
            $_SESSION['WinCheck'] = true;

            if ($score['B'] > $score['W'])
            {
                $winnerColor = 'B';
                $winnerName = ($_SESSION['startingColor'] == 'B') ? $_SESSION['firstPlayer'] : ($_SESSION['firstPlayer'] == $_SESSION['player1'] ? $_SESSION['player2'] : $_SESSION['player1']);
                $statusMessage = "Game over! Winner: $winnerName with the black tiles.";
            }
            else if ($score['W'] > $score['B'])
            {
                $winnerColor = 'W';
                $winnerName = ($_SESSION['startingColor'] == 'W') ? $_SESSION['firstPlayer'] : ($_SESSION['firstPlayer'] == $_SESSION['player1'] ? $_SESSION['player2'] : $_SESSION['player1']);
                $statusMessage = "Game over! Winner: $winnerName with the white tiles.";
            }
            else
            {
                $statusMessage = "Game over! It's a tie.";
            }

            return [
                'mark' => $mark,
                'Row' => $row,
                'Col' => $col,
                'flippedDiscs' => $flippable,
                'statusMessage' => $statusMessage,
                'GameEndCheck' => true,
                'score' => $score
            ];
        }

        //Swap turn
        $nextPlayer = ($currentPlayer == $_SESSION['player1']) ? $_SESSION['player2'] : $_SESSION['player1'];
        $_SESSION['currentTurn'] = $nextPlayer;

        $nextColor = ($mark == $_SESSION['startingColor']) ? $_SESSION['secondColor'] : $_SESSION['startingColor'];
        $nextValidMoves = getValidMoves($board, $nextColor);

        if(count($nextValidMoves) < 1)
        {
            // Check if current player ALSO has no valid moves
            $currentColor = $mark;
            $currentValidMoves = getValidMoves($board, $currentColor);

            if (count($currentValidMoves) < 1) 
            {
                $_SESSION['WinCheck'] = true;

                if ($score['B'] > $score['W']) 
                {
                    $winnerColor = 'B';
                    $winnerName = ($_SESSION['startingColor'] == 'B') ? $_SESSION['firstPlayer'] : ($_SESSION['firstPlayer'] == $_SESSION['player1'] ? $_SESSION['player2'] : $_SESSION['player1']);
                    $statusMessage = "Game over! Winner: $winnerName with the black tiles.";
                } 
                else if ($score['W'] > $score['B']) 
                {
                    $winnerColor = 'W';
                    $winnerName = ($_SESSION['startingColor'] == 'W') ? $_SESSION['firstPlayer'] : ($_SESSION['firstPlayer'] == $_SESSION['player1'] ? $_SESSION['player2'] : $_SESSION['player1']);
                    $statusMessage = "Game over! Winner: $winnerName with the white tiles.";
                } 
                else 
                {
                    $statusMessage = "Game over! It's a tie.";
                }

                return
                [
                    'mark' => $mark,
                    'Row' => $row,
                    'Col' => $col,
                    'flippedDiscs' => $flippable,
                    'statusMessage' => $statusMessage,
                    'GameEndCheck' => true,
                    'score' => $score,
                    'validMoves' => []
                ];
            }

            // Otherwise, skip turn and keep current player
            $_SESSION['currentTurn'] = $currentPlayer;
            return 
            [
               'mark' => $mark,
               'Row' => $row,
               'Col' => $col,
               'flippedDiscs' => $flippable,
               'statusMessage' => "$nextPlayer has no valid moves. $currentPlayer goes again.",
               'GameEndCheck' => false,
               'score' => $score,
               'validMoves' => $currentValidMoves
           ];
        } 

        //Return normal turn result
        return [
            'mark' => $mark,
            'statusMessage' => "$nextPlayer's turn with the " . ($nextColor == 'W' ? 'white' : 'black') . " tiles.",
            'Row' => $row,
            'Col' => $col,
            'flippedDiscs' => $flippable,
            'GameEndCheck' => false,
            'validMoves' => $nextValidMoves,
            'score' => $score
        ];
    }
    else
    {
        $score = countDiscs($_SESSION['gameBoard']);
        return [
            'GameEndCheck' => true,
            'score' => $score
        ];
    }
}

//Count discs gets the number of each color of tile on the board at the current moment.
function countDiscs($board)
{
    $counts = ['B' => 0, 'W' => 0];

    foreach($board as $row)
    {
        foreach($row as $cell)
        {
            if($cell == 'B' || $cell == 'W')
            {
                $counts[$cell]++;
            }
        }
    }
    return $counts;
}


//getFlipDiscs loops through each direction from the placed tile.
function getFlipDisc(&$board, $row, $col, $color)
{
    if ($board[$row][$col] != 0) {
        return [];
    }

    $directions = [[-1,0],[1,0],[0,-1],[0,1],[-1,-1],[-1,1],[1,-1],[1,1]];
    $flippable = [];

    foreach ($directions as [$dr, $dc]) {
        $flips = checkDirection($board, $row, $col, $dr, $dc, $color);
        if (count($flips) > 0) {

            $flippable = array_merge($flippable, $flips); // Track for frontend
            
            
        }
    }

    // Only change board board if the move is valid
    if (count($flippable) > 0) {
        foreach ($flippable as [$r, $c])
        {
            $board[$r][$c] = $color;
        }
        $board[$row][$col] = $color; // Place the new disc
    }


    return $flippable;
}



//checkDirection is a recursive method that checks a path on the board for opposite colors of the placed one, to turn them into the opposite
//color. Will walk in a direction till it hits a boundary or matching color.

//$board is the current board state
//row is the row thats being checked
//dr is the direction of the row
//dc is the direction of the collumn.
//color is the color of the tile being placed
//path is the array of the tiles in the row being flipped
//The next cell to check
function checkDirection(&$board, $row, $col, $dr, $dc, $color, $path = [])
{
    $r = $row + $dr;
    $c = $col + $dc;

    // Out of bounds
    if ($r < 0 || $r >= 8 || $c < 0 || $c >= 8) {
        return [];
    }

    $cell = $board[$r][$c];

    // Empty cell — invalid path
    if ($cell == 0) {
        return [];
    }

    // Same color — valid path closure
    if ($cell == $color) {
        return count($path) > 0 ? $path : [];
    }

    // Opponent disc — add to path and recurse
    $path[] = [$r, $c];
    return checkDirection($board, $r, $c, $dr, $dc, $color, $path);
}



//A function checking if all the spaces are filled. Will only run so long as no body has won the game. If no one has won the game and
//all the space have a mark, will result in a tie and return true for a tie, ending the game.
function CheckBoardFull($board)
{
    foreach($board as $row)
    {
        foreach($row as $cell)
        {
            if ($cell == 0)
            {
                return false;
            }
        }
    }
    return true;
}


//////////////////////////////////////////////////////////////////////////////////

//Same as the recursive function except it just displays all the elegible places to be able to place a tile.
function getValidMoves($board, $color)
{
    $valid = []; //Arrya to store Valid move coordinates

    //loops each row
    for ($r = 0; $r < 8; $r++)
    {
        //loops each collumn
        for ($c = 0; $c < 8; $c++)
        {
            //Only lets empty cells through
            if($board[$r][$c] == 0)
            {
                //Checking if placing a disc here will flip an apponents tile
                $flips = checkFlippable($board, $r, $c, $color);

                //If at least one disc would be flipped, its a valid move
                if(count($flips) > 0)
                {
                    $valid[] = [$r,$c]; //Adding cell to the list of valid moves
                }
            }
        }
    }
    return $valid; //Returns all valid coordinates
}


function checkFlippable($board, $row, $col, $color)
{
    if ($board[$row][$col] != 0) {
        return false;
    }

    $directions = [[-1,0],[1,0],[0,-1],[0,1],[-1,-1],[-1,1],[1,-1],[1,1]];

    foreach ($directions as [$dr, $dc]) {
        $flips = checkDirection($board, $row, $col, $dr, $dc, $color);
        if (checkDirectionPreview($board, $row, $col, $dr, $dc, $color)) {
            return $flips;
        }
    }

    return [];
}


function checkDirectionPreview($board, $row, $col, $dr, $dc, $color, $path = [])
{
    $r = $row + $dr;
    $c = $col + $dc;

    if ($r < 0 || $r >= 8 || $c < 0 || $c >= 8) {
        return false;
    }

    $cell = $board[$r][$c];

    if ($cell == 0) {
        return false;
    }

    if ($cell == $color) {
        return count($path) > 0;
    }

    $path[] = [$r, $c];
    return checkDirectionPreview($board, $r, $c, $dr, $dc, $color, $path);
}
///////////////////////////////////////////////////////////////////////////////////////////////

