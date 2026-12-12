using GDIDrawer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_DrakeB
{
    internal class Ball : IComparable
    {
        //////////////////////GLOBAL VARIABLES//////////////////////////


        //Variable representing friction
        public static float _friction = 0.991f;

        //Global random variable
        private static Random random = new Random();

        //Location of center of ball
        private Vector2 _center;

        //Velocity of ball
        private Vector2 _velocity;

        //public property of Center
        public Vector2 Center { get => _center; }

        //public property of Velocity
        public Vector2 Velocity { get => _velocity; }

        //Property of Radius with private set
        public int Radius { get; private set; }

        //Property of Hits with private set
        public int Hits { get; private set; }

        //Property of TotalHits with private set
        public int TotalHits { get; private set; }

        //Property of BallColor with private set
        public Color BallColor { get; private set; }


        //////////////////////CONSTRUCTOR(S)////////////////////////////


        //Constructor in charge of making the random balls on the table
        public Ball(CDrawer drawer, Color col)
        {
            BallColor = col;

            Radius = random.Next(20, 50 + 1);

            _center.X = random.Next(Radius, (drawer.ScaledWidth - Radius) + 1);
            _center.Y = random.Next(Radius, (drawer.ScaledHeight - Radius) + 1);
        }


        //Constructor in charge of making the Cue Ball
        public Ball(CDrawer drawer)
        {
            Radius = 30;
            BallColor = Color.White;

            _center.X = random.Next(Radius, (drawer.ScaledWidth - Radius) + 1);
            _center.Y = random.Next(Radius, (drawer.ScaledHeight - Radius) + 1);
        }


        //////////////////////METHODS///////////////////////////////////


        /// <summary>
        /// Resets the number of hits the ball has
        /// </summary>
        public void ResetHits()
        {
            Hits = 0;
        }



        /// <summary>
        /// Sets the velocity of the ball
        /// </summary>
        /// <param name="vel">The velocity being assigned to the ball</param>
        public void SetVelocity(Vector2 vel)
        {
            _velocity = vel;
        }



        /// <summary>
        /// CompareTo will compare Radius and sort in descending order
        /// </summary>
        /// <param name="obj">Object being compared</param>
        /// <returns></returns>
        public int CompareTo(object obj)
        {
            if (obj is not Ball b)
            {
               return 0; 
            }

            return b.Radius.CompareTo(this.Radius); 
        }



        /// <summary>
        /// CompareByHits will compare a and b by their hits amount in descending order
        /// </summary>
        /// <param name="a">The first ball being compared</param>
        /// <param name="b">The second ball being compared</param>
        /// <returns></returns>
        public static int CompareByHits(Ball a, Ball b)
        {
            if(a == null || b == null)
            {
                return 0;
            }

            return b.Hits.CompareTo(a.Hits);
        }



        /// <summary>
        /// CompareByTotalHits will compare a and b by their TotalHit amount in descending order
        /// </summary>
        /// <param name="a">First ball being compared</param>
        /// <param name="b">Second ball being compared</param>
        /// <returns></returns>
        public static int CompareByTotalHits(Ball a, Ball b)
        {
            if (a == null || b == null)
            {
                return 0;
            }

            return b.TotalHits.CompareTo(a.TotalHits);
        }



        /// <summary>
        /// Show() takes in a canvas and draws a ball onto it, using the variables that have been assigned to the ball.
        /// If the ball happens to be the Que Ball, it will give the ball a yellow border.
        /// Will then enter teh ball details in black text on the ball, using the ToString() method.
        /// </summary>
        /// <param name="drawer">The CDrawer being drawn on</param>
        public void Show(CDrawer drawer)
        {
            if(BallColor == Color.White)
            {
                drawer.AddCenteredEllipse((int)_center.X, (int)_center.Y, Radius*2, Radius*2, BallColor, 2, Color.Yellow);
                return;
            }


            drawer.AddCenteredEllipse((int)_center.X, (int)_center.Y, Radius*2, Radius*2, BallColor);
            drawer.AddText(this.ToString(), Radius/3, (int)this._center.X - Radius, (int)this._center.Y - Radius, Radius*2, Radius*2, Color.Black);
        }


        /// <summary>
        /// Move will take a list of Ball and a CDrawer as parameters. It is in charge of
        /// moving a ball by its velocity, while slowing the ball down with friction.
        /// Will handle wall bounces and hits with other balls.
        /// </summary>
        /// <param name="drawer"></param>
        /// <param name="list"></param>
        public void Move(CDrawer drawer, List<Ball> list)
        {
            //Slowing the velocity with the friction variable.
            _velocity *= _friction;

            //If velocity is low enough, will set to 0
            if(_velocity.LengthSquared() < 0.1f)
            {
                _velocity = Vector2.Zero;
                return;
            }

            //Handling wall bounces
            if(_center.X - Radius <= 0 || _center.X + Radius >= drawer.ScaledWidth)
            {
                _velocity.X *= -1;
            }
            if (_center.Y - Radius <= 0 || _center.Y + Radius >= drawer.ScaledHeight)
            {
                _velocity.Y *= -1;
            }

            //Moving the ball
            _center += _velocity;

            //Checking if other balls are hitting eachother.
            foreach(Ball b in list)
            {
                if(b == this)
                {
                    continue;
                }

                if(this.Equals(b))
                {
                    ProcessCollision(b);
                }
            }
        }

        /// <summary>
        /// ProcessCollision will check if any balls are touching eachother, and simulate them
        /// bouncing off of eachother.
        /// </summary>
        /// <param name="tar"></param>
        private void ProcessCollision(Ball tar)
        {
            Vector2 dist = tar._center - _center; // Get Collision Vector
            Vector2 myNorm = Vector2.Normalize(tar._center - _center); // Normalize for invoking ball
            Vector2 targetNorm = Vector2.Normalize(_center - tar._center); // Normalize for target ball

            // Calculate Radius weighted velocity vector
            //Vector2 CMVelocity = Vector2.Add(Vector2.Multiply((float)_iRadius / (_iRadius + tar._iRadius), _v), Vector2.Multiply((float)tar._iRadius / (_iRadius + tar._iRadius), tar._v));
            Vector2 CMVelocity = (_velocity * ((float)Radius / (Radius + tar.Radius)) + (tar._velocity * ((float)tar.Radius / (Radius + tar.Radius))));

            // Process invoking ball
            _velocity -= CMVelocity;// Vector2.Subtract(_v, CMVelocity);
            _velocity = Vector2.Reflect(_velocity, myNorm); // perform "bounce"
            _velocity += CMVelocity;// Vector2.Add(_v, CMVelocity);
            Hits++;
            TotalHits++;

            // Process target ball
            tar._velocity -= CMVelocity;
            tar._velocity = Vector2.Reflect(tar._velocity, targetNorm); // perform bounce
            tar._velocity += CMVelocity;// Vector2.Add(tar._v, CMVelocity);
            tar.Hits++;
            tar.TotalHits++;

            // "Fix" collision if balls overlapped - could apply weighted adjustment shift between both balls
            //       but here we just move the target ball over on collision vector so it doesn't overlap
            //tar._center = Vector2.Add(tar._center, Vector2.Multiply((float)((_iRadius + tar._iRadius - dist.Length()) / (_iRadius + tar._iRadius)), dist));
            tar._center += dist * (float)((Radius + tar.Radius - dist.Length()) / (Radius + tar.Radius));
        }

        //////////////////////OVRRIDES//////////////////////////////////

        public override bool Equals(object? obj)
        {
            if(obj is not Ball b)
            {
                return false;
            }

            float distance = Vector2.Distance(this._center, b._center);
            int totalRadius = this.Radius + b.Radius;

            return distance <= totalRadius;
        }

        public override int GetHashCode()
        {
            return 1;
        }


        public override string ToString()
        {
            return $"{Radius} : {Hits}";
        }
    }
}
