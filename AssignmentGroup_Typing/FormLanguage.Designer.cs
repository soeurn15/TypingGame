namespace AssignmentGroup_Typing
{
    partial class FormLanguage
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
            this.btnEnglish = new System.Windows.Forms.Button();
            this.btnKhmer = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEnglish
            // 
            this.btnEnglish.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnEnglish.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnglish.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEnglish.Location = new System.Drawing.Point(436, 206);
            this.btnEnglish.Name = "btnEnglish";
            this.btnEnglish.Size = new System.Drawing.Size(258, 177);
            this.btnEnglish.TabIndex = 0;
            this.btnEnglish.Text = "English";
            this.btnEnglish.UseVisualStyleBackColor = false;
            this.btnEnglish.Click += new System.EventHandler(this.btnEnglish_Click);
            // 
            // btnKhmer
            // 
            this.btnKhmer.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnKhmer.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKhmer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnKhmer.Location = new System.Drawing.Point(105, 206);
            this.btnKhmer.Name = "btnKhmer";
            this.btnKhmer.Size = new System.Drawing.Size(258, 177);
            this.btnKhmer.TabIndex = 1;
            this.btnKhmer.Text = "Khmer";
            this.btnKhmer.UseVisualStyleBackColor = false;
            this.btnKhmer.Click += new System.EventHandler(this.btnKhmer_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Khmer OS Bokor", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(103, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(375, 72);
            this.label1.TabIndex = 2;
            this.label1.Text = "សូមជ្រើសរើសភាសាខាងក្រោម:";
            // 
            // FormLanguage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 549);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKhmer);
            this.Controls.Add(this.btnEnglish);
            this.Name = "FormLanguage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormLanguage";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEnglish;
        private System.Windows.Forms.Button btnKhmer;
        private System.Windows.Forms.Label label1;
    }
}