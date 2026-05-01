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
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
          
            StudentForm search = new StudentForm();
            search.Show();
            this.Hide();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
     
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
    }

