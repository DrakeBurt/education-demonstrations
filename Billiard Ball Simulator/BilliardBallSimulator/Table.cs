using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GDIDrawer;

namespace Lab2_DrakeB
{
    internal class Table
    {
        //////////////////////GLOBAL VARIABLES//////////////////////////

        //Global CDrawer variable
        public CDrawer canvas = null;

        //A list of balls on the table
        private List<Ball> ballList = new List<Ball>();

        //A vector2 variable representing the location of the mouse
        private Vector2 mouseLocation;

        //The Que Ball
        private Ball cueBall = null;

        //Returns a NEW copy of member list
        public List<Ball> ListOfBall {     get{ return new List<Ball>(ballList); }    }

        public float lineLength;

        //Checking if a ball still has a velocity or not.
        //Will return true if a ball still has velocity.
        public bool Running
        {
            get
            {
                foreach(Ball b in ballList)
                {
                    if(b.Velocity.X != 0 || b.Velocity.Y != 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }



        //////////////////////CONSTRUCTOR(S)////////////////////////////

        //Empty constructor that does nothing
        public Table()
        {

        }


        //////////////////////METHODS///////////////////////////////////



        /// <summary>
        /// MakeTable takes a width, height, and number of balls to make. If
        /// a canvas already exists it will close the canvas and make a new one
        /// using the width and height. Will then make event handlers for the canvas for mouseMove and MouseLeftClick.
        /// Invokes MakeBalls and ShowTable.
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="numballs"></param>
        public void MakeTable(int width, int height, int numballs)
        {
            //If a canvas exists, close the canvas.
            if (canvas != null)
            {
                canvas.Close();
            }

            //Makes new canvas using width and height.
            canvas = new CDrawer(width, height, false, true);

            //Assigning event handlers
            canvas.MouseMoveScaled += Canvas_MouseMoveScaled;
            canvas.MouseLeftClickScaled += Canvas_MouseLeftClickScaled;

            //Invoking MakeBalls and ShowTable
            MakeBalls(numballs);
            ShowTable();

        }


        /// <summary>
        /// Show table will return if there is no CDrawer.
        /// If a CDrawer is present, will clear it, and call move and show for each ball in the list.
        /// If the program isnt running anymore, will display a yellow line to simulate a cue pole.
        /// </summary>
        public void ShowTable()
        {
            if(canvas == null)
            {
                return;
            }

            canvas.Clear();

            foreach(Ball b in ballList)
            {
                b.Move(canvas, ballList);
                b.Show(canvas);
            }

            if(!Running)
            {
                canvas.AddLine((int)cueBall.Center.X, (int)cueBall.Center.Y, (int)mouseLocation.X, (int)mouseLocation.Y, Color.Yellow);
                lineLength = Vector2.Distance(new Vector2(cueBall.Center.X, cueBall.Center.Y), new Vector2(mouseLocation.X, mouseLocation.Y));
            }

            canvas.Render();

        }


        /// <summary>
        /// MakeBalls will take the number of balls being made and make that many
        /// non overlapping balls on the table, and then make a que ball to finalize.
        /// </summary>
        /// <param name="numBalls"></param>
        public void MakeBalls(int numBalls)
        {
            ballList.Clear();

            for(int i = 0; i < numBalls; i++)
            {
                Ball newBall;

                do
                {
                    Color col = RandColor.GetColor();

                    newBall = new Ball(canvas, col);

                } while (ballList.Any(b => b.Equals(newBall)));

                ballList.Add(newBall);
            }

            Ball tempQueBall;
            do
            {
                tempQueBall = new Ball(canvas);

            } while (ballList.Any(b => b.Equals(tempQueBall)));

            cueBall = tempQueBall;
            ballList.Add(cueBall);

        }




        //////////////////////EVENT HANDLERS/////////////////////////////
        

        private void Canvas_MouseMoveScaled(Point pos, CDrawer dr)
        {
            mouseLocation = new Vector2(pos.X, pos.Y);

            if(!Running)
            {
                ShowTable();
            }
        }


        private void Canvas_MouseLeftClickScaled(Point pos, CDrawer dr)
        {
            foreach(Ball b in ballList)
            {
                b.ResetHits();
            }

            Vector2 shotDirection = Vector2.Normalize(new Vector2(pos.X, pos.Y) - cueBall.Center);

            //Using the shot direction, multiplying by lineLength to have the initial speed scale with
            //the line length
            Vector2 shotVelocity = shotDirection * lineLength/15;

            cueBall.SetVelocity(shotVelocity);
            ShowTable();
            
        }


    }
}
