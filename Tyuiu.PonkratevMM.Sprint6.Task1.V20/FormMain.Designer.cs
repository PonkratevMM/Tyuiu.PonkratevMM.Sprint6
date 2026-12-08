namespace Tyuiu.PonkratevMM.Sprint6.Task1.V20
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
            labelStart_PMM = new Label();
            textBoxStartStep_PMM = new TextBox();
            labelStop_PMM = new Label();
            textBoxStopStep_PMM = new TextBox();
            textBoxTask_PMM = new TextBox();
            groupBoxResult_PMM = new GroupBox();
            textBoxResult_PMM = new TextBox();
            buttonDone_PMM = new Button();
            buttonHelp_PMM = new Button();
            groupBoxData_PMM.SuspendLayout();
            groupBoxResult_PMM.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxData_PMM
            // 
            groupBoxData_PMM.Controls.Add(labelStart_PMM);
            groupBoxData_PMM.Controls.Add(textBoxStartStep_PMM);
            groupBoxData_PMM.Controls.Add(labelStop_PMM);
            groupBoxData_PMM.Controls.Add(textBoxStopStep_PMM);
            groupBoxData_PMM.Location = new Point(10, 10);
            groupBoxData_PMM.Margin = new Padding(2, 2, 2, 2);
            groupBoxData_PMM.Name = "groupBoxData_PMM";
            groupBoxData_PMM.Padding = new Padding(2, 2, 2, 2);
            groupBoxData_PMM.Size = new Size(620, 72);
            groupBoxData_PMM.TabIndex = 0;
            groupBoxData_PMM.TabStop = false;
            groupBoxData_PMM.Text = "Входные данные";
            // 
            // labelStart_PMM
            // 
            labelStart_PMM.AutoSize = true;
            labelStart_PMM.Location = new Point(13, 36);
            labelStart_PMM.Margin = new Padding(2, 0, 2, 0);
            labelStart_PMM.Name = "labelStart_PMM";
            labelStart_PMM.Size = new Size(88, 20);
            labelStart_PMM.TabIndex = 0;
            labelStart_PMM.Text = "Старт шага:";
            // 
            // textBoxStartStep_PMM
            // 
            textBoxStartStep_PMM.Location = new Point(105, 34);
            textBoxStartStep_PMM.Margin = new Padding(2, 2, 2, 2);
            textBoxStartStep_PMM.Name = "textBoxStartStep_PMM";
            textBoxStartStep_PMM.Size = new Size(113, 27);
            textBoxStartStep_PMM.TabIndex = 1;
            textBoxStartStep_PMM.Text = "-5";
            textBoxStartStep_PMM.KeyPress += TextBoxInt_KeyPress;
            // 
            // labelStop_PMM
            // 
            labelStop_PMM.AutoSize = true;
            labelStop_PMM.Location = new Point(240, 36);
            labelStop_PMM.Margin = new Padding(2, 0, 2, 0);
            labelStop_PMM.Name = "labelStop_PMM";
            labelStop_PMM.Size = new Size(83, 20);
            labelStop_PMM.TabIndex = 2;
            labelStop_PMM.Text = "Стоп шага:";
            // 
            // textBoxStopStep_PMM
            // 
            textBoxStopStep_PMM.Location = new Point(327, 34);
            textBoxStopStep_PMM.Margin = new Padding(2, 2, 2, 2);
            textBoxStopStep_PMM.Name = "textBoxStopStep_PMM";
            textBoxStopStep_PMM.Size = new Size(113, 27);
            textBoxStopStep_PMM.TabIndex = 3;
            textBoxStopStep_PMM.Text = "5";
            textBoxStopStep_PMM.KeyPress += TextBoxInt_KeyPress;
            // 
            // textBoxTask_PMM
            // 
            textBoxTask_PMM.BorderStyle = BorderStyle.None;
            textBoxTask_PMM.Location = new Point(10, 87);
            textBoxTask_PMM.Margin = new Padding(2, 2, 2, 2);
            textBoxTask_PMM.Multiline = true;
            textBoxTask_PMM.Name = "textBoxTask_PMM";
            textBoxTask_PMM.ReadOnly = true;
            textBoxTask_PMM.Size = new Size(620, 44);
            textBoxTask_PMM.TabIndex = 1;
            textBoxTask_PMM.Text = "F(x) = (2x-3)/(cos(x)-2x) + 5x - sin(x)  |  табулирование на [-5;5] шаг 1, при делении на ноль вернуть 0, округлить до 2 знаков";
            // 
            // groupBoxResult_PMM
            // 
            groupBoxResult_PMM.Controls.Add(textBoxResult_PMM);
            groupBoxResult_PMM.Location = new Point(10, 136);
            groupBoxResult_PMM.Margin = new Padding(2, 2, 2, 2);
            groupBoxResult_PMM.Name = "groupBoxResult_PMM";
            groupBoxResult_PMM.Padding = new Padding(2, 2, 2, 2);
            groupBoxResult_PMM.Size = new Size(448, 176);
            groupBoxResult_PMM.TabIndex = 2;
            groupBoxResult_PMM.TabStop = false;
            groupBoxResult_PMM.Text = "Результат";
            // 
            // textBoxResult_PMM
            // 
            textBoxResult_PMM.Dock = DockStyle.Fill;
            textBoxResult_PMM.Font = new Font("Consolas", 10F);
            textBoxResult_PMM.Location = new Point(2, 22);
            textBoxResult_PMM.Margin = new Padding(2, 2, 2, 2);
            textBoxResult_PMM.Multiline = true;
            textBoxResult_PMM.Name = "textBoxResult_PMM";
            textBoxResult_PMM.ReadOnly = true;
            textBoxResult_PMM.ScrollBars = ScrollBars.Vertical;
            textBoxResult_PMM.Size = new Size(444, 152);
            textBoxResult_PMM.TabIndex = 0;
            // 
            // buttonDone_PMM
            // 
            buttonDone_PMM.BackColor = Color.LightGreen;
            buttonDone_PMM.Location = new Point(10, 317);
            buttonDone_PMM.Margin = new Padding(2, 2, 2, 2);
            buttonDone_PMM.Name = "buttonDone_PMM";
            buttonDone_PMM.Size = new Size(120, 29);
            buttonDone_PMM.TabIndex = 3;
            buttonDone_PMM.Text = "Выполнить";
            buttonDone_PMM.UseVisualStyleBackColor = false;
            buttonDone_PMM.Click += buttonDone_PMM_Click;
            // 
            // buttonHelp_PMM
            // 
            buttonHelp_PMM.BackColor = Color.LightSkyBlue;
            buttonHelp_PMM.FlatStyle = FlatStyle.Flat;
            buttonHelp_PMM.Location = new Point(600, 317);
            buttonHelp_PMM.Margin = new Padding(2, 2, 2, 2);
            buttonHelp_PMM.Name = "buttonHelp_PMM";
            buttonHelp_PMM.Size = new Size(30, 29);
            buttonHelp_PMM.TabIndex = 4;
            buttonHelp_PMM.Text = "?";
            buttonHelp_PMM.UseVisualStyleBackColor = false;
            buttonHelp_PMM.Click += buttonHelp_PMM_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 358);
            Controls.Add(buttonHelp_PMM);
            Controls.Add(buttonDone_PMM);
            Controls.Add(groupBoxResult_PMM);
            Controls.Add(textBoxTask_PMM);
            Controls.Add(groupBoxData_PMM);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Понкратев М. М. | ИИПб-24-1";
            groupBoxData_PMM.ResumeLayout(false);
            groupBoxData_PMM.PerformLayout();
            groupBoxResult_PMM.ResumeLayout(false);
            groupBoxResult_PMM.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxData_PMM;
        private System.Windows.Forms.Label labelStart_PMM;
        private System.Windows.Forms.TextBox textBoxStartStep_PMM;
        private System.Windows.Forms.Label labelStop_PMM;
        private System.Windows.Forms.TextBox textBoxStopStep_PMM;
        private System.Windows.Forms.TextBox textBoxTask_PMM;
        private System.Windows.Forms.GroupBox groupBoxResult_PMM;
        private System.Windows.Forms.TextBox textBoxResult_PMM;
        private System.Windows.Forms.Button buttonDone_PMM;
        private System.Windows.Forms.Button buttonHelp_PMM;
    }
}