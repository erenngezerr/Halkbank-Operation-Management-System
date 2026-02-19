namespace Halkbank.OperationManagement.UI.Forms
{
    partial class View_Statement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(View_Statement));
            this.panelTop = new System.Windows.Forms.Panel();
            this.label_AccountName = new System.Windows.Forms.Label();
            this.lbl_ViewStatement = new System.Windows.Forms.Label();
            this.img_Halkbank = new System.Windows.Forms.PictureBox();
            this.dataGridView_Accounts = new System.Windows.Forms.DataGridView();
            this.groupBox_Filter = new System.Windows.Forms.GroupBox();
            this.dateTimePicker_StatementDate = new System.Windows.Forms.DateTimePicker();
            this.label_StatementDate = new System.Windows.Forms.Label();
            this.label_TransactionType = new System.Windows.Forms.Label();
            this.comboBox_AccType = new System.Windows.Forms.ComboBox();
            this.button_Close = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Accounts)).BeginInit();
            this.groupBox_Filter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.label_AccountName);
            this.panelTop.Controls.Add(this.lbl_ViewStatement);
            this.panelTop.Controls.Add(this.img_Halkbank);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(734, 100);
            this.panelTop.TabIndex = 1;
            // 
            // label_AccountName
            // 
            this.label_AccountName.AutoSize = true;
            this.label_AccountName.Font = new System.Drawing.Font("Open Sans", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AccountName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.label_AccountName.Location = new System.Drawing.Point(302, 54);
            this.label_AccountName.Name = "label_AccountName";
            this.label_AccountName.Size = new System.Drawing.Size(217, 39);
            this.label_AccountName.TabIndex = 3;
            this.label_AccountName.Text = "Account Name";
            // 
            // lbl_ViewStatement
            // 
            this.lbl_ViewStatement.AutoSize = true;
            this.lbl_ViewStatement.Font = new System.Drawing.Font("Open Sans", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_ViewStatement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_ViewStatement.Location = new System.Drawing.Point(300, 4);
            this.lbl_ViewStatement.Name = "lbl_ViewStatement";
            this.lbl_ViewStatement.Size = new System.Drawing.Size(300, 50);
            this.lbl_ViewStatement.TabIndex = 2;
            this.lbl_ViewStatement.Text = "View Statement";
            // 
            // img_Halkbank
            // 
            this.img_Halkbank.Image = ((System.Drawing.Image)(resources.GetObject("img_Halkbank.Image")));
            this.img_Halkbank.Location = new System.Drawing.Point(15, -23);
            this.img_Halkbank.Name = "img_Halkbank";
            this.img_Halkbank.Size = new System.Drawing.Size(270, 150);
            this.img_Halkbank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img_Halkbank.TabIndex = 1;
            this.img_Halkbank.TabStop = false;
            // 
            // dataGridView_Accounts
            // 
            this.dataGridView_Accounts.AllowUserToAddRows = false;
            this.dataGridView_Accounts.AllowUserToDeleteRows = false;
            this.dataGridView_Accounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_Accounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Accounts.Location = new System.Drawing.Point(12, 116);
            this.dataGridView_Accounts.MultiSelect = false;
            this.dataGridView_Accounts.Name = "dataGridView_Accounts";
            this.dataGridView_Accounts.ReadOnly = true;
            this.dataGridView_Accounts.RowHeadersVisible = false;
            this.dataGridView_Accounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Accounts.Size = new System.Drawing.Size(539, 281);
            this.dataGridView_Accounts.TabIndex = 2;
            // 
            // groupBox_Filter
            // 
            this.groupBox_Filter.Controls.Add(this.dateTimePicker_StatementDate);
            this.groupBox_Filter.Controls.Add(this.label_StatementDate);
            this.groupBox_Filter.Controls.Add(this.label_TransactionType);
            this.groupBox_Filter.Controls.Add(this.comboBox_AccType);
            this.groupBox_Filter.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_Filter.ForeColor = System.Drawing.Color.White;
            this.groupBox_Filter.Location = new System.Drawing.Point(557, 116);
            this.groupBox_Filter.Name = "groupBox_Filter";
            this.groupBox_Filter.Size = new System.Drawing.Size(165, 172);
            this.groupBox_Filter.TabIndex = 3;
            this.groupBox_Filter.TabStop = false;
            this.groupBox_Filter.Text = "Filter";
            // 
            // dateTimePicker_StatementDate
            // 
            this.dateTimePicker_StatementDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dateTimePicker_StatementDate.CalendarTitleForeColor = System.Drawing.Color.AliceBlue;
            this.dateTimePicker_StatementDate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePicker_StatementDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker_StatementDate.Location = new System.Drawing.Point(6, 111);
            this.dateTimePicker_StatementDate.Name = "dateTimePicker_StatementDate";
            this.dateTimePicker_StatementDate.Size = new System.Drawing.Size(139, 25);
            this.dateTimePicker_StatementDate.TabIndex = 23;
            this.dateTimePicker_StatementDate.ValueChanged += new System.EventHandler(this.dateTimePicker_StatementDate_ValueChanged);
            // 
            // label_StatementDate
            // 
            this.label_StatementDate.AutoSize = true;
            this.label_StatementDate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_StatementDate.ForeColor = System.Drawing.Color.White;
            this.label_StatementDate.Location = new System.Drawing.Point(3, 89);
            this.label_StatementDate.Name = "label_StatementDate";
            this.label_StatementDate.Size = new System.Drawing.Size(115, 19);
            this.label_StatementDate.TabIndex = 22;
            this.label_StatementDate.Text = "Statement Date";
            // 
            // label_TransactionType
            // 
            this.label_TransactionType.AutoSize = true;
            this.label_TransactionType.Location = new System.Drawing.Point(4, 37);
            this.label_TransactionType.Name = "label_TransactionType";
            this.label_TransactionType.Size = new System.Drawing.Size(122, 19);
            this.label_TransactionType.TabIndex = 1;
            this.label_TransactionType.Text = "Transaction Type";
            // 
            // comboBox_AccType
            // 
            this.comboBox_AccType.FormattingEnabled = true;
            this.comboBox_AccType.Location = new System.Drawing.Point(6, 59);
            this.comboBox_AccType.Name = "comboBox_AccType";
            this.comboBox_AccType.Size = new System.Drawing.Size(153, 27);
            this.comboBox_AccType.TabIndex = 0;
            this.comboBox_AccType.SelectedIndexChanged += new System.EventHandler(this.comboBox_AccType_SelectedIndexChanged);
            // 
            // button_Close
            // 
            this.button_Close.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_Close.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_Close.Location = new System.Drawing.Point(557, 307);
            this.button_Close.Name = "button_Close";
            this.button_Close.Size = new System.Drawing.Size(165, 90);
            this.button_Close.TabIndex = 4;
            this.button_Close.Text = "Close";
            this.button_Close.UseVisualStyleBackColor = true;
            this.button_Close.Click += new System.EventHandler(this.button_Close_Click);
            // 
            // View_Statement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.ClientSize = new System.Drawing.Size(734, 411);
            this.Controls.Add(this.button_Close);
            this.Controls.Add(this.groupBox_Filter);
            this.Controls.Add(this.dataGridView_Accounts);
            this.Controls.Add(this.panelTop);
            this.Name = "View_Statement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View_Statement";
            this.Load += new System.EventHandler(this.View_Statement_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Accounts)).EndInit();
            this.groupBox_Filter.ResumeLayout(false);
            this.groupBox_Filter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lbl_ViewStatement;
        private System.Windows.Forms.PictureBox img_Halkbank;
        private System.Windows.Forms.Label label_AccountName;
        private System.Windows.Forms.DataGridView dataGridView_Accounts;
        private System.Windows.Forms.GroupBox groupBox_Filter;
        private System.Windows.Forms.Label label_TransactionType;
        private System.Windows.Forms.ComboBox comboBox_AccType;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StatementDate;
        private System.Windows.Forms.Label label_StatementDate;
        private System.Windows.Forms.Button button_Close;
    }
}