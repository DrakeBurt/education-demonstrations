/*CMPE1666 - Intermediate Programming
 * Lab3_DrakeB
 * 
 * Purpose: To create a candy-crush like game where the user has to click on colored balls.
 *          the balls with similar colors around the clicked one will all break and the balls above
 *          will fall into the empty spots.
 *          
 *Author: Drake Burton
 *Date: April 4th, 2025
 */


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GDIDrawer;
using System.Threading;
using System.IO;

namespace Lab3_DrakeB
{

    public delegate int sendDiff();

    public partial class Form1 : Form
    {

        /////////Dialogs//////////
        DifficultyDialogForm diffDialog = new DifficultyDialogForm();
        ScoreDialogForm scoreDialog;
        AnimationSpeedDialogForm animationSpeedDialog;
        HighScoreDialogForm highScoreDialog;
        
        //Constant Variables//////
        const int SWIDTH = 800;
        const int SHEIGHT = 600;
        const int BallSize = 50;
        const int RowCount = SHEIGHT / BallSize;
        const int ColCount = SWIDTH / BallSize;
        int totalScore;
        int difficulty;
        ////////////////////////////////////////////

        public delegate int getSpeed();
        sendDiff getDiffDel;

        ////Threads/////
        Thread CanvasThread;








        /// <summary>
        /// A struct that represents the state and color of each individual ball
        /// </summary>
        private struct Ball
        {
            public Color _color;
            public State _state;
        }

        /// <summary>
        /// An enum to hold the state of each ball
        /// </summary>
        public enum State { alive, dead};


        Ball[,] balls = new Ball[RowCount, ColCount]; //Creating a 2D array of Ball Structs

        CDrawer canvas = new CDrawer(SWIDTH, SHEIGHT); //Creating the GDIDrawer canvas variable


        private struct ThreadData
        {
            public CDrawer _canvas;
            public int _size;
            public Ball[,] _balls;
        }


        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Randomizes the colors in the 2D array and sets the states of active
        /// </summary>
        /// <param name="ballArr"></param>
        /// <param name="diff"></param>
        private void Randomize(Ball[,] ballArr, int diff, int size)
        {
            Random random = new Random();
            Color[] randColor =  { Color.Red, Color.Blue, Color.Yellow, Color.Green, Color.Purple};

            for(int r = 0; r < ballArr.GetLength(0); r++)
            {
                for(int c = 0; c<ballArr.GetLength(1); c++)
                {
                    ballArr[r, c]._color = randColor[random.Next(diff)];
                    ballArr[r, c]._state = State.alive;
                }
            }

        }

        /// <summary>
        /// Displays the balls onto the canvas
        /// </summary>
        private void Display(CDrawer ballCanvas, Ball[,] ballArr, int size)
        {
            ballCanvas.Clear();

            for (int r = 0; r < ballArr.GetLength(0); r++)
            {
                for (int c = 0; c < ballArr.GetLength(1); c++)
                {
                    if(ballArr[r, c]._state == State.alive)
                    {
                        ballCanvas.AddEllipse( c*size, r*size, size, size, ballArr[r, c]._color);
                    }
                    
                }
            }


        }

        /// <summary>
        /// A method that counts the amount of balls that are alive.
        /// </summary>
        /// <param name="ballArr"></param>
        /// <returns></returns>
        private int BallsAlive(Ball[,] ballArr)
        {
            int aliveBalls = 0;

            for (int r = 0; r < ballArr.GetLength(0); r++)
            {
                for (int c = 0; c < ballArr.GetLength(1); c++)
                {
                    if (ballArr[r, c]._state == State.alive)
                    {
                        aliveBalls++;
                    }

                }
            }
            return aliveBalls;
        }

        /// <summary>
        /// A resursive method that checks all sides of a ball and gets rid of any matching the same color as the current one.
        /// </summary>
        /// <param name="ballArr"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="color"></param>
        /// <returns></returns>
        private int CheckBalls(Ball[,] ballArr, int row, int col, Color color)
        {
            //Check if the row/column is valid
            if (row < 0 || row >= ballArr.GetLength(0) || col < 0 || col >= ballArr.GetLength(1))
                return 0;

            // Check if the ball is already dead
            if (ballArr[row, col]._state == State.dead)
                return 0;

            //Check if the ball is a different color
            if (ballArr[row, col]._color != color)
                return 0;

            // Mark the ball as dead
            ballArr[row, col]._state = State.dead;

            // Count this ball as killed
            int ballsKilled = 1;

            // Recursive calls to check adjacent balls
            ballsKilled += CheckBalls(ballArr, row - 1, col, color); // Check Above
            ballsKilled += CheckBalls(ballArr, row + 1, col, color); // Check Below
            ballsKilled += CheckBalls(ballArr, row, col - 1, color); // Check Left
            ballsKilled += CheckBalls(ballArr, row, col + 1, color); // Check Right

            // Return the total number of balls killed
            return ballsKilled;
        }

        /// <summary>
        /// A method that checks for dead states. If it finds a dead state, will check above the dead ball for a living ball.
        /// If a living ball exists, will replace both balls and update the display to simulate the balls falling.
        /// </summary>
        /// <param name="ballArr"></param>
        /// <param name="size"></param>
        /// <param name="canvas"></param>
        /// <returns></returns>
        private int StepDown(Ball[,] ballArr, int size, CDrawer canvas)
        {
            try
            {
                getSpeed speed = null;
                int ballsDropped = 0;
                for (int col = 0; col < ballArr.GetLength(1); col++)
                {
                    for (int row = ballArr.GetLength(0) - 1; row > 0; row--) // Start from the bottom of the game and move upward
                    {
                        // Enter if statement if the cell is dead
                        if (ballArr[row, col]._state == State.dead)
                        {
                            //Checks above the dead ball for a living ball
                            for (int aboveRow = row - 1; aboveRow >= 0; aboveRow--)
                            {
                                if (ballArr[aboveRow, col]._state == State.alive)
                                {
                                    // Move the alive ball down
                                    ballArr[row, col]._color = ballArr[aboveRow, col]._color;
                                    ballArr[row, col]._state = State.alive;

                                    // Mark the above ball as dead
                                    ballArr[aboveRow, col]._state = State.dead;

                                    if (animationSpeedDialog == null)
                                    {

                                        animationSpeedDialog = new AnimationSpeedDialogForm();


                                        animationSpeedDialog._dFormClosing = CallBackFromClosingSpeed;
                                    }
                                    speed = animationSpeedDialog.SendMS;

                                    int speedVal = (int)Invoke(speed);

                                    Thread.Sleep(speedVal);//Sleep and display to simulate the balls falling.
                                    Display(canvas, ballArr, size);

                                    // Break to handle the next dead cell in this column
                                    break;
                                }
                            }
                        }
                    }
                }


                  Display(canvas, ballArr, size); //Has a second display because without one or the other the game breaks for some reason. idk.
                  return ballsDropped;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return 0;

            }

            
        }

        /// <summary>
        /// A Method that calls StepDown untill no more balls are moving (Everything is settled and not falling)
        /// </summary>
        /// <param name="obj"></param>
        private void FallDown(Object obj)
        {
            if (obj is ThreadData data)
            {
                int calls = 0;
                while (StepDown(data._balls, data._size, data._canvas) != 0)
                {
                    calls++;
                }
                return;
            }
        }

        
        /// <summary>
        /// Pick checks for mouse clicks. Once the mouse is clicked, it checks if the click was on a dead or alive ball. If dead, will beep at the user
        /// else it will call Check balls which starts the chain reaction of methods to get rid of the ball and all around it, plus make them fall into place.
        /// Will send a score based on how many balls were destoryed per click. Bonus for more.
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="size"></param>
        /// <param name="ballArr"></param>
        /// <returns></returns>
        private int Pick(CDrawer canvas, int size, Ball[,] ballArr)
        {
            try
            {


                Thread thCanvas = new Thread(new ParameterizedThreadStart(FallDown));//Creates new thread for the fall down method
                thCanvas.IsBackground = true; //making it a background Thread
                ThreadData threadData = new ThreadData { _balls = ballArr, _canvas = canvas, _size = size };//Creating a struct to send data with the thread


                int score = 0;
                Point P;

                if (canvas.GetLastMouseLeftClick(out P))//Checking for mouse clicks
                {
                    int colVal = P.X / size;
                    int rowVal = P.Y / size;

                    if (ballArr[rowVal, colVal]._state == State.dead)
                    {
                        Console.Beep(500, 500);
                    }
                    else
                    {
                        int ballsDestroyed = CheckBalls(ballArr, rowVal, colVal, ballArr[rowVal, colVal]._color);
                        int bonus = 0;
                        if (ballsDestroyed > 2)
                        {
                            int bonusBalls = ballsDestroyed - 2;
                            for (int i = 10; (i / 10) <= bonusBalls; i += 10)//Bonus is based on extra balls killed. If more than 2 were killed, 
                            {                                            //then they get an extra 10 points that gets increased by 10 every extra ball.
                                bonus += i;

                            }
                        }
                        score = (ballsDestroyed * 50) + bonus;//Totalling the score

                    }

                    thCanvas.Start(threadData);

                }


                return score;
            }
            catch(Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }

                
        }

        /// <summary>
        /// Upon clicking play, the program will call the diffDialog, where the player can determin the difficulty.
        /// Will also start the timer that checks for clicks from the user and creates the gameboard it's self. Dissables the play button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_Play_Btn_Click(object sender, EventArgs e)
        {
            canvas.Clear();
            totalScore = 0;
            if (diffDialog.ShowDialog() == DialogResult.OK)
            {
                difficulty = diffDialog.GetDiff();
                scoreDialog.SetDiff(difficulty);
                Randomize(balls, difficulty, BallSize);
                Display(canvas, balls, BallSize);
                UI_Timer.Start();
                UI_Play_Btn.Enabled = false;

            }

        }

        

        /// <summary>
        /// A timer that is constantly checking for the amount of balls left. If that hits 0, will check the score and compare it with the high score.
        /// If the score beats the high score for that difficulty, a dialog will pop up for the user to enter their name to hold the new high score.
        /// Saves high score to the files. If there are still balls left, will run over Pick over and over looking for a left click. Also constantly updates the score.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_Timer_Tick(object sender, EventArgs e)
        {
            
            if (BallsAlive(balls) == 0)
            {
                UI_Timer.Stop();
                canvas.Clear();
                canvas.AddText("Game Over", 50, Color.Gray);
                UI_Play_Btn.Enabled=true;
                scoreDialog.Show();
                UI_ShowScore_Cbx.Checked = true;


                //If new score beats high score, will enter to update high score.
                if(totalScore > CurrentHighScore())
                {
                    if (highScoreDialog == null)
                    {
                        highScoreDialog = new HighScoreDialogForm();

                        

                    }
                    if(highScoreDialog.ShowDialog() == DialogResult.OK)
                    {
                        if(difficulty == 3)
                        {
                            File.WriteAllText("../../../EasyHighScore.txt", $"Easy Mode High Score - {highScoreDialog.GetName()} with a total score of: {totalScore}");

                        }
                        else if(difficulty == 4)
                        {
                            File.WriteAllText("../../../MediumHighScore.txt", $"Medium Mode High Score - {highScoreDialog.GetName()} with a total score of: {totalScore}");

                        }
                        else if(difficulty == 5)
                        {
                            File.WriteAllText("../../../HardHighScore.txt", $"Hard Mode High Score - {highScoreDialog.GetName()} with a total score of: {totalScore}");

                        }
                    }
                }
            }
            totalScore += Pick(canvas, BallSize, balls);
            if (scoreDialog == null)
            {
                //Create an instance of the ModelessDialogForm
                scoreDialog = new ScoreDialogForm();

                //We assign the method CallBackFormClosing to
                //the _dFormClosing delegate object of the
                //modeless dialog form
                scoreDialog._dFormClosing = CallBackFromClosing;
            }
            
            scoreDialog.UpdateScore(totalScore);
        }

        /// <summary>
        /// If the checkbox for score is checked, will display the score, if unchecked will hide it.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_ShowScore_Cbx_CheckedChanged(object sender, EventArgs e)
        {
            if (UI_ShowScore_Cbx.Checked)
            {
                //if we havent created the instance of the modelessdialogform
                //so far then we create it

                if (scoreDialog == null)
                {
                    //Create an instance of the ModelessDialogForm
                    scoreDialog = new ScoreDialogForm();




                    //We assign the method CallBackFormClosing to
                    //the _dFormClosing delegate object of the
                    //modeless dialog form
                    scoreDialog._dFormClosing = CallBackFromClosing;
                }

                scoreDialog.Show(); //To display the modelessDialogForm
            }
            else //Checkbox is unchecked
            {
                scoreDialog.Hide();

            }
        }
        /// <summary>
        /// Un checks the score check box if the score dialog is closed
        /// </summary>
        private void CallBackFromClosing()
        {
            UI_ShowScore_Cbx.Checked = false;
        }

        /// <summary>
        /// If the animation speed box is checked will show speed modeless dialog, if unchecked will hide it.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_ShowAnimationSpeed_Cbx_CheckedChanged(object sender, EventArgs e)
        {
            if (UI_ShowAnimationSpeed_Cbx.Checked)
            {
                //if we havent created the instance of the modelessdialogform
                //so far then we create it

                if (animationSpeedDialog == null)
                {
                    //Create an instance of the ModelessDialogForm
                    animationSpeedDialog = new AnimationSpeedDialogForm();




                    //We assign the method CallBackFormClosing to
                    //the _dFormClosing delegate object of the
                    //modeless dialog form
                    animationSpeedDialog._dFormClosing = CallBackFromClosingSpeed;
                }

                animationSpeedDialog.Show(); //To display the modelessDialogForm
            }
            else //Checkbox is unchecked
            {
                animationSpeedDialog.Hide();

            }

        }

        /// <summary>
        /// If speed dialog is closed, unchecks the speed checkbox
        /// </summary>
        private void CallBackFromClosingSpeed()
        {
            UI_ShowAnimationSpeed_Cbx.Checked = false;
        }


        /// <summary>
        /// A method that grabs the highscore for the current selected difficulty to compare too.
        /// </summary>
        /// <returns></returns>
        private int CurrentHighScore()
        {
            int score = 0;
            string unParsed = "";
            if (difficulty == 3)
            {
                unParsed = File.ReadAllText("../../../EasyHighScore.txt");

            }
            else if (difficulty == 4)
            {
                unParsed = File.ReadAllText("../../../MediumHighScore.txt");
            }
            else if (difficulty == 5)
            {
                unParsed = File.ReadAllText("../../../HardHighScore.txt");

            }
            string[] parsed = unParsed.Split(':');

            int.TryParse(parsed[1], out score);


            return score;

                    
        }

        /// <summary>
        /// A method thats used to get the current difficulty to a modeless dialog
        /// </summary>
        /// <returns></returns>
        public int GetDifficulty()
        {
            getDiffDel = GetDifficulty;
            return difficulty;
        }
    }
}
