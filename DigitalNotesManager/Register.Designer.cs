namespace DigitalNotesManager
{
    partial class Register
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
            txtUsename = new TextBox();
            txtPassword = new TextBox();
            btnRegister = new Button();
            txtConfirmPass = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtUsename
            // 
            txtUsename.Location = new Point(241, 142);
            txtUsename.Name = "txtUsename";
            txtUsename.Size = new Size(238, 27);
            txtUsename.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(241, 239);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(238, 27);
            txtPassword.TabIndex = 1;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.DarkKhaki;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Location = new Point(186, 432);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 29);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Rgister";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Location = new Point(241, 323);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.PasswordChar = '*';
            txtConfirmPass.Size = new Size(238, 27);
            txtConfirmPass.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkKhaki;
            label1.Font = new Font("Segoe UI", 13.8F);
            label1.Location = new Point(39, 136);
            label1.Name = "label1";
            label1.Size = new Size(127, 31);
            label1.TabIndex = 4;
            label1.Text = "User Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkKhaki;
            label2.Font = new Font("Segoe UI", 13.8F);
            label2.Location = new Point(39, 239);
            label2.Name = "label2";
            label2.Size = new Size(110, 31);
            label2.TabIndex = 5;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkKhaki;
            label3.Font = new Font("Segoe UI", 13.8F);
            label3.Location = new Point(39, 319);
            label3.Name = "label3";
            label3.Size = new Size(197, 31);
            label3.TabIndex = 6;
            label3.Text = "Confirm Password";
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BurlyWood;
            BackgroundImage = Properties.Resources.note;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(526, 522);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtConfirmPass);
            Controls.Add(btnRegister);
            Controls.Add(txtPassword);
            Controls.Add(txtUsename);
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsename;
        private TextBox txtPassword;
        private Button btnRegister;
        private TextBox txtConfirmPass;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}