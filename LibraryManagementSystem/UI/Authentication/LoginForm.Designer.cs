namespace LibraryManagementSystem.UI.Authentication
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.Button visibility;
        private System.Windows.Forms.Button submit;

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label signInLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.PictureBox seal;
        private System.Windows.Forms.PictureBox illustration;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.email = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.visibility = new System.Windows.Forms.Button();
            this.submit = new System.Windows.Forms.Button();
            this.titleLabel = new System.Windows.Forms.Label();
            this.signInLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.seal = new System.Windows.Forms.PictureBox();
            this.illustration = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.seal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.illustration)).BeginInit();
            this.SuspendLayout();
            // 
            // email
            // 
            this.email.AccessibleName = "Email or username";
            this.email.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(122)))), ((int)(((byte)(122)))));
            this.email.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.email.Font = new System.Drawing.Font("Geist", 14F);
            this.email.ForeColor = System.Drawing.Color.White;
            this.email.Location = new System.Drawing.Point(440, 261);
            this.email.Multiline = true;
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(363, 48);
            this.email.TabIndex = 0;
            this.email.TextChanged += new System.EventHandler(this.email_TextChanged);
            // 
            // password
            // 
            this.password.AccessibleName = "Password";
            this.password.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(122)))), ((int)(((byte)(122)))));
            this.password.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.password.Font = new System.Drawing.Font("Geist", 14F);
            this.password.ForeColor = System.Drawing.Color.White;
            this.password.Location = new System.Drawing.Point(440, 375);
            this.password.Multiline = true;
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(363, 48);
            this.password.TabIndex = 1;
            this.password.TextChanged += new System.EventHandler(this.password_TextChanged);
            // 
            // visibility
            // 
            this.visibility.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(122)))), ((int)(((byte)(122)))));
            this.visibility.FlatAppearance.BorderSize = 0;
            this.visibility.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.visibility.ForeColor = System.Drawing.Color.White;
            this.visibility.Image = ((System.Drawing.Image)(resources.GetObject("visibility.Image")));
            this.visibility.Location = new System.Drawing.Point(760, 387);
            this.visibility.Name = "visibility";
            this.visibility.Size = new System.Drawing.Size(24, 24);
            this.visibility.TabIndex = 2;
            this.visibility.UseVisualStyleBackColor = false;
            // 
            // submit
            // 
            this.submit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(36)))), ((int)(((byte)(52)))));
            this.submit.FlatAppearance.BorderSize = 0;
            this.submit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.submit.Font = new System.Drawing.Font("Geist SemiBold", 14F);
            this.submit.ForeColor = System.Drawing.Color.White;
            this.submit.Location = new System.Drawing.Point(440, 451);
            this.submit.Name = "submit";
            this.submit.Size = new System.Drawing.Size(363, 48);
            this.submit.TabIndex = 3;
            this.submit.Text = "Sign in";
            this.submit.UseVisualStyleBackColor = false;
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Poppins Black", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(329, 34);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(505, 82);
            this.titleLabel.TabIndex = 4;
            this.titleLabel.Text = "Library Management System";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Click += new System.EventHandler(this.titleLabel_Click);
            // 
            // signInLabel
            // 
            this.signInLabel.BackColor = System.Drawing.Color.Transparent;
            this.signInLabel.Font = new System.Drawing.Font("Geist SemiBold", 18F);
            this.signInLabel.ForeColor = System.Drawing.Color.White;
            this.signInLabel.Location = new System.Drawing.Point(440, 131);
            this.signInLabel.Name = "signInLabel";
            this.signInLabel.Size = new System.Drawing.Size(363, 37);
            this.signInLabel.TabIndex = 5;
            this.signInLabel.Text = "Sign in";
            this.signInLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.Font = new System.Drawing.Font("Geist", 14F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.White;
            this.subtitleLabel.Location = new System.Drawing.Point(440, 166);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(363, 30);
            this.subtitleLabel.TabIndex = 6;
            this.subtitleLabel.Text = "to access your account";
            this.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // emailLabel
            // 
            this.emailLabel.BackColor = System.Drawing.Color.Transparent;
            this.emailLabel.Font = new System.Drawing.Font("Geist", 14F);
            this.emailLabel.ForeColor = System.Drawing.Color.White;
            this.emailLabel.Location = new System.Drawing.Point(440, 223);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(363, 30);
            this.emailLabel.TabIndex = 7;
            this.emailLabel.Text = "Email or username";
            this.emailLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.emailLabel.Click += new System.EventHandler(this.emailLabel_Click);
            // 
            // passwordLabel
            // 
            this.passwordLabel.BackColor = System.Drawing.Color.Transparent;
            this.passwordLabel.Font = new System.Drawing.Font("Geist", 14F);
            this.passwordLabel.ForeColor = System.Drawing.Color.White;
            this.passwordLabel.Location = new System.Drawing.Point(440, 337);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(363, 30);
            this.passwordLabel.TabIndex = 8;
            this.passwordLabel.Text = "Password";
            this.passwordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // seal
            // 
            this.seal.BackColor = System.Drawing.Color.Transparent;
            this.seal.Image = ((System.Drawing.Image)(resources.GetObject("seal.Image")));
            this.seal.Location = new System.Drawing.Point(238, 34);
            this.seal.Name = "seal";
            this.seal.Size = new System.Drawing.Size(86, 82);
            this.seal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.seal.TabIndex = 9;
            this.seal.TabStop = false;
            // 
            // illustration
            // 
            this.illustration.BackColor = System.Drawing.Color.Transparent;
            this.illustration.Image = ((System.Drawing.Image)(resources.GetObject("illustration.Image")));
            this.illustration.Location = new System.Drawing.Point(0, 159);
            this.illustration.Name = "illustration";
            this.illustration.Size = new System.Drawing.Size(418, 379);
            this.illustration.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.illustration.TabIndex = 10;
            this.illustration.TabStop = false;
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(854, 559);
            this.Controls.Add(this.email);
            this.Controls.Add(this.visibility);
            this.Controls.Add(this.password);
            this.Controls.Add(this.submit);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.signInLabel);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.seal);
            this.Controls.Add(this.illustration);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.Text = "Library Management System";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.seal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.illustration)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
