namespace Payroll
{
    partial class Form3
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
            label1 = new Label();
            panel1 = new Panel();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            listBox2 = new ListBox();
            dateTimePicker1 = new DateTimePicker();
            listBox1 = new ListBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            listBox3 = new ListBox();
            button3 = new Button();
            textBox2 = new TextBox();
            label5 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label6 = new Label();
            richTextBox1 = new RichTextBox();
            button4 = new Button();
            textBox3 = new TextBox();
            label7 = new Label();
            panel2 = new Panel();
            textBox4 = new TextBox();
            label8 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(515, 55);
            label1.Name = "label1";
            label1.Size = new Size(525, 40);
            label1.TabIndex = 0;
            label1.Text = "Employee Attendance System";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(listBox2);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(listBox1);
            panel1.Font = new Font("Microsoft Sans Serif", 11F);
            panel1.Location = new Point(276, 169);
            panel1.Name = "panel1";
            panel1.Size = new Size(466, 553);
            panel1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.ForeColor = Color.SteelBlue;
            textBox1.Location = new Point(24, 189);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(426, 32);
            textBox1.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.ForeColor = Color.SteelBlue;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(24, 119);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(426, 34);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // listBox2
            // 
            listBox2.ForeColor = Color.SteelBlue;
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 26;
            listBox2.Location = new Point(25, 427);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(425, 108);
            listBox2.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarTitleBackColor = SystemColors.ControlText;
            dateTimePicker1.CalendarTitleForeColor = Color.AliceBlue;
            dateTimePicker1.Location = new Point(24, 44);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(426, 32);
            dateTimePicker1.TabIndex = 1;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // listBox1
            // 
            listBox1.ForeColor = Color.SteelBlue;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 26;
            listBox1.Location = new Point(25, 265);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(425, 108);
            listBox1.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(48, 125);
            label2.Name = "label2";
            label2.Size = new Size(128, 29);
            label2.TabIndex = 0;
            label2.Text = "Employee:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(24, 47);
            label3.Name = "label3";
            label3.Size = new Size(156, 29);
            label3.TabIndex = 1;
            label3.Text = "Today's date:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 11F);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(114, 190);
            label4.Name = "label4";
            label4.Size = new Size(34, 26);
            label4.TabIndex = 2;
            label4.Text = "ID";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Microsoft Sans Serif", 12F);
            button1.ForeColor = Color.MidnightBlue;
            button1.Location = new Point(36, 249);
            button1.Name = "button1";
            button1.Size = new Size(140, 51);
            button1.TabIndex = 3;
            button1.Text = "Mark IN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Font = new Font("Microsoft Sans Serif", 12F);
            button2.ForeColor = Color.MidnightBlue;
            button2.Location = new Point(36, 412);
            button2.Name = "button2";
            button2.Size = new Size(140, 49);
            button2.TabIndex = 4;
            button2.Text = "Mark OUT";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // listBox3
            // 
            listBox3.BackColor = Color.LightSteelBlue;
            listBox3.Font = new Font("Microsoft Sans Serif", 11F);
            listBox3.ForeColor = Color.SteelBlue;
            listBox3.FormattingEnabled = true;
            listBox3.ItemHeight = 26;
            listBox3.Location = new Point(777, 172);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(477, 550);
            listBox3.TabIndex = 7;
            // 
            // button3
            // 
            button3.BackColor = Color.LightSteelBlue;
            button3.Font = new Font("Microsoft Sans Serif", 12F);
            button3.ForeColor = Color.MidnightBlue;
            button3.Location = new Point(105, 488);
            button3.Name = "button3";
            button3.Size = new Size(208, 47);
            button3.TabIndex = 8;
            button3.Text = "Calculate";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Microsoft Sans Serif", 11F);
            textBox2.Location = new Point(189, 48);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 32);
            textBox2.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(39, 58);
            label5.Name = "label5";
            label5.Size = new Size(79, 29);
            label5.TabIndex = 10;
            label5.Text = "Month";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Font = new Font("Microsoft Sans Serif", 11F);
            dateTimePicker2.Location = new Point(39, 119);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(300, 32);
            dateTimePicker2.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F);
            label6.ForeColor = Color.MidnightBlue;
            label6.Location = new Point(39, 180);
            label6.Name = "label6";
            label6.Size = new Size(81, 29);
            label6.TabIndex = 13;
            label6.Text = "Result\r\n";
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Microsoft Sans Serif", 11F);
            richTextBox1.ForeColor = Color.SteelBlue;
            richTextBox1.Location = new Point(39, 234);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(421, 232);
            richTextBox1.TabIndex = 15;
            richTextBox1.Text = "";
            // 
            // button4
            // 
            button4.BackColor = Color.AliceBlue;
            button4.FlatAppearance.BorderSize = 5;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Arial Rounded MT Bold", 13F);
            button4.ForeColor = Color.CornflowerBlue;
            button4.Location = new Point(13, 91);
            button4.Name = "button4";
            button4.Size = new Size(215, 45);
            button4.TabIndex = 36;
            button4.Text = "DASHBOARD";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Malgun Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(259, 774);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(529, 37);
            textBox3.TabIndex = 37;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.MidnightBlue;
            label7.Location = new Point(1321, 91);
            label7.Name = "label7";
            label7.Size = new Size(143, 32);
            label7.TabIndex = 38;
            label7.Text = "Calculator";
            // 
            // panel2
            // 
            panel2.Controls.Add(richTextBox1);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(dateTimePicker2);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(1333, 172);
            panel2.Name = "panel2";
            panel2.Size = new Size(482, 572);
            panel2.TabIndex = 39;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Malgun Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(1248, 789);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(376, 39);
            textBox4.TabIndex = 40;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.MidnightBlue;
            label8.Location = new Point(1087, 795);
            label8.Name = "label8";
            label8.Size = new Size(120, 29);
            label8.TabIndex = 16;
            label8.Text = "Half Days:";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveCaption;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(button4);
            panel3.Location = new Point(12, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(1900, 151);
            panel3.TabIndex = 41;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveCaption;
            panel4.Controls.Add(button2);
            panel4.Controls.Add(button1);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(12, 169);
            panel4.Name = "panel4";
            panel4.Size = new Size(228, 642);
            panel4.TabIndex = 42;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1924, 942);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(label8);
            Controls.Add(textBox4);
            Controls.Add(panel2);
            Controls.Add(textBox3);
            Controls.Add(listBox3);
            Controls.Add(panel1);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Label label4;
        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private ListBox listBox1;
        private ListBox listBox2;
        private ListBox listBox3;
        private Button button3;
        private TextBox textBox2;
        private Label label5;
        private DateTimePicker dateTimePicker2;
        private Label label6;
        private RichTextBox richTextBox1;
        private Button button4;
        private TextBox textBox3;
        private Label label7;
        private Panel panel2;
        private TextBox textBox4;
        private Label label8;
        private Panel panel3;
        private Panel panel4;
    }
}