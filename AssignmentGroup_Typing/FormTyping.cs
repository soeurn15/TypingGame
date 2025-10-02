using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace AssignmentGroup_Typing
{
    public partial class FormTyping : Form
    {
        public string Lesson;
        public Form ParentFormReference { get; set; }

        private string typing;
        private char currentkey;
        private int wrongTyping;
        private DateTime startTime;

        public FormTyping()
        {
            InitializeComponent();
        }

        private void FormTyping_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Lesson))
                richDocument.Text = Lesson;

            richTyping.Enabled = false;
        }

        private void richTyping_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
                e.Handled = true; // disable backspace
        }

        private void richTyping_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (Lesson == null || typing.Length >= Lesson.Length)
            {
                e.Handled = true;
                return;
            }

            e.Handled = true;

            if (e.KeyChar == currentkey)
            {
                typing += e.KeyChar;
                if (typing.Length < Lesson.Length)
                    currentkey = Lesson[typing.Length];

                // Highlight typed text
                richDocument.Select(0, typing.Length);
                richDocument.SelectionColor = Color.White;
                richDocument.SelectionBackColor = Color.Blue;

                richTyping.AppendText(e.KeyChar.ToString());
            }
            else
            {
                wrongTyping++;
                richTyping.SelectionStart = richTyping.TextLength;
                richTyping.SelectionLength = 0;
                richTyping.SelectionColor = Color.Red;
                richTyping.AppendText(e.KeyChar.ToString());
                richTyping.SelectionColor = richTyping.ForeColor;

                SystemSounds.Beep.Play();
            }
        }

        private void richTyping_Enter_1(object sender, EventArgs e)
        {
            richTyping.SelectionStart = richTyping.Text.Length;
            richTyping.SelectionLength = 0;
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Lesson)) return;

            typing = "";
            wrongTyping = 0;
            startTime = DateTime.Now;

            txtAccuracy.Text = "";
            txtComplete.Text = "";
            txtWrongTyping.Text = "";
            txtTimeSpend.Text = "";

            currentkey = Lesson[0];
            richTyping.Text = "";
            richTyping.Enabled = true;
            richTyping.Focus();
        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Lesson)) return;

            int completed = (int)(((double)typing.Length / Lesson.Length) * 100);
            int accuracy = (int)(((double)(Lesson.Length - wrongTyping) / Lesson.Length) * 100);
            TimeSpan timeSpend = DateTime.Now - startTime;

            txtAccuracy.Text = accuracy + "%";
            txtComplete.Text = completed + "%";
            txtWrongTyping.Text = wrongTyping.ToString();
            txtTimeSpend.Text = $"{timeSpend.Minutes}m {timeSpend.Seconds}s";
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            // Return to the parent form
            if (ParentFormReference != null)
                ParentFormReference.Show();

            this.Close();
        }
    }
}
