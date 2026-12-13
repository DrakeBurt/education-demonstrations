namespace Lab3_DrakeB
{
    partial class ScoreDialogForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.UI_ScoreVal_Lbl = new System.Windows.Forms.Label();
            this.UI_CurrentHighScore_Lbl = new System.Windows.Forms.Label();
            this.UI_ScoreTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 35);
            this.label1.TabIndex = 0;
            this.label1.Text = "Score:";
            // 
            // UI_ScoreVal_Lbl
            // 
            this.UI_ScoreVal_Lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UI_ScoreVal_Lbl.Location = new System.Drawing.Point(211, 55);
            this.UI_ScoreVal_Lbl.Name = "UI_ScoreVal_Lbl";
            this.UI_ScoreVal_Lbl.Size = new System.Drawing.Size(100, 35);
            this.UI_ScoreVal_Lbl.TabIndex = 1;
            this.UI_ScoreVal_Lbl.Text = "0000";
            // 
            // UI_CurrentHighScore_Lbl
            // 
            this.UI_CurrentHighScore_Lbl.AutoSize = true;
            this.UI_CurrentHighScore_Lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UI_CurrentHighScore_Lbl.Location = new System.Drawing.Point(35, 9);
            this.UI_CurrentHighScore_Lbl.Name = "UI_CurrentHighScore_Lbl";
            this.UI_CurrentHighScore_Lbl.Size = new System.Drawing.Size(0, 16);
            this.UI_CurrentHighScore_Lbl.TabIndex = 2;
            // 
            // UI_ScoreTimer
            // 
            this.UI_ScoreTimer.Enabled = true;
            this.UI_ScoreTimer.Interval = 500;
            this.UI_ScoreTimer.Tick += new System.EventHandler(this.UI_ScoreTimer_Tick);
            // 
            // ScoreDialogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 150);
            this.Controls.Add(this.UI_CurrentHighScore_Lbl);
            this.Controls.Add(this.UI_ScoreVal_Lbl);
            this.Controls.Add(this.label1);
            this.Name = "ScoreDialogForm";
            this.Text = "ScoreDialogForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ScoreDialogForm_FormClosing);
            this.Load += new System.EventHandler(this.ScoreDialogForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label UI_ScoreVal_Lbl;
        private System.Windows.Forms.Label UI_CurrentHighScore_Lbl;
        private System.Windows.Forms.Timer UI_ScoreTimer;
    }
}