namespace Payroll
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel2 = new Panel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel3 = new Panel();
            label2 = new Label();
            panel4 = new Panel();
            label3 = new Label();
            panel5 = new Panel();
            label4 = new Label();
            panel6 = new Panel();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1738, 121);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.infosys_logo_jpeg_removebg_preview;
            pictureBox1.Location = new Point(26, 38);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(131, 64);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(639, 38);
            label1.Name = "label1";
            label1.Size = new Size(181, 44);
            label1.TabIndex = 0;
            label1.Text = "Dashboard";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Location = new Point(12, 139);
            panel2.Name = "panel2";
            panel2.Size = new Size(280, 485);
            panel2.TabIndex = 2;
            // 
            // button3
            // 
            button3.BackColor = Color.RoyalBlue;
            button3.Font = new Font("Arial Rounded MT Bold", 11F);
            button3.ForeColor = Color.LightSteelBlue;
            button3.Location = new Point(26, 257);
            button3.Name = "button3";
            button3.Size = new Size(210, 60);
            button3.TabIndex = 4;
            button3.Text = "Salary Slip";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.RoyalBlue;
            button2.Font = new Font("Arial Rounded MT Bold", 11F);
            button2.ForeColor = Color.LightSteelBlue;
            button2.Location = new Point(26, 169);
            button2.Name = "button2";
            button2.Size = new Size(210, 57);
            button2.TabIndex = 4;
            button2.Text = "Add Attendance";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.RoyalBlue;
            button1.Font = new Font("Arial Rounded MT Bold", 11F);
            button1.ForeColor = Color.LightSteelBlue;
            button1.Location = new Point(26, 75);
            button1.Name = "button1";
            button1.Size = new Size(210, 59);
            button1.TabIndex = 3;
            button1.Text = "Add Employee";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightBlue;
            panel3.Controls.Add(label2);
            panel3.Font = new Font("Microsoft JhengHei", 12F, FontStyle.Bold);
            panel3.ForeColor = Color.RoyalBlue;
            panel3.Location = new Point(370, 168);
            panel3.Name = "panel3";
            panel3.Size = new Size(242, 150);
            panel3.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 58);
            label2.Name = "label2";
            label2.Size = new Size(204, 31);
            label2.TabIndex = 0;
            label2.Text = "Total Employees";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightBlue;
            panel4.Controls.Add(label3);
            panel4.Font = new Font("Microsoft JhengHei", 12F, FontStyle.Bold);
            panel4.ForeColor = Color.RoyalBlue;
            panel4.Location = new Point(754, 168);
            panel4.Name = "panel4";
            panel4.Size = new Size(242, 150);
            panel4.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 55);
            label3.Name = "label3";
            label3.Size = new Size(191, 31);
            label3.TabIndex = 0;
            label3.Text = "Total Payments\r\n";
            // 
            // panel5
            // 
            panel5.BackColor = Color.LightBlue;
            panel5.Controls.Add(label4);
            panel5.Font = new Font("Microsoft JhengHei", 12F, FontStyle.Bold);
            panel5.ForeColor = Color.RoyalBlue;
            panel5.Location = new Point(754, 396);
            panel5.Name = "panel5";
            panel5.Size = new Size(242, 150);
            panel5.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 58);
            label4.Name = "label4";
            label4.Size = new Size(149, 31);
            label4.TabIndex = 0;
            label4.Text = "Total Bonus";
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightBlue;
            panel6.Controls.Add(label5);
            panel6.Font = new Font("Microsoft JhengHei", 12F, FontStyle.Bold);
            panel6.ForeColor = Color.RoyalBlue;
            panel6.Location = new Point(370, 396);
            panel6.Name = "panel6";
            panel6.Size = new Size(242, 150);
            panel6.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 58);
            label5.Name = "label5";
            label5.Size = new Size(179, 31);
            label5.TabIndex = 0;
            label5.Text = "Total Holidays";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1762, 789);
            Controls.Add(panel5);
            Controls.Add(panel6);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form4";
            Text = "Form4";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Button button2;
        private Button button1;
        private Button button3;
        private Panel panel3;
        private Label label2;
        private Panel panel4;
        private Label label3;
        private Panel panel5;
        private Label label4;
        private Panel panel6;
        private Label label5;
        private PictureBox pictureBox1;
    }
}