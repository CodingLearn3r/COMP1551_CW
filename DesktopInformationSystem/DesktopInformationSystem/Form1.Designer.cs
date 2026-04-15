namespace DesktopInformationSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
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
            txtName = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            cmbRole = new ComboBox();
            btnAdd = new Button();
            btnLoad = new Button();
            grid = new DataGridView();
            btnFilter = new Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            lblName = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblRole = new Label();
            button1 = new Button();
            txtSalaryTeacher = new TextBox();
            lblSalaryTeacher = new Label();
            label2 = new Label();
            gbTeacher = new GroupBox();
            txtS2Teacher = new TextBox();
            txtS1Teacher = new TextBox();
            lblSubject2Teacher = new Label();
            lblSubject1Teacher = new Label();
            gbAdmin = new GroupBox();
            txtWorkHours = new TextBox();
            txtWorkType = new TextBox();
            lblWorkHours = new Label();
            lblWorkType = new Label();
            lblSalaryAdmin = new Label();
            txtSalaryAdmin = new TextBox();
            gbStudent = new GroupBox();
            txtS3Student = new TextBox();
            lblS1Student = new Label();
            lblS2Student = new Label();
            txtS2Student = new TextBox();
            lblS3Student = new Label();
            txtS1Student = new TextBox();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            gbTeacher.SuspendLayout();
            gbAdmin.SuspendLayout();
            gbStudent.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(86, 108);
            txtName.Name = "txtName";
            txtName.Size = new Size(105, 27);
            txtName.TabIndex = 0;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(86, 162);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(105, 27);
            txtPhone.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(86, 221);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(105, 27);
            txtEmail.TabIndex = 2;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Teacher", "Admin", "Student" });
            cmbRole.Location = new Point(86, 53);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(105, 28);
            cmbRole.TabIndex = 3;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(711, 7);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(77, 39);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(711, 52);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(77, 38);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // grid
            // 
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Location = new Point(86, 254);
            grid.Name = "grid";
            grid.RowHeadersWidth = 51;
            grid.Size = new Size(597, 188);
            grid.TabIndex = 6;
            grid.CellClick += grid_CellClick;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(711, 98);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(77, 48);
            btnFilter.TabIndex = 7;
            btnFilter.Text = "Load by Role";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // lblName
            // 
            lblName.AllowDrop = true;
            lblName.AutoSize = true;
            lblName.Location = new Point(3, 110);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 8;
            lblName.Text = "Name:";
            // 
            // lblPhone
            // 
            lblPhone.AllowDrop = true;
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(3, 165);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(53, 20);
            lblPhone.TabIndex = 9;
            lblPhone.Text = "Phone:";
            // 
            // lblEmail
            // 
            lblEmail.AllowDrop = true;
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(2, 221);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email";
            // 
            // lblRole
            // 
            lblRole.AllowDrop = true;
            lblRole.AutoSize = true;
            lblRole.Location = new Point(3, 56);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(42, 20);
            lblRole.TabIndex = 11;
            lblRole.Text = "Role:";
            // 
            // button1
            // 
            button1.Location = new Point(711, 155);
            button1.Name = "button1";
            button1.Size = new Size(77, 40);
            button1.TabIndex = 12;
            button1.Text = "Update";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnUpdate_Click;
            // 
            // txtSalaryTeacher
            // 
            txtSalaryTeacher.Location = new Point(64, 36);
            txtSalaryTeacher.Name = "txtSalaryTeacher";
            txtSalaryTeacher.Size = new Size(84, 27);
            txtSalaryTeacher.TabIndex = 13;
            // 
            // lblSalaryTeacher
            // 
            lblSalaryTeacher.AllowDrop = true;
            lblSalaryTeacher.AutoSize = true;
            lblSalaryTeacher.Location = new Point(6, 39);
            lblSalaryTeacher.Name = "lblSalaryTeacher";
            lblSalaryTeacher.Size = new Size(52, 20);
            lblSalaryTeacher.TabIndex = 14;
            lblSalaryTeacher.Text = "Salary:";
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.Location = new Point(3, 26);
            label2.Name = "label2";
            label2.Size = new Size(175, 20);
            label2.TabIndex = 15;
            label2.Text = "Select Role for more info";
            // 
            // gbTeacher
            // 
            gbTeacher.Controls.Add(txtS2Teacher);
            gbTeacher.Controls.Add(txtS1Teacher);
            gbTeacher.Controls.Add(lblSubject2Teacher);
            gbTeacher.Controls.Add(lblSubject1Teacher);
            gbTeacher.Controls.Add(lblSalaryTeacher);
            gbTeacher.Controls.Add(txtSalaryTeacher);
            gbTeacher.Location = new Point(197, 7);
            gbTeacher.Name = "gbTeacher";
            gbTeacher.Size = new Size(160, 159);
            gbTeacher.TabIndex = 16;
            gbTeacher.TabStop = false;
            gbTeacher.Text = "Teacher";
            gbTeacher.Visible = false;
            // 
            // txtS2Teacher
            // 
            txtS2Teacher.Location = new Point(66, 119);
            txtS2Teacher.Name = "txtS2Teacher";
            txtS2Teacher.Size = new Size(82, 27);
            txtS2Teacher.TabIndex = 18;
            // 
            // txtS1Teacher
            // 
            txtS1Teacher.Location = new Point(64, 77);
            txtS1Teacher.Name = "txtS1Teacher";
            txtS1Teacher.Size = new Size(82, 27);
            txtS1Teacher.TabIndex = 17;
            // 
            // lblSubject2Teacher
            // 
            lblSubject2Teacher.AllowDrop = true;
            lblSubject2Teacher.AutoSize = true;
            lblSubject2Teacher.Location = new Point(0, 122);
            lblSubject2Teacher.Name = "lblSubject2Teacher";
            lblSubject2Teacher.Size = new Size(73, 20);
            lblSubject2Teacher.TabIndex = 16;
            lblSubject2Teacher.Text = "Subject 2:";
            // 
            // lblSubject1Teacher
            // 
            lblSubject1Teacher.AllowDrop = true;
            lblSubject1Teacher.AutoSize = true;
            lblSubject1Teacher.Location = new Point(0, 80);
            lblSubject1Teacher.Name = "lblSubject1Teacher";
            lblSubject1Teacher.Size = new Size(73, 20);
            lblSubject1Teacher.TabIndex = 15;
            lblSubject1Teacher.Text = "Subject 1:";
            // 
            // gbAdmin
            // 
            gbAdmin.Controls.Add(txtWorkHours);
            gbAdmin.Controls.Add(txtWorkType);
            gbAdmin.Controls.Add(lblWorkHours);
            gbAdmin.Controls.Add(lblWorkType);
            gbAdmin.Controls.Add(lblSalaryAdmin);
            gbAdmin.Controls.Add(txtSalaryAdmin);
            gbAdmin.Location = new Point(541, 7);
            gbAdmin.Name = "gbAdmin";
            gbAdmin.Size = new Size(183, 159);
            gbAdmin.TabIndex = 19;
            gbAdmin.TabStop = false;
            gbAdmin.Text = "Administrator";
            gbAdmin.Visible = false;
            // 
            // txtWorkHours
            // 
            txtWorkHours.Location = new Point(90, 115);
            txtWorkHours.Name = "txtWorkHours";
            txtWorkHours.Size = new Size(74, 27);
            txtWorkHours.TabIndex = 18;
            // 
            // txtWorkType
            // 
            txtWorkType.Location = new Point(87, 77);
            txtWorkType.Name = "txtWorkType";
            txtWorkType.Size = new Size(74, 27);
            txtWorkType.TabIndex = 17;
            // 
            // lblWorkHours
            // 
            lblWorkHours.AllowDrop = true;
            lblWorkHours.AutoSize = true;
            lblWorkHours.Location = new Point(0, 122);
            lblWorkHours.Name = "lblWorkHours";
            lblWorkHours.Size = new Size(89, 20);
            lblWorkHours.TabIndex = 16;
            lblWorkHours.Text = "Work Hours:";
            // 
            // lblWorkType
            // 
            lblWorkType.AllowDrop = true;
            lblWorkType.AutoSize = true;
            lblWorkType.Location = new Point(0, 80);
            lblWorkType.Name = "lblWorkType";
            lblWorkType.Size = new Size(81, 20);
            lblWorkType.TabIndex = 15;
            lblWorkType.Text = "Work Type:";
            // 
            // lblSalaryAdmin
            // 
            lblSalaryAdmin.AllowDrop = true;
            lblSalaryAdmin.AutoSize = true;
            lblSalaryAdmin.Location = new Point(6, 39);
            lblSalaryAdmin.Name = "lblSalaryAdmin";
            lblSalaryAdmin.Size = new Size(52, 20);
            lblSalaryAdmin.TabIndex = 14;
            lblSalaryAdmin.Text = "Salary:";
            // 
            // txtSalaryAdmin
            // 
            txtSalaryAdmin.Location = new Point(90, 34);
            txtSalaryAdmin.Name = "txtSalaryAdmin";
            txtSalaryAdmin.Size = new Size(74, 27);
            txtSalaryAdmin.TabIndex = 13;
            // 
            // gbStudent
            // 
            gbStudent.Controls.Add(txtS3Student);
            gbStudent.Controls.Add(lblS1Student);
            gbStudent.Controls.Add(lblS2Student);
            gbStudent.Controls.Add(txtS2Student);
            gbStudent.Controls.Add(lblS3Student);
            gbStudent.Controls.Add(txtS1Student);
            gbStudent.Location = new Point(363, 7);
            gbStudent.Name = "gbStudent";
            gbStudent.Size = new Size(172, 159);
            gbStudent.TabIndex = 20;
            gbStudent.TabStop = false;
            gbStudent.Text = "Student";
            gbStudent.Visible = false;
            // 
            // txtS3Student
            // 
            txtS3Student.Location = new Point(79, 122);
            txtS3Student.Name = "txtS3Student";
            txtS3Student.Size = new Size(85, 27);
            txtS3Student.TabIndex = 20;
            // 
            // lblS1Student
            // 
            lblS1Student.AllowDrop = true;
            lblS1Student.AutoSize = true;
            lblS1Student.Location = new Point(0, 39);
            lblS1Student.Name = "lblS1Student";
            lblS1Student.Size = new Size(73, 20);
            lblS1Student.TabIndex = 19;
            lblS1Student.Text = "Subject 1:";
            // 
            // lblS2Student
            // 
            lblS2Student.AllowDrop = true;
            lblS2Student.AutoSize = true;
            lblS2Student.Location = new Point(0, 80);
            lblS2Student.Name = "lblS2Student";
            lblS2Student.Size = new Size(73, 20);
            lblS2Student.TabIndex = 18;
            lblS2Student.Text = "Subject 2:";
            // 
            // txtS2Student
            // 
            txtS2Student.Location = new Point(79, 77);
            txtS2Student.Name = "txtS2Student";
            txtS2Student.Size = new Size(85, 27);
            txtS2Student.TabIndex = 17;
            // 
            // lblS3Student
            // 
            lblS3Student.AllowDrop = true;
            lblS3Student.AutoSize = true;
            lblS3Student.Location = new Point(0, 122);
            lblS3Student.Name = "lblS3Student";
            lblS3Student.Size = new Size(73, 20);
            lblS3Student.TabIndex = 16;
            lblS3Student.Text = "Subject 3:";
            // 
            // txtS1Student
            // 
            txtS1Student.Location = new Point(79, 36);
            txtS1Student.Name = "txtS1Student";
            txtS1Student.Size = new Size(85, 27);
            txtS1Student.TabIndex = 13;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(711, 208);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(77, 40);
            btnDelete.TabIndex = 21;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(gbStudent);
            Controls.Add(gbAdmin);
            Controls.Add(gbTeacher);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(lblRole);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(lblName);
            Controls.Add(btnFilter);
            Controls.Add(grid);
            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(cmbRole);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            gbTeacher.ResumeLayout(false);
            gbTeacher.PerformLayout();
            gbAdmin.ResumeLayout(false);
            gbAdmin.PerformLayout();
            gbStudent.ResumeLayout(false);
            gbStudent.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private ComboBox cmbRole;
        private Button btnAdd;
        private Button btnLoad;
        private DataGridView grid;
        private Button btnFilter;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label lblName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblRole;
        private Button button1;
        private TextBox txtSalaryTeacher;
        private Label lblSalaryTeacher;
        private Label label2;
        private GroupBox gbTeacher;
        private Label lblSubject1Teacher;
        private TextBox txtS2Teacher;
        private TextBox txtS1Teacher;
        private Label lblSubject2Teacher;
        private GroupBox gbAdmin;
        private TextBox txtWorkHours;
        private TextBox txtWorkType;
        private Label lblWorkHours;
        private Label lblWorkType;
        private Label lblSalaryAdmin;
        private TextBox txtSalaryAdmin;
        private TextBox txtS3Student;
        private TextBox txtS2Student;
        private Label lblS3Student;
        private Label lblS2Student;
        private Label lblS1Student;
        private Button btnDelete;
        private GroupBox gbStudent;
        private TextBox txtS1Student;
    }
}
