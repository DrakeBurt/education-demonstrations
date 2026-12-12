$(document).ready(DrakesLoadMethod); //Calls the onload function

$(document).on("click", "#RollDice2", GetPropVals);

///////Global Variables/////////

let diceArr = [];

const takeAChanceText = ["Second Place in Beauty Contest: $10", "Bank Pays You Dividend of $50",
    "Repair your Properties. You owe $250", "Speeding Fine: $15",
    "Holiday Fund Matures: Receive $100", "Pay Hospital Fees: $100"
];

const takeAChanceMoney = [10, 50, -250, -15, 100, -100];1


let doubles = false;

let moves;

let turn = 1;

let P1 = new Players(1);
let P2 = new Players(2);

let rollBtn = true;


////////////////////////////////

function DrakesLoadMethod() {

    //Initializing the CSS and other vars for the page
    Init();

    if (rollBtn) {

        rollBtn = false;
        $("#RollDice").click(Roll);
    }
}



function Players(playerNum) {
    this.money = 3000

    this.image = new Image();
    this.image.src = `./Images/player${playerNum}.png`;

    this.spot = 0;

    this.RailsOwned = 0;

    this.square = `.playerSpot`;

    this.haveMoved = false;

    this.color;

    this.UpdateStatus = function () {

        let section = $('section');
        let currentPSpot = section.eq(this.spot);

        

        if (currentPSpot.hasClass("chance") || currentPSpot.hasClass("cc")) {
            let chanceTime = GetRandomVal(6);

            let chanceAlert = takeAChanceText[chanceTime];

            alert(chanceAlert);

            this.money += takeAChanceMoney[chanceTime];
        }
        if (currentPSpot.hasClass("tax")) {
            alert(`${currentPSpot.prop("outerText").split("$")[0]}: pay $${currentPSpot.attr("val")}`)
            this.money -= Number(currentPSpot.attr("val"));
        }
        if (currentPSpot.hasClass("jail")) {
            alert(`Jail. Lose $50`)
            this.money -= 50;
        }
        if (currentPSpot.hasClass("goToJail")) {
            let currentSpot = $(this.square).eq(this.spot);
            let playerImage = $(`img[src="${this.image.src}"]`);


            this.spot = 10;
            alert("Go To Jail")
            currentSpot.children(playerImage).remove();
            $(this.square).eq(this.spot).prop("innerHTML", `<img src=${this.image.src}></img>`);
            this.PMove();
        }



        ///////Purchaseable Properties/////////////
        if (this.color == "lightgreen") {
            if (currentPSpot.css("backgroundColor") == "rgb(238, 130, 238)") {
                


                if ((currentPSpot.hasClass("utility"))) {
                    alert(`${currentPSpot.prop("outerText").split("$")[0]} Owned by Player 2. Lose $${rollVal * 5}`);
                    this.money -= (rollVal * 5);
                    P2.money += (rollVal * 5)
                }
                else if ((currentPSpot.hasClass("rr"))) {
                    alert(`${currentPSpot.prop("outerText").split("$")[0]} Owned by Player 2. Lose $${P2.RailsOwned * 25}`);
                    this.money -= (P2.RailsOwned * 25);
                    P2.money += (P2.RailsOwned * 25)

                }
                else if ((currentPSpot.hasClass("brown") || currentPSpot.hasClass("lightblue") ||
                    currentPSpot.hasClass("purple") || currentPSpot.hasClass("orange") ||
                    currentPSpot.hasClass("red") || currentPSpot.hasClass("yellow") ||
                    currentPSpot.hasClass("green") || currentPSpot.hasClass("blue"))) {

                    let price = currentPSpot.attr("taxVal");
                    let newPrice = Number(price) + Number(20);

                    price = (price / 100) * currentPSpot.attr("val");

                    alert(`${currentPSpot.prop("outerText").split("$")[0]} Owned by Player 2. Lose $${price}`);

                    this.money -= price;
                    P2.money += price;

                    currentPSpot.attr("taxVal", newPrice);
                }



            }
            else if ((currentPSpot.hasClass("utility")) && !(currentPSpot.hasClass("owned"))) {
                currentPSpot.addClass("owned");
                currentPSpot.css("backgroundColor", this.color);
                alert(`Player 1 has purchased ${currentPSpot.prop("outerText").split("$")[0]} for $${currentPSpot.attr("val")}`);
                this.money -= currentPSpot.attr("val");
            }
            else if ((currentPSpot.hasClass("rr")) && !(currentPSpot.hasClass("owned"))) {
                currentPSpot.addClass("owned");
                currentPSpot.css("backgroundColor", this.color);
                alert(`Player 1 has purchased ${currentPSpot.prop("outerText").split("$")[0]} for $${currentPSpot.attr("val")}`);
                this.money -= currentPSpot.attr("val");
                this.RailsOwned += 1;
            }
            else if ((currentPSpot.hasClass("brown") || currentPSpot.hasClass("lightblue") ||
                      currentPSpot.hasClass("purple") || currentPSpot.hasClass("orange") ||
                      currentPSpot.hasClass("red") || currentPSpot.hasClass("yellow") ||
                      currentPSpot.hasClass("green") || currentPSpot.hasClass("blue")) && !(currentPSpot.hasClass("owned"))) {
                        
                currentPSpot.addClass("owned");
                currentPSpot.css("backgroundColor", this.color);
                alert(`Player 1 has purchased ${currentPSpot.prop("outerText").split("$")[0]} for $${currentPSpot.attr("val")}`);
                this.money -= currentPSpot.attr("val");

            }

        }
        else if (this.color == "violet") {

            
            if (currentPSpot.css("backgroundColor") == "rgb(144, 238, 144)") {

                if ((currentPSpot.hasClass("utility"))) {
                    alert(`${currentPSpot.prop("outerText").split("$")[0]} Owned by Player 1. Lose $${rollVal * 5}`);
                    this.money -= (rollVal * 5);
                    P1.money += (rollVal * 5);
                }
                else if ((currentPSpot.hasClass("rr"))) {
                    alert(`${currentPSpot.prop("outerText").split("$")[0]} Owned by Player 1. Lose $${P1.RailsOwned * 25}`);
                    this.money -= (P1.RailsOwned * 25);
                    P1.money += (P1.RailsOwned * 25)

                }
                else if ((currentPSpot.hasClass("brown") || currentPSpot.hasClass("lightblue") ||
                    currentPSpot.hasClass("purple") || currentPSpot.hasClass("orange") ||
                    currentPSpot.hasClass("red") || currentPSpot.hasClass("yellow") ||
                    currentPSpot.hasClass("green") || currentPSpot.hasClass("blue"))) {
                    let price = currentPSpot.attr("taxVal");
                    let newPrice = Number(price) + Number(20);

                    price = (price / 100) * currentPSpot.attr("val");

                    alert(`${currentPSpot.prop("outerText").split("$")[0]} Owned by Player 1. Lose $${price}`);

                    this.money -= price;
                    P1.money += price;

                    currentPSpot.attr("taxVal", newPrice);
                }


            }
            else if ((currentPSpot.hasClass("utility")) && !(currentPSpot.hasClass("owned"))) {
                currentPSpot.addClass("owned");
                currentPSpot.css("backgroundColor", this.color);
                alert(`Player 2 has purchased ${currentPSpot.prop("outerText").split("$")[0]} for $${currentPSpot.attr("val")}`);
                this.money -= currentPSpot.attr("val");
            }
            else if ((currentPSpot.hasClass("rr")) && !(currentPSpot.hasClass("owned"))) {
                currentPSpot.addClass("owned");
                currentPSpot.css("backgroundColor", this.color);
                alert(`Player 2 has purchased ${currentPSpot.prop("outerText").split("$")[0]} for $${currentPSpot.attr("val")}`);
                this.money -= currentPSpot.attr("val");
                this.RailsOwned += 1;
            }
            else if ((currentPSpot.hasClass("brown") || currentPSpot.hasClass("lightblue") ||
                currentPSpot.hasClass("purple") || currentPSpot.hasClass("orange") ||
                currentPSpot.hasClass("red") || currentPSpot.hasClass("yellow") ||
                currentPSpot.hasClass("green") || currentPSpot.hasClass("blue")) && !(currentPSpot.hasClass("owned"))) {

                currentPSpot.addClass("owned");
                currentPSpot.css("backgroundColor", this.color);
                alert(`Player 2 has purchased ${currentPSpot.prop("outerText").split("$")[0]} for $${currentPSpot.attr("val")}`);
                this.money -= currentPSpot.attr("val");

            }
        }


        $(".amount:eq(0)").prop("innerHTML", `$${P1.money}`); //Updates the money status 
        $(".amount:eq(1)").prop("innerHTML", `$${P2.money}`); //In the middle of the board.


        if (P1.money < 1) {
            alert("Player 1 has run out of money. Player 2 Wins!!");
            alert("Game Will Reset Now");
            location.reload();
        }
        if (P2.money < 1) {
            alert("Player 2 has run out of money. Player 1 Wins!!");
            alert("Game Will Reset Now");
            location.reload();
        }
    }
}


//-------------------------------------------------------------------------------------


Players.prototype.PMove = function () {

    

    let section = $('section');
    let currentPSpot = section.eq(this.spot);

    if (moves < 1) {
        clearInterval(MoveTimer);
        if (turn == 1 && doubles) {
            turn = 2;
            doubles = false;
        }
        else if (turn == 2 && doubles) {
            turn = 1;
            doubles = false;
        }

        if (turn == 1) {
            turn = 2;
            $("#centerPlayer2").addClass("active");
            $("#centerPlayer1").removeClass("active");

        }
        else if (turn == 2) {
            turn = 1;
            $("#centerPlayer1").addClass("active");
            $("#centerPlayer2").removeClass("active");
        }

        $("#RollDice").prop("disabled", false);

        this.UpdateStatus();

        rollBtn = true;

        return;
    }

    moves -= 1;

    let currentSpot = $(this.square).eq(this.spot);

// Remove ONLY the current player's image, leaving others untouched
currentSpot.find(`img[src="${this.image.src}"]`).remove();

if (this.spot >= 39) {
    this.spot = 0;
} else {
    this.spot += 1;
}

let currentSection = $("section").eq(this.spot);

// Append instead of replacing, to avoid clearing other players
currentSection.find(".playerSpot").append(`<img src="${this.image.src}" style="display:block; visibility:visible;">`);
    
    


    if (currentPSpot.hasClass("go") && this.haveMoved) {

        alert("You have passed GO! You get 200$");
        this.money += 200;

    }
    this.haveMoved = true;

    
}


//------------------------------------------------------------------------------------------------------------------

function Roll() {
    $("#RollDice").prop("disabled", true);
    timerID = setInterval(RollDice, 300);
    limiter = 6;
}



//-------------------------------------------------------------------------------------------------------------------



let limiter = 6;
let rollVal;
let rand1; 
let rand2; 
//Calling the ajax function everytime to update the dice values.
function RollDice() {
    ajaxFunc(`https://thor.cnt.sast.ca/~aulakhha/filesAssLab/lab3.php`, 'post', 'json', {"action":"diceroll"}, diceSuccess, ajaxError);
    
}

//------------------------------------------------------------------------------------------------------

function Move() {

    if (turn == 1) {
        P1.PMove();

    }
    else {
        P2.PMove();
    }

}

function ManualMove(playerNumMoves, NumOfMoves) {
    moves = NumOfMoves;


    turn = playerNumMoves

    MoveTimer = setInterval(Move, 300);//erro
}



//------------------------------------------------------------------------------------------------------

//Returns a random value between 0 and the max given.
function GetRandomVal(max) {

    return Math.floor(Math.random() * max);

}


//------------------------------------------------------------------------------------------------------


//A function that activates one time initializations at the load of the page
function Init() {
    //A set of for-loops that put all of the locations in their respective spots and give them 
    //specific attributes

    for (let r = 0; r < 11; r++) {
        $(`section:eq(${r})`).css("gridColumn", 11 - r);
        $(`section:eq(${r})`).css("gridRow", 11);
        $(`section:eq(${r})`).addClass("top");
        $(`section:eq(${r})`).append(" <label id=moneySpot></label>");
    }
    for (let r = 0; r < 10; r++) {
        $(`section:eq(${r + 11})`).css("gridColumn", 1);
        $(`section:eq(${r + 11})`).css("gridRow", 10 - r);
        $(`section:eq(${r + 11})`).addClass("right")
        $(`section:eq(${r + 11})`).append(" <label id=moneySpot></label>");

        $(`section:eq(${r + 21})`).css("gridColumn", 2 + r);
        $(`section:eq(${r + 21})`).css("gridRow", 1);
        $(`section:eq(${r + 21})`).addClass("bottom");
        $(`section:eq(${r + 21})`).append(" <label id=moneySpot></label>");
    }
    for (let r = 0; r < 9; r++) {
        $(`section:eq(${r + 31})`).addClass("left");
        $(`section:eq(${r + 31})`).append(" <label id=moneySpot></label>");
    }

    $("section").each(function () {
        $(this).append("<label class='playerSpot'></label>");
    });


    $("#player1").prop("innerHTML" ,"<label>Player 1</label><br><br><img src=./Images/player1.png id=centerPlayer1></img>");
    $("#player2").prop("innerHTML" ,"<label>Player 2</label><br><br><img src=./Images/player2.png id=centerPlayer2></img>");



    for (let r = 0; r < 40; r++) {
        let currentPSpot = $(`section:eq(${r})`)
        if ((currentPSpot.hasClass("brown") || currentPSpot.hasClass("lightblue") ||
            currentPSpot.hasClass("purple") || currentPSpot.hasClass("orange") ||
            currentPSpot.hasClass("red") || currentPSpot.hasClass("yellow") ||
            currentPSpot.hasClass("green") || currentPSpot.hasClass("blue"))) {


            currentPSpot.attr("taxVal", 10)


        }
    }


    for (let i = 0; i < 6; i++) //Pre-loading all of the dice images
    {
        tempImage = new Image();
        tempImage.src = `./Images/dice${i + 1}.png`;
        diceArr.push(tempImage);
    }


    $(".amount:eq(0)").prop("innerHTML", `$${P1.money}`);
    $(".amount:eq(1)").prop("innerHTML", `$${P2.money}`);

    $(".playerSpot:eq(0)").append(`<img src=${P1.image.src}></img>`);
    $(".playerSpot:eq(0)").append(`<img src=${P2.image.src}></img>`);

    P1.color = "lightgreen";
    P2.color = "violet";

    $("#centerPlayer1").addClass("active");

    $("#monopoly").append("<h2><button id=RollDice2>Display Property Values</button></h2>")

    $("#RollDice").prop("disabled", true);
    alert("Welcome to the game of Monopoly!")
   
}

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

function ajaxError(ajaxRequest, textStatus, errorThrown) {
    console.log(`ERROR!! ${textStatus}: ${errorThrown}`)
    

}

function ajaxSuccess(responseData, responseStatus) {

    console.log(responseData);

    for (let r = 0; r < 40; r++) {
        
        if($(`section:eq(${r})`).attr("val") != null && $(`section:eq(${r})`).attr("val") > 0)
        {
            $(`section:eq(${r})`).append("<label class='moneySpot'></label>");
            $(`section:eq(${r})`).find(".moneySpot").html(`$${responseData[r]}`);
            
        }
        
    }
    $("#RollDice").prop("disabled", false);
    $("#RollDice2").prop("disabled", true);
    
}

function GetPropVals()
{
    ajaxFunc(`https://thor.cnt.sast.ca/~aulakhha/filesAssLab/lab3.php`, 'post', 'json', {"action":"propertyPrices"}, ajaxSuccess, ajaxError);
    

}

function diceSuccess(responseData, responseStatus)
{
    console.log(responseData);
    rand1 = responseData.dice1;
    rand2 = responseData.dice2;
    let dice1 = $(`.die:eq(0)`);
    let dice2 = $(".die:eq(1)")

    dice1.prop("src", `./Images/dice${rand1}.png`);
    dice2.prop("src", `./Images/dice${rand2}.png`);

    limiter--;

    if (limiter < 1) {
        
        clearInterval(timerID);
        if ((rand1) == (rand2)) {
            doubles = true;
        }
        rollVal = (rand1) + (rand2)

        moves = rollVal;


        

        MoveTimer = setInterval(Move, 300);//erro

    }

}



