namespace Login_and_Register_System
{
    partial class FormRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtUsername = new TextBox();
            password = new TextBox();
            txtpassword = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            checkBxShowPas = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MS UI Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(116, 86, 174);
            label1.Location = new Point(28, 68);
            label1.Name = "label1";
            label1.Size = new Size(155, 27);
            label1.TabIndex = 0;
            label1.Text = "Get Started";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 115);
            label2.Name = "label2";
            label2.Size = new Size(69, 17);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = SystemColors.WindowFrame;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("MS UI Gothic", 16F);
            txtUsername.Location = new Point(34, 135);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(216, 28);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // password
            // 
            password.BackColor = SystemColors.WindowFrame;
            password.BorderStyle = BorderStyle.None;
            password.Font = new Font("MS UI Gothic", 16F);
            password.Location = new Point(34, 207);
            password.Multiline = true;
            password.Name = "password";
            password.Size = new Size(216, 28);
            password.TabIndex = 3;
            password.Tag = "txtpassword";
            // 
            // txtpassword
            // 
            txtpassword.AutoSize = true;
            txtpassword.Location = new Point(34, 187);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(66, 17);
            txtpassword.TabIndex = 4;
            txtpassword.Tag = "txtpassword";
            txtpassword.Text = "Password";
            txtpassword.Click += txtpassword_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.WindowFrame;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("MS UI Gothic", 16F);
            textBox1.Location = new Point(34, 276);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(216, 28);
            textBox1.TabIndex = 5;
            textBox1.Tag = "txtComPassword";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 256);
            label3.Name = "label3";
            label3.Size = new Size(120, 17);
            label3.TabIndex = 6;
            label3.Tag = "txtpassword";
            label3.Text = "Confirm Password";
            // 
            // checkBxShowPas
            // 
            checkBxShowPas.AutoSize = true;
            checkBxShowPas.Cursor = Cursors.Hand;
            checkBxShowPas.FlatStyle = FlatStyle.Flat;
            checkBxShowPas.Location = new Point(123, 309);
            checkBxShowPas.Name = "checkBxShowPas";
            checkBxShowPas.Size = new Size(119, 21);
            checkBxShowPas.TabIndex = 7;
            checkBxShowPas.Text = "Show Password";
            checkBxShowPas.UseVisualStyleBackColor = true;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(285, 877);
            Controls.Add(checkBxShowPas);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(txtpassword);
            Controls.Add(password);
            Controls.Add(txtUsername);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(164, 165, 169);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUsername;
        private TextBox password;
        private Label txtpassword;
        private TextBox textBox1;
        private Label label3;
        private CheckBox checkBxShowPas;
    }
}
