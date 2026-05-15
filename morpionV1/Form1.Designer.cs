namespace morpionV1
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
            p1 = new Button();
            p2 = new Button();
            p3 = new Button();
            p4 = new Button();
            p5 = new Button();
            p6 = new Button();
            p7 = new Button();
            p8 = new Button();
            p9 = new Button();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            textBox1 = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // p1
            // 
            p1.Location = new Point(428, 121);
            p1.Name = "p1";
            p1.Size = new Size(112, 96);
            p1.TabIndex = 0;
            p1.UseVisualStyleBackColor = true;
            p1.Click += button1_Click;
            // 
            // p2
            // 
            p2.Location = new Point(546, 121);
            p2.Name = "p2";
            p2.Size = new Size(112, 96);
            p2.TabIndex = 1;
            p2.UseVisualStyleBackColor = true;
            // 
            // p3
            // 
            p3.Location = new Point(664, 121);
            p3.Name = "p3";
            p3.Size = new Size(112, 96);
            p3.TabIndex = 2;
            p3.UseVisualStyleBackColor = true;
            p3.Click += button3_Click;
            // 
            // p4
            // 
            p4.Location = new Point(428, 223);
            p4.Name = "p4";
            p4.Size = new Size(112, 96);
            p4.TabIndex = 5;
            p4.UseVisualStyleBackColor = true;
            // 
            // p5
            // 
            p5.Location = new Point(546, 223);
            p5.Name = "p5";
            p5.Size = new Size(112, 96);
            p5.TabIndex = 4;
            p5.UseVisualStyleBackColor = true;
            // 
            // p6
            // 
            p6.Location = new Point(664, 223);
            p6.Name = "p6";
            p6.Size = new Size(112, 96);
            p6.TabIndex = 3;
            p6.UseVisualStyleBackColor = true;
            // 
            // p7
            // 
            p7.Location = new Point(428, 325);
            p7.Name = "p7";
            p7.Size = new Size(112, 96);
            p7.TabIndex = 8;
            p7.UseVisualStyleBackColor = true;
            // 
            // p8
            // 
            p8.Location = new Point(546, 325);
            p8.Name = "p8";
            p8.Size = new Size(112, 96);
            p8.TabIndex = 7;
            p8.UseVisualStyleBackColor = true;
            // 
            // p9
            // 
            p9.Location = new Point(664, 325);
            p9.Name = "p9";
            p9.Size = new Size(112, 96);
            p9.TabIndex = 6;
            p9.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("MV Boli", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(524, 463);
            button1.Name = "button1";
            button1.Size = new Size(152, 96);
            button1.TabIndex = 9;
            button1.Text = "REJOUER";
            button1.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.tt;
            pictureBox1.Location = new Point(12, 108);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(356, 451);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.TUTU;
            pictureBox2.Location = new Point(836, 108);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(337, 451);
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("MV Boli", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(444, 36);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(322, 59);
            textBox1.TabIndex = 12;
            textBox1.Text = "MORPION";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MV Boli", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(836, 53);
            label1.Name = "label1";
            label1.Size = new Size(314, 23);
            label1.TabIndex = 13;
            label1.Text = "JOUEUR X A VOUS DE JOUER";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1173, 647);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(p7);
            Controls.Add(p8);
            Controls.Add(p9);
            Controls.Add(p4);
            Controls.Add(p5);
            Controls.Add(p6);
            Controls.Add(p3);
            Controls.Add(p2);
            Controls.Add(p1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button p1;
        private Button p2;
        private Button p3;
        private Button p4;
        private Button p5;
        private Button p6;
        private Button p7;
        private Button p8;
        private Button p9;
        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private TextBox textBox1;
        private Label label1;
    }
}
