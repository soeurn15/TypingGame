using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentGroup_Typing
{
    public partial class FormLanguage : Form
    {
        public FormLanguage()
        {
            InitializeComponent();
        }

        private void btnKhmer_Click(object sender, EventArgs e)
        {
            LessonKhmer lessonKhmer = new LessonKhmer();
            lessonKhmer.Show();
            this.Close();
        }

        private void btnEnglish_Click(object sender, EventArgs e)
        {
            LessionEnglish lessonEnglish = new LessionEnglish();
            lessonEnglish.Show();
            this.Close();
        }
    }
}
