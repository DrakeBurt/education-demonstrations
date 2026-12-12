namespace Lab2_DrakeB
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UI_NewTable_Btn = new Button();
            UI_Friction_Lbl = new Label();
            groupBox1 = new GroupBox();
            UI_TotalHits_Radio = new RadioButton();
            UI_Hits_Radio = new RadioButton();
            UI_Radius_Radio = new RadioButton();
            UI_Display_DGV = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UI_Display_DGV).BeginInit();
            SuspendLayout();
            // 
            // UI_NewTable_Btn
            // 
            UI_NewTable_Btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UI_NewTable_Btn.Location = new Point(12, 12);
            UI_NewTable_Btn.Name = "UI_NewTable_Btn";
            UI_NewTable_Btn.Size = new Size(164, 34);
            UI_NewTable_Btn.TabIndex = 0;
            UI_NewTable_Btn.Text = "New Table [10]";
            UI_NewTable_Btn.UseVisualStyleBackColor = true;
            // 
            // UI_Friction_Lbl
            // 
            UI_Friction_Lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UI_Friction_Lbl.AutoSize = true;
            UI_Friction_Lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UI_Friction_Lbl.Location = new Point(240, 17);
            UI_Friction_Lbl.Name = "UI_Friction_Lbl";
            UI_Friction_Lbl.Size = new Size(76, 21);
            UI_Friction_Lbl.TabIndex = 1;
            UI_Friction_Lbl.Text = "Friction: ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(UI_TotalHits_Radio);
            groupBox1.Controls.Add(UI_Hits_Radio);
            groupBox1.Controls.Add(UI_Radius_Radio);
            groupBox1.Location = new Point(12, 52);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(353, 56);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sort Mode";
            // 
            // UI_TotalHits_Radio
            // 
            UI_TotalHits_Radio.AutoSize = true;
            UI_TotalHits_Radio.Location = new Point(265, 22);
            UI_TotalHits_Radio.Name = "UI_TotalHits_Radio";
            UI_TotalHits_Radio.Size = new Size(75, 19);
            UI_TotalHits_Radio.TabIndex = 2;
            UI_TotalHits_Radio.Text = "Total Hits";
            UI_TotalHits_Radio.UseVisualStyleBackColor = true;
            // 
            // UI_Hits_Radio
            // 
            UI_Hits_Radio.AutoSize = true;
            UI_Hits_Radio.Location = new Point(138, 22);
            UI_Hits_Radio.Name = "UI_Hits_Radio";
            UI_Hits_Radio.Size = new Size(46, 19);
            UI_Hits_Radio.TabIndex = 1;
            UI_Hits_Radio.Text = "Hits";
            UI_Hits_Radio.UseVisualStyleBackColor = true;
            // 
            // UI_Radius_Radio
            // 
            UI_Radius_Radio.AutoSize = true;
            UI_Radius_Radio.Checked = true;
            UI_Radius_Radio.Location = new Point(12, 22);
            UI_Radius_Radio.Name = "UI_Radius_Radio";
            UI_Radius_Radio.Size = new Size(60, 19);
            UI_Radius_Radio.TabIndex = 0;
            UI_Radius_Radio.TabStop = true;
            UI_Radius_Radio.Text = "Radius";
            UI_Radius_Radio.UseVisualStyleBackColor = true;
            // 
            // UI_Display_DGV
            // 
            UI_Display_DGV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UI_Display_DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            UI_Display_DGV.Location = new Point(12, 114);
            UI_Display_DGV.Name = "UI_Display_DGV";
            UI_Display_DGV.Size = new Size(353, 324);
            UI_Display_DGV.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(377, 450);
            Controls.Add(UI_Display_DGV);
            Controls.Add(groupBox1);
            Controls.Add(UI_Friction_Lbl);
            Controls.Add(UI_NewTable_Btn);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UI_Display_DGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button UI_NewTable_Btn;
        private Label UI_Friction_Lbl;
        private GroupBox groupBox1;
        private RadioButton UI_TotalHits_Radio;
        private RadioButton UI_Hits_Radio;
        private RadioButton UI_Radius_Radio;
        private DataGridView UI_Display_DGV;
    }
}
