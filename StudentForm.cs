using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtSearchName.Text.Trim();
            int searchId;

            if (!int.TryParse(txtSearchID.Text, out searchId))
            {
                MessageBox.Show("Please Enter ID Correctly");
                return;
            }

            bool found = false;

            foreach (var s in DataStore.creditStudents)
            {
                if (s.GetId() == searchId && s.GetName().Equals(searchName, StringComparison.OrdinalIgnoreCase))
                {
                    DisplayStudentData(s, "Credit");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                foreach (var s in DataStore.generalStudents)
                {
                    if (s.GetId() == searchId && s.GetName().Equals(searchName, StringComparison.OrdinalIgnoreCase))
                    {
                        DisplayStudentData(s, "General");
                        found = true;
                        break;
                    }
                }
            }

            if (!found) MessageBox.Show("Sorry,Student Not Found");
        }
        private void DisplayStudentData(dynamic student, string dept)
        {
            try
            {
                dgvGrades.Rows.Clear();
                dgvGrades.Columns.Clear();
                dgvGrades.Columns.Add("Course", "اسم المادة");
                dgvGrades.Columns.Add("Grade", "الدرجة");

                string[] studentCourses = (string[])student.Courses;

                var studentGrades = student.Grades;

                if (studentCourses != null && studentGrades != null)
                {
                    for (int i = 0; i < studentCourses.Length; i++)
                    {
                        dgvGrades.Rows.Add(studentCourses[i], studentGrades[i]);
                    }
                }

                dgvGrades.Visible = true;
                dgvGrades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dept == "Credit")
                {
                    double finalGpa = student.GPA;
                    lblGPA.Text = "Your GPA: " + finalGpa.ToString("0.00");
                    lblGPA.Visible = true;
                }
                else
                {
                    lblGPA.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Happened: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StartForm start = new StartForm();

            
            start.Show();

            this.Close();
        }
    }
    }


