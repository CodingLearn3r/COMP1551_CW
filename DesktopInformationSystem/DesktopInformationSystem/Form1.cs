using System;
using System.Data;
using System.Windows.Forms;
using static DesktopInformationSystem.Person;

namespace DesktopInformationSystem
{
    public partial class Form1 : Form
    {
        PersonController controller = new PersonController();
        int selectedId = -1;
        string selectedRole = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            string role = cmbRole.Text;
            Person p;

            if (role == "Teacher")
            {
                p = new Teacher
                {
                    Salary = Convert.ToDouble(txtSalaryTeacher.Text),
                    Subject1 = txtS1Teacher.Text,
                    Subject2 = txtS2Teacher.Text
                };
            }
            else if (role == "Admin")
            {
                p = new Admin
                {
                    Salary = Convert.ToDouble(txtSalaryAdmin.Text),
                    WorkType = txtWorkType.Text,
                    WorkingHours = Convert.ToInt32(txtWorkHours.Text)
                };
            }
            else
            {
                p = new Student
                {
                    Subject1 = txtS1Student.Text,
                    Subject2 = txtS2Student.Text,
                    Subject3 = txtS3Student.Text
                };
            }

            p.Name = txtName.Text;
            p.Phone = txtPhone.Text;
            p.Email = txtEmail.Text;
            p.Role = role;

            controller.Add(p);
            MessageBox.Show("Added");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            grid.DataSource = null;
            grid.DataSource = controller.GetAll();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedItem == null) return;

            grid.DataSource = null;
            grid.DataSource = controller.GetByRole(cmbRole.Text);
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = grid.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);
                selectedRole = row.Cells["role"].Value?.ToString() ?? "";

                txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["email"].Value?.ToString() ?? "";

                cmbRole.Text = selectedRole;

                // 🔴 Load role-specific fields
                if (selectedRole == "Admin")
                {
                    txtSalaryAdmin.Text = row.Cells["Salary"]?.Value?.ToString() ?? "";
                    txtWorkType.Text = row.Cells["WorkType"]?.Value?.ToString() ?? "";
                    txtWorkHours.Text = row.Cells["WorkHours"]?.Value?.ToString() ?? "";
                }
                else if (selectedRole == "Teacher")
                {
                    txtSalaryTeacher.Text = row.Cells["Salary"]?.Value?.ToString() ?? "";
                    txtS1Teacher.Text = row.Cells["Subject1"]?.Value?.ToString() ?? "";
                    txtS2Teacher.Text = row.Cells["Subject2"]?.Value?.ToString() ?? "";
                }
                else if (selectedRole == "Student")
                {
                    txtS1Student.Text = row.Cells["Subject1"]?.Value?.ToString() ?? "";
                    txtS2Student.Text = row.Cells["Subject2"]?.Value?.ToString() ?? "";
                    txtS3Student.Text = row.Cells["Subject3"]?.Value?.ToString() ?? "";
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            controller.Delete(selectedId, selectedRole);

            MessageBox.Show("Deleted successfully");

            if (cmbRole.SelectedItem != null)
                grid.DataSource = controller.GetByRole(cmbRole.Text);
            else
                grid.DataSource = controller.GetAll();
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            string role = cmbRole.Text;
            Person p;

            if (role == "Admin")
            {
                p = new Admin
                {
                    Id = selectedId,
                    Name = txtName.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    Role = role,

                    Salary = Convert.ToDouble(txtSalaryAdmin.Text),
                    WorkType = txtWorkType.Text,
                    WorkingHours = Convert.ToInt32(txtWorkHours.Text)
                };
            }
            else if (role == "Teacher")
            {
                p = new Teacher
                {
                    Id = selectedId,
                    Name = txtName.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    Role = role,

                    Salary = Convert.ToDouble(txtSalaryTeacher.Text),
                    Subject1 = txtS1Teacher.Text,
                    Subject2 = txtS2Teacher.Text
                };
            }
            else // Student
            {
                p = new Student
                {
                    Id = selectedId,
                    Name = txtName.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    Role = role,

                    Subject1 = txtS1Student.Text,
                    Subject2 = txtS2Student.Text,
                    Subject3 = txtS3Student.Text
                };
            }

            controller.Update(p);

            MessageBox.Show("Updated");

            // keep role view
            if (cmbRole.SelectedItem != null)
                grid.DataSource = controller.GetByRole(role);
            else
                grid.DataSource = controller.GetAll();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            gbTeacher.Visible = false;
            gbStudent.Visible = false;
            gbAdmin.Visible = false;

            if (cmbRole.Text == "Teacher")
                gbTeacher.Visible = true;
            else if (cmbRole.Text == "Student")
                gbStudent.Visible = true;
            else if (cmbRole.Text == "Admin")
                gbAdmin.Visible = true;
        }


    }
}


