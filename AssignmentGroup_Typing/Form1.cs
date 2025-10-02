using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace AssignmentGroup_Typing
{
    public partial class formLogin : Form
    {
        int count;
        public formLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
            
        {
            string password = "123";
            if(string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                errorProvider1.SetError(txtUsername, "Please Enter your Username");
                return;
            }
           
            
            if (txtPassword.Text == "123")
            {
                FormLanguage formLanguage = new FormLanguage(); 
                formLanguage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("សូមបញ្ចូលពា្យសម្ងាត់ម្តងទៀត");
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
         
            if (string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                errorProvider1.SetError(txtUsername, "Please Enter your Username");
                return;
            }


            if (txtPassword.Text == "123")
            {
                FormLanguage formLanguage = new FormLanguage();
                formLanguage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("សូមបញ្ចូលពា្យសម្ងាត់ម្តងទៀត");
            }
        }

        private void btmClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
