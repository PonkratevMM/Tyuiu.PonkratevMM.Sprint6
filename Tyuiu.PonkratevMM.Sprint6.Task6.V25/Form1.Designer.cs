namespace Tyuiu.PonkratevMM.Sprint6.Task6.V25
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
            this.panelClient = new System.Windows.Forms.Panel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.groupBoxIn = new System.Windows.Forms.GroupBox();
            this.textBoxIn = new System.Windows.Forms.TextBox();
            this.groupBoxOut = new System.Windows.Forms.GroupBox();
            this.textBoxOut = new System.Windows.Forms.TextBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.openFileDialogTask6V25 = new System.Windows.Forms.OpenFileDialog();
            this.toolTipTask6V25 = new System.Windows.Forms.ToolTip(this.components);
            this.panelTop.SuspendLayout();
            this.panelClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.groupBoxIn.SuspendLayout();
            this.groupBoxOut.SuspendLayout();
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
            this.labelCondition.Size = new System.Drawing.Size(590, 20);
            this.labelCondition.TabIndex = 0;
            this.labelCondition.Text = "Загрузить файл, найти слова с буквой Е и вывести их в textBoxOut.";
            //
            // panelClient
            //
            this.panelClient.Controls.Add(this.splitContainer);
            this.panelClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelClient.Location = new System.Drawing.Point(0, 60);
            this.panelClient.Name = "panelClient";
            this.panelClient.Padding = new System.Windows.Forms.Padding(5);
            this.panelClient.Size = new System.Drawing.Size(900, 340);
            this.panelClient.TabIndex = 1;
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(5, 5);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.groupBoxIn);
            this.splitContainer.Panel1MinSize = 200;
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.groupBoxOut);
            this.splitContainer.Panel2MinSize = 200;
            this.splitContainer.Size = new System.Drawing.Size(890, 330);
            this.splitContainer.TabIndex = 0;
            //
            // groupBoxIn
            //
            this.groupBoxIn.Controls.Add(this.textBoxIn);
            this.groupBoxIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxIn.Location = new System.Drawing.Point(0, 0);
            this.groupBoxIn.Name = "groupBoxIn";
            this.groupBoxIn.Size = new System.Drawing.Size(440, 330);
            this.groupBoxIn.TabIndex = 0;
            this.groupBoxIn.TabStop = false;
            this.groupBoxIn.Text = "Входной файл (textBoxIn)";
            //
            // textBoxIn
            //
            this.textBoxIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxIn.Location = new System.Drawing.Point(3, 25);
            this.textBoxIn.Multiline = true;
            this.textBoxIn.Name = "textBoxIn";
            this.textBoxIn.ReadOnly = true;
            this.textBoxIn.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxIn.Size = new System.Drawing.Size(434, 302);
            this.textBoxIn.TabIndex = 0;
            //
            // groupBoxOut
            //
            this.groupBoxOut.Controls.Add(this.textBoxOut);
            this.groupBoxOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxOut.Location = new System.Drawing.Point(0, 0);
            this.groupBoxOut.Name = "groupBoxOut";
            this.groupBoxOut.Size = new System.Drawing.Size(440, 330);
            this.groupBoxOut.TabIndex = 0;
            this.groupBoxOut.TabStop = false;
            this.groupBoxOut.Text = "Результат (textBoxOut)";
            //
            // textBoxOut
            //
            this.textBoxOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxOut.Location = new System.Drawing.Point(3, 25);
            this.textBoxOut.Multiline = true;
            this.textBoxOut.Name = "textBoxOut";
            this.textBoxOut.ReadOnly = true;
            this.textBoxOut.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxOut.Size = new System.Drawing.Size(434, 302);
            this.textBoxOut.TabIndex = 0;
            //
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.buttonHelp);
            this.panelBottom.Controls.Add(this.buttonDone);
            this.panelBottom.Controls.Add(this.buttonOpenFile);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 400);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(8);
            this.panelBottom.Size = new System.Drawing.Size(900, 60);
            this.panelBottom.TabIndex = 2;
            //
            // buttonOpenFile
            //
            this.buttonOpenFile.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.buttonOpenFile.Location = new System.Drawing.Point(15, 12);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(140, 36);
            this.buttonOpenFile.TabIndex = 0;
            this.buttonOpenFile.Text = "Открыть файл";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);
            //
            // buttonDone
            //
            this.buttonDone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.buttonDone.Enabled = false;
            this.buttonDone.Location = new System.Drawing.Point(170, 12);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(140, 36);
            this.buttonDone.TabIndex = 1;
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);
            //
            // buttonHelp
            //
            this.buttonHelp.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.buttonHelp.Location = new System.Drawing.Point(770, 12);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(110, 36);
            this.buttonHelp.TabIndex = 2;
            this.buttonHelp.Text = "О программе";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
            //
            // openFileDialogTask6V25
            //
            this.openFileDialogTask6V25.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 460);
            this.Controls.Add(this.panelClient);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(700, 400);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Группа ИИПб-24-1 | Понкратев М. М. | Таск 6 | Вариант 25";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelClient.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.groupBoxIn.ResumeLayout(false);
            this.groupBoxIn.PerformLayout();
            this.groupBoxOut.ResumeLayout(false);
            this.groupBoxOut.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelCondition;
        private System.Windows.Forms.Panel panelClient;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.GroupBox groupBoxIn;
        private System.Windows.Forms.TextBox textBoxIn;
        private System.Windows.Forms.GroupBox groupBoxOut;
        private System.Windows.Forms.TextBox textBoxOut;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask6V25;
        private System.Windows.Forms.ToolTip toolTipTask6V25;
    }
}