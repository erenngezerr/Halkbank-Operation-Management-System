namespace Halkbank.OperationManagement.UI.Forms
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
            if(disposing && (components != null))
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
            this.img_Halkbank = new System.Windows.Forms.PictureBox();
            this.panel_Top = new System.Windows.Forms.Panel();
            this.lbl_PersonalLogIn = new System.Windows.Forms.Label();
            this.lbl_Username = new System.Windows.Forms.Label();
            this.lbl_Password = new System.Windows.Forms.Label();
            this.txtB_Username = new System.Windows.Forms.TextBox();
            this.txtB_Password = new System.Windows.Forms.TextBox();
            this.btn_LogIn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).BeginInit();
            this.panel_Top.SuspendLayout();
            this.SuspendLayout();
            // 
            // img_Halkbank
            // 
            this.img_Halkbank.Image = ((System.Drawing.Image)(resources.GetObject("img_Halkbank.Image")));
            this.img_Halkbank.Location = new System.Drawing.Point(75, -20);
            this.img_Halkbank.Name = "img_Halkbank";
            this.img_Halkbank.Size = new System.Drawing.Size(175, 100);
            this.img_Halkbank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img_Halkbank.TabIndex = 0;
            this.img_Halkbank.TabStop = false;
            // 
            // panel_Top
            // 
            this.panel_Top.BackColor = System.Drawing.Color.White;
            this.panel_Top.Controls.Add(this.lbl_PersonalLogIn);
            this.panel_Top.Controls.Add(this.img_Halkbank);
            this.panel_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Top.Location = new System.Drawing.Point(0, 0);
            this.panel_Top.Name = "panel_Top";
            this.panel_Top.Size = new System.Drawing.Size(334, 80);
            this.panel_Top.TabIndex = 1;
            // 
            // lbl_PersonalLogIn
            // 
            this.lbl_PersonalLogIn.AutoSize = true;
            this.lbl_PersonalLogIn.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_PersonalLogIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_PersonalLogIn.Location = new System.Drawing.Point(85, 47);
            this.lbl_PersonalLogIn.Name = "lbl_PersonalLogIn";
            this.lbl_PersonalLogIn.Size = new System.Drawing.Size(156, 27);
            this.lbl_PersonalLogIn.TabIndex = 1;
            this.lbl_PersonalLogIn.Text = "Personal Log In";
            // 
            // lbl_Username
            // 
            this.lbl_Username.AutoSize = true;
            this.lbl_Username.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Username.ForeColor = System.Drawing.Color.White;
            this.lbl_Username.Location = new System.Drawing.Point(12, 130);
            this.lbl_Username.Name = "lbl_Username";
            this.lbl_Username.Size = new System.Drawing.Size(113, 27);
            this.lbl_Username.TabIndex = 3;
            this.lbl_Username.Text = "Username:";
            // 
            // lbl_Password
            // 
            this.lbl_Password.AutoSize = true;
            this.lbl_Password.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Password.ForeColor = System.Drawing.Color.White;
            this.lbl_Password.Location = new System.Drawing.Point(18, 200);
            this.lbl_Password.Name = "lbl_Password";
            this.lbl_Password.Size = new System.Drawing.Size(107, 27);
            this.lbl_Password.TabIndex = 4;
            this.lbl_Password.Text = "Password:";
            // 
            // txtB_Username
            // 
            this.txtB_Username.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtB_Username.Location = new System.Drawing.Point(130, 130);
            this.txtB_Username.Name = "txtB_Username";
            this.txtB_Username.Size = new System.Drawing.Size(191, 33);
            this.txtB_Username.TabIndex = 5;
            // 
            // txtB_Password
            // 
            this.txtB_Password.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtB_Password.Location = new System.Drawing.Point(130, 200);
            this.txtB_Password.Name = "txtB_Password";
            this.txtB_Password.Size = new System.Drawing.Size(191, 33);
            this.txtB_Password.TabIndex = 6;
            this.txtB_Password.UseSystemPasswordChar = true;
            // 
            // btn_LogIn
            // 
            this.btn_LogIn.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_LogIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.btn_LogIn.Location = new System.Drawing.Point(75, 270);
            this.btn_LogIn.Name = "btn_LogIn";
            this.btn_LogIn.Size = new System.Drawing.Size(175, 40);
            this.btn_LogIn.TabIndex = 7;
            this.btn_LogIn.Text = "Log In";
            this.btn_LogIn.UseVisualStyleBackColor = true;
            this.btn_LogIn.Click += new System.EventHandler(this.btn_LogIn_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btn_LogIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.ClientSize = new System.Drawing.Size(334, 361);
            this.Controls.Add(this.btn_LogIn);
            this.Controls.Add(this.txtB_Password);
            this.Controls.Add(this.txtB_Username);
            this.Controls.Add(this.lbl_Username);
            this.Controls.Add(this.lbl_Password);
            this.Controls.Add(this.panel_Top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HALKBANK OMS ";
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).EndInit();
            this.panel_Top.ResumeLayout(false);
            this.panel_Top.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox img_Halkbank;
        private System.Windows.Forms.Panel panel_Top;
        private System.Windows.Forms.Label lbl_PersonalLogIn;
        private System.Windows.Forms.Label lbl_Username;
        private System.Windows.Forms.Label lbl_Password;
        private System.Windows.Forms.TextBox txtB_Username;
        private System.Windows.Forms.TextBox txtB_Password;
        private System.Windows.Forms.Button btn_LogIn;
    }
}