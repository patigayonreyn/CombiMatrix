namespace CombiMatrix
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tbMain = new TextBox();
            pbMain = new PictureBox();
            pbTag = new PictureBox();
            tbTag = new TextBox();
            pbOutPut = new PictureBox();
            tbSave = new TextBox();
            pbTagList = new PictureBox();
            tbTagList = new TextBox();
            btMerge = new Button();
            ((System.ComponentModel.ISupportInitialize)pbMain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbTag).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbOutPut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbTagList).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(149, 22);
            label1.TabIndex = 0;
            label1.Text = "Main's Directory:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 61);
            label2.Name = "label2";
            label2.Size = new Size(141, 22);
            label2.TabIndex = 1;
            label2.Text = "Tag's Directory:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 118);
            label3.Name = "label3";
            label3.Size = new Size(152, 22);
            label3.TabIndex = 2;
            label3.Text = "Output Directory:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(80, 172);
            label4.Name = "label4";
            label4.Size = new Size(81, 22);
            label4.TabIndex = 3;
            label4.Text = "Tag List:";
            // 
            // tbMain
            // 
            tbMain.Location = new Point(167, 6);
            tbMain.Name = "tbMain";
            tbMain.Size = new Size(652, 29);
            tbMain.TabIndex = 4;
            // 
            // pbMain
            // 
            pbMain.BackColor = SystemColors.ActiveCaptionText;
            pbMain.Cursor = Cursors.Hand;
            pbMain.Location = new Point(825, 6);
            pbMain.Name = "pbMain";
            pbMain.Size = new Size(29, 29);
            pbMain.TabIndex = 5;
            pbMain.TabStop = false;
            pbMain.Click += pbMain_Click;
            // 
            // pbTag
            // 
            pbTag.BackColor = SystemColors.ActiveCaptionText;
            pbTag.Cursor = Cursors.Hand;
            pbTag.Location = new Point(825, 58);
            pbTag.Name = "pbTag";
            pbTag.Size = new Size(29, 29);
            pbTag.TabIndex = 7;
            pbTag.TabStop = false;
            pbTag.Click += pbTag_Click;
            // 
            // tbTag
            // 
            tbTag.Location = new Point(167, 58);
            tbTag.Name = "tbTag";
            tbTag.Size = new Size(652, 29);
            tbTag.TabIndex = 6;
            // 
            // pbOutPut
            // 
            pbOutPut.BackColor = SystemColors.ActiveCaptionText;
            pbOutPut.Cursor = Cursors.Hand;
            pbOutPut.Location = new Point(825, 115);
            pbOutPut.Name = "pbOutPut";
            pbOutPut.Size = new Size(29, 29);
            pbOutPut.TabIndex = 9;
            pbOutPut.TabStop = false;
            pbOutPut.Click += pbOutPut_Click;
            // 
            // tbSave
            // 
            tbSave.Location = new Point(167, 115);
            tbSave.Name = "tbSave";
            tbSave.Size = new Size(652, 29);
            tbSave.TabIndex = 8;
            // 
            // pbTagList
            // 
            pbTagList.BackColor = SystemColors.ActiveCaptionText;
            pbTagList.Cursor = Cursors.Hand;
            pbTagList.Location = new Point(825, 169);
            pbTagList.Name = "pbTagList";
            pbTagList.Size = new Size(29, 29);
            pbTagList.TabIndex = 11;
            pbTagList.TabStop = false;
            pbTagList.Click += pbTagList_Click;
            // 
            // tbTagList
            // 
            tbTagList.Location = new Point(167, 169);
            tbTagList.Name = "tbTagList";
            tbTagList.Size = new Size(652, 29);
            tbTagList.TabIndex = 10;
            // 
            // btMerge
            // 
            btMerge.Dock = DockStyle.Bottom;
            btMerge.Location = new Point(0, 265);
            btMerge.Name = "btMerge";
            btMerge.Size = new Size(879, 29);
            btMerge.TabIndex = 12;
            btMerge.Text = "Lock and Load";
            btMerge.UseVisualStyleBackColor = true;
            btMerge.Click += btMerge_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(879, 294);
            Controls.Add(btMerge);
            Controls.Add(pbTagList);
            Controls.Add(tbTagList);
            Controls.Add(pbOutPut);
            Controls.Add(tbSave);
            Controls.Add(pbTag);
            Controls.Add(tbTag);
            Controls.Add(pbMain);
            Controls.Add(tbMain);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Arial", 14.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 4, 5, 4);
            Name = "Form1";
            Opacity = 0.95D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CombiMatrix";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbMain).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbTag).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbOutPut).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbTagList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox tbMain;
        private PictureBox pbMain;
        private PictureBox pbTag;
        private TextBox tbTag;
        private PictureBox pbOutPut;
        private TextBox tbSave;
        private PictureBox pbTagList;
        private TextBox tbTagList;
        private Button btMerge;
    }
}
