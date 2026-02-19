namespace Halkbank.OperationManagement.UI.Forms
{
    partial class OpenAccount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OpenAccount));
            this.panel_Top = new System.Windows.Forms.Panel();
            this.lbl_OpenAcc = new System.Windows.Forms.Label();
            this.img_Halkbank = new System.Windows.Forms.PictureBox();
            this.button_OpenAcc = new System.Windows.Forms.Button();
            this.textBox_AccNo = new System.Windows.Forms.TextBox();
            this.label_AccNo = new System.Windows.Forms.Label();
            this.label_AccType = new System.Windows.Forms.Label();
            this.textBox_BranchID = new System.Windows.Forms.TextBox();
            this.label_BranchID = new System.Windows.Forms.Label();
            this.textBox_TCID = new System.Windows.Forms.TextBox();
            this.label_TCID = new System.Windows.Forms.Label();
            this.comboBox_AccType = new System.Windows.Forms.ComboBox();
            this.panel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Top
            // 
            this.panel_Top.BackColor = System.Drawing.Color.White;
            this.panel_Top.Controls.Add(this.lbl_OpenAcc);
            this.panel_Top.Controls.Add(this.img_Halkbank);
            this.panel_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Top.Location = new System.Drawing.Point(0, 0);
            this.panel_Top.Name = "panel_Top";
            this.panel_Top.Size = new System.Drawing.Size(334, 80);
            this.panel_Top.TabIndex = 3;
            // 
            // lbl_OpenAcc
            // 
            this.lbl_OpenAcc.AutoSize = true;
            this.lbl_OpenAcc.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_OpenAcc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_OpenAcc.Location = new System.Drawing.Point(89, 47);
            this.lbl_OpenAcc.Name = "lbl_OpenAcc";
            this.lbl_OpenAcc.Size = new System.Drawing.Size(144, 27);
            this.lbl_OpenAcc.TabIndex = 1;
            this.lbl_OpenAcc.Text = "Open Account";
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
            // button_OpenAcc
            // 
            this.button_OpenAcc.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_OpenAcc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_OpenAcc.Location = new System.Drawing.Point(12, 308);
            this.button_OpenAcc.Name = "button_OpenAcc";
            this.button_OpenAcc.Size = new System.Drawing.Size(310, 40);
            this.button_OpenAcc.TabIndex = 24;
            this.button_OpenAcc.Text = "Open Account";
            this.button_OpenAcc.UseVisualStyleBackColor = true;
            this.button_OpenAcc.Click += new System.EventHandler(this.button_OpenAcc_Click);
            // 
            // textBox_AccNo
            // 
            this.textBox_AccNo.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_AccNo.Location = new System.Drawing.Point(12, 163);
            this.textBox_AccNo.Name = "textBox_AccNo";
            this.textBox_AccNo.ReadOnly = true;
            this.textBox_AccNo.Size = new System.Drawing.Size(308, 25);
            this.textBox_AccNo.TabIndex = 21;
            // 
            // label_AccNo
            // 
            this.label_AccNo.AutoSize = true;
            this.label_AccNo.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AccNo.ForeColor = System.Drawing.Color.White;
            this.label_AccNo.Location = new System.Drawing.Point(8, 141);
            this.label_AccNo.Name = "label_AccNo";
            this.label_AccNo.Size = new System.Drawing.Size(122, 19);
            this.label_AccNo.TabIndex = 20;
            this.label_AccNo.Text = "Account Number";
            // 
            // label_AccType
            // 
            this.label_AccType.AutoSize = true;
            this.label_AccType.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AccType.ForeColor = System.Drawing.Color.White;
            this.label_AccType.Location = new System.Drawing.Point(8, 193);
            this.label_AccType.Name = "label_AccType";
            this.label_AccType.Size = new System.Drawing.Size(98, 19);
            this.label_AccType.TabIndex = 18;
            this.label_AccType.Text = "Account Type";
            // 
            // textBox_BranchID
            // 
            this.textBox_BranchID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_BranchID.Location = new System.Drawing.Point(12, 267);
            this.textBox_BranchID.Name = "textBox_BranchID";
            this.textBox_BranchID.Size = new System.Drawing.Size(310, 25);
            this.textBox_BranchID.TabIndex = 17;
            // 
            // label_BranchID
            // 
            this.label_BranchID.AutoSize = true;
            this.label_BranchID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_BranchID.ForeColor = System.Drawing.Color.White;
            this.label_BranchID.Location = new System.Drawing.Point(8, 245);
            this.label_BranchID.Name = "label_BranchID";
            this.label_BranchID.Size = new System.Drawing.Size(74, 19);
            this.label_BranchID.TabIndex = 16;
            this.label_BranchID.Text = "Branch ID";
            // 
            // textBox_TCID
            // 
            this.textBox_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_TCID.Location = new System.Drawing.Point(12, 111);
            this.textBox_TCID.Name = "textBox_TCID";
            this.textBox_TCID.Size = new System.Drawing.Size(308, 25);
            this.textBox_TCID.TabIndex = 15;
            // 
            // label_TCID
            // 
            this.label_TCID.AutoSize = true;
            this.label_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_TCID.ForeColor = System.Drawing.Color.White;
            this.label_TCID.Location = new System.Drawing.Point(8, 89);
            this.label_TCID.Name = "label_TCID";
            this.label_TCID.Size = new System.Drawing.Size(42, 19);
            this.label_TCID.TabIndex = 14;
            this.label_TCID.Text = "TC ID";
            // 
            // comboBox_AccType
            // 
            this.comboBox_AccType.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox_AccType.FormattingEnabled = true;
            this.comboBox_AccType.Location = new System.Drawing.Point(12, 215);
            this.comboBox_AccType.Name = "comboBox_AccType";
            this.comboBox_AccType.Size = new System.Drawing.Size(308, 27);
            this.comboBox_AccType.TabIndex = 25;
            // 
            // OpenAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.ClientSize = new System.Drawing.Size(334, 361);
            this.Controls.Add(this.comboBox_AccType);
            this.Controls.Add(this.button_OpenAcc);
            this.Controls.Add(this.textBox_AccNo);
            this.Controls.Add(this.label_AccNo);
            this.Controls.Add(this.label_AccType);
            this.Controls.Add(this.textBox_BranchID);
            this.Controls.Add(this.label_BranchID);
            this.Controls.Add(this.textBox_TCID);
            this.Controls.Add(this.label_TCID);
            this.Controls.Add(this.panel_Top);
            this.Name = "OpenAccount";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Open Account";
            this.Load += new System.EventHandler(this.OpenAccount_Load);
            this.panel_Top.ResumeLayout(false);
            this.panel_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_Top;
        private System.Windows.Forms.Label lbl_OpenAcc;
        private System.Windows.Forms.PictureBox img_Halkbank;
        private System.Windows.Forms.Button button_OpenAcc;
        private System.Windows.Forms.TextBox textBox_AccNo;
        private System.Windows.Forms.Label label_AccNo;
        private System.Windows.Forms.Label label_AccType;
        private System.Windows.Forms.TextBox textBox_BranchID;
        private System.Windows.Forms.Label label_BranchID;
        private System.Windows.Forms.TextBox textBox_TCID;
        private System.Windows.Forms.Label label_TCID;
        private System.Windows.Forms.ComboBox comboBox_AccType;
    }
}