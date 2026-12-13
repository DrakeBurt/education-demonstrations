using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Lab3_DrakeB
{
    public delegate void delFormClosing();
    public partial class ScoreDialogForm : Form
    {
        int difficulty = 0;

        public delFormClosing _dFormClosing = null;
        public ScoreDialogForm()
        {
            InitializeComponent();

            
        }

        /// <summary>
        /// Takes in the total score from main form and displays it on the score label for
        /// the user to see visually
        /// </summary>
        /// <param name="score"></param>
        public void UpdateScore(int score)
        {
            if (score < 10)
            {
                UI_ScoreVal_Lbl.Text = $"000{score}";
            }
            else if(score >= 10 && score < 100)
            {
                UI_ScoreVal_Lbl.Text = $"00{score}";
            }
            else if(score >=100 && score < 1000)
            {
                UI_ScoreVal_Lbl.Text = $"0{score}";
            }
            else
            {
                UI_ScoreVal_Lbl.Text = $"{score}";
            }
        }

        /// <summary>
        /// Hids form instead of closing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ScoreDialogForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {


                //When the form is closing, we invoke the _dFormClosing
                //delegate

                if (_dFormClosing != null)
                {
                    _dFormClosing();
                }

                e.Cancel = true;
                Hide();
            }
        }

        /// <summary>
        /// Updates the display of the high score every 500ms so that the user may see what they have to beat no metter the difficulty they are in.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_ScoreTimer_Tick(object sender, EventArgs e)
        {

             
            string scorer = "";
            

            if (difficulty == 3)
            {
                scorer = File.ReadAllText("../../../EasyHighScore.txt");

            }
            else if (difficulty == 4)
            {
                scorer = File.ReadAllText("../../../MediumHighScore.txt");
            }
            else if (difficulty == 5)
            {
                scorer = File.ReadAllText("../../../HardHighScore.txt");

            }

            UI_CurrentHighScore_Lbl.Text = scorer;
        }

        /// <summary>
        /// To get the difficulty from the main form.
        /// </summary>
        /// <param name="diff"></param>
        public void SetDiff(int diff)
        {
            difficulty = diff;

        }











        //////////////////////////////////////////////////////////////
        private void ScoreDialogForm_Load(object sender, EventArgs e)
        {

        }
    }
}
