namespace Tyuiu.PonkratevMM.Sprint6.Task7.V14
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
            this.components = new System.ComponentModel.Container();
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelCondition = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.groupBoxIn = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupBoxOut = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut = new System.Windows.Forms.DataGridView();
            this.panelSplit = new System.Windows.Forms.Panel();
            this.splitter = new System.Windows.Forms.Splitter();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.openFileDialogTask7V14 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialogTask7V14 = new System.Windows.Forms.SaveFileDialog();
            this.toolTipButton = new System.Windows.Forms.ToolTip(this.components);
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupBoxIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupBoxOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut)).BeginInit();
            this.panelSplit.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTop
            //
            this.panelTop.Controls.Add(this.labelCondition);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(5);
            this.panelTop.Size = new System.Drawing.Size(900, 60);
            this.panelTop.TabIndex = 0;
            //
            // labelCondition
            //
            this.labelCondition.AutoSize = true;
            this.labelCondition.Location = new System.Drawing.Point(8, 15);
            this.labelCondition.Name = "labelCondition";
            this.labelCondition.Size = new System.Drawing.Size(640, 20);
            this.labelCondition.TabIndex = 0;
            this.labelCondition.Text = "Cчитать матрицу из файла, во второй строке четные элементы заменить на 44.";
            //
            // panelLeft
            //
            this.panelLeft.Controls.Add(this.groupBoxIn);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(5);
            this.panelLeft.Size = new System.Drawing.Size(440, 300);
            this.panelLeft.TabIndex = 1;
            //
            // groupBoxIn
            //
            this.groupBoxIn.Controls.Add(this.dataGridViewIn);
            this.groupBoxIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxIn.Location = new System.Drawing.Point(5, 5);
            this.groupBoxIn.Name = "groupBoxIn";
            this.groupBoxIn.Size = new System.Drawing.Size(430, 290);
            this.groupBoxIn.TabIndex = 0;
            this.groupBoxIn.TabStop = false;
            this.groupBoxIn.Text = "Входные данные (dataGridViewIn)";
            //
            // dataGridViewIn
            //
            this.dataGridViewIn.AllowUserToAddRows = false;
            this.dataGridViewIn.AllowUserToDeleteRows = false;
            this.dataGridViewIn.ColumnHeadersVisible = false;
            this.dataGridViewIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewIn.Location = new System.Drawing.Point(3, 25);
            this.dataGridViewIn.Name = "dataGridViewIn";
            this.dataGridViewIn.ReadOnly = true;
            this.dataGridViewIn.RowHeadersVisible = false;
            this.dataGridViewIn.Size = new System.Drawing.Size(424, 262);
            this.dataGridViewIn.TabIndex = 0;
            //
            // panelRight
            //
            this.panelRight.Controls.Add(this.groupBoxOut);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(446, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(5);
            this.panelRight.Size = new System.Drawing.Size(454, 300);
            this.panelRight.TabIndex = 2;
            //
            // groupBoxOut
            //
            this.groupBoxOut.Controls.Add(this.dataGridViewOut);
            this.groupBoxOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxOut.Location = new System.Drawing.Point(5, 5);
            this.groupBoxOut.Name = "groupBoxOut";
            this.groupBoxOut.Size = new System.Drawing.Size(444, 290);
            this.groupBoxOut.TabIndex = 0;
            this.groupBoxOut.TabStop = false;
            this.groupBoxOut.Text = "Результат (dataGridViewOut)";
            //
            // dataGridViewOut
            //
            this.dataGridViewOut.AllowUserToAddRows = false;
            this.dataGridViewOut.AllowUserToDeleteRows = false;
            this.dataGridViewOut.ColumnHeadersVisible = false;
            this.dataGridViewOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOut.Location = new System.Drawing.Point(3, 25);
            this.dataGridViewOut.Name = "dataGridViewOut";
            this.dataGridViewOut.ReadOnly = true;
            this.dataGridViewOut.RowHeadersVisible = false;
            this.dataGridViewOut.Size = new System.Drawing.Size(438, 262);
            this.dataGridViewOut.TabIndex = 0;
            //
            // panelSplit
            //
            this.panelSplit.Controls.Add(this.splitter);
            this.panelSplit.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSplit.Location = new System.Drawing.Point(440, 60);
            this.panelSplit.Name = "panelSplit";
            this.panelSplit.Size = new System.Drawing.Size(6, 300);
            this.panelSplit.TabIndex = 3;
            //
            // splitter
            //
            this.splitter.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitter.Location = new System.Drawing.Point(0, 0);
            this.splitter.Name = "splitter";
            this.splitter.Size = new System.Drawing.Size(6, 300);
            this.splitter.TabIndex = 0;
            this.splitter.TabStop = false;
            //
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.buttonHelp);
            this.panelBottom.Controls.Add(this.buttonSave);
            this.panelBottom.Controls.Add(this.buttonDone);
            this.panelBottom.Controls.Add(this.buttonOpenFile);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 360);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(8);
            this.panelBottom.Size = new System.Drawing.Size(900, 60);
            this.panelBottom.TabIndex = 4;
            //
            // buttonOpenFile
            //
            this.buttonOpenFile.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.buttonOpenFile.Location = new System.Drawing.Point(15, 12);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(150, 36);
            this.buttonOpenFile.TabIndex = 0;
            this.buttonOpenFile.Text = "Открыть файл";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);
            this.buttonOpenFile.MouseEnter += new System.EventHandler(this.buttonOpenFile_MouseEnter);
            //
            // buttonDone
            //
            this.buttonDone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.buttonDone.Enabled = false;
            this.buttonDone.Location = new System.Drawing.Point(180, 12);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(150, 36);
            this.buttonDone.TabIndex = 1;
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);
            this.buttonDone.MouseEnter += new System.EventHandler(this.buttonDone_MouseEnter);
            //
            // buttonSave
            //
            this.buttonSave.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.buttonSave.Enabled = false;
            this.buttonSave.Location = new System.Drawing.Point(345, 12);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(150, 36);
            this.buttonSave.TabIndex = 2;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            this.buttonSave.MouseEnter += new System.EventHandler(this.buttonSave_MouseEnter);
            //
            // buttonHelp
            //
            this.buttonHelp.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.buttonHelp.Location = new System.Drawing.Point(770, 12);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(110, 36);
            this.buttonHelp.TabIndex = 3;
            this.buttonHelp.Text = "О программе";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
            //
            // openFileDialogTask7V14
            //
            this.openFileDialogTask7V14.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            //
            // saveFileDialogTask7V14
            //
            this.saveFileDialogTask7V14.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            this.saveFileDialogTask7V14.FileName = "OutPutFileTask7.csv";
            this.saveFileDialogTask7V14.DefaultExt = "csv";
            //
            // toolTipButton
            //
            this.toolTipButton.IsBalloon = true;
            this.toolTipButton.ToolTipTitle = "Подсказка";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 420);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelSplit);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 400);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Группа ИИПб-24-1 | Понкратев М. М. | Таск 7 | Вариант 14";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.groupBoxIn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.groupBoxOut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut)).EndInit();
            this.panelSplit.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelCondition;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox groupBoxIn;
        private System.Windows.Forms.DataGridView dataGridViewIn;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupBoxOut;
        private System.Windows.Forms.DataGridView dataGridViewOut;
        private System.Windows.Forms.Panel panelSplit;
        private System.Windows.Forms.Splitter splitter;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask7V14;
        private System.Windows.Forms.SaveFileDialog saveFileDialogTask7V14;
        private System.Windows.Forms.ToolTip toolTipButton;
    }
}