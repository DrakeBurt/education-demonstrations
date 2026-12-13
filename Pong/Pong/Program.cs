/* Vintage Pong
 * 
 * Purpose:
 * 
 * 
 * Author: Drake Burton
 * Date:
 * 
 * 
 * Pseudocode:
 * 
 * DISPLAY: Title
 * 
 * CDrawer canvas = new CDrawer(160 x5, 120 x5)
 * VAR: Point P
 * VAR: Point P2
 * VAR: bool repeat = false
 * VAR: bool start = false
 * Canvas.AddText("Left Click To Start", 50, Color.White)
 * canvas.Render()
 * 
 * DO
 *   canvas.Render()
 *   IF (canvas.GetLastMouseLeftClick(out P2)) THEN
 *     IF(P2.X > 0) THEN
 *       start = true
 *     ENDIF
 *   ENDIF
 * WHILE (start is not true)
 * 
 * canvas.Clear()
 * 
 * DO
 *   canvas.Render()
 *   canvas.Scale = 5
 *   Random rand = new Random()
 *   VAR: int x = rand.Next(20,160)
 *   VAR: int y = rand.Next(0, 120)
 *   VAR: x_vel = 1
 *   VAR: y_vel = 1
 *   VAR: int background_top = 0
 *   VAR: int background_bottom = 0
 *   VAR: int background_right = 0
 *   VAR: int score = 0
 *   VAR: int user_answer
 *   VAR: int speed_increase = 0
 *   repeat = false
 *   
 *   WHILE (background_top < 160 and background_bottom < 160 and background_right < 600)
 *     canvas.Render()
 *     IF (background_top <160) THEN
 *       canvas.SetBBScaledPixel(background_top, 1 / 5, Color.Teal)
 *       CALCULATE: background_top + 1
 *     ENDIF
 *     IF (background_bottom < 160) THEN
 *       canvas.SetBBScaledPixel(backgroundBottom, 119, Color.Teal)
 *       CALCULATE: background_bottom + 1
 *     ENDIF
 *     IF (background_right < 119) THEN
 *       canvas.SetBBScaledPixel(799 / 5, backgroundRight, Color.Teal)
 *       CALCULATE: background_right + 1
 *     ENDIF
 *   ENDWHILE
 *   
 *   WHILE (x > 0)
 *     canvas.Render()
 *     canvas.GetLastMousePosition(out P) 
 *     canvas.AddRectangle(x, y, 2, 2, RandColor.GetColor()) 
 *     Thread.Sleep(20-speed_increase)    
 *     CALCULATE: x + x_vel 
 *     CALCULATE: y + y_vel
 *     
 *     IF (x > or = 158) THEN
 *       CALCULATE: x_vel * -1
 *       Console.Beep(800, 50)
 *     ENDIF
 *     IF (y <= 1 or y >= 117) THEN
 *       CALCULATE: y_vel * -1
 *       Console.Beep(800, 50)
 *     ENDIF
 *     IF (x < 0) THEN
 *       break
 *     ENDIF
 *     canvas.Clear()
 *     
 *     VAR: int paddle = P.Y + 7
 *     paddle = (P.Y < 45) ? 45 : paddle
 *     paddle = (P.Y > 555) ? 555 : paddle
 *     canvas.AddLine(1, paddle/5-7, 1, paddle/5+7, Color.Red, 10)
 *     
 *     IF (x = 2 and y >= (paddle/5-7) and y <= (paddle/5+7)) THEN
 *       CALCULATE: x_vel * -1
 *       CALCULATE:P score + 1
 *       Console.Beep(1000, 50)
 *       IF (score = 5 or score = 10 or score = 15 or score = 20 or score = 25 or score = 30 or score = 35 or score = 40 or score = 45 or score = 50) THEN
 *         Console.Beep(1500, 70)
 *         speed_increase + 3
 *       ENDIF
 *     ENDIF
 *     canvas.AddText($"{score}", 50, Color.Gray)
 *     Console.Beep(700, 100); 
 *     Console.Beep(650, 100);
 *     Console.Beep(600, 300);
 *
 *     canvas.Clear();
 *     canvas.AddText($"Final Score: {score}", 50, Color.Gold);
 *     Thread.Sleep(1000);
 *     canvas.Render()
 *     canvas.AddRectangle(37, 94, 37, 17, Color.Green);
 *     canvas.AddRectangle(38, 95, 35, 15);
 *     canvas.AddRectangle(100, 94, 37, 17, Color.Red);
 *     canvas.AddRectangle(101, 95, 35, 15);
 *     canvas.AddText("Play Again", 17, 40, 100, 30, 5, Color.Green);
 *     canvas.AddText("EXIT", 17, 103, 100, 30, 5, Color.Red);
 *     canvas.Render()
 *
 *     WHILE (user_answer <= 0)
 *       IF (canvas.GetLastMouseLeftClick(out P2))
 *         IF (P2.X >= 185 and P2.X <= 370 and P2.Y >= 470 and P2.Y <= 555)
 *           repeat = true
 *           CALCULATE: user_answer + 1
 *           canvas.Clear()
 *         ENDIF
 *         IF (P2.X >= 500 and P2.X <= 685 and P2.Y >= 470 and P2.Y <= 555)
 *           repeat = false;
 *           CALCULATE: user_answer + 1
 *           EXIT
 *         ENDIF
 *       ENDIF
 *       canvas.Clear();
 *     ENDWHILE
 * WHILE (repeat = true)
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using GDIDrawer;
using System.Threading;
using System.Runtime.CompilerServices;

namespace Drake_Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CDrawer canvas = new CDrawer(160 * 5, 120 * 5); //Creating the canvas and treating the length and width like its being scaled by 5
            canvas.ContinuousUpdate = false;
            Point P; //Creating a place holder for P
            Point P2; //Creating a placeholder for P2
            bool repeat = false; //Creating a bool check for repeat
            bool start = false; //Creating a bool check for start
            canvas.AddText("Left Click To Start", 50, Color.White); //Adding text to let the user know that they must click to start the game
            canvas.Render(); //Renders the canvas

            //Creating a do-while loop to make it so if the user left clicks anywhere, it will start the program
            do
            {
                canvas.Render(); //Renders the canvas
                if (canvas.GetLastMouseLeftClick(out P2))
                {
                    if (P2.X > 0)
                    {
                        start = true;
                    }
                }
            } while(!start);
            canvas.Clear(); //Clears the console after so the click to start text dissapears

            //Another do-while loop to constantly run while the game is in session
            do
            {
                canvas.Render(); //Renders the canvas
                canvas.Scale = 5; //Scales all the canvas values by 5
                Random rand = new Random(); //Creating a random value
                int x = rand.Next(20, 160); //Setting a random x value for the ball to start with
                int y = rand.Next(0, 120); //Setting a random x value for the ball to start with
                int xVel = 1; //Creating the x vilocity with a starting value of one
                int yVel = 1; //Creating the y velocity with a starting value of one
                int backgroundTop = 0; //Creating the value for the top border to limit how long its drawn
                int backgroundBottom = 0; //Creating the value for the bottom border to limit how long its drawn
                int backgroundRight = 0; //Creating the value for the right border to limit how long its drawn
                int score = 0; //Setting the score, starting at 0
                int userAnswer = 0; //Creating a value help decide the actions based on user choice
                int speedIncrease = 0; // A value that will increase, increasing the ball speed
                repeat = false; //Creating a bool value for repeat


                //Creating the borders around the arena
                while (backgroundTop < 160 && backgroundBottom < 160 && backgroundRight < 600)
                {
                    canvas.Render(); //Renders the canvas
                    if (backgroundTop < 160)
                    {
                        canvas.SetBBScaledPixel(backgroundTop, 1 / 5, Color.Teal);
                        backgroundTop++;
                    }
                    if (backgroundBottom < 160)
                    {
                        canvas.SetBBScaledPixel(backgroundBottom, 119, Color.Teal);
                        backgroundBottom++;
                    }
                    if (backgroundRight < 119)
                    {
                        canvas.SetBBScaledPixel(799 / 5, backgroundRight, Color.Teal);
                        backgroundRight++;
                    }
                }

                //Creating a while loop that will repeat until the game is over, which is when the ball misses the paddle
                while (x > 0)
                {
                    canvas.Render(); //Renders the canvas
                    canvas.GetLastMousePosition(out P); //Setting P to check where the mouse is being left clicked
                    canvas.AddRectangle(x, y, 2, 2, RandColor.GetColor()); //Creating the ball
                    Thread.Sleep(15-speedIncrease); //Slows the ball down to a reasonable rate
                    x += xVel; //Creates the velocity for the x value
                    y += yVel; //Creates the velocity for the y value


                    if (x >= 159) //If the ball hits the right wall, reverse the direction its going (x velocity)
                    {
                        xVel *= -1;
                        Console.Beep(800, 50);
                    }

                    if (y <= 1 || y >= 116) //If the ball hits the bottom or top of the room, it reverses the y velocity.
                    {
                        yVel *= -1;
                        Console.Beep(800, 50);
                    }
                    if (x < 0) //If the ball misses the paddle and hits the back wall, it ends the game loop.
                    {
                        break;
                    }
                    canvas.Clear(); //Clears the screen so that the ball and paddle dont continuously draw and make a line.

                    //Setting the perameters for the paddle
                    int paddle = P.Y + 7;
                    paddle = (P.Y < 45) ? 45 : paddle;
                    paddle = (P.Y > 555) ? 555 : paddle;
                    canvas.AddLine(1, (paddle) / 5 - 7, 1, (paddle) / 5 + 7, Color.Red, 10);

                    if (x == 2 && y >= paddle / 5 - 7 && y <= paddle / 5 + 7) //If the ball hits the quardinates of the paddle, reveres the x velocity and add a point.
                    {
                        xVel *= -1;
                        score++;
                        Console.Beep(1000, 50);
                        if (score == 5 || score == 10 || score == 15 || score == 20 || score == 25 || score == 30 || score == 35 || score == 40 || score == 45 || score == 50)
                        {
                            Console.Beep(1500, 70);
                            speedIncrease+=5;
                        }
                    }
                    canvas.AddText($"{score}", 50, Color.Gray); //Displaying the score (paddle hits) in the background of the game.
                }
                Console.Beep(700, 100); //Beeps to alert that the player lost
                Console.Beep(650, 100);
                Console.Beep(600, 300);

                //When the player loses, it clears the screen and displays the final score in gold.
                //Two buttons appear to replay or exit
                canvas.Clear();
                canvas.AddText($"Final Score: {score}", 50, Color.Gold);
                canvas.Render(); //Renders the canvas
                Thread.Sleep(1000);
                canvas.AddRectangle(37, 94, 37, 17, Color.Green);
                canvas.AddRectangle(38, 95, 35, 15);
                canvas.AddRectangle(100, 94, 37, 17, Color.Red);
                canvas.AddRectangle(101, 95, 35, 15);
                canvas.AddText("Play Again", 17, 40, 100, 30, 5, Color.Green);
                canvas.AddText("EXIT", 17, 103, 100, 30, 5, Color.Red);
                canvas.Render(); //Renders the canvas


                while (userAnswer <= 0)
                {
                    

                    //We check for mouse left-click and obtain the position
                    //on the GDIWindow where the click occured
                    if (canvas.GetLastMouseLeftClick(out P2))
                    {
                        if (P2.X >= 185 && P2.X <= 370 && P2.Y >= 470 && P2.Y <= 555) //If player clicks replay, it puts them through the do-while loop once more
                        {
                            repeat = true;
                            userAnswer++;
                            canvas.Clear();
                        }
                        if (P2.X >= 500 && P2.X <= 685 && P2.Y >= 470 && P2.Y <= 555) //If player chooses to exit, it closes the program.
                        {
                            repeat = false;
                            userAnswer++;
                            System.Environment.Exit(0);
                        }

                    }
                }
                canvas.Clear(); //Clears the canvas if the player chooses to repeat the program, so they can start fresh once more
                

            } while (repeat); //End of do-while loop
        }
    }
}
