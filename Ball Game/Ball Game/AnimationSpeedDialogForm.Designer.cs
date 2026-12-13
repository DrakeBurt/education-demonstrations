namespace Lab3_DrakeB
{
    partial class AnimationSpeedDialogForm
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
            this.UI_TrackBar_TckBr = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.UI_TrackBar_TckBr)).BeginInit();
            this.SuspendLayout();
            // 
            // UI_TrackBar_TckBr
            // 
            this.UI_TrackBar_TckBr.Location = new System.Drawing.Point(12, 33);
            this.UI_TrackBar_TckBr.Maximum = 200;
            this.UI_TrackBar_TckBr.Minimum = 10;
            this.UI_TrackBar_TckBr.Name = "UI_TrackBar_TckBr";
            this.UI_TrackBar_TckBr.Size = new System.Drawing.Size(441, 45);
            this.UI_TrackBar_TckBr.TabIndex = 0;
            this.UI_TrackBar_TckBr.TickFrequency = 20;
            this.UI_TrackBar_TckBr.Value = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "10 ms";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(418, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "200 ms";
            // 
            // AnimationSpeedDialogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(465, 117);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.UI_TrackBar_TckBr);
            this.Name = "AnimationSpeedDialogForm";
            this.Text = "AnimationSpeedDialogForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnimationSpeedDialogForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.UI_TrackBar_TckBr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TrackBar UI_TrackBar_TckBr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}