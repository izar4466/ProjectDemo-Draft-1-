
namespace ProjectDemo
{
    partial class LoginPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            this.UserIDLebel_LoginPage = new System.Windows.Forms.Label();
            this.UserPasswordLabel_LoginPage = new System.Windows.Forms.Label();
            this.UserIDTextBox_LoginPage = new System.Windows.Forms.TextBox();
            this.UserPasswordTextBox_LoginPage = new System.Windows.Forms.TextBox();
            this.LoginButton_LoginPage = new System.Windows.Forms.Button();
            this.ExitButton_LoginPage = new System.Windows.Forms.Button();
            this.ClearButton_LoginPage = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // UserIDLebel_LoginPage
            // 
            this.UserIDLebel_LoginPage.AutoSize = true;
            this.UserIDLebel_LoginPage.Font = new System.Drawing.Font("Swis721 BdOul BT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserIDLebel_LoginPage.Location = new System.Drawing.Point(310, 46);
            this.UserIDLebel_LoginPage.Name = "UserIDLebel_LoginPage";
            this.UserIDLebel_LoginPage.Size = new System.Drawing.Size(97, 29);
            this.UserIDLebel_LoginPage.TabIndex = 0;
            this.UserIDLebel_LoginPage.Text = "User ID";
            // 
            // UserPasswordLabel_LoginPage
            // 
            this.UserPasswordLabel_LoginPage.AutoSize = true;
            this.UserPasswordLabel_LoginPage.Font = new System.Drawing.Font("Swis721 BdOul BT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserPasswordLabel_LoginPage.Location = new System.Drawing.Point(310, 141);
            this.UserPasswordLabel_LoginPage.Name = "UserPasswordLabel_LoginPage";
            this.UserPasswordLabel_LoginPage.Size = new System.Drawing.Size(185, 29);
            this.UserPasswordLabel_LoginPage.TabIndex = 1;
            this.UserPasswordLabel_LoginPage.Text = "User Password";
            this.UserPasswordLabel_LoginPage.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // UserIDTextBox_LoginPage
            // 
            this.UserIDTextBox_LoginPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserIDTextBox_LoginPage.Location = new System.Drawing.Point(315, 88);
            this.UserIDTextBox_LoginPage.Name = "UserIDTextBox_LoginPage";
            this.UserIDTextBox_LoginPage.Size = new System.Drawing.Size(209, 38);
            this.UserIDTextBox_LoginPage.TabIndex = 2;
            this.UserIDTextBox_LoginPage.TextChanged += new System.EventHandler(this.UserIDTextBox_LoginPage_TextChanged);
            // 
            // UserPasswordTextBox_LoginPage
            // 
            this.UserPasswordTextBox_LoginPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserPasswordTextBox_LoginPage.Location = new System.Drawing.Point(315, 186);
            this.UserPasswordTextBox_LoginPage.Name = "UserPasswordTextBox_LoginPage";
            this.UserPasswordTextBox_LoginPage.Size = new System.Drawing.Size(209, 38);
            this.UserPasswordTextBox_LoginPage.TabIndex = 3;
            // 
            // LoginButton_LoginPage
            // 
            this.LoginButton_LoginPage.Font = new System.Drawing.Font("Swis721 BdOul BT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginButton_LoginPage.Location = new System.Drawing.Point(315, 243);
            this.LoginButton_LoginPage.Name = "LoginButton_LoginPage";
            this.LoginButton_LoginPage.Size = new System.Drawing.Size(209, 39);
            this.LoginButton_LoginPage.TabIndex = 5;
            this.LoginButton_LoginPage.Text = "Login";
            this.LoginButton_LoginPage.UseVisualStyleBackColor = true;
            this.LoginButton_LoginPage.Click += new System.EventHandler(this.LoginButton_LoginPage_Click);
            // 
            // ExitButton_LoginPage
            // 
            this.ExitButton_LoginPage.Font = new System.Drawing.Font("Swis721 BdOul BT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton_LoginPage.Location = new System.Drawing.Point(431, 288);
            this.ExitButton_LoginPage.Name = "ExitButton_LoginPage";
            this.ExitButton_LoginPage.Size = new System.Drawing.Size(93, 39);
            this.ExitButton_LoginPage.TabIndex = 6;
            this.ExitButton_LoginPage.Text = "Exit";
            this.ExitButton_LoginPage.UseVisualStyleBackColor = true;
            this.ExitButton_LoginPage.Click += new System.EventHandler(this.ExitButton_LoginPage_Click);
            // 
            // ClearButton_LoginPage
            // 
            this.ClearButton_LoginPage.Font = new System.Drawing.Font("Swis721 BdOul BT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearButton_LoginPage.Location = new System.Drawing.Point(315, 288);
            this.ClearButton_LoginPage.Name = "ClearButton_LoginPage";
            this.ClearButton_LoginPage.Size = new System.Drawing.Size(110, 39);
            this.ClearButton_LoginPage.TabIndex = 7;
            this.ClearButton_LoginPage.Text = "Clear";
            this.ClearButton_LoginPage.UseVisualStyleBackColor = true;
            this.ClearButton_LoginPage.Click += new System.EventHandler(this.ClearButton_LoginPage_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(25, 46);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(260, 281);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // LoginPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(549, 353);
            this.Controls.Add(this.ClearButton_LoginPage);
            this.Controls.Add(this.ExitButton_LoginPage);
            this.Controls.Add(this.LoginButton_LoginPage);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.UserPasswordTextBox_LoginPage);
            this.Controls.Add(this.UserIDTextBox_LoginPage);
            this.Controls.Add(this.UserPasswordLabel_LoginPage);
            this.Controls.Add(this.UserIDLebel_LoginPage);
            this.Name = "LoginPage";
            this.Text = "LoginPage";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label UserIDLebel_LoginPage;
        private System.Windows.Forms.Label UserPasswordLabel_LoginPage;
        private System.Windows.Forms.TextBox UserIDTextBox_LoginPage;
        private System.Windows.Forms.TextBox UserPasswordTextBox_LoginPage;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button LoginButton_LoginPage;
        private System.Windows.Forms.Button ExitButton_LoginPage;
        private System.Windows.Forms.Button ClearButton_LoginPage;
    }
}