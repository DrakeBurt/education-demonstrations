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
    public partial class DifficultyDialogForm : Form
    {
        public DifficultyDialogForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Sends back the OK response
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_OK_Btn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Sends back the Cancel Response
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UI_Cancel_Btn_Click(object sender, EventArgs e)
        {
            DialogResult=DialogResult.Cancel;
        }

        private void UI_RadioChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Returns the difficulty selected which will affect the game.
        /// </summary>
        /// <returns></returns>
        public int GetDiff()
        {
            if (UI_Easy_Radio.Checked)
            {
                return 3;
            }
            else if(UI_Medium_Radio.Checked)
            {
                return 4;
            }
            return 5;
        }
    }
}
