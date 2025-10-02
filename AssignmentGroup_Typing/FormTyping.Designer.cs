namespace AssignmentGroup_Typing
{
    partial class FormTyping
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtComplete = new System.Windows.Forms.TextBox();
            this.txtWrongTyping = new System.Windows.Forms.TextBox();
            this.txtAccuracy = new System.Windows.Forms.TextBox();
            this.txtTimeSpend = new System.Windows.Forms.TextBox();
            this.lblStatistic = new System.Windows.Forms.Label();
            this.lblTimeSpend = new System.Windows.Forms.Label();
            this.lblAccuracy = new System.Windows.Forms.Label();
            this.lblWrongTyping = new System.Windows.Forms.Label();
            this.btnComplete = new System.Windows.Forms.Label();
            this.btncancel = new System.Windows.Forms.Button();
            this.richTyping = new System.Windows.Forms.RichTextBox();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.richDocument = new System.Windows.Forms.RichTextBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::AssignmentGroup_Typing.Properties.Resources.pic;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.btncancel);
            this.panel2.Controls.Add(this.richTyping);
            this.panel2.Controls.Add(this.btnStop);
            this.panel2.Controls.Add(this.btnStart);
            this.panel2.Controls.Add(this.richDocument);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2564, 1329);
            this.panel2.TabIndex = 29;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.txtComplete);
            this.panel1.Controls.Add(this.txtWrongTyping);
            this.panel1.Controls.Add(this.txtAccuracy);
            this.panel1.Controls.Add(this.txtTimeSpend);
            this.panel1.Controls.Add(this.lblStatistic);
            this.panel1.Controls.Add(this.lblTimeSpend);
            this.panel1.Controls.Add(this.lblAccuracy);
            this.panel1.Controls.Add(this.lblWrongTyping);
            this.panel1.Controls.Add(this.btnComplete);
            this.panel1.Location = new System.Drawing.Point(1793, 385);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(651, 381);
            this.panel1.TabIndex = 34;
            // 
            // txtComplete
            // 
            this.txtComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComplete.Location = new System.Drawing.Point(188, 71);
            this.txtComplete.Name = "txtComplete";
            this.txtComplete.Size = new System.Drawing.Size(395, 35);
            this.txtComplete.TabIndex = 34;
            // 
            // txtWrongTyping
            // 
            this.txtWrongTyping.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWrongTyping.Location = new System.Drawing.Point(188, 135);
            this.txtWrongTyping.Name = "txtWrongTyping";
            this.txtWrongTyping.Size = new System.Drawing.Size(395, 35);
            this.txtWrongTyping.TabIndex = 33;
            // 
            // txtAccuracy
            // 
            this.txtAccuracy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccuracy.Location = new System.Drawing.Point(188, 202);
            this.txtAccuracy.Name = "txtAccuracy";
            this.txtAccuracy.Size = new System.Drawing.Size(395, 35);
            this.txtAccuracy.TabIndex = 32;
            // 
            // txtTimeSpend
            // 
            this.txtTimeSpend.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimeSpend.Location = new System.Drawing.Point(188, 266);
            this.txtTimeSpend.Name = "txtTimeSpend";
            this.txtTimeSpend.Size = new System.Drawing.Size(395, 35);
            this.txtTimeSpend.TabIndex = 31;
            // 
            // lblStatistic
            // 
            this.lblStatistic.AutoSize = true;
            this.lblStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatistic.Location = new System.Drawing.Point(3, 6);
            this.lblStatistic.Name = "lblStatistic";
            this.lblStatistic.Size = new System.Drawing.Size(174, 47);
            this.lblStatistic.TabIndex = 30;
            this.lblStatistic.Text = "Statistic";
            // 
            // lblTimeSpend
            // 
            this.lblTimeSpend.AutoSize = true;
            this.lblTimeSpend.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeSpend.Location = new System.Drawing.Point(21, 275);
            this.lblTimeSpend.Name = "lblTimeSpend";
            this.lblTimeSpend.Size = new System.Drawing.Size(146, 29);
            this.lblTimeSpend.TabIndex = 29;
            this.lblTimeSpend.Text = "Time Spend";
            // 
            // lblAccuracy
            // 
            this.lblAccuracy.AutoSize = true;
            this.lblAccuracy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccuracy.Location = new System.Drawing.Point(21, 211);
            this.lblAccuracy.Name = "lblAccuracy";
            this.lblAccuracy.Size = new System.Drawing.Size(109, 29);
            this.lblAccuracy.TabIndex = 28;
            this.lblAccuracy.Text = "Accuracy";
            // 
            // lblWrongTyping
            // 
            this.lblWrongTyping.AutoSize = true;
            this.lblWrongTyping.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWrongTyping.Location = new System.Drawing.Point(21, 145);
            this.lblWrongTyping.Name = "lblWrongTyping";
            this.lblWrongTyping.Size = new System.Drawing.Size(164, 29);
            this.lblWrongTyping.TabIndex = 27;
            this.lblWrongTyping.Text = "Wrong Typing";
            // 
            // btnComplete
            // 
            this.btnComplete.AutoSize = true;
            this.btnComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComplete.Location = new System.Drawing.Point(21, 80);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(132, 29);
            this.btnComplete.TabIndex = 26;
            this.btnComplete.Text = "Completed";
            // 
            // btncancel
            // 
            this.btncancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancel.Location = new System.Drawing.Point(2229, 839);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(172, 68);
            this.btncancel.TabIndex = 33;
            this.btncancel.Text = "Cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // richTyping
            // 
            this.richTyping.Font = new System.Drawing.Font("Khmer OS Battambang", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTyping.Location = new System.Drawing.Point(380, 839);
            this.richTyping.Name = "richTyping";
            this.richTyping.Size = new System.Drawing.Size(1313, 546);
            this.richTyping.TabIndex = 32;
            this.richTyping.Text = "";
            this.richTyping.Enter += new System.EventHandler(this.richTyping_Enter_1);
            this.richTyping.KeyDown += new System.Windows.Forms.KeyEventHandler(this.richTyping_KeyDown_1);
            this.richTyping.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.richTyping_KeyPress_1);
            // 
            // btnStop
            // 
            this.btnStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.Location = new System.Drawing.Point(2023, 839);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(166, 68);
            this.btnStop.TabIndex = 31;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click_1);
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(1821, 839);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(165, 68);
            this.btnStart.TabIndex = 30;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click_1);
            // 
            // richDocument
            // 
            this.richDocument.Font = new System.Drawing.Font("Khmer OS Battambang", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richDocument.Location = new System.Drawing.Point(380, 136);
            this.richDocument.Name = "richDocument";
            this.richDocument.Size = new System.Drawing.Size(1313, 630);
            this.richDocument.TabIndex = 29;
            this.richDocument.Text = "";
            // 
            // FormTyping
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::AssignmentGroup_Typing.Properties.Resources.pic;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(2564, 1329);
            this.Controls.Add(this.panel2);
            this.DoubleBuffered = true;
            this.Name = "FormTyping";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormTyping";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormTyping_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtComplete;
        private System.Windows.Forms.TextBox txtWrongTyping;
        private System.Windows.Forms.TextBox txtAccuracy;
        private System.Windows.Forms.TextBox txtTimeSpend;
        private System.Windows.Forms.Label lblStatistic;
        private System.Windows.Forms.Label lblTimeSpend;
        private System.Windows.Forms.Label lblAccuracy;
        private System.Windows.Forms.Label lblWrongTyping;
        private System.Windows.Forms.Label btnComplete;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.RichTextBox richTyping;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.RichTextBox richDocument;
    }
}