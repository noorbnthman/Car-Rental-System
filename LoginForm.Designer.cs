namespace CAR_RENTAL.UI
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.bntLogin = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.picLock = new System.Windows.Forms.PictureBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lalTitle = new System.Windows.Forms.Label();
            this.lalPassword = new System.Windows.Forms.Label();
            this.lalUsername = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // bntLogin
            // 
            this.bntLogin.BackColor = System.Drawing.Color.CornflowerBlue;
            this.bntLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntLogin.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntLogin.ForeColor = System.Drawing.Color.White;
            this.bntLogin.Location = new System.Drawing.Point(441, 407);
            this.bntLogin.Name = "bntLogin";
            this.bntLogin.Size = new System.Drawing.Size(90, 35);
            this.bntLogin.TabIndex = 14;
            this.bntLogin.Text = "Login";
            this.bntLogin.UseVisualStyleBackColor = false;
            this.bntLogin.Click += new System.EventHandler(this.bntLogin_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::CAR_RENTAL.Properties.Resources._1771256645966;
            this.pictureBox2.Location = new System.Drawing.Point(613, 252);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(42, 31);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 13;
            this.pictureBox2.TabStop = false;
            // 
            // picLock
            // 
            this.picLock.Image = global::CAR_RENTAL.Properties.Resources._1771256645950;
            this.picLock.Location = new System.Drawing.Point(613, 325);
            this.picLock.Name = "picLock";
            this.picLock.Size = new System.Drawing.Size(42, 31);
            this.picLock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLock.TabIndex = 12;
            this.picLock.TabStop = false;
            this.picLock.Click += new System.EventHandler(this.picLock_Click_1);
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(286, 320);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(379, 47);
            this.txtPassword.TabIndex = 9;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.txtPassword.MouseEnter += new System.EventHandler(this.txtPassword_MouseEnter_1);
            this.txtPassword.MouseLeave += new System.EventHandler(this.txtPassword_MouseLeave_1);
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.SystemColors.Window;
            this.txtUsername.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.Location = new System.Drawing.Point(286, 244);
            this.txtUsername.Multiline = true;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(379, 50);
            this.txtUsername.TabIndex = 8;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            this.txtUsername.MouseEnter += new System.EventHandler(this.txtUsername_MouseEnter);
            this.txtUsername.MouseLeave += new System.EventHandler(this.txtUsername_MouseLeave);
            // 
            // lalTitle
            // 
            this.lalTitle.AutoSize = true;
            this.lalTitle.BackColor = System.Drawing.Color.Transparent;
            this.lalTitle.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalTitle.ForeColor = System.Drawing.Color.White;
            this.lalTitle.Location = new System.Drawing.Point(302, 154);
            this.lalTitle.Name = "lalTitle";
            this.lalTitle.Size = new System.Drawing.Size(363, 45);
            this.lalTitle.TabIndex = 7;
            this.lalTitle.Text = "Login to RentalaPro";
            // 
            // lalPassword
            // 
            this.lalPassword.AutoSize = true;
            this.lalPassword.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalPassword.ForeColor = System.Drawing.Color.Silver;
            this.lalPassword.Location = new System.Drawing.Point(294, 336);
            this.lalPassword.Name = "lalPassword";
            this.lalPassword.Size = new System.Drawing.Size(79, 20);
            this.lalPassword.TabIndex = 11;
            this.lalPassword.Text = "Password";
            // 
            // lalUsername
            // 
            this.lalUsername.AutoSize = true;
            this.lalUsername.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalUsername.ForeColor = System.Drawing.Color.Silver;
            this.lalUsername.Location = new System.Drawing.Point(294, 263);
            this.lalUsername.Name = "lalUsername";
            this.lalUsername.Size = new System.Drawing.Size(82, 20);
            this.lalUsername.TabIndex = 15;
            this.lalUsername.Text = "Username";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::CAR_RENTAL.Properties.Resources._1778312808470;
            this.pictureBox1.Location = new System.Drawing.Point(854, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(88, 47);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImage = global::CAR_RENTAL.Properties.Resources.WhatsApp_Image_2026_05_09_at_8_19_14_AM;
            this.ClientSize = new System.Drawing.Size(941, 513);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lalUsername);
            this.Controls.Add(this.bntLogin);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.lalTitle);
            this.Controls.Add(this.picLock);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lalPassword);
            this.Controls.Add(this.txtPassword);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = resources.GetString("$this.Text");
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lalTitle;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox picLock;
        private System.Windows.Forms.Button bntLogin;
        private System.Windows.Forms.Label lalPassword;
        private System.Windows.Forms.Label lalUsername;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

