namespace Halkbank.OperationManagement.UI.Forms
{
    partial class UpdateCustomer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateCustomer));
            this.panel_Top = new System.Windows.Forms.Panel();
            this.lbl_PersonalAddCustomer = new System.Windows.Forms.Label();
            this.img_Halkbank = new System.Windows.Forms.PictureBox();
            this.button_AddCustomer = new System.Windows.Forms.Button();
            this.textBox_Surname = new System.Windows.Forms.TextBox();
            this.label_Surname = new System.Windows.Forms.Label();
            this.textBox_TCIC = new System.Windows.Forms.TextBox();
            this.label_TCID = new System.Windows.Forms.Label();
            this.textBox_PhoneNo = new System.Windows.Forms.TextBox();
            this.label_pH = new System.Windows.Forms.Label();
            this.textBox_Email = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_Name = new System.Windows.Forms.TextBox();
            this.label_Name = new System.Windows.Forms.Label();
            this.panel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Top
            // 
            this.panel_Top.BackColor = System.Drawing.Color.White;
            this.panel_Top.Controls.Add(this.lbl_PersonalAddCustomer);
            this.panel_Top.Controls.Add(this.img_Halkbank);
            this.panel_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Top.Location = new System.Drawing.Point(0, 0);
            this.panel_Top.Name = "panel_Top";
            this.panel_Top.Size = new System.Drawing.Size(334, 80);
            this.panel_Top.TabIndex = 3;
            // 
            // lbl_PersonalAddCustomer
            // 
            this.lbl_PersonalAddCustomer.AutoSize = true;
            this.lbl_PersonalAddCustomer.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_PersonalAddCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_PersonalAddCustomer.Location = new System.Drawing.Point(75, 47);
            this.lbl_PersonalAddCustomer.Name = "lbl_PersonalAddCustomer";
            this.lbl_PersonalAddCustomer.Size = new System.Drawing.Size(177, 27);
            this.lbl_PersonalAddCustomer.TabIndex = 1;
            this.lbl_PersonalAddCustomer.Text = "Update Customer";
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
            // button_AddCustomer
            // 
            this.button_AddCustomer.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_AddCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_AddCustomer.Location = new System.Drawing.Point(12, 308);
            this.button_AddCustomer.Name = "button_AddCustomer";
            this.button_AddCustomer.Size = new System.Drawing.Size(310, 40);
            this.button_AddCustomer.TabIndex = 24;
            this.button_AddCustomer.Text = "Update Customer";
            this.button_AddCustomer.UseVisualStyleBackColor = true;
            this.button_AddCustomer.Click += new System.EventHandler(this.button_AddCustomer_Click);
            // 
            // textBox_Surname
            // 
            this.textBox_Surname.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_Surname.Location = new System.Drawing.Point(170, 111);
            this.textBox_Surname.Name = "textBox_Surname";
            this.textBox_Surname.Size = new System.Drawing.Size(150, 25);
            this.textBox_Surname.TabIndex = 23;
            // 
            // label_Surname
            // 
            this.label_Surname.AutoSize = true;
            this.label_Surname.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_Surname.ForeColor = System.Drawing.Color.White;
            this.label_Surname.Location = new System.Drawing.Point(166, 89);
            this.label_Surname.Name = "label_Surname";
            this.label_Surname.Size = new System.Drawing.Size(69, 19);
            this.label_Surname.TabIndex = 22;
            this.label_Surname.Text = "Surname";
            // 
            // textBox_TCIC
            // 
            this.textBox_TCIC.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_TCIC.Location = new System.Drawing.Point(12, 163);
            this.textBox_TCIC.Name = "textBox_TCIC";
            this.textBox_TCIC.ReadOnly = true;
            this.textBox_TCIC.Size = new System.Drawing.Size(308, 25);
            this.textBox_TCIC.TabIndex = 21;
            // 
            // label_TCID
            // 
            this.label_TCID.AutoSize = true;
            this.label_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_TCID.ForeColor = System.Drawing.Color.White;
            this.label_TCID.Location = new System.Drawing.Point(8, 141);
            this.label_TCID.Name = "label_TCID";
            this.label_TCID.Size = new System.Drawing.Size(42, 19);
            this.label_TCID.TabIndex = 20;
            this.label_TCID.Text = "TC ID";
            // 
            // textBox_PhoneNo
            // 
            this.textBox_PhoneNo.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_PhoneNo.Location = new System.Drawing.Point(12, 215);
            this.textBox_PhoneNo.Name = "textBox_PhoneNo";
            this.textBox_PhoneNo.Size = new System.Drawing.Size(308, 25);
            this.textBox_PhoneNo.TabIndex = 19;
            // 
            // label_pH
            // 
            this.label_pH.AutoSize = true;
            this.label_pH.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_pH.ForeColor = System.Drawing.Color.White;
            this.label_pH.Location = new System.Drawing.Point(8, 193);
            this.label_pH.Name = "label_pH";
            this.label_pH.Size = new System.Drawing.Size(109, 19);
            this.label_pH.TabIndex = 18;
            this.label_pH.Text = "Phone Number";
            // 
            // textBox_Email
            // 
            this.textBox_Email.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_Email.Location = new System.Drawing.Point(12, 267);
            this.textBox_Email.Name = "textBox_Email";
            this.textBox_Email.Size = new System.Drawing.Size(310, 25);
            this.textBox_Email.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(8, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 19);
            this.label2.TabIndex = 16;
            this.label2.Text = "E - Mail";
            // 
            // textBox_Name
            // 
            this.textBox_Name.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_Name.Location = new System.Drawing.Point(12, 111);
            this.textBox_Name.Name = "textBox_Name";
            this.textBox_Name.Size = new System.Drawing.Size(150, 25);
            this.textBox_Name.TabIndex = 15;
            // 
            // label_Name
            // 
            this.label_Name.AutoSize = true;
            this.label_Name.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_Name.ForeColor = System.Drawing.Color.White;
            this.label_Name.Location = new System.Drawing.Point(8, 89);
            this.label_Name.Name = "label_Name";
            this.label_Name.Size = new System.Drawing.Size(49, 19);
            this.label_Name.TabIndex = 14;
            this.label_Name.Text = "Name";
            // 
            // UpdateCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.ClientSize = new System.Drawing.Size(334, 361);
            this.Controls.Add(this.button_AddCustomer);
            this.Controls.Add(this.textBox_Surname);
            this.Controls.Add(this.label_Surname);
            this.Controls.Add(this.textBox_TCIC);
            this.Controls.Add(this.label_TCID);
            this.Controls.Add(this.textBox_PhoneNo);
            this.Controls.Add(this.label_pH);
            this.Controls.Add(this.textBox_Email);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_Name);
            this.Controls.Add(this.label_Name);
            this.Controls.Add(this.panel_Top);
            this.Name = "UpdateCustomer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Customer";
            this.Load += new System.EventHandler(this.UpdateCustomer_Load);
            this.panel_Top.ResumeLayout(false);
            this.panel_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_Top;
        private System.Windows.Forms.Label lbl_PersonalAddCustomer;
        private System.Windows.Forms.PictureBox img_Halkbank;
        private System.Windows.Forms.Button button_AddCustomer;
        private System.Windows.Forms.TextBox textBox_Surname;
        private System.Windows.Forms.Label label_Surname;
        private System.Windows.Forms.TextBox textBox_TCIC;
        private System.Windows.Forms.Label label_TCID;
        private System.Windows.Forms.TextBox textBox_PhoneNo;
        private System.Windows.Forms.Label label_pH;
        private System.Windows.Forms.TextBox textBox_Email;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_Name;
        private System.Windows.Forms.Label label_Name;
    }
}