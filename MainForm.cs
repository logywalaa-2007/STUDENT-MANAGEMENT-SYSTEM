using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string sName = txtNAME.Text;
                int id = int.Parse(txtID.Text);

                if (tabControl1.SelectedTab.Text == "Credit")
                {
                    Credit s = new Credit(id, sName, "Credit");

                    double[] points = {
            double.Parse(txtGradeProgC.Text), double.Parse(txtGradeMathC.Text),
            double.Parse(txtGradeDiscreteC.Text), double.Parse(txtGradePhysC.Text),
            double.Parse(txtGradeIntroC.Text), double.Parse(txtGradeEngC.Text),
            double.Parse(txtGradeLogicC.Text)
        };

                    Employee emp = new Employee();
                    emp.SetStudentGPA(s, points);
                    DataStore.creditStudents.Add(s);
                  
                    txtNAME.Clear();
                    txtID.Clear();

                    
                    txtGradeProgC.Clear();
                    txtGradeMathC.Clear();
                    txtGradeDiscreteC.Clear();
                    txtGradePhysC.Clear();
                    txtGradeIntroC.Clear();
                    txtGradeEngC.Clear();
                    txtGradeLogicC.Clear();
                }
                else 
                {
                    General s = new General(id, sName, "General");

                    double[] grades = {
            double.Parse(txtGradePhys.Text), double.Parse(txtGradeProg.Text),
            double.Parse(txtGradeDiscrete.Text), double.Parse(txtGradeIT.Text),
            double.Parse(txtGradeIS.Text)
        };

                    Employee emp = new Employee();
                    emp.SetStudentGrade(s, grades);
                    DataStore.generalStudents.Add(s);

                    txtNAME.Clear();
                    txtID.Clear();
                    txtGradeProg.Clear();
                    txtGradeDiscrete.Clear();
                    txtGradePhys.Clear();
                    txtGradeIT.Clear();
                    txtGradeIS.Clear();
                   
                }

                MessageBox.Show("Information of student is saved!");

                txtNAME.Clear();
                txtID.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Enter information correctly(Id,Grades)");
            }
        }

        private void txtNAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
          
    if (comboBox1.SelectedItem.ToString() == "Credit")
    {
        tabControl1.SelectedTab = tabPageCredit; 
    }
    else
    {
        tabControl1.SelectedTab = tabPageGeneral; 
    }
}

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            StartForm start = new StartForm();
            start.Show();
            this.Close();
        }
    }
    }
    

