/* CMPE2300 - Pbject Oriented Programming
 * Lab2_DrakeB
 * 
 * Purpose: This program will simulate a game similar to "Pool". The user will be able to hit a main
 *          ball via a cue and it will hit other balls. Each ball will have stats of their own and 
 *          will keep track of how many times they have been hit. When all the balls have stopped moving,
 *          the program will go back into que state and allow the user to hit the main ball once again.
 * 
 * Author: Drake Burton
 * Date Started: 5/11/2025 9:12am
 * Date Finished: 21/11/2025 9:06am
 */

namespace Lab2_DrakeB
{
    public partial class Form1 : Form
    {
        //////////////////////GLOBAL VARIABLES//////////////////////////

        //Variable of class Table
        private Table table = null;

        //Timer variable
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        //Bool representing if the shot is running
        private bool running = false;

        //int representing the number of balls
        private int numBalls = 10;



        //////////////////////CONSTRUCTOR(S)////////////////////////////
        

        public Form1()
        {
            InitializeComponent();

            //Setting up event handlers
            UI_NewTable_Btn.MouseWheel += UI_NewTable_Btn_MouseWheel;
            UI_NewTable_Btn.Click += UI_NewTable_Btn_Click;
            UI_Friction_Lbl.MouseWheel += UI_Friction_Lbl_MouseWheel;
            UI_Radius_Radio.Click += UI_Radio_Click;
            UI_Hits_Radio.Click += UI_Radio_Click;
            UI_TotalHits_Radio.Click += UI_Radio_Click;

            //Setting up the interval, enabling, and assigning an event handler 
            //for the timer.
            timer.Interval = 35;
            timer.Enabled = true;
            timer.Tick += Timer_Tick;

            //Setting the DataSource to null.
            UI_Display_DGV.DataSource = null;

            //Initial display of friction
            UI_Friction_Lbl.Text = $"Friction: {Ball._friction:F3}";
        }



        //////////////////////EVENT HANDLERS////////////////////////////

        private void UI_NewTable_Btn_MouseWheel(object? sender, MouseEventArgs e)
        {
            if(e.Delta > 0)
            {
                numBalls += 1;
            }
            else
            {
                numBalls -= 1;
            }

            if(numBalls <= 0)
            {
                numBalls = 1;
            }

            UI_NewTable_Btn.Text = $"New Table [{numBalls}]";
        }



        private void UI_NewTable_Btn_Click(object? sender, EventArgs e)
        {
            //Create new table
            table = new Table();
            table.MakeTable(800, 600, numBalls);
        }



        private void UI_Friction_Lbl_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                Ball._friction += 0.001f;
            else
                Ball._friction -= 0.001f;

            if(Ball._friction >= 1.000f)
            {
                Ball._friction = 0.999f;
            }


            UI_Friction_Lbl.Text = $"Friction: {Ball._friction:F3}";
        }



        private void UI_Radio_Click(object? sender, EventArgs e)
        {
            UpdateGridView();
        }



        private void Timer_Tick(object? sender, EventArgs e)
        {
            if(table != null)
            {
                table.ShowTable();
                UpdateGridView();
            }
        }



        //////////////////////METHODS///////////////////////////////////


        /// <summary>
        /// UpdateGridView() will check if a table is available, if not then will return.
        /// The function will then check which radio is checked and sort the table based on what one is selected.
        /// Will then update all the data in the datagridview for the user to see and display it.
        /// </summary>
        private void UpdateGridView()
        {
            //Is table available
            if (table == null)
            {
                return;
            }
            
            List<Ball> sorted = table.ListOfBall;

            //Checking what radio is checked
            if (UI_Radius_Radio.Checked)
            {
                sorted.Sort();
            } 
            else if (UI_Hits_Radio.Checked)
            {
                sorted.Sort(Ball.CompareByHits);
            }    
            else if (UI_TotalHits_Radio.Checked)
            {
                sorted.Sort(Ball.CompareByTotalHits);
            }
                

            //Updating all the GridView Data
            UI_Display_DGV.DataSource = null;
            UI_Display_DGV.DataSource = sorted.Select(b => new
            {
                Radius = b.Radius,
                Hits = b.Hits,
                TotalHits = b.TotalHits,
                BallColor = b.BallColor,
                Center = b.Center,
                Velocity = b.Velocity
            }).ToList();

           
            //Setting some collumns to false since we dont want to see all the data.
            UI_Display_DGV.RowHeadersVisible = false;
            UI_Display_DGV.Columns["BallColor"].Visible = false;
            UI_Display_DGV.Columns["Center"].Visible = false;
            UI_Display_DGV.Columns["Velocity"].Visible = false;

            //Updating cell color of each color cell.
            foreach (DataGridViewRow row in UI_Display_DGV.Rows)
            {
                if (row.Cells["BallColor"].Value is Color c)
                {
                    row.Cells["Radius"].Style.BackColor = c;
                }
            }

            //Display GridView
            UI_Display_DGV.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        }

    }
}
