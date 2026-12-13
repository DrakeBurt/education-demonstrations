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
    public delegate void delMS();


    public partial class AnimationSpeedDialogForm : Form
    {
        public delMS _dFormClosing = null;


        public AnimationSpeedDialogForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Returns the value of the track bar as an int to be used as a delay.
        /// </summary>
        /// <returns></returns>
        public int SendMS()
        {
            return UI_TrackBar_TckBr.Value;
        }

        /// <summary>
        /// hides the form instead of closing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AnimationSpeedDialogForm_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}
