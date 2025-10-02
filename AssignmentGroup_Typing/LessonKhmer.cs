using System;
using System.IO;
using System.Windows.Forms;

namespace AssignmentGroup_Typing
{
    public partial class LessonKhmer : Form
    {
        public string Lesson;

        public LessonKhmer()
        {
            InitializeComponent();
        }

        private void LessonKhmer_Load(object sender, EventArgs e)
        {
        }

        // Generic method to open typing form
        private void OpenTypingForm(string relativePath)
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            Lesson = File.ReadAllText(fullPath);

            FormTyping typingForm = new FormTyping();
            typingForm.Lesson = Lesson;
            typingForm.ParentFormReference = this; // pass current form
            this.Hide(); // hide this form instead of closing
            typingForm.Show();
        }

        private void btnlession1_Click(object sender, EventArgs e)
        {
            OpenTypingForm(@"Khmer\Khmer1.txt");
        }

        private void btnLession2_Click(object sender, EventArgs e)
        {
            OpenTypingForm(@"Khmer\Khmer2.txt");
        }

        private void btnLession3_Click(object sender, EventArgs e)
        {
            OpenTypingForm(@"Khmer\Khmer3.txt");
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormLanguage loginForm = new FormLanguage();
            loginForm.Show();
            this.Close();
        }
    }
}
