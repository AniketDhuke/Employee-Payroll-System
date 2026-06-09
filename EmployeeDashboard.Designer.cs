namespace Payroll
{
    partial class EmployeeDashboard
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
            button1 = new Button();
            btnDownloadPayslip = new Button();
            lblWelcomeHeader = new Label();
            label3 = new Label();
            lblName = new Label();
            label5 = new Label();
            lblEmpId = new Label();
            label2 = new Label();
            lblDepartment = new Label();
            label6 = new Label();
            lblDesignation = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(143, 23);
            label1.Name = "label1";
            label1.Size = new Size(270, 25);
            label1.TabIndex = 0;
            label1.Text = "Welcome to the Employee Portal";
            // 
            // button1
            // 
            button1.Location = new Point(84, 98);
            button1.Name = "button1";
            button1.Size = new Size(191, 34);
            button1.TabIndex = 1;
            button1.Text = "View Attendance";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnDownloadPayslip
            // 
            btnDownloadPayslip.Location = new Point(334, 98);
            btnDownloadPayslip.Name = "btnDownloadPayslip";
            btnDownloadPayslip.Size = new Size(190, 34);
            btnDownloadPayslip.TabIndex = 2;
            btnDownloadPayslip.Text = "Download Payslip";
            btnDownloadPayslip.UseVisualStyleBackColor = true;
            btnDownloadPayslip.Click += btnDownloadPayslip_Click;
            // 
            // lblWelcomeHeader
            // 
            lblWelcomeHeader.AutoSize = true;
            lblWelcomeHeader.Location = new Point(12, 167);
            lblWelcomeHeader.Name = "lblWelcomeHeader";
            lblWelcomeHeader.Size = new Size(59, 25);
            lblWelcomeHeader.TabIndex = 3;
            lblWelcomeHeader.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(196, 167);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 4;
            label3.Text = "Name";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(287, 167);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 5;
            lblName.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(387, 167);
            label5.Name = "label5";
            label5.Size = new Size(113, 25);
            label5.TabIndex = 6;
            label5.Text = "Employee ID";
            // 
            // lblEmpId
            // 
            lblEmpId.AutoSize = true;
            lblEmpId.Location = new Point(506, 167);
            lblEmpId.Name = "lblEmpId";
            lblEmpId.Size = new Size(59, 25);
            lblEmpId.TabIndex = 7;
            lblEmpId.Text = "label6";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(590, 167);
            label2.Name = "label2";
            label2.Size = new Size(107, 25);
            label2.TabIndex = 8;
            label2.Text = "Department";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(703, 167);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(59, 25);
            lblDepartment.TabIndex = 9;
            lblDepartment.Text = "label4";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(208, 222);
            label6.Name = "label6";
            label6.Size = new Size(107, 25);
            label6.TabIndex = 10;
            label6.Text = "Designation";
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.Location = new Point(334, 222);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new Size(59, 25);
            lblDesignation.TabIndex = 11;
            lblDesignation.Text = "label7";
            // 
            // EmployeeDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDesignation);
            Controls.Add(label6);
            Controls.Add(lblDepartment);
            Controls.Add(label2);
            Controls.Add(lblEmpId);
            Controls.Add(label5);
            Controls.Add(lblName);
            Controls.Add(label3);
            Controls.Add(lblWelcomeHeader);
            Controls.Add(btnDownloadPayslip);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "EmployeeDashboard";
            Text = "EmployeeDashboard";
            Load += EmployeeDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button btnDownloadPayslip;
        private Label lblWelcomeHeader;
        private Label label3;
        private Label lblName;
        private Label label5;
        private Label lblEmpId;
        private Label label2;
        private Label lblDepartment;
        private Label label6;
        private Label lblDesignation;
    }
}