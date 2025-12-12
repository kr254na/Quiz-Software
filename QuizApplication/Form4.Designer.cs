namespace QuizApplication
{
    partial class Form4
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
            label3 = new Label();
            groupBox1 = new GroupBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(545, 37);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(243, 43);
            label3.TabIndex = 5;
            label3.Text = "Quiz Report";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(376, 83);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(625, 417);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Impact", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(99, 363);
            label12.Name = "label12";
            label12.Size = new Size(343, 25);
            label12.TabIndex = 16;
            label12.Text = "Congratulations! You passed the Quiz";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(411, 314);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 15;
            label11.Text = "label11";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(411, 255);
            label10.Name = "label10";
            label10.Size = new Size(58, 20);
            label10.TabIndex = 14;
            label10.Text = "label10";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(411, 196);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 13;
            label9.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(411, 136);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 12;
            label8.Text = "label8";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(411, 75);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 7;
            label7.Text = "label7";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(69, 306);
            label6.Name = "label6";
            label6.Size = new Size(117, 28);
            label6.TabIndex = 11;
            label6.Text = "Percentage";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(69, 247);
            label5.Name = "label5";
            label5.Size = new Size(161, 28);
            label5.TabIndex = 10;
            label5.Text = "Wrong Answers";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(69, 128);
            label4.Name = "label4";
            label4.Size = new Size(297, 28);
            label4.TabIndex = 9;
            label4.Text = "No. of unattempted questions";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(69, 188);
            label2.Name = "label2";
            label2.Size = new Size(166, 28);
            label2.TabIndex = 8;
            label2.Text = "Correct Answers";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(69, 67);
            label1.Name = "label1";
            label1.Size = new Size(273, 28);
            label1.TabIndex = 7;
            label1.Text = "No. of attempted questions";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1355, 529);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Name = "Form4";
            Text = "Result";
            Load += Form4_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private GroupBox groupBox1;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label12;
    }
}