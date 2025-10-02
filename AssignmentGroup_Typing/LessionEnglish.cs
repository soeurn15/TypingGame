using System;
using System.IO;
using System.Windows.Forms;

namespace AssignmentGroup_Typing
{
    public partial class LessionEnglish : Form
    {
        public string Lesson;

        public LessionEnglish()
        {
            InitializeComponent();
        }

        private void LessionEnglish_Load(object sender, EventArgs e)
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
            this.Hide(); // hide current form instead of closing
            typingForm.Show();
        }

        private void btnLesson2_Click_1(object sender, EventArgs e)
        {
            OpenTypingForm(@"English\Lesson2.txt");
        }

        private void btnLesson3_Click_1(object sender, EventArgs e)
        {
            OpenTypingForm(@"English\Lesson3.txt");
        }

        private void btnCancle_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnlesson1_Click(object sender, EventArgs e)
        {
            OpenTypingForm(@"English\Lesson1.txt");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormLanguage loginForm = new FormLanguage();
            loginForm.Show();
            this.Close();
        }
    }
}
