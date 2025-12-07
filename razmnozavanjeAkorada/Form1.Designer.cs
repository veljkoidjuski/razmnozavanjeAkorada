namespace razmnozavanjeAkorada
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
        /// 
        private void InitializeComponent()
        {
            label1 = new Label();
            pictureBox1 = new PictureBox();
            progressBar1 = new ProgressBar();
            button2 = new Button();
            groupBox1 = new GroupBox();
            label4 = new Label();
            perGen = new NumericUpDown();
            label3 = new Label();
            nMut = new NumericUpDown();
            label2 = new Label();
            nGen = new NumericUpDown();
            groupBox2 = new GroupBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)perGen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nMut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nGen).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Dotum", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(172, 6);
            label1.Name = "label1";
            label1.Size = new Size(279, 21);
            label1.TabIndex = 0;
            label1.Text = "Размножавање акорада";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.BackgroundImage = Properties.Resources.viol;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Location = new Point(172, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(300, 300);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // progressBar1
            // 
            progressBar1.Enabled = false;
            progressBar1.Location = new Point(8, 284);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(158, 48);
            progressBar1.TabIndex = 3;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(8, 254);
            button2.Name = "button2";
            button2.Size = new Size(158, 23);
            button2.TabIndex = 4;
            button2.Text = "Започни";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(perGen);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(nMut);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(nGen);
            groupBox1.Location = new Point(8, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(158, 107);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Под. еволуције";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(94, 78);
            label4.Name = "label4";
            label4.Size = new Size(40, 12);
            label4.TabIndex = 5;
            label4.Text = "/ ген.";
            // 
            // perGen
            // 
            perGen.Location = new Point(6, 74);
            perGen.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            perGen.Name = "perGen";
            perGen.Size = new Size(74, 21);
            perGen.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(94, 52);
            label3.Name = "label3";
            label3.Size = new Size(46, 12);
            label3.TabIndex = 3;
            label3.Text = "мут. %";
            // 
            // nMut
            // 
            nMut.Location = new Point(6, 47);
            nMut.Name = "nMut";
            nMut.Size = new Size(74, 21);
            nMut.TabIndex = 2;
            nMut.ValueChanged += numericUpDown2_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(94, 25);
            label2.Name = "label2";
            label2.Size = new Size(54, 12);
            label2.TabIndex = 1;
            label2.Text = "бр. ген.";
            // 
            // nGen
            // 
            nGen.Location = new Point(6, 20);
            nGen.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nGen.Name = "nGen";
            nGen.Size = new Size(74, 21);
            nGen.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radioButton2);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Location = new Point(8, 139);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(158, 59);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Консонанција";
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(6, 37);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(101, 16);
            radioButton2.TabIndex = 1;
            radioButton2.Text = "дисонанција";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(6, 20);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(109, 16);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "консонанција";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 12F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(484, 342);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(button2);
            Controls.Add(progressBar1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Font = new Font("Dotum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)perGen).EndInit();
            ((System.ComponentModel.ISupportInitialize)nMut).EndInit();
            ((System.ComponentModel.ISupportInitialize)nGen).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private ProgressBar progressBar1;
        private Button button2;
        private GroupBox groupBox1;
        private Label label3;
        private NumericUpDown nMut;
        private Label label2;
        private NumericUpDown nGen;
        private Label label4;
        private NumericUpDown perGen;
        private GroupBox groupBox2;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
    }
}
