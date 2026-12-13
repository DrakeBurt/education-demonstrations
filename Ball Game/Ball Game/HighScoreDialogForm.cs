using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_DrakeB
{
    public delegate void HighScoreFormClosing();
    public partial class HighScoreDialogForm : Form
    {
        public HighScoreFormClosing _dFormClosing = null;

        string CurrentName;
        public HighScoreDialogForm()
        {
            InitializeComponent();
            UI_Warning_Lbl.Text = "";
            UI_PlayerName_Tbx.Text = "";
            CurrentName = "";
        }

        /// <summary>
        /// Upon closing the form, we hide instead to prevent errors.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HighScoreDialogForm_FormClosing(object sender, FormClosingEventArgs e)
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
        /// When the OK button is pressed, checks if the textbox has an actual name in it. If so,
        /// then sends the OK back and saves the name in a variable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_OK_Btn_Click(object sender, EventArgs e)
        {
            if(UI_PlayerName_Tbx.Text == "")
            {
                UI_Warning_Lbl.Text = "Please enter a name";
            }
            else
            {
                CurrentName = UI_PlayerName_Tbx.Text;
                UI_PlayerName_Tbx.Text = "";
                DialogResult = DialogResult.OK;
            }
        }

        /// <summary>
        /// A method to get the current name of the high score holder
        /// </summary>
        /// <returns></returns>
        public string GetName()
        {
            return CurrentName;
        }

        /// <summary>
        /// Sends back a cancel result if the cancel button is pressed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_Cancel_Btn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
