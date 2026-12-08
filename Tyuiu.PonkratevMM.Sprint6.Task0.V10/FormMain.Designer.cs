namespace Tyuiu.PonkratevMM.Sprint6.Task0.V10
{
    partial class FormMain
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
            groupBoxData_PMM = new GroupBox();
            labelX_PMM = new Label();
            textBoxX_PMM = new TextBox();
            textBoxTask_PMM = new TextBox();
            pictureBoxFormula_PMM = new PictureBox();
            textBoxResult_PMM = new TextBox();
            labelResult_PMM = new Label();
            buttonDone_PMM = new Button();
            buttonHelp_PMM = new Button();
            groupBoxData_PMM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_PMM).BeginInit();
            SuspendLayout();
            // 
            // groupBoxData_PMM
            // 
            groupBoxData_PMM.Controls.Add(labelX_PMM);
            groupBoxData_PMM.Controls.Add(textBoxX_PMM);
            groupBoxData_PMM.Location = new Point(10, 10);
            groupBoxData_PMM.Margin = new Padding(2);
            groupBoxData_PMM.Name = "groupBoxData_PMM";
            groupBoxData_PMM.Padding = new Padding(2);
            groupBoxData_PMM.Size = new Size(310, 80);
            groupBoxData_PMM.TabIndex = 0;
            groupBoxData_PMM.TabStop = false;
            groupBoxData_PMM.Text = "Входные данные";
            // 
            // labelX_PMM
            // 
            labelX_PMM.AutoSize = true;
            labelX_PMM.Location = new Point(13, 34);
            labelX_PMM.Margin = new Padding(2, 0, 2, 0);
            labelX_PMM.Name = "labelX_PMM";
            labelX_PMM.Size = new Size(125, 20);
            labelX_PMM.TabIndex = 0;
            labelX_PMM.Text = "Переменная X =";
            labelX_PMM.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBoxX_PMM
            // 
            textBoxX_PMM.Location = new Point(142, 31);
            textBoxX_PMM.Margin = new Padding(2);
            textBoxX_PMM.Name = "textBoxX_PMM";
            textBoxX_PMM.Size = new Size(118, 27);
            textBoxX_PMM.TabIndex = 1;
            textBoxX_PMM.Text = "2";
            textBoxX_PMM.KeyPress += TextBoxX_KeyPress;
            // 
            // textBoxTask_PMM
            // 
            textBoxTask_PMM.BorderStyle = BorderStyle.None;
            textBoxTask_PMM.Location = new Point(10, 104);
            textBoxTask_PMM.Margin = new Padding(2);
            textBoxTask_PMM.Multiline = true;
            textBoxTask_PMM.Name = "textBoxTask_PMM";
            textBoxTask_PMM.ReadOnly = true;
            textBoxTask_PMM.Size = new Size(620, 32);
            textBoxTask_PMM.TabIndex = 2;
            textBoxTask_PMM.Text = "Дано выражение F(x) = 2.12x^3 + 1.05x^2 + 4.1x * 2, вычислить его значение при x = 2";
            // 
            // pictureBoxFormula_PMM
            // 
            pictureBoxFormula_PMM.Location = new Point(10, 141);
            pictureBoxFormula_PMM.Margin = new Padding(2);
            pictureBoxFormula_PMM.Name = "pictureBoxFormula_PMM";
            pictureBoxFormula_PMM.Size = new Size(406, 107);
            pictureBoxFormula_PMM.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_PMM.TabIndex = 3;
            pictureBoxFormula_PMM.TabStop = false;
            // 
            // textBoxResult_PMM
            // 
            textBoxResult_PMM.Location = new Point(10, 274);
            textBoxResult_PMM.Margin = new Padding(2);
            textBoxResult_PMM.Name = "textBoxResult_PMM";
            textBoxResult_PMM.ReadOnly = true;
            textBoxResult_PMM.Size = new Size(407, 27);
            textBoxResult_PMM.TabIndex = 5;
            // 
            // labelResult_PMM
            // 
            labelResult_PMM.AutoSize = true;
            labelResult_PMM.Location = new Point(10, 250);
            labelResult_PMM.Margin = new Padding(2, 0, 2, 0);
            labelResult_PMM.Name = "labelResult_PMM";
            labelResult_PMM.Size = new Size(78, 20);
            labelResult_PMM.TabIndex = 4;
            labelResult_PMM.Text = "Результат:";
            // 
            // buttonDone_PMM
            // 
            buttonDone_PMM.Location = new Point(10, 320);
            buttonDone_PMM.Margin = new Padding(2);
            buttonDone_PMM.Name = "buttonDone_PMM";
            buttonDone_PMM.Size = new Size(120, 29);
            buttonDone_PMM.TabIndex = 6;
            buttonDone_PMM.Text = "Выполнить";
            buttonDone_PMM.UseVisualStyleBackColor = true;
            buttonDone_PMM.Click += buttonDone_PMM_Click;
            // 
            // buttonHelp_PMM
            // 
            buttonHelp_PMM.FlatStyle = FlatStyle.Flat;
            buttonHelp_PMM.Location = new Point(600, 320);
            buttonHelp_PMM.Margin = new Padding(2);
            buttonHelp_PMM.Name = "buttonHelp_PMM";
            buttonHelp_PMM.Size = new Size(30, 29);
            buttonHelp_PMM.TabIndex = 7;
            buttonHelp_PMM.Text = "?";
            buttonHelp_PMM.UseVisualStyleBackColor = true;
            buttonHelp_PMM.Click += buttonHelp_PMM_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 358);
            Controls.Add(buttonHelp_PMM);
            Controls.Add(buttonDone_PMM);
            Controls.Add(textBoxResult_PMM);
            Controls.Add(labelResult_PMM);
            Controls.Add(pictureBoxFormula_PMM);
            Controls.Add(textBoxTask_PMM);
            Controls.Add(groupBoxData_PMM);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Понкратев М. М. | ИИПб-24-1";
            groupBoxData_PMM.ResumeLayout(false);
            groupBoxData_PMM.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_PMM).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxData_PMM;
        private System.Windows.Forms.Label labelX_PMM;
        private System.Windows.Forms.TextBox textBoxX_PMM;
        private System.Windows.Forms.TextBox textBoxTask_PMM;
        private System.Windows.Forms.PictureBox pictureBoxFormula_PMM;
        private System.Windows.Forms.Label labelResult_PMM;
        private System.Windows.Forms.TextBox textBoxResult_PMM;
        private System.Windows.Forms.Button buttonDone_PMM;
        private System.Windows.Forms.Button buttonHelp_PMM;
    }
}