/* Othello

  Purpose: To make a game of othello and send all data to to a php page where the data is processed and the game logic is applied
           The js file will then display the data given from the php page to the main page so the user can see the live changes.
    
           
    Author: Drake Burton
    Date:2025/10/11
*/

$(document).ready(function()
{
    //On window load, the page will be ready to check if the new game or quit game buttons will be pressed.
    //If pressed they run their respective functions.
    $("#NewGame").click(NewGame);
    $("#QuitGame").click(QuitGame);
})

function NewGame()
{
    //Grabbing the values from the text boxes and trimming them for use.
    player1 = $('#name1').val().trim();
    player2 = $('#name2').val().trim();

    //If any of the name boxes are empty, will tell the user so and return preventing the rest of the function from executing.
    if(player1.length < 1 && player2.length < 1)
    {
        $("#msgToUser").text("Both names must be at least ONE character!!!");
        return;
    }
    else if(player1.length < 1)
    {
        $("#msgToUser").text("Player 1 name must be at least ONE character!!!");
        return;
    }
    else if(player2.length < 1)
    {
        $("#msgToUser").text("Player 2 name must be at least ONE character!!!");
        return;
    }

    //Calling the GenerateBoard function which will create the board.
    GenerateBoard()


    ajaxFunc("gameFlow.php", 'Post', 'json', { "action": `NewGame`, "player1": `${player1}`, "player2": `${player2}`}, SuccessStart, ajaxError)


    
}

function QuitGame()
{
    ajaxFunc("gameFlow.php", 'Post', 'json', { "action": `QuitGame`}, SuccessQuit, ajaxError)

}

function GenerateBoard()
{
    //When the GenerateBoard function is called, will create the board with a nested for loop
    boardHTML = '';
    for(r = 0; r<8; r++)
    {
        for(c = 0; c<8; c++)
        {
            boardHTML += `<input type="text" id="cell_${r}_${c}" readonly class="cell">`;
        }
        boardHTML += '<br>';
    }
    $('#gameboard').html(boardHTML);

    //Revealing the hidden board with the slide down animation
    $('#gameboard').slideDown();

}


//The ajax function that can be given all the data needed for an AJAX call so that I don't have to 
//re-use all the variables for each different call I make.
function ajaxFunc(url, type, dataType, data, success, error) {
    let ajaxOptions = {};
    ajaxOptions['url'] = url;
    ajaxOptions['type'] = type;
    ajaxOptions['dataType'] = dataType;
    ajaxOptions['data'] = data;
    //ajaxOptions['success'] = success;
    //ajaxOptions['error'] = error;

    return $.ajax(ajaxOptions).done(success).fail(error);
}

//When AJAX has an error, will come to this function and log the error in the console
function ajaxError(ajaxRequest, textStatus, errorThrown) {

    console.log(`ERROR!! ${textStatus}: ${errorThrown}`)
}

//When the game successfully starts, will run this function.
function SuccessStart(responseData, responseStatus) {

    console.log(responseData);

    //Alerting the player what stage of the game their at.
    $("#msgToUser").text(`${responseData.gameData.statusMessage}`);

    //Applying inital disc colors
    let board = responseData.gameData.board;
    for(r = 0; r<8; r++)
    {
        for(c = 0; c<8; c++)
        {
           let cell = $(`#cell_${r}_${c}`)

           if(board[r][c] == 'B')
           {
            cell.val(String.fromCharCode(9679)).css('color', 'black');
           }
           else if(board[r][c] == 'W')
           {
            cell.val(String.fromCharCode(9679)).css('color', 'white');
           }

           //add a click handler to all of the cells
           cell.click(((row, col) => () => {
           sendMoveToServer(row, col);
        })(r, c));

        }
    }


    // Show initial valid moves
    if (responseData.gameData.validMoves) {
    responseData.gameData.validMoves.forEach(([r, c]) => {
        $(`#cell_${r}_${c}`)
            .val(String.fromCharCode(9675)) // ○
            .css('color', 'orange');
    });

    UpdateScore(responseData.gameData.score);
}

}

//When a section is clicked on the game board, will take the row and col and send it to AJAX to process.
function sendMoveToServer(row,col)
{
    ajaxFunc("gameFlow.php", 'Post', 'json', { "action": `MakeMove`, "RowVal": `${row}`, "ColumnVal": `${col}`}, SuccessClick, ajaxError)
}

//After succesfully calling AJAX after clicking a section, will find the cell that was clicked on and put and X or O depending on what player clicked on it.
function SuccessClick(responseData, responseStatus)
{
    console.log(responseData);

    //Placing new disc
    let cell = $(`#cell_${responseData.gameState.Row}_${responseData.gameState.Col}`);
    cell.val(String.fromCharCode(9679)).css('color', responseData.gameState.mark == 'B' ? 'black' : 'white');


    //Flipping the sandwiched discs
    if (responseData.gameState.flippedDiscs) {
        responseData.gameState.flippedDiscs.forEach(([r, c]) => {
            let flipCell = $(`#cell_${r}_${c}`);
            flipCell.fadeOut(200, function() {
               $(this)
               .val(String.fromCharCode(9679))
               .css('color', responseData.gameState.mark === 'B' ? 'black' : 'white')
               .fadeIn(200);
            });

        });
    }

    


    //Showing new valid moves
    if(responseData.gameState.validMoves)
    {

        //Clearing old markers
        $('.cell').each(function()
        {
           let val = $(this).val();
           if (val === String.fromCharCode(9675)) 
           {
           $(this).val('').css('color', 'black');
           }
        });


        //Adding a small orange circle to squares with available moves
        responseData.gameState.validMoves.forEach(([r,c]) =>{
            $(`#cell_${r}_${c}`).val(String.fromCharCode(9675)).css('color', 'orange');
        });
    }
    UpdateScore(responseData.gameState.score);

    $('#msgToUser').text(responseData.gameState.statusMessage);

}

//When the quit button is pressed and AJAX succesfully called, will hide and reset the game board, and reset names in the name boxes.
function SuccessQuit(responseData, responseStatus)
{
    //When the game is quit, will reset the board and hide it with a slide up animation. 
    $('#gameboard').slideUp( () => {

        $('#gameboard').html('');
    });
    //Sets status to default message
    $('#msgToUser').text('Enter your names below:');

    //Resets name boxes
    $('#name1').val('');
    $('#name2').val('');

    //Clears the score upon quitting the game
    $("#scoreDisplay").text(``);
}

function UpdateScore(score)
{
    //Displaying the current score
    $("#scoreDisplay").text(`Black: ${score.B} | White: ${score.W}`);
}
