namespace Halkbank.OperationManagement.UI.Forms
{
    partial class DashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            this.panelTop = new System.Windows.Forms.Panel();
            this.lbl_OMS = new System.Windows.Forms.Label();
            this.img_Halkbank = new System.Windows.Forms.PictureBox();
            this.panel_Left = new System.Windows.Forms.Panel();
            this.panel_MM_Buttons = new System.Windows.Forms.Panel();
            this.button_MoneyTransfer = new System.Windows.Forms.Button();
            this.button_AccountT = new System.Windows.Forms.Button();
            this.button_CustomerT = new System.Windows.Forms.Button();
            this.button_MainMenu = new System.Windows.Forms.Button();
            this.lbl_PBranchName = new System.Windows.Forms.Label();
            this.lbl_PersonalName = new System.Windows.Forms.Label();
            this.lbl_Welcome = new System.Windows.Forms.Label();
            this.panel_PersonalInfo = new System.Windows.Forms.Panel();
            this.panelMainMenu = new System.Windows.Forms.Panel();
            this.groupBox_MM_ExchangeRates = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.MM_GPBV = new System.Windows.Forms.Label();
            this.MM_USDV = new System.Windows.Forms.Label();
            this.MM_EURV = new System.Windows.Forms.Label();
            this.label_MM_GPB = new System.Windows.Forms.Label();
            this.label_MM_USD = new System.Windows.Forms.Label();
            this.label_MM_EUR = new System.Windows.Forms.Label();
            this.groupBox_MM_QuickStats = new System.Windows.Forms.GroupBox();
            this.MM_DailyMoneyVolume = new System.Windows.Forms.Label();
            this.MM_DailyTransactions = new System.Windows.Forms.Label();
            this.MM_TotalCustomersV = new System.Windows.Forms.Label();
            this.label_MM_DailyMoneyVolume = new System.Windows.Forms.Label();
            this.label_MM_DailyTransactions = new System.Windows.Forms.Label();
            this.label_MM_TotalCustomers = new System.Windows.Forms.Label();
            this.DGW_MM_LastActions = new System.Windows.Forms.DataGridView();
            this.label_MM_LatestTransfers = new System.Windows.Forms.Label();
            this.groupBox_MM_QuickAccess = new System.Windows.Forms.GroupBox();
            this.button_MM_Deposit = new System.Windows.Forms.Button();
            this.button_MM_SearchCustomer = new System.Windows.Forms.Button();
            this.button_MM_OpenAcc = new System.Windows.Forms.Button();
            this.button_MM_NewCustomer = new System.Windows.Forms.Button();
            this.panel_AccTransActions = new System.Windows.Forms.Panel();
            this.panel_AT_Buttons = new System.Windows.Forms.Panel();
            this.button_AT_ViewStatement = new System.Windows.Forms.Button();
            this.button_AT_ACTStatus = new System.Windows.Forms.Button();
            this.button_AT_OpenAcc = new System.Windows.Forms.Button();
            this.groupBox_AT_Filter = new System.Windows.Forms.GroupBox();
            this.dateTimePicker_AT_CreatedDateAcc = new System.Windows.Forms.DateTimePicker();
            this.button_AT_CLEAR = new System.Windows.Forms.Button();
            this.radioButton_AT_Both = new System.Windows.Forms.RadioButton();
            this.radioButton_AT_NonActive = new System.Windows.Forms.RadioButton();
            this.radioButton_AT_Active = new System.Windows.Forms.RadioButton();
            this.label_AT_ActivityStatus = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.numericUpDown_AT_MIN = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_AT_MAX = new System.Windows.Forms.NumericUpDown();
            this.label_AT_CreatedDate = new System.Windows.Forms.Label();
            this.textBox_AT_CustomersName = new System.Windows.Forms.TextBox();
            this.label_AT_CustomersName = new System.Windows.Forms.Label();
            this.textBox_AT_AccNo = new System.Windows.Forms.TextBox();
            this.label_AT_AccountNumber = new System.Windows.Forms.Label();
            this.textBox_AT_TCID = new System.Windows.Forms.TextBox();
            this.label_AT_TCID = new System.Windows.Forms.Label();
            this.DGW_AT_FilterAcc = new System.Windows.Forms.DataGridView();
            this.panel_MoneyTransfer = new System.Windows.Forms.Panel();
            this.button_MT_Confirm = new System.Windows.Forms.Button();
            this.groupBox_MT_Details = new System.Windows.Forms.GroupBox();
            this.label_MT_FeeVal = new System.Windows.Forms.Label();
            this.richTextBox_MT_Desc = new System.Windows.Forms.RichTextBox();
            this.label_MT_Amount = new System.Windows.Forms.Label();
            this.label_MT_Fee = new System.Windows.Forms.Label();
            this.textBox_MT_Amount = new System.Windows.Forms.TextBox();
            this.label_MT_Desc = new System.Windows.Forms.Label();
            this.groupBox_MT_Receiver = new System.Windows.Forms.GroupBox();
            this.button_MT_InquiryReceiver = new System.Windows.Forms.Button();
            this.label_MT_AccTypeReceiver = new System.Windows.Forms.Label();
            this.comboBox_MT_AccTypeReceiver = new System.Windows.Forms.ComboBox();
            this.textBox_MT_BankName = new System.Windows.Forms.TextBox();
            this.label_MT_BankName = new System.Windows.Forms.Label();
            this.textBox_MT_FullNameReceiver = new System.Windows.Forms.TextBox();
            this.label_MT_FullNameReceiver = new System.Windows.Forms.Label();
            this.textBox_MT_AccNoReceiver = new System.Windows.Forms.TextBox();
            this.label_MT_AccNoReceiver = new System.Windows.Forms.Label();
            this.label_MT_TransferType = new System.Windows.Forms.Label();
            this.radioButton_MT_EFT = new System.Windows.Forms.RadioButton();
            this.radioButton_MT_HalkbankAcc = new System.Windows.Forms.RadioButton();
            this.groupBox_MT_Sender = new System.Windows.Forms.GroupBox();
            this.label_MT_InfoSender = new System.Windows.Forms.Label();
            this.button_MT_InquirySender = new System.Windows.Forms.Button();
            this.label_MT_AvaBalance = new System.Windows.Forms.Label();
            this.textBox_MT_AvaBalance = new System.Windows.Forms.TextBox();
            this.label_MT_AccountNumberSender = new System.Windows.Forms.Label();
            this.comboBox_MT_AccNumberSender = new System.Windows.Forms.ComboBox();
            this.textBox_MT_FullNameSender = new System.Windows.Forms.TextBox();
            this.label_MT_FullNameSender = new System.Windows.Forms.Label();
            this.textBox_MT_TCID = new System.Windows.Forms.TextBox();
            this.label_MT_TCID = new System.Windows.Forms.Label();
            this.button_MT_Deposit = new System.Windows.Forms.Button();
            this.button_MT_Withdraw = new System.Windows.Forms.Button();
            this.button_MT_MoneyTransfer = new System.Windows.Forms.Button();
            this.panel_CustomerTransactions = new System.Windows.Forms.Panel();
            this.panel_CT_Buttons = new System.Windows.Forms.Panel();
            this.button_CT_ViewAcc = new System.Windows.Forms.Button();
            this.button_CT_UpdateCustomer = new System.Windows.Forms.Button();
            this.button_CT_AddCustomer = new System.Windows.Forms.Button();
            this.groupBox_CT_SearchAcc = new System.Windows.Forms.GroupBox();
            this.textBox_CT_Email = new System.Windows.Forms.TextBox();
            this.textBox_CT_Phone = new System.Windows.Forms.TextBox();
            this.button_CT_Clear = new System.Windows.Forms.Button();
            this.radioButton_CT_Both = new System.Windows.Forms.RadioButton();
            this.radioButton_CT_NonActive = new System.Windows.Forms.RadioButton();
            this.radioButton_CT_Active = new System.Windows.Forms.RadioButton();
            this.label_CT_ActStatus = new System.Windows.Forms.Label();
            this.label_CT_Email = new System.Windows.Forms.Label();
            this.label_CT_CustPhone = new System.Windows.Forms.Label();
            this.textBox_CT_Surname = new System.Windows.Forms.TextBox();
            this.label_CT_Surname = new System.Windows.Forms.Label();
            this.textBox_CT_Name = new System.Windows.Forms.TextBox();
            this.label_CT_Name = new System.Windows.Forms.Label();
            this.textBox_CT_TCID = new System.Windows.Forms.TextBox();
            this.label_CT_TCID = new System.Windows.Forms.Label();
            this.dataGridView_CT = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).BeginInit();
            this.panel_Left.SuspendLayout();
            this.panel_MM_Buttons.SuspendLayout();
            this.panelMainMenu.SuspendLayout();
            this.groupBox_MM_ExchangeRates.SuspendLayout();
            this.groupBox_MM_QuickStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGW_MM_LastActions)).BeginInit();
            this.groupBox_MM_QuickAccess.SuspendLayout();
            this.panel_AccTransActions.SuspendLayout();
            this.panel_AT_Buttons.SuspendLayout();
            this.groupBox_AT_Filter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_AT_MIN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_AT_MAX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGW_AT_FilterAcc)).BeginInit();
            this.panel_MoneyTransfer.SuspendLayout();
            this.groupBox_MT_Details.SuspendLayout();
            this.groupBox_MT_Receiver.SuspendLayout();
            this.groupBox_MT_Sender.SuspendLayout();
            this.panel_CustomerTransactions.SuspendLayout();
            this.panel_CT_Buttons.SuspendLayout();
            this.groupBox_CT_SearchAcc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CT)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lbl_OMS);
            this.panelTop.Controls.Add(this.img_Halkbank);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1312, 148);
            this.panelTop.TabIndex = 0;
            // 
            // lbl_OMS
            // 
            this.lbl_OMS.AutoSize = true;
            this.lbl_OMS.Font = new System.Drawing.Font("Open Sans", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_OMS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_OMS.Location = new System.Drawing.Point(400, 37);
            this.lbl_OMS.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_OMS.Name = "lbl_OMS";
            this.lbl_OMS.Size = new System.Drawing.Size(577, 50);
            this.lbl_OMS.TabIndex = 2;
            this.lbl_OMS.Text = "Operation Management System";
            // 
            // img_Halkbank
            // 
            this.img_Halkbank.Image = ((System.Drawing.Image)(resources.GetObject("img_Halkbank.Image")));
            this.img_Halkbank.Location = new System.Drawing.Point(20, -22);
            this.img_Halkbank.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.img_Halkbank.Name = "img_Halkbank";
            this.img_Halkbank.Size = new System.Drawing.Size(360, 185);
            this.img_Halkbank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img_Halkbank.TabIndex = 1;
            this.img_Halkbank.TabStop = false;
            // 
            // panel_Left
            // 
            this.panel_Left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel_Left.Controls.Add(this.panel_MM_Buttons);
            this.panel_Left.Controls.Add(this.lbl_PBranchName);
            this.panel_Left.Controls.Add(this.lbl_PersonalName);
            this.panel_Left.Controls.Add(this.lbl_Welcome);
            this.panel_Left.Controls.Add(this.panel_PersonalInfo);
            this.panel_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_Left.Location = new System.Drawing.Point(0, 148);
            this.panel_Left.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_Left.Name = "panel_Left";
            this.panel_Left.Size = new System.Drawing.Size(400, 542);
            this.panel_Left.TabIndex = 1;
            // 
            // panel_MM_Buttons
            // 
            this.panel_MM_Buttons.Controls.Add(this.button_MoneyTransfer);
            this.panel_MM_Buttons.Controls.Add(this.button_AccountT);
            this.panel_MM_Buttons.Controls.Add(this.button_CustomerT);
            this.panel_MM_Buttons.Controls.Add(this.button_MainMenu);
            this.panel_MM_Buttons.Location = new System.Drawing.Point(0, 129);
            this.panel_MM_Buttons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_MM_Buttons.Name = "panel_MM_Buttons";
            this.panel_MM_Buttons.Size = new System.Drawing.Size(400, 399);
            this.panel_MM_Buttons.TabIndex = 2;
            // 
            // button_MoneyTransfer
            // 
            this.button_MoneyTransfer.FlatAppearance.BorderSize = 0;
            this.button_MoneyTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MoneyTransfer.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MoneyTransfer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MoneyTransfer.Location = new System.Drawing.Point(0, 240);
            this.button_MoneyTransfer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_MoneyTransfer.Name = "button_MoneyTransfer";
            this.button_MoneyTransfer.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.button_MoneyTransfer.Size = new System.Drawing.Size(400, 62);
            this.button_MoneyTransfer.TabIndex = 3;
            this.button_MoneyTransfer.Text = "Money Transfer";
            this.button_MoneyTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_MoneyTransfer.UseVisualStyleBackColor = true;
            this.button_MoneyTransfer.Click += new System.EventHandler(this.button_MoneyTransfer_Click);
            // 
            // button_AccountT
            // 
            this.button_AccountT.FlatAppearance.BorderSize = 0;
            this.button_AccountT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_AccountT.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_AccountT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_AccountT.Location = new System.Drawing.Point(0, 178);
            this.button_AccountT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_AccountT.Name = "button_AccountT";
            this.button_AccountT.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.button_AccountT.Size = new System.Drawing.Size(400, 62);
            this.button_AccountT.TabIndex = 2;
            this.button_AccountT.Text = "Account Transactions";
            this.button_AccountT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_AccountT.UseVisualStyleBackColor = true;
            this.button_AccountT.Click += new System.EventHandler(this.button_AccountT_Click);
            // 
            // button_CustomerT
            // 
            this.button_CustomerT.FlatAppearance.BorderSize = 0;
            this.button_CustomerT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_CustomerT.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_CustomerT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_CustomerT.Location = new System.Drawing.Point(0, 117);
            this.button_CustomerT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_CustomerT.Name = "button_CustomerT";
            this.button_CustomerT.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.button_CustomerT.Size = new System.Drawing.Size(400, 62);
            this.button_CustomerT.TabIndex = 1;
            this.button_CustomerT.Text = "Customer Transactions";
            this.button_CustomerT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_CustomerT.UseVisualStyleBackColor = true;
            this.button_CustomerT.Click += new System.EventHandler(this.button_CustomerT_Click);
            // 
            // button_MainMenu
            // 
            this.button_MainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button_MainMenu.FlatAppearance.BorderSize = 0;
            this.button_MainMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MainMenu.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MainMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MainMenu.Location = new System.Drawing.Point(0, 55);
            this.button_MainMenu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_MainMenu.Name = "button_MainMenu";
            this.button_MainMenu.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.button_MainMenu.Size = new System.Drawing.Size(400, 62);
            this.button_MainMenu.TabIndex = 0;
            this.button_MainMenu.Text = "Main Menu";
            this.button_MainMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_MainMenu.UseVisualStyleBackColor = false;
            this.button_MainMenu.Click += new System.EventHandler(this.button_MainMenu_Click);
            // 
            // lbl_PBranchName
            // 
            this.lbl_PBranchName.AutoSize = true;
            this.lbl_PBranchName.Font = new System.Drawing.Font("Open Sans", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_PBranchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_PBranchName.Location = new System.Drawing.Point(20, 92);
            this.lbl_PBranchName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_PBranchName.Name = "lbl_PBranchName";
            this.lbl_PBranchName.Size = new System.Drawing.Size(82, 15);
            this.lbl_PBranchName.TabIndex = 4;
            this.lbl_PBranchName.Text = "Branch Name";
            // 
            // lbl_PersonalName
            // 
            this.lbl_PersonalName.AutoSize = true;
            this.lbl_PersonalName.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_PersonalName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_PersonalName.Location = new System.Drawing.Point(20, 55);
            this.lbl_PersonalName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_PersonalName.Name = "lbl_PersonalName";
            this.lbl_PersonalName.Size = new System.Drawing.Size(155, 27);
            this.lbl_PersonalName.TabIndex = 3;
            this.lbl_PersonalName.Text = "Personal Name";
            // 
            // lbl_Welcome
            // 
            this.lbl_Welcome.AutoSize = true;
            this.lbl_Welcome.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Welcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.lbl_Welcome.Location = new System.Drawing.Point(20, 18);
            this.lbl_Welcome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Welcome.Name = "lbl_Welcome";
            this.lbl_Welcome.Size = new System.Drawing.Size(104, 27);
            this.lbl_Welcome.TabIndex = 2;
            this.lbl_Welcome.Text = "Welcome,";
            // 
            // panel_PersonalInfo
            // 
            this.panel_PersonalInfo.Location = new System.Drawing.Point(4, 4);
            this.panel_PersonalInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_PersonalInfo.Name = "panel_PersonalInfo";
            this.panel_PersonalInfo.Size = new System.Drawing.Size(392, 123);
            this.panel_PersonalInfo.TabIndex = 1;
            // 
            // panelMainMenu
            // 
            this.panelMainMenu.Controls.Add(this.groupBox_MM_ExchangeRates);
            this.panelMainMenu.Controls.Add(this.groupBox_MM_QuickStats);
            this.panelMainMenu.Controls.Add(this.DGW_MM_LastActions);
            this.panelMainMenu.Controls.Add(this.label_MM_LatestTransfers);
            this.panelMainMenu.Controls.Add(this.groupBox_MM_QuickAccess);
            this.panelMainMenu.Location = new System.Drawing.Point(413, 160);
            this.panelMainMenu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelMainMenu.Name = "panelMainMenu";
            this.panelMainMenu.Size = new System.Drawing.Size(887, 517);
            this.panelMainMenu.TabIndex = 2;
            // 
            // groupBox_MM_ExchangeRates
            // 
            this.groupBox_MM_ExchangeRates.Controls.Add(this.button1);
            this.groupBox_MM_ExchangeRates.Controls.Add(this.MM_GPBV);
            this.groupBox_MM_ExchangeRates.Controls.Add(this.MM_USDV);
            this.groupBox_MM_ExchangeRates.Controls.Add(this.MM_EURV);
            this.groupBox_MM_ExchangeRates.Controls.Add(this.label_MM_GPB);
            this.groupBox_MM_ExchangeRates.Controls.Add(this.label_MM_USD);
            this.groupBox_MM_ExchangeRates.Controls.Add(this.label_MM_EUR);
            this.groupBox_MM_ExchangeRates.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_MM_ExchangeRates.ForeColor = System.Drawing.Color.White;
            this.groupBox_MM_ExchangeRates.Location = new System.Drawing.Point(12, 25);
            this.groupBox_MM_ExchangeRates.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_MM_ExchangeRates.Name = "groupBox_MM_ExchangeRates";
            this.groupBox_MM_ExchangeRates.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_MM_ExchangeRates.Size = new System.Drawing.Size(239, 263);
            this.groupBox_MM_ExchangeRates.TabIndex = 13;
            this.groupBox_MM_ExchangeRates.TabStop = false;
            this.groupBox_MM_ExchangeRates.Text = "Exchange Rates";
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Open Sans", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1, 212);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(233, 49);
            this.button1.TabIndex = 8;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MM_GPBV
            // 
            this.MM_GPBV.AutoSize = true;
            this.MM_GPBV.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MM_GPBV.ForeColor = System.Drawing.Color.White;
            this.MM_GPBV.Location = new System.Drawing.Point(99, 174);
            this.MM_GPBV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MM_GPBV.Name = "MM_GPBV";
            this.MM_GPBV.Size = new System.Drawing.Size(50, 27);
            this.MM_GPBV.TabIndex = 17;
            this.MM_GPBV.Text = "0 TL";
            // 
            // MM_USDV
            // 
            this.MM_USDV.AutoSize = true;
            this.MM_USDV.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MM_USDV.ForeColor = System.Drawing.Color.White;
            this.MM_USDV.Location = new System.Drawing.Point(99, 53);
            this.MM_USDV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MM_USDV.Name = "MM_USDV";
            this.MM_USDV.Size = new System.Drawing.Size(50, 27);
            this.MM_USDV.TabIndex = 15;
            this.MM_USDV.Text = "0 TL";
            // 
            // MM_EURV
            // 
            this.MM_EURV.AutoSize = true;
            this.MM_EURV.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MM_EURV.ForeColor = System.Drawing.Color.White;
            this.MM_EURV.Location = new System.Drawing.Point(99, 113);
            this.MM_EURV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MM_EURV.Name = "MM_EURV";
            this.MM_EURV.Size = new System.Drawing.Size(45, 27);
            this.MM_EURV.TabIndex = 16;
            this.MM_EURV.Text = "0TL";
            // 
            // label_MM_GPB
            // 
            this.label_MM_GPB.AutoSize = true;
            this.label_MM_GPB.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_GPB.ForeColor = System.Drawing.Color.White;
            this.label_MM_GPB.Location = new System.Drawing.Point(21, 174);
            this.label_MM_GPB.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_GPB.Name = "label_MM_GPB";
            this.label_MM_GPB.Size = new System.Drawing.Size(61, 27);
            this.label_MM_GPB.TabIndex = 14;
            this.label_MM_GPB.Text = "GPB :";
            // 
            // label_MM_USD
            // 
            this.label_MM_USD.AutoSize = true;
            this.label_MM_USD.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_USD.ForeColor = System.Drawing.Color.White;
            this.label_MM_USD.Location = new System.Drawing.Point(21, 53);
            this.label_MM_USD.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_USD.Name = "label_MM_USD";
            this.label_MM_USD.Size = new System.Drawing.Size(60, 27);
            this.label_MM_USD.TabIndex = 12;
            this.label_MM_USD.Text = "USD :";
            // 
            // label_MM_EUR
            // 
            this.label_MM_EUR.AutoSize = true;
            this.label_MM_EUR.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_EUR.ForeColor = System.Drawing.Color.White;
            this.label_MM_EUR.Location = new System.Drawing.Point(23, 113);
            this.label_MM_EUR.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_EUR.Name = "label_MM_EUR";
            this.label_MM_EUR.Size = new System.Drawing.Size(60, 27);
            this.label_MM_EUR.TabIndex = 13;
            this.label_MM_EUR.Text = "EUR :";
            // 
            // groupBox_MM_QuickStats
            // 
            this.groupBox_MM_QuickStats.Controls.Add(this.MM_DailyMoneyVolume);
            this.groupBox_MM_QuickStats.Controls.Add(this.MM_DailyTransactions);
            this.groupBox_MM_QuickStats.Controls.Add(this.MM_TotalCustomersV);
            this.groupBox_MM_QuickStats.Controls.Add(this.label_MM_DailyMoneyVolume);
            this.groupBox_MM_QuickStats.Controls.Add(this.label_MM_DailyTransactions);
            this.groupBox_MM_QuickStats.Controls.Add(this.label_MM_TotalCustomers);
            this.groupBox_MM_QuickStats.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_MM_QuickStats.ForeColor = System.Drawing.Color.White;
            this.groupBox_MM_QuickStats.Location = new System.Drawing.Point(13, 295);
            this.groupBox_MM_QuickStats.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_MM_QuickStats.Name = "groupBox_MM_QuickStats";
            this.groupBox_MM_QuickStats.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_MM_QuickStats.Size = new System.Drawing.Size(467, 209);
            this.groupBox_MM_QuickStats.TabIndex = 6;
            this.groupBox_MM_QuickStats.TabStop = false;
            this.groupBox_MM_QuickStats.Text = "Quick Stats";
            // 
            // MM_DailyMoneyVolume
            // 
            this.MM_DailyMoneyVolume.AutoSize = true;
            this.MM_DailyMoneyVolume.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MM_DailyMoneyVolume.ForeColor = System.Drawing.Color.White;
            this.MM_DailyMoneyVolume.Location = new System.Drawing.Point(280, 144);
            this.MM_DailyMoneyVolume.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MM_DailyMoneyVolume.Name = "MM_DailyMoneyVolume";
            this.MM_DailyMoneyVolume.Size = new System.Drawing.Size(50, 27);
            this.MM_DailyMoneyVolume.TabIndex = 11;
            this.MM_DailyMoneyVolume.Text = "0 TL";
            // 
            // MM_DailyTransactions
            // 
            this.MM_DailyTransactions.AutoSize = true;
            this.MM_DailyTransactions.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MM_DailyTransactions.ForeColor = System.Drawing.Color.White;
            this.MM_DailyTransactions.Location = new System.Drawing.Point(280, 100);
            this.MM_DailyTransactions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MM_DailyTransactions.Name = "MM_DailyTransactions";
            this.MM_DailyTransactions.Size = new System.Drawing.Size(23, 27);
            this.MM_DailyTransactions.TabIndex = 10;
            this.MM_DailyTransactions.Text = "0";
            // 
            // MM_TotalCustomersV
            // 
            this.MM_TotalCustomersV.AutoSize = true;
            this.MM_TotalCustomersV.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MM_TotalCustomersV.ForeColor = System.Drawing.Color.White;
            this.MM_TotalCustomersV.Location = new System.Drawing.Point(280, 55);
            this.MM_TotalCustomersV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MM_TotalCustomersV.Name = "MM_TotalCustomersV";
            this.MM_TotalCustomersV.Size = new System.Drawing.Size(23, 27);
            this.MM_TotalCustomersV.TabIndex = 9;
            this.MM_TotalCustomersV.Text = "0";
            // 
            // label_MM_DailyMoneyVolume
            // 
            this.label_MM_DailyMoneyVolume.AutoSize = true;
            this.label_MM_DailyMoneyVolume.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_DailyMoneyVolume.ForeColor = System.Drawing.Color.White;
            this.label_MM_DailyMoneyVolume.Location = new System.Drawing.Point(5, 144);
            this.label_MM_DailyMoneyVolume.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_DailyMoneyVolume.Name = "label_MM_DailyMoneyVolume";
            this.label_MM_DailyMoneyVolume.Size = new System.Drawing.Size(211, 27);
            this.label_MM_DailyMoneyVolume.TabIndex = 8;
            this.label_MM_DailyMoneyVolume.Text = "Daily Money Volume:";
            // 
            // label_MM_DailyTransactions
            // 
            this.label_MM_DailyTransactions.AutoSize = true;
            this.label_MM_DailyTransactions.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_DailyTransactions.ForeColor = System.Drawing.Color.White;
            this.label_MM_DailyTransactions.Location = new System.Drawing.Point(33, 100);
            this.label_MM_DailyTransactions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_DailyTransactions.Name = "label_MM_DailyTransactions";
            this.label_MM_DailyTransactions.Size = new System.Drawing.Size(190, 27);
            this.label_MM_DailyTransactions.TabIndex = 7;
            this.label_MM_DailyTransactions.Text = "Daily Transactions:";
            // 
            // label_MM_TotalCustomers
            // 
            this.label_MM_TotalCustomers.AutoSize = true;
            this.label_MM_TotalCustomers.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_TotalCustomers.ForeColor = System.Drawing.Color.White;
            this.label_MM_TotalCustomers.Location = new System.Drawing.Point(59, 55);
            this.label_MM_TotalCustomers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_TotalCustomers.Name = "label_MM_TotalCustomers";
            this.label_MM_TotalCustomers.Size = new System.Drawing.Size(171, 27);
            this.label_MM_TotalCustomers.TabIndex = 6;
            this.label_MM_TotalCustomers.Text = "Total Customers:";
            // 
            // DGW_MM_LastActions
            // 
            this.DGW_MM_LastActions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGW_MM_LastActions.Location = new System.Drawing.Point(488, 55);
            this.DGW_MM_LastActions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DGW_MM_LastActions.Name = "DGW_MM_LastActions";
            this.DGW_MM_LastActions.RowHeadersWidth = 51;
            this.DGW_MM_LastActions.Size = new System.Drawing.Size(395, 449);
            this.DGW_MM_LastActions.TabIndex = 0;
            // 
            // label_MM_LatestTransfers
            // 
            this.label_MM_LatestTransfers.AutoSize = true;
            this.label_MM_LatestTransfers.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MM_LatestTransfers.ForeColor = System.Drawing.Color.White;
            this.label_MM_LatestTransfers.Location = new System.Drawing.Point(481, 18);
            this.label_MM_LatestTransfers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MM_LatestTransfers.Name = "label_MM_LatestTransfers";
            this.label_MM_LatestTransfers.Size = new System.Drawing.Size(163, 27);
            this.label_MM_LatestTransfers.TabIndex = 5;
            this.label_MM_LatestTransfers.Text = "Latest Transfers";
            // 
            // groupBox_MM_QuickAccess
            // 
            this.groupBox_MM_QuickAccess.Controls.Add(this.button_MM_Deposit);
            this.groupBox_MM_QuickAccess.Controls.Add(this.button_MM_SearchCustomer);
            this.groupBox_MM_QuickAccess.Controls.Add(this.button_MM_OpenAcc);
            this.groupBox_MM_QuickAccess.Controls.Add(this.button_MM_NewCustomer);
            this.groupBox_MM_QuickAccess.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_MM_QuickAccess.ForeColor = System.Drawing.Color.White;
            this.groupBox_MM_QuickAccess.Location = new System.Drawing.Point(259, 25);
            this.groupBox_MM_QuickAccess.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_MM_QuickAccess.Name = "groupBox_MM_QuickAccess";
            this.groupBox_MM_QuickAccess.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_MM_QuickAccess.Size = new System.Drawing.Size(221, 263);
            this.groupBox_MM_QuickAccess.TabIndex = 12;
            this.groupBox_MM_QuickAccess.TabStop = false;
            this.groupBox_MM_QuickAccess.Text = "Quick Access";
            // 
            // button_MM_Deposit
            // 
            this.button_MM_Deposit.FlatAppearance.BorderSize = 0;
            this.button_MM_Deposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MM_Deposit.Font = new System.Drawing.Font("Open Sans", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MM_Deposit.ForeColor = System.Drawing.Color.White;
            this.button_MM_Deposit.Location = new System.Drawing.Point(4, 193);
            this.button_MM_Deposit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_MM_Deposit.Name = "button_MM_Deposit";
            this.button_MM_Deposit.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button_MM_Deposit.Size = new System.Drawing.Size(213, 49);
            this.button_MM_Deposit.TabIndex = 7;
            this.button_MM_Deposit.Text = "Deposit";
            this.button_MM_Deposit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_MM_Deposit.UseVisualStyleBackColor = true;
            this.button_MM_Deposit.Click += new System.EventHandler(this.button_MM_Deposit_Click);
            // 
            // button_MM_SearchCustomer
            // 
            this.button_MM_SearchCustomer.FlatAppearance.BorderSize = 0;
            this.button_MM_SearchCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MM_SearchCustomer.Font = new System.Drawing.Font("Open Sans", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MM_SearchCustomer.ForeColor = System.Drawing.Color.White;
            this.button_MM_SearchCustomer.Location = new System.Drawing.Point(4, 46);
            this.button_MM_SearchCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_MM_SearchCustomer.Name = "button_MM_SearchCustomer";
            this.button_MM_SearchCustomer.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button_MM_SearchCustomer.Size = new System.Drawing.Size(213, 49);
            this.button_MM_SearchCustomer.TabIndex = 4;
            this.button_MM_SearchCustomer.Text = "Search Customer";
            this.button_MM_SearchCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_MM_SearchCustomer.UseVisualStyleBackColor = true;
            this.button_MM_SearchCustomer.Click += new System.EventHandler(this.button_MM_SearchCustomer_Click);
            // 
            // button_MM_OpenAcc
            // 
            this.button_MM_OpenAcc.FlatAppearance.BorderSize = 0;
            this.button_MM_OpenAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MM_OpenAcc.Font = new System.Drawing.Font("Open Sans", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MM_OpenAcc.ForeColor = System.Drawing.Color.White;
            this.button_MM_OpenAcc.Location = new System.Drawing.Point(4, 144);
            this.button_MM_OpenAcc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_MM_OpenAcc.Name = "button_MM_OpenAcc";
            this.button_MM_OpenAcc.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button_MM_OpenAcc.Size = new System.Drawing.Size(213, 49);
            this.button_MM_OpenAcc.TabIndex = 6;
            this.button_MM_OpenAcc.Text = "Open Account";
            this.button_MM_OpenAcc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_MM_OpenAcc.UseVisualStyleBackColor = true;
            this.button_MM_OpenAcc.Click += new System.EventHandler(this.button_MM_OpenAcc_Click);
            // 
            // button_MM_NewCustomer
            // 
            this.button_MM_NewCustomer.FlatAppearance.BorderSize = 0;
            this.button_MM_NewCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MM_NewCustomer.Font = new System.Drawing.Font("Open Sans", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MM_NewCustomer.ForeColor = System.Drawing.Color.White;
            this.button_MM_NewCustomer.Location = new System.Drawing.Point(4, 95);
            this.button_MM_NewCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_MM_NewCustomer.Name = "button_MM_NewCustomer";
            this.button_MM_NewCustomer.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button_MM_NewCustomer.Size = new System.Drawing.Size(213, 49);
            this.button_MM_NewCustomer.TabIndex = 5;
            this.button_MM_NewCustomer.Text = "New Customer";
            this.button_MM_NewCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_MM_NewCustomer.UseVisualStyleBackColor = true;
            this.button_MM_NewCustomer.Click += new System.EventHandler(this.button_MM_NewCustomer_Click);
            // 
            // panel_AccTransActions
            // 
            this.panel_AccTransActions.Controls.Add(this.panel_AT_Buttons);
            this.panel_AccTransActions.Controls.Add(this.groupBox_AT_Filter);
            this.panel_AccTransActions.Controls.Add(this.DGW_AT_FilterAcc);
            this.panel_AccTransActions.Location = new System.Drawing.Point(413, 160);
            this.panel_AccTransActions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_AccTransActions.Name = "panel_AccTransActions";
            this.panel_AccTransActions.Size = new System.Drawing.Size(887, 517);
            this.panel_AccTransActions.TabIndex = 15;
            // 
            // panel_AT_Buttons
            // 
            this.panel_AT_Buttons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel_AT_Buttons.Controls.Add(this.button_AT_ViewStatement);
            this.panel_AT_Buttons.Controls.Add(this.button_AT_ACTStatus);
            this.panel_AT_Buttons.Controls.Add(this.button_AT_OpenAcc);
            this.panel_AT_Buttons.Location = new System.Drawing.Point(7, 274);
            this.panel_AT_Buttons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_AT_Buttons.Name = "panel_AT_Buttons";
            this.panel_AT_Buttons.Size = new System.Drawing.Size(500, 230);
            this.panel_AT_Buttons.TabIndex = 8;
            // 
            // button_AT_ViewStatement
            // 
            this.button_AT_ViewStatement.FlatAppearance.BorderSize = 0;
            this.button_AT_ViewStatement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button_AT_ViewStatement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_AT_ViewStatement.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_AT_ViewStatement.ForeColor = System.Drawing.Color.White;
            this.button_AT_ViewStatement.Location = new System.Drawing.Point(0, 146);
            this.button_AT_ViewStatement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_AT_ViewStatement.Name = "button_AT_ViewStatement";
            this.button_AT_ViewStatement.Size = new System.Drawing.Size(500, 62);
            this.button_AT_ViewStatement.TabIndex = 3;
            this.button_AT_ViewStatement.Text = "View Statement";
            this.button_AT_ViewStatement.UseVisualStyleBackColor = true;
            this.button_AT_ViewStatement.Click += new System.EventHandler(this.button_AT_ViewStatement_Click);
            // 
            // button_AT_ACTStatus
            // 
            this.button_AT_ACTStatus.FlatAppearance.BorderSize = 0;
            this.button_AT_ACTStatus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button_AT_ACTStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_AT_ACTStatus.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_AT_ACTStatus.ForeColor = System.Drawing.Color.White;
            this.button_AT_ACTStatus.Location = new System.Drawing.Point(0, 82);
            this.button_AT_ACTStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_AT_ACTStatus.Name = "button_AT_ACTStatus";
            this.button_AT_ACTStatus.Size = new System.Drawing.Size(500, 62);
            this.button_AT_ACTStatus.TabIndex = 2;
            this.button_AT_ACTStatus.Text = "Change Activity Status";
            this.button_AT_ACTStatus.UseVisualStyleBackColor = true;
            this.button_AT_ACTStatus.Click += new System.EventHandler(this.button_AT_ACTStatus_Click);
            // 
            // button_AT_OpenAcc
            // 
            this.button_AT_OpenAcc.FlatAppearance.BorderSize = 0;
            this.button_AT_OpenAcc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button_AT_OpenAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_AT_OpenAcc.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_AT_OpenAcc.ForeColor = System.Drawing.Color.White;
            this.button_AT_OpenAcc.Location = new System.Drawing.Point(0, 18);
            this.button_AT_OpenAcc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_AT_OpenAcc.Name = "button_AT_OpenAcc";
            this.button_AT_OpenAcc.Size = new System.Drawing.Size(500, 62);
            this.button_AT_OpenAcc.TabIndex = 1;
            this.button_AT_OpenAcc.Text = "Open New Account";
            this.button_AT_OpenAcc.UseVisualStyleBackColor = true;
            this.button_AT_OpenAcc.Click += new System.EventHandler(this.button_AT_OpenAcc_Click);
            // 
            // groupBox_AT_Filter
            // 
            this.groupBox_AT_Filter.Controls.Add(this.dateTimePicker_AT_CreatedDateAcc);
            this.groupBox_AT_Filter.Controls.Add(this.button_AT_CLEAR);
            this.groupBox_AT_Filter.Controls.Add(this.radioButton_AT_Both);
            this.groupBox_AT_Filter.Controls.Add(this.radioButton_AT_NonActive);
            this.groupBox_AT_Filter.Controls.Add(this.radioButton_AT_Active);
            this.groupBox_AT_Filter.Controls.Add(this.label_AT_ActivityStatus);
            this.groupBox_AT_Filter.Controls.Add(this.lbl);
            this.groupBox_AT_Filter.Controls.Add(this.label16);
            this.groupBox_AT_Filter.Controls.Add(this.numericUpDown_AT_MIN);
            this.groupBox_AT_Filter.Controls.Add(this.numericUpDown_AT_MAX);
            this.groupBox_AT_Filter.Controls.Add(this.label_AT_CreatedDate);
            this.groupBox_AT_Filter.Controls.Add(this.textBox_AT_CustomersName);
            this.groupBox_AT_Filter.Controls.Add(this.label_AT_CustomersName);
            this.groupBox_AT_Filter.Controls.Add(this.textBox_AT_AccNo);
            this.groupBox_AT_Filter.Controls.Add(this.label_AT_AccountNumber);
            this.groupBox_AT_Filter.Controls.Add(this.textBox_AT_TCID);
            this.groupBox_AT_Filter.Controls.Add(this.label_AT_TCID);
            this.groupBox_AT_Filter.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_AT_Filter.ForeColor = System.Drawing.Color.White;
            this.groupBox_AT_Filter.Location = new System.Drawing.Point(521, -2);
            this.groupBox_AT_Filter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_AT_Filter.Name = "groupBox_AT_Filter";
            this.groupBox_AT_Filter.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_AT_Filter.Size = new System.Drawing.Size(352, 507);
            this.groupBox_AT_Filter.TabIndex = 7;
            this.groupBox_AT_Filter.TabStop = false;
            this.groupBox_AT_Filter.Text = "Search Accounts";
            // 
            // dateTimePicker_AT_CreatedDateAcc
            // 
            this.dateTimePicker_AT_CreatedDateAcc.Checked = false;
            this.dateTimePicker_AT_CreatedDateAcc.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePicker_AT_CreatedDateAcc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker_AT_CreatedDateAcc.Location = new System.Drawing.Point(20, 257);
            this.dateTimePicker_AT_CreatedDateAcc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePicker_AT_CreatedDateAcc.Name = "dateTimePicker_AT_CreatedDateAcc";
            this.dateTimePicker_AT_CreatedDateAcc.ShowCheckBox = true;
            this.dateTimePicker_AT_CreatedDateAcc.Size = new System.Drawing.Size(308, 25);
            this.dateTimePicker_AT_CreatedDateAcc.TabIndex = 21;
            this.dateTimePicker_AT_CreatedDateAcc.ValueChanged += new System.EventHandler(this.dateTimePicker_AT_CreatedDateAcc_ValueChanged);
            // 
            // button_AT_CLEAR
            // 
            this.button_AT_CLEAR.FlatAppearance.BorderSize = 2;
            this.button_AT_CLEAR.Font = new System.Drawing.Font("Open Sans ExtraBold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_AT_CLEAR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_AT_CLEAR.Location = new System.Drawing.Point(20, 426);
            this.button_AT_CLEAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_AT_CLEAR.Name = "button_AT_CLEAR";
            this.button_AT_CLEAR.Size = new System.Drawing.Size(309, 62);
            this.button_AT_CLEAR.TabIndex = 4;
            this.button_AT_CLEAR.Text = "CLEAR";
            this.button_AT_CLEAR.UseVisualStyleBackColor = true;
            this.button_AT_CLEAR.Click += new System.EventHandler(this.button_AT_CLEAR_Click);
            // 
            // radioButton_AT_Both
            // 
            this.radioButton_AT_Both.AutoSize = true;
            this.radioButton_AT_Both.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_AT_Both.Location = new System.Drawing.Point(251, 390);
            this.radioButton_AT_Both.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButton_AT_Both.Name = "radioButton_AT_Both";
            this.radioButton_AT_Both.Size = new System.Drawing.Size(59, 23);
            this.radioButton_AT_Both.TabIndex = 20;
            this.radioButton_AT_Both.TabStop = true;
            this.radioButton_AT_Both.Text = "Both";
            this.radioButton_AT_Both.UseVisualStyleBackColor = true;
            this.radioButton_AT_Both.CheckedChanged += new System.EventHandler(this.radioButton_AT_Both_CheckedChanged);
            // 
            // radioButton_AT_NonActive
            // 
            this.radioButton_AT_NonActive.AutoSize = true;
            this.radioButton_AT_NonActive.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_AT_NonActive.Location = new System.Drawing.Point(119, 390);
            this.radioButton_AT_NonActive.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButton_AT_NonActive.Name = "radioButton_AT_NonActive";
            this.radioButton_AT_NonActive.Size = new System.Drawing.Size(96, 23);
            this.radioButton_AT_NonActive.TabIndex = 19;
            this.radioButton_AT_NonActive.TabStop = true;
            this.radioButton_AT_NonActive.Text = "NonActive";
            this.radioButton_AT_NonActive.UseVisualStyleBackColor = true;
            this.radioButton_AT_NonActive.CheckedChanged += new System.EventHandler(this.radioButton_AT_NonActive_CheckedChanged);
            // 
            // radioButton_AT_Active
            // 
            this.radioButton_AT_Active.AutoSize = true;
            this.radioButton_AT_Active.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_AT_Active.Location = new System.Drawing.Point(20, 390);
            this.radioButton_AT_Active.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButton_AT_Active.Name = "radioButton_AT_Active";
            this.radioButton_AT_Active.Size = new System.Drawing.Size(68, 23);
            this.radioButton_AT_Active.TabIndex = 18;
            this.radioButton_AT_Active.TabStop = true;
            this.radioButton_AT_Active.Text = "Active";
            this.radioButton_AT_Active.UseVisualStyleBackColor = true;
            this.radioButton_AT_Active.CheckedChanged += new System.EventHandler(this.radioButton_AT_Active_CheckedChanged);
            // 
            // label_AT_ActivityStatus
            // 
            this.label_AT_ActivityStatus.AutoSize = true;
            this.label_AT_ActivityStatus.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AT_ActivityStatus.ForeColor = System.Drawing.Color.White;
            this.label_AT_ActivityStatus.Location = new System.Drawing.Point(15, 363);
            this.label_AT_ActivityStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_AT_ActivityStatus.Name = "label_AT_ActivityStatus";
            this.label_AT_ActivityStatus.Size = new System.Drawing.Size(104, 19);
            this.label_AT_ActivityStatus.TabIndex = 17;
            this.label_AT_ActivityStatus.Text = "Activity Status";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl.ForeColor = System.Drawing.Color.White;
            this.lbl.Location = new System.Drawing.Point(141, 325);
            this.lbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(13, 19);
            this.lbl.TabIndex = 16;
            this.lbl.Text = "-";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(13, 294);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(106, 19);
            this.label16.TabIndex = 15;
            this.label16.Text = "Balance Range";
            // 
            // numericUpDown_AT_MIN
            // 
            this.numericUpDown_AT_MIN.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDown_AT_MIN.Location = new System.Drawing.Point(19, 322);
            this.numericUpDown_AT_MIN.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numericUpDown_AT_MIN.Maximum = new decimal(new int[] {
            -159383553,
            46653770,
            5421,
            0});
            this.numericUpDown_AT_MIN.Name = "numericUpDown_AT_MIN";
            this.numericUpDown_AT_MIN.Size = new System.Drawing.Size(107, 25);
            this.numericUpDown_AT_MIN.TabIndex = 14;
            this.numericUpDown_AT_MIN.ValueChanged += new System.EventHandler(this.numericUpDown_AT_MIN_ValueChanged);
            // 
            // numericUpDown_AT_MAX
            // 
            this.numericUpDown_AT_MAX.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDown_AT_MAX.Location = new System.Drawing.Point(173, 322);
            this.numericUpDown_AT_MAX.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numericUpDown_AT_MAX.Maximum = new decimal(new int[] {
            -402653185,
            -1613725636,
            54210108,
            0});
            this.numericUpDown_AT_MAX.Name = "numericUpDown_AT_MAX";
            this.numericUpDown_AT_MAX.Size = new System.Drawing.Size(107, 25);
            this.numericUpDown_AT_MAX.TabIndex = 13;
            this.numericUpDown_AT_MAX.ValueChanged += new System.EventHandler(this.numericUpDown_AT_MAX_ValueChanged);
            // 
            // label_AT_CreatedDate
            // 
            this.label_AT_CreatedDate.AutoSize = true;
            this.label_AT_CreatedDate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AT_CreatedDate.ForeColor = System.Drawing.Color.White;
            this.label_AT_CreatedDate.Location = new System.Drawing.Point(13, 230);
            this.label_AT_CreatedDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_AT_CreatedDate.Name = "label_AT_CreatedDate";
            this.label_AT_CreatedDate.Size = new System.Drawing.Size(96, 19);
            this.label_AT_CreatedDate.TabIndex = 12;
            this.label_AT_CreatedDate.Text = "Created Date";
            // 
            // textBox_AT_CustomersName
            // 
            this.textBox_AT_CustomersName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_AT_CustomersName.Location = new System.Drawing.Point(19, 194);
            this.textBox_AT_CustomersName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_AT_CustomersName.Name = "textBox_AT_CustomersName";
            this.textBox_AT_CustomersName.Size = new System.Drawing.Size(309, 25);
            this.textBox_AT_CustomersName.TabIndex = 10;
            this.textBox_AT_CustomersName.TextChanged += new System.EventHandler(this.textBox_AT_CustomersName_TextChanged);
            // 
            // label_AT_CustomersName
            // 
            this.label_AT_CustomersName.AutoSize = true;
            this.label_AT_CustomersName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AT_CustomersName.ForeColor = System.Drawing.Color.White;
            this.label_AT_CustomersName.Location = new System.Drawing.Point(13, 170);
            this.label_AT_CustomersName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_AT_CustomersName.Name = "label_AT_CustomersName";
            this.label_AT_CustomersName.Size = new System.Drawing.Size(125, 19);
            this.label_AT_CustomersName.TabIndex = 9;
            this.label_AT_CustomersName.Text = "Costumer\'s Name";
            // 
            // textBox_AT_AccNo
            // 
            this.textBox_AT_AccNo.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_AT_AccNo.Location = new System.Drawing.Point(19, 133);
            this.textBox_AT_AccNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_AT_AccNo.Name = "textBox_AT_AccNo";
            this.textBox_AT_AccNo.Size = new System.Drawing.Size(309, 25);
            this.textBox_AT_AccNo.TabIndex = 8;
            this.textBox_AT_AccNo.TextChanged += new System.EventHandler(this.textBox_AT_AccNo_TextChanged);
            // 
            // label_AT_AccountNumber
            // 
            this.label_AT_AccountNumber.AutoSize = true;
            this.label_AT_AccountNumber.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AT_AccountNumber.ForeColor = System.Drawing.Color.White;
            this.label_AT_AccountNumber.Location = new System.Drawing.Point(13, 108);
            this.label_AT_AccountNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_AT_AccountNumber.Name = "label_AT_AccountNumber";
            this.label_AT_AccountNumber.Size = new System.Drawing.Size(122, 19);
            this.label_AT_AccountNumber.TabIndex = 7;
            this.label_AT_AccountNumber.Text = "Account Number";
            // 
            // textBox_AT_TCID
            // 
            this.textBox_AT_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_AT_TCID.Location = new System.Drawing.Point(19, 70);
            this.textBox_AT_TCID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_AT_TCID.Name = "textBox_AT_TCID";
            this.textBox_AT_TCID.Size = new System.Drawing.Size(309, 25);
            this.textBox_AT_TCID.TabIndex = 6;
            this.textBox_AT_TCID.TextChanged += new System.EventHandler(this.textBox_AT_TCID_TextChanged);
            // 
            // label_AT_TCID
            // 
            this.label_AT_TCID.AutoSize = true;
            this.label_AT_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_AT_TCID.ForeColor = System.Drawing.Color.White;
            this.label_AT_TCID.Location = new System.Drawing.Point(13, 46);
            this.label_AT_TCID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_AT_TCID.Name = "label_AT_TCID";
            this.label_AT_TCID.Size = new System.Drawing.Size(42, 19);
            this.label_AT_TCID.TabIndex = 5;
            this.label_AT_TCID.Text = "TC ID";
            // 
            // DGW_AT_FilterAcc
            // 
            this.DGW_AT_FilterAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGW_AT_FilterAcc.Location = new System.Drawing.Point(7, 12);
            this.DGW_AT_FilterAcc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DGW_AT_FilterAcc.Name = "DGW_AT_FilterAcc";
            this.DGW_AT_FilterAcc.RowHeadersWidth = 51;
            this.DGW_AT_FilterAcc.Size = new System.Drawing.Size(500, 255);
            this.DGW_AT_FilterAcc.TabIndex = 0;
            // 
            // panel_MoneyTransfer
            // 
            this.panel_MoneyTransfer.Controls.Add(this.button_MT_Confirm);
            this.panel_MoneyTransfer.Controls.Add(this.groupBox_MT_Details);
            this.panel_MoneyTransfer.Controls.Add(this.groupBox_MT_Receiver);
            this.panel_MoneyTransfer.Controls.Add(this.groupBox_MT_Sender);
            this.panel_MoneyTransfer.Controls.Add(this.button_MT_Deposit);
            this.panel_MoneyTransfer.Controls.Add(this.button_MT_Withdraw);
            this.panel_MoneyTransfer.Controls.Add(this.button_MT_MoneyTransfer);
            this.panel_MoneyTransfer.Location = new System.Drawing.Point(413, 160);
            this.panel_MoneyTransfer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_MoneyTransfer.Name = "panel_MoneyTransfer";
            this.panel_MoneyTransfer.Size = new System.Drawing.Size(887, 517);
            this.panel_MoneyTransfer.TabIndex = 16;
            // 
            // button_MT_Confirm
            // 
            this.button_MT_Confirm.Font = new System.Drawing.Font("Open Sans", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MT_Confirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MT_Confirm.Location = new System.Drawing.Point(604, 430);
            this.button_MT_Confirm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_MT_Confirm.Name = "button_MT_Confirm";
            this.button_MT_Confirm.Size = new System.Drawing.Size(269, 74);
            this.button_MT_Confirm.TabIndex = 15;
            this.button_MT_Confirm.Text = "Confirm";
            this.button_MT_Confirm.UseVisualStyleBackColor = true;
            this.button_MT_Confirm.Click += new System.EventHandler(this.button_MT_Confirm_Click);
            // 
            // groupBox_MT_Details
            // 
            this.groupBox_MT_Details.Controls.Add(this.label_MT_FeeVal);
            this.groupBox_MT_Details.Controls.Add(this.richTextBox_MT_Desc);
            this.groupBox_MT_Details.Controls.Add(this.label_MT_Amount);
            this.groupBox_MT_Details.Controls.Add(this.label_MT_Fee);
            this.groupBox_MT_Details.Controls.Add(this.textBox_MT_Amount);
            this.groupBox_MT_Details.Controls.Add(this.label_MT_Desc);
            this.groupBox_MT_Details.Font = new System.Drawing.Font("Open Sans", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_MT_Details.ForeColor = System.Drawing.Color.White;
            this.groupBox_MT_Details.Location = new System.Drawing.Point(604, 80);
            this.groupBox_MT_Details.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_MT_Details.Name = "groupBox_MT_Details";
            this.groupBox_MT_Details.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_MT_Details.Size = new System.Drawing.Size(269, 331);
            this.groupBox_MT_Details.TabIndex = 5;
            this.groupBox_MT_Details.TabStop = false;
            this.groupBox_MT_Details.Text = "Details";
            // 
            // label_MT_FeeVal
            // 
            this.label_MT_FeeVal.AutoSize = true;
            this.label_MT_FeeVal.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_FeeVal.Location = new System.Drawing.Point(173, 286);
            this.label_MT_FeeVal.Name = "label_MT_FeeVal";
            this.label_MT_FeeVal.Size = new System.Drawing.Size(32, 17);
            this.label_MT_FeeVal.TabIndex = 20;
            this.label_MT_FeeVal.Text = "0 TL";
            // 
            // richTextBox_MT_Desc
            // 
            this.richTextBox_MT_Desc.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.richTextBox_MT_Desc.Location = new System.Drawing.Point(21, 138);
            this.richTextBox_MT_Desc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.richTextBox_MT_Desc.Name = "richTextBox_MT_Desc";
            this.richTextBox_MT_Desc.Size = new System.Drawing.Size(223, 125);
            this.richTextBox_MT_Desc.TabIndex = 19;
            this.richTextBox_MT_Desc.Text = "";
            // 
            // label_MT_Amount
            // 
            this.label_MT_Amount.AutoSize = true;
            this.label_MT_Amount.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_Amount.Location = new System.Drawing.Point(21, 39);
            this.label_MT_Amount.Name = "label_MT_Amount";
            this.label_MT_Amount.Size = new System.Drawing.Size(63, 19);
            this.label_MT_Amount.TabIndex = 13;
            this.label_MT_Amount.Text = "Amount";
            // 
            // label_MT_Fee
            // 
            this.label_MT_Fee.AutoSize = true;
            this.label_MT_Fee.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_Fee.Location = new System.Drawing.Point(21, 286);
            this.label_MT_Fee.Name = "label_MT_Fee";
            this.label_MT_Fee.Size = new System.Drawing.Size(105, 17);
            this.label_MT_Fee.TabIndex = 17;
            this.label_MT_Fee.Text = "Transaction Fee:";
            // 
            // textBox_MT_Amount
            // 
            this.textBox_MT_Amount.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_Amount.Location = new System.Drawing.Point(21, 69);
            this.textBox_MT_Amount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_Amount.Name = "textBox_MT_Amount";
            this.textBox_MT_Amount.Size = new System.Drawing.Size(220, 25);
            this.textBox_MT_Amount.TabIndex = 14;
            this.textBox_MT_Amount.TextChanged += new System.EventHandler(this.textBox_MT_Amount_TextChanged);
            // 
            // label_MT_Desc
            // 
            this.label_MT_Desc.AutoSize = true;
            this.label_MT_Desc.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_Desc.Location = new System.Drawing.Point(21, 111);
            this.label_MT_Desc.Name = "label_MT_Desc";
            this.label_MT_Desc.Size = new System.Drawing.Size(85, 19);
            this.label_MT_Desc.TabIndex = 15;
            this.label_MT_Desc.Text = "Description";
            // 
            // groupBox_MT_Receiver
            // 
            this.groupBox_MT_Receiver.Controls.Add(this.button_MT_InquiryReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.label_MT_AccTypeReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.comboBox_MT_AccTypeReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.textBox_MT_BankName);
            this.groupBox_MT_Receiver.Controls.Add(this.label_MT_BankName);
            this.groupBox_MT_Receiver.Controls.Add(this.textBox_MT_FullNameReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.label_MT_FullNameReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.textBox_MT_AccNoReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.label_MT_AccNoReceiver);
            this.groupBox_MT_Receiver.Controls.Add(this.label_MT_TransferType);
            this.groupBox_MT_Receiver.Controls.Add(this.radioButton_MT_EFT);
            this.groupBox_MT_Receiver.Controls.Add(this.radioButton_MT_HalkbankAcc);
            this.groupBox_MT_Receiver.Font = new System.Drawing.Font("Open Sans", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_MT_Receiver.ForeColor = System.Drawing.Color.White;
            this.groupBox_MT_Receiver.Location = new System.Drawing.Point(309, 80);
            this.groupBox_MT_Receiver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_MT_Receiver.Name = "groupBox_MT_Receiver";
            this.groupBox_MT_Receiver.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_MT_Receiver.Size = new System.Drawing.Size(269, 425);
            this.groupBox_MT_Receiver.TabIndex = 4;
            this.groupBox_MT_Receiver.TabStop = false;
            this.groupBox_MT_Receiver.Text = "Receiver";
            // 
            // button_MT_InquiryReceiver
            // 
            this.button_MT_InquiryReceiver.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MT_InquiryReceiver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MT_InquiryReceiver.Location = new System.Drawing.Point(24, 363);
            this.button_MT_InquiryReceiver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_MT_InquiryReceiver.Name = "button_MT_InquiryReceiver";
            this.button_MT_InquiryReceiver.Size = new System.Drawing.Size(221, 42);
            this.button_MT_InquiryReceiver.TabIndex = 13;
            this.button_MT_InquiryReceiver.Text = "Inquiry";
            this.button_MT_InquiryReceiver.UseVisualStyleBackColor = true;
            this.button_MT_InquiryReceiver.Click += new System.EventHandler(this.button_MT_InquiryReceiver_Click);
            // 
            // label_MT_AccTypeReceiver
            // 
            this.label_MT_AccTypeReceiver.AutoSize = true;
            this.label_MT_AccTypeReceiver.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_AccTypeReceiver.Location = new System.Drawing.Point(24, 233);
            this.label_MT_AccTypeReceiver.Name = "label_MT_AccTypeReceiver";
            this.label_MT_AccTypeReceiver.Size = new System.Drawing.Size(88, 17);
            this.label_MT_AccTypeReceiver.TabIndex = 14;
            this.label_MT_AccTypeReceiver.Text = "Account Type";
            // 
            // comboBox_MT_AccTypeReceiver
            // 
            this.comboBox_MT_AccTypeReceiver.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox_MT_AccTypeReceiver.FormattingEnabled = true;
            this.comboBox_MT_AccTypeReceiver.Location = new System.Drawing.Point(24, 257);
            this.comboBox_MT_AccTypeReceiver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBox_MT_AccTypeReceiver.Name = "comboBox_MT_AccTypeReceiver";
            this.comboBox_MT_AccTypeReceiver.Size = new System.Drawing.Size(219, 27);
            this.comboBox_MT_AccTypeReceiver.TabIndex = 13;
            // 
            // textBox_MT_BankName
            // 
            this.textBox_MT_BankName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_BankName.Location = new System.Drawing.Point(24, 319);
            this.textBox_MT_BankName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_BankName.Name = "textBox_MT_BankName";
            this.textBox_MT_BankName.Size = new System.Drawing.Size(220, 25);
            this.textBox_MT_BankName.TabIndex = 9;
            // 
            // label_MT_BankName
            // 
            this.label_MT_BankName.AutoSize = true;
            this.label_MT_BankName.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_BankName.Location = new System.Drawing.Point(24, 294);
            this.label_MT_BankName.Name = "label_MT_BankName";
            this.label_MT_BankName.Size = new System.Drawing.Size(77, 17);
            this.label_MT_BankName.TabIndex = 8;
            this.label_MT_BankName.Text = "Bank Name";
            // 
            // textBox_MT_FullNameReceiver
            // 
            this.textBox_MT_FullNameReceiver.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_FullNameReceiver.Location = new System.Drawing.Point(24, 198);
            this.textBox_MT_FullNameReceiver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_FullNameReceiver.Name = "textBox_MT_FullNameReceiver";
            this.textBox_MT_FullNameReceiver.Size = new System.Drawing.Size(220, 25);
            this.textBox_MT_FullNameReceiver.TabIndex = 7;
            // 
            // label_MT_FullNameReceiver
            // 
            this.label_MT_FullNameReceiver.AutoSize = true;
            this.label_MT_FullNameReceiver.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_FullNameReceiver.Location = new System.Drawing.Point(24, 174);
            this.label_MT_FullNameReceiver.Name = "label_MT_FullNameReceiver";
            this.label_MT_FullNameReceiver.Size = new System.Drawing.Size(70, 17);
            this.label_MT_FullNameReceiver.TabIndex = 6;
            this.label_MT_FullNameReceiver.Text = "Full Name";
            // 
            // textBox_MT_AccNoReceiver
            // 
            this.textBox_MT_AccNoReceiver.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_AccNoReceiver.Location = new System.Drawing.Point(24, 139);
            this.textBox_MT_AccNoReceiver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_AccNoReceiver.Name = "textBox_MT_AccNoReceiver";
            this.textBox_MT_AccNoReceiver.Size = new System.Drawing.Size(220, 25);
            this.textBox_MT_AccNoReceiver.TabIndex = 5;
            // 
            // label_MT_AccNoReceiver
            // 
            this.label_MT_AccNoReceiver.AutoSize = true;
            this.label_MT_AccNoReceiver.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_AccNoReceiver.Location = new System.Drawing.Point(24, 114);
            this.label_MT_AccNoReceiver.Name = "label_MT_AccNoReceiver";
            this.label_MT_AccNoReceiver.Size = new System.Drawing.Size(144, 17);
            this.label_MT_AccNoReceiver.TabIndex = 4;
            this.label_MT_AccNoReceiver.Text = "Account Number/IBAN";
            // 
            // label_MT_TransferType
            // 
            this.label_MT_TransferType.AutoSize = true;
            this.label_MT_TransferType.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_TransferType.Location = new System.Drawing.Point(24, 42);
            this.label_MT_TransferType.Name = "label_MT_TransferType";
            this.label_MT_TransferType.Size = new System.Drawing.Size(99, 19);
            this.label_MT_TransferType.TabIndex = 2;
            this.label_MT_TransferType.Text = "Transfer Type";
            // 
            // radioButton_MT_EFT
            // 
            this.radioButton_MT_EFT.AutoSize = true;
            this.radioButton_MT_EFT.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_MT_EFT.Location = new System.Drawing.Point(24, 86);
            this.radioButton_MT_EFT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radioButton_MT_EFT.Name = "radioButton_MT_EFT";
            this.radioButton_MT_EFT.Size = new System.Drawing.Size(85, 23);
            this.radioButton_MT_EFT.TabIndex = 1;
            this.radioButton_MT_EFT.TabStop = true;
            this.radioButton_MT_EFT.Text = "EFT/FAST";
            this.radioButton_MT_EFT.UseVisualStyleBackColor = true;
            this.radioButton_MT_EFT.CheckedChanged += new System.EventHandler(this.radioButton_MT_EFT_CheckedChanged);
            // 
            // radioButton_MT_HalkbankAcc
            // 
            this.radioButton_MT_HalkbankAcc.AutoSize = true;
            this.radioButton_MT_HalkbankAcc.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_MT_HalkbankAcc.Location = new System.Drawing.Point(24, 63);
            this.radioButton_MT_HalkbankAcc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radioButton_MT_HalkbankAcc.Name = "radioButton_MT_HalkbankAcc";
            this.radioButton_MT_HalkbankAcc.Size = new System.Drawing.Size(148, 23);
            this.radioButton_MT_HalkbankAcc.TabIndex = 0;
            this.radioButton_MT_HalkbankAcc.TabStop = true;
            this.radioButton_MT_HalkbankAcc.Text = "Halkbank Account";
            this.radioButton_MT_HalkbankAcc.UseVisualStyleBackColor = true;
            this.radioButton_MT_HalkbankAcc.CheckedChanged += new System.EventHandler(this.radioButton_MT_HalkbankAcc_CheckedChanged);
            // 
            // groupBox_MT_Sender
            // 
            this.groupBox_MT_Sender.Controls.Add(this.label_MT_InfoSender);
            this.groupBox_MT_Sender.Controls.Add(this.button_MT_InquirySender);
            this.groupBox_MT_Sender.Controls.Add(this.label_MT_AvaBalance);
            this.groupBox_MT_Sender.Controls.Add(this.textBox_MT_AvaBalance);
            this.groupBox_MT_Sender.Controls.Add(this.label_MT_AccountNumberSender);
            this.groupBox_MT_Sender.Controls.Add(this.comboBox_MT_AccNumberSender);
            this.groupBox_MT_Sender.Controls.Add(this.textBox_MT_FullNameSender);
            this.groupBox_MT_Sender.Controls.Add(this.label_MT_FullNameSender);
            this.groupBox_MT_Sender.Controls.Add(this.textBox_MT_TCID);
            this.groupBox_MT_Sender.Controls.Add(this.label_MT_TCID);
            this.groupBox_MT_Sender.Font = new System.Drawing.Font("Open Sans", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_MT_Sender.ForeColor = System.Drawing.Color.White;
            this.groupBox_MT_Sender.Location = new System.Drawing.Point(20, 80);
            this.groupBox_MT_Sender.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_MT_Sender.Name = "groupBox_MT_Sender";
            this.groupBox_MT_Sender.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_MT_Sender.Size = new System.Drawing.Size(269, 423);
            this.groupBox_MT_Sender.TabIndex = 3;
            this.groupBox_MT_Sender.TabStop = false;
            this.groupBox_MT_Sender.Text = "Sender";
            // 
            // label_MT_InfoSender
            // 
            this.label_MT_InfoSender.AutoSize = true;
            this.label_MT_InfoSender.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_InfoSender.Location = new System.Drawing.Point(23, 54);
            this.label_MT_InfoSender.Name = "label_MT_InfoSender";
            this.label_MT_InfoSender.Size = new System.Drawing.Size(100, 17);
            this.label_MT_InfoSender.TabIndex = 13;
            this.label_MT_InfoSender.Text = "Please enter TC";
            // 
            // button_MT_InquirySender
            // 
            this.button_MT_InquirySender.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MT_InquirySender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MT_InquirySender.Location = new System.Drawing.Point(20, 363);
            this.button_MT_InquirySender.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_MT_InquirySender.Name = "button_MT_InquirySender";
            this.button_MT_InquirySender.Size = new System.Drawing.Size(224, 42);
            this.button_MT_InquirySender.TabIndex = 6;
            this.button_MT_InquirySender.Text = "Inquiry";
            this.button_MT_InquirySender.UseVisualStyleBackColor = true;
            this.button_MT_InquirySender.Click += new System.EventHandler(this.button_MT_InquirySender_Click);
            // 
            // label_MT_AvaBalance
            // 
            this.label_MT_AvaBalance.AutoSize = true;
            this.label_MT_AvaBalance.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_AvaBalance.Location = new System.Drawing.Point(23, 274);
            this.label_MT_AvaBalance.Name = "label_MT_AvaBalance";
            this.label_MT_AvaBalance.Size = new System.Drawing.Size(114, 17);
            this.label_MT_AvaBalance.TabIndex = 12;
            this.label_MT_AvaBalance.Text = "Available Balance";
            // 
            // textBox_MT_AvaBalance
            // 
            this.textBox_MT_AvaBalance.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_AvaBalance.Location = new System.Drawing.Point(21, 300);
            this.textBox_MT_AvaBalance.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_AvaBalance.Name = "textBox_MT_AvaBalance";
            this.textBox_MT_AvaBalance.ReadOnly = true;
            this.textBox_MT_AvaBalance.Size = new System.Drawing.Size(219, 25);
            this.textBox_MT_AvaBalance.TabIndex = 11;
            // 
            // label_MT_AccountNumberSender
            // 
            this.label_MT_AccountNumberSender.AutoSize = true;
            this.label_MT_AccountNumberSender.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_AccountNumberSender.Location = new System.Drawing.Point(23, 210);
            this.label_MT_AccountNumberSender.Name = "label_MT_AccountNumberSender";
            this.label_MT_AccountNumberSender.Size = new System.Drawing.Size(109, 17);
            this.label_MT_AccountNumberSender.TabIndex = 7;
            this.label_MT_AccountNumberSender.Text = "Account Number";
            // 
            // comboBox_MT_AccNumberSender
            // 
            this.comboBox_MT_AccNumberSender.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox_MT_AccNumberSender.FormattingEnabled = true;
            this.comboBox_MT_AccNumberSender.Location = new System.Drawing.Point(23, 235);
            this.comboBox_MT_AccNumberSender.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBox_MT_AccNumberSender.Name = "comboBox_MT_AccNumberSender";
            this.comboBox_MT_AccNumberSender.Size = new System.Drawing.Size(219, 27);
            this.comboBox_MT_AccNumberSender.TabIndex = 6;
            this.comboBox_MT_AccNumberSender.SelectedIndexChanged += new System.EventHandler(this.comboBox_MT_AccNumberSender_SelectedIndexChanged);
            // 
            // textBox_MT_FullNameSender
            // 
            this.textBox_MT_FullNameSender.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_FullNameSender.Location = new System.Drawing.Point(23, 172);
            this.textBox_MT_FullNameSender.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_FullNameSender.Name = "textBox_MT_FullNameSender";
            this.textBox_MT_FullNameSender.ReadOnly = true;
            this.textBox_MT_FullNameSender.Size = new System.Drawing.Size(220, 25);
            this.textBox_MT_FullNameSender.TabIndex = 5;
            // 
            // label_MT_FullNameSender
            // 
            this.label_MT_FullNameSender.AutoSize = true;
            this.label_MT_FullNameSender.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_FullNameSender.Location = new System.Drawing.Point(23, 149);
            this.label_MT_FullNameSender.Name = "label_MT_FullNameSender";
            this.label_MT_FullNameSender.Size = new System.Drawing.Size(70, 17);
            this.label_MT_FullNameSender.TabIndex = 4;
            this.label_MT_FullNameSender.Text = "Full Name";
            // 
            // textBox_MT_TCID
            // 
            this.textBox_MT_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_MT_TCID.Location = new System.Drawing.Point(23, 110);
            this.textBox_MT_TCID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MT_TCID.Name = "textBox_MT_TCID";
            this.textBox_MT_TCID.Size = new System.Drawing.Size(220, 25);
            this.textBox_MT_TCID.TabIndex = 1;
            // 
            // label_MT_TCID
            // 
            this.label_MT_TCID.AutoSize = true;
            this.label_MT_TCID.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_MT_TCID.Location = new System.Drawing.Point(23, 91);
            this.label_MT_TCID.Name = "label_MT_TCID";
            this.label_MT_TCID.Size = new System.Drawing.Size(39, 17);
            this.label_MT_TCID.TabIndex = 0;
            this.label_MT_TCID.Text = "TC ID";
            // 
            // button_MT_Deposit
            // 
            this.button_MT_Deposit.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MT_Deposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MT_Deposit.Location = new System.Drawing.Point(309, 20);
            this.button_MT_Deposit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_MT_Deposit.Name = "button_MT_Deposit";
            this.button_MT_Deposit.Size = new System.Drawing.Size(269, 55);
            this.button_MT_Deposit.TabIndex = 2;
            this.button_MT_Deposit.Text = "Deposit";
            this.button_MT_Deposit.UseVisualStyleBackColor = true;
            this.button_MT_Deposit.Click += new System.EventHandler(this.button_MT_Deposit_Click);
            // 
            // button_MT_Withdraw
            // 
            this.button_MT_Withdraw.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MT_Withdraw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MT_Withdraw.Location = new System.Drawing.Point(597, 20);
            this.button_MT_Withdraw.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_MT_Withdraw.Name = "button_MT_Withdraw";
            this.button_MT_Withdraw.Size = new System.Drawing.Size(269, 55);
            this.button_MT_Withdraw.TabIndex = 1;
            this.button_MT_Withdraw.Text = "Withdraw";
            this.button_MT_Withdraw.UseVisualStyleBackColor = true;
            this.button_MT_Withdraw.Click += new System.EventHandler(this.button_MT_Withdraw_Click);
            // 
            // button_MT_MoneyTransfer
            // 
            this.button_MT_MoneyTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_MT_MoneyTransfer.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_MT_MoneyTransfer.ForeColor = System.Drawing.Color.White;
            this.button_MT_MoneyTransfer.Location = new System.Drawing.Point(20, 20);
            this.button_MT_MoneyTransfer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_MT_MoneyTransfer.Name = "button_MT_MoneyTransfer";
            this.button_MT_MoneyTransfer.Size = new System.Drawing.Size(269, 55);
            this.button_MT_MoneyTransfer.TabIndex = 0;
            this.button_MT_MoneyTransfer.Text = "Money Transfer";
            this.button_MT_MoneyTransfer.UseVisualStyleBackColor = false;
            this.button_MT_MoneyTransfer.Click += new System.EventHandler(this.button_MT_MoneyTransfer_Click);
            // 
            // panel_CustomerTransactions
            // 
            this.panel_CustomerTransactions.Controls.Add(this.panel_CT_Buttons);
            this.panel_CustomerTransactions.Controls.Add(this.groupBox_CT_SearchAcc);
            this.panel_CustomerTransactions.Controls.Add(this.dataGridView_CT);
            this.panel_CustomerTransactions.Location = new System.Drawing.Point(413, 160);
            this.panel_CustomerTransactions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_CustomerTransactions.Name = "panel_CustomerTransactions";
            this.panel_CustomerTransactions.Size = new System.Drawing.Size(887, 517);
            this.panel_CustomerTransactions.TabIndex = 16;
            // 
            // panel_CT_Buttons
            // 
            this.panel_CT_Buttons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel_CT_Buttons.Controls.Add(this.button_CT_ViewAcc);
            this.panel_CT_Buttons.Controls.Add(this.button_CT_UpdateCustomer);
            this.panel_CT_Buttons.Controls.Add(this.button_CT_AddCustomer);
            this.panel_CT_Buttons.Location = new System.Drawing.Point(7, 274);
            this.panel_CT_Buttons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_CT_Buttons.Name = "panel_CT_Buttons";
            this.panel_CT_Buttons.Size = new System.Drawing.Size(500, 230);
            this.panel_CT_Buttons.TabIndex = 8;
            // 
            // button_CT_ViewAcc
            // 
            this.button_CT_ViewAcc.FlatAppearance.BorderSize = 0;
            this.button_CT_ViewAcc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button_CT_ViewAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_CT_ViewAcc.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_CT_ViewAcc.ForeColor = System.Drawing.Color.White;
            this.button_CT_ViewAcc.Location = new System.Drawing.Point(0, 146);
            this.button_CT_ViewAcc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_CT_ViewAcc.Name = "button_CT_ViewAcc";
            this.button_CT_ViewAcc.Size = new System.Drawing.Size(500, 62);
            this.button_CT_ViewAcc.TabIndex = 3;
            this.button_CT_ViewAcc.Text = "View Account";
            this.button_CT_ViewAcc.UseVisualStyleBackColor = true;
            this.button_CT_ViewAcc.Click += new System.EventHandler(this.button_CT_ViewAcc_Click);
            // 
            // button_CT_UpdateCustomer
            // 
            this.button_CT_UpdateCustomer.FlatAppearance.BorderSize = 0;
            this.button_CT_UpdateCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button_CT_UpdateCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_CT_UpdateCustomer.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_CT_UpdateCustomer.ForeColor = System.Drawing.Color.White;
            this.button_CT_UpdateCustomer.Location = new System.Drawing.Point(0, 82);
            this.button_CT_UpdateCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_CT_UpdateCustomer.Name = "button_CT_UpdateCustomer";
            this.button_CT_UpdateCustomer.Size = new System.Drawing.Size(500, 62);
            this.button_CT_UpdateCustomer.TabIndex = 2;
            this.button_CT_UpdateCustomer.Text = "Update Customer";
            this.button_CT_UpdateCustomer.UseVisualStyleBackColor = true;
            this.button_CT_UpdateCustomer.Click += new System.EventHandler(this.button_CT_UpdateCustomer_Click);
            // 
            // button_CT_AddCustomer
            // 
            this.button_CT_AddCustomer.FlatAppearance.BorderSize = 0;
            this.button_CT_AddCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button_CT_AddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_CT_AddCustomer.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_CT_AddCustomer.ForeColor = System.Drawing.Color.White;
            this.button_CT_AddCustomer.Location = new System.Drawing.Point(0, 18);
            this.button_CT_AddCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_CT_AddCustomer.Name = "button_CT_AddCustomer";
            this.button_CT_AddCustomer.Size = new System.Drawing.Size(500, 62);
            this.button_CT_AddCustomer.TabIndex = 1;
            this.button_CT_AddCustomer.Text = "Add New Customer";
            this.button_CT_AddCustomer.UseVisualStyleBackColor = true;
            this.button_CT_AddCustomer.Click += new System.EventHandler(this.button_CT_AddCustomer_Click);
            // 
            // groupBox_CT_SearchAcc
            // 
            this.groupBox_CT_SearchAcc.Controls.Add(this.textBox_CT_Email);
            this.groupBox_CT_SearchAcc.Controls.Add(this.textBox_CT_Phone);
            this.groupBox_CT_SearchAcc.Controls.Add(this.button_CT_Clear);
            this.groupBox_CT_SearchAcc.Controls.Add(this.radioButton_CT_Both);
            this.groupBox_CT_SearchAcc.Controls.Add(this.radioButton_CT_NonActive);
            this.groupBox_CT_SearchAcc.Controls.Add(this.radioButton_CT_Active);
            this.groupBox_CT_SearchAcc.Controls.Add(this.label_CT_ActStatus);
            this.groupBox_CT_SearchAcc.Controls.Add(this.label_CT_Email);
            this.groupBox_CT_SearchAcc.Controls.Add(this.label_CT_CustPhone);
            this.groupBox_CT_SearchAcc.Controls.Add(this.textBox_CT_Surname);
            this.groupBox_CT_SearchAcc.Controls.Add(this.label_CT_Surname);
            this.groupBox_CT_SearchAcc.Controls.Add(this.textBox_CT_Name);
            this.groupBox_CT_SearchAcc.Controls.Add(this.label_CT_Name);
            this.groupBox_CT_SearchAcc.Controls.Add(this.textBox_CT_TCID);
            this.groupBox_CT_SearchAcc.Controls.Add(this.label_CT_TCID);
            this.groupBox_CT_SearchAcc.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox_CT_SearchAcc.ForeColor = System.Drawing.Color.White;
            this.groupBox_CT_SearchAcc.Location = new System.Drawing.Point(521, -2);
            this.groupBox_CT_SearchAcc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_CT_SearchAcc.Name = "groupBox_CT_SearchAcc";
            this.groupBox_CT_SearchAcc.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_CT_SearchAcc.Size = new System.Drawing.Size(352, 507);
            this.groupBox_CT_SearchAcc.TabIndex = 7;
            this.groupBox_CT_SearchAcc.TabStop = false;
            this.groupBox_CT_SearchAcc.Text = "Search Customers";
            // 
            // textBox_CT_Email
            // 
            this.textBox_CT_Email.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_CT_Email.Location = new System.Drawing.Point(20, 321);
            this.textBox_CT_Email.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_CT_Email.Name = "textBox_CT_Email";
            this.textBox_CT_Email.Size = new System.Drawing.Size(309, 25);
            this.textBox_CT_Email.TabIndex = 22;
            this.textBox_CT_Email.TextChanged += new System.EventHandler(this.SearchBox_TextChanged_CustomersT);
            // 
            // textBox_CT_Phone
            // 
            this.textBox_CT_Phone.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_CT_Phone.Location = new System.Drawing.Point(19, 260);
            this.textBox_CT_Phone.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_CT_Phone.Name = "textBox_CT_Phone";
            this.textBox_CT_Phone.Size = new System.Drawing.Size(309, 25);
            this.textBox_CT_Phone.TabIndex = 21;
            this.textBox_CT_Phone.TextChanged += new System.EventHandler(this.SearchBox_TextChanged_CustomersT);
            // 
            // button_CT_Clear
            // 
            this.button_CT_Clear.FlatAppearance.BorderSize = 2;
            this.button_CT_Clear.Font = new System.Drawing.Font("Open Sans ExtraBold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button_CT_Clear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.button_CT_Clear.Location = new System.Drawing.Point(20, 426);
            this.button_CT_Clear.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_CT_Clear.Name = "button_CT_Clear";
            this.button_CT_Clear.Size = new System.Drawing.Size(309, 62);
            this.button_CT_Clear.TabIndex = 4;
            this.button_CT_Clear.Text = "CLEAR";
            this.button_CT_Clear.UseVisualStyleBackColor = true;
            this.button_CT_Clear.Click += new System.EventHandler(this.button_CT_Clear_Click);
            // 
            // radioButton_CT_Both
            // 
            this.radioButton_CT_Both.AutoSize = true;
            this.radioButton_CT_Both.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_CT_Both.Location = new System.Drawing.Point(251, 390);
            this.radioButton_CT_Both.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButton_CT_Both.Name = "radioButton_CT_Both";
            this.radioButton_CT_Both.Size = new System.Drawing.Size(59, 23);
            this.radioButton_CT_Both.TabIndex = 20;
            this.radioButton_CT_Both.TabStop = true;
            this.radioButton_CT_Both.Text = "Both";
            this.radioButton_CT_Both.UseVisualStyleBackColor = true;
            this.radioButton_CT_Both.CheckedChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            this.radioButton_CT_Both.TextChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            // 
            // radioButton_CT_NonActive
            // 
            this.radioButton_CT_NonActive.AutoSize = true;
            this.radioButton_CT_NonActive.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_CT_NonActive.Location = new System.Drawing.Point(119, 390);
            this.radioButton_CT_NonActive.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButton_CT_NonActive.Name = "radioButton_CT_NonActive";
            this.radioButton_CT_NonActive.Size = new System.Drawing.Size(96, 23);
            this.radioButton_CT_NonActive.TabIndex = 19;
            this.radioButton_CT_NonActive.TabStop = true;
            this.radioButton_CT_NonActive.Text = "NonActive";
            this.radioButton_CT_NonActive.UseVisualStyleBackColor = true;
            this.radioButton_CT_NonActive.CheckedChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            this.radioButton_CT_NonActive.TextChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            // 
            // radioButton_CT_Active
            // 
            this.radioButton_CT_Active.AutoSize = true;
            this.radioButton_CT_Active.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioButton_CT_Active.Location = new System.Drawing.Point(20, 390);
            this.radioButton_CT_Active.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButton_CT_Active.Name = "radioButton_CT_Active";
            this.radioButton_CT_Active.Size = new System.Drawing.Size(68, 23);
            this.radioButton_CT_Active.TabIndex = 18;
            this.radioButton_CT_Active.TabStop = true;
            this.radioButton_CT_Active.Text = "Active";
            this.radioButton_CT_Active.UseVisualStyleBackColor = true;
            this.radioButton_CT_Active.CheckedChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            this.radioButton_CT_Active.TextChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            // 
            // label_CT_ActStatus
            // 
            this.label_CT_ActStatus.AutoSize = true;
            this.label_CT_ActStatus.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_CT_ActStatus.ForeColor = System.Drawing.Color.White;
            this.label_CT_ActStatus.Location = new System.Drawing.Point(15, 363);
            this.label_CT_ActStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_CT_ActStatus.Name = "label_CT_ActStatus";
            this.label_CT_ActStatus.Size = new System.Drawing.Size(104, 19);
            this.label_CT_ActStatus.TabIndex = 17;
            this.label_CT_ActStatus.Text = "Activity Status";
            // 
            // label_CT_Email
            // 
            this.label_CT_Email.AutoSize = true;
            this.label_CT_Email.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_CT_Email.ForeColor = System.Drawing.Color.White;
            this.label_CT_Email.Location = new System.Drawing.Point(13, 294);
            this.label_CT_Email.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_CT_Email.Name = "label_CT_Email";
            this.label_CT_Email.Size = new System.Drawing.Size(49, 19);
            this.label_CT_Email.TabIndex = 15;
            this.label_CT_Email.Text = "E-mail";
            // 
            // label_CT_CustPhone
            // 
            this.label_CT_CustPhone.AutoSize = true;
            this.label_CT_CustPhone.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_CT_CustPhone.ForeColor = System.Drawing.Color.White;
            this.label_CT_CustPhone.Location = new System.Drawing.Point(13, 230);
            this.label_CT_CustPhone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_CT_CustPhone.Name = "label_CT_CustPhone";
            this.label_CT_CustPhone.Size = new System.Drawing.Size(118, 19);
            this.label_CT_CustPhone.TabIndex = 12;
            this.label_CT_CustPhone.Text = "Customer Phone";
            // 
            // textBox_CT_Surname
            // 
            this.textBox_CT_Surname.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_CT_Surname.Location = new System.Drawing.Point(19, 194);
            this.textBox_CT_Surname.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_CT_Surname.Name = "textBox_CT_Surname";
            this.textBox_CT_Surname.Size = new System.Drawing.Size(309, 25);
            this.textBox_CT_Surname.TabIndex = 10;
            this.textBox_CT_Surname.TextChanged += new System.EventHandler(this.SearchBox_TextChanged_CustomersT);
            // 
            // label_CT_Surname
            // 
            this.label_CT_Surname.AutoSize = true;
            this.label_CT_Surname.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_CT_Surname.ForeColor = System.Drawing.Color.White;
            this.label_CT_Surname.Location = new System.Drawing.Point(13, 170);
            this.label_CT_Surname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_CT_Surname.Name = "label_CT_Surname";
            this.label_CT_Surname.Size = new System.Drawing.Size(69, 19);
            this.label_CT_Surname.TabIndex = 9;
            this.label_CT_Surname.Text = "Surname";
            // 
            // textBox_CT_Name
            // 
            this.textBox_CT_Name.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_CT_Name.Location = new System.Drawing.Point(19, 133);
            this.textBox_CT_Name.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_CT_Name.Name = "textBox_CT_Name";
            this.textBox_CT_Name.Size = new System.Drawing.Size(309, 25);
            this.textBox_CT_Name.TabIndex = 8;
            this.textBox_CT_Name.TextChanged += new System.EventHandler(this.SearchBox_TextChanged_CustomersT);
            // 
            // label_CT_Name
            // 
            this.label_CT_Name.AutoSize = true;
            this.label_CT_Name.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_CT_Name.ForeColor = System.Drawing.Color.White;
            this.label_CT_Name.Location = new System.Drawing.Point(13, 108);
            this.label_CT_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_CT_Name.Name = "label_CT_Name";
            this.label_CT_Name.Size = new System.Drawing.Size(49, 19);
            this.label_CT_Name.TabIndex = 7;
            this.label_CT_Name.Text = "Name";
            // 
            // textBox_CT_TCID
            // 
            this.textBox_CT_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_CT_TCID.Location = new System.Drawing.Point(19, 70);
            this.textBox_CT_TCID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_CT_TCID.Name = "textBox_CT_TCID";
            this.textBox_CT_TCID.Size = new System.Drawing.Size(309, 25);
            this.textBox_CT_TCID.TabIndex = 6;
            this.textBox_CT_TCID.TextChanged += new System.EventHandler(this.SearchBox_TextChanged_CustomersT);
            // 
            // label_CT_TCID
            // 
            this.label_CT_TCID.AutoSize = true;
            this.label_CT_TCID.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_CT_TCID.ForeColor = System.Drawing.Color.White;
            this.label_CT_TCID.Location = new System.Drawing.Point(13, 46);
            this.label_CT_TCID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_CT_TCID.Name = "label_CT_TCID";
            this.label_CT_TCID.Size = new System.Drawing.Size(42, 19);
            this.label_CT_TCID.TabIndex = 5;
            this.label_CT_TCID.Text = "TC ID";
            // 
            // dataGridView_CT
            // 
            this.dataGridView_CT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_CT.Location = new System.Drawing.Point(7, 12);
            this.dataGridView_CT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView_CT.Name = "dataGridView_CT";
            this.dataGridView_CT.RowHeadersWidth = 51;
            this.dataGridView_CT.Size = new System.Drawing.Size(500, 255);
            this.dataGridView_CT.TabIndex = 0;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(150)))));
            this.ClientSize = new System.Drawing.Size(1312, 690);
            this.Controls.Add(this.panel_Left);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelMainMenu);
            this.Controls.Add(this.panel_CustomerTransactions);
            this.Controls.Add(this.panel_AccTransActions);
            this.Controls.Add(this.panel_MoneyTransfer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard Form";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img_Halkbank)).EndInit();
            this.panel_Left.ResumeLayout(false);
            this.panel_Left.PerformLayout();
            this.panel_MM_Buttons.ResumeLayout(false);
            this.panelMainMenu.ResumeLayout(false);
            this.panelMainMenu.PerformLayout();
            this.groupBox_MM_ExchangeRates.ResumeLayout(false);
            this.groupBox_MM_ExchangeRates.PerformLayout();
            this.groupBox_MM_QuickStats.ResumeLayout(false);
            this.groupBox_MM_QuickStats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGW_MM_LastActions)).EndInit();
            this.groupBox_MM_QuickAccess.ResumeLayout(false);
            this.panel_AccTransActions.ResumeLayout(false);
            this.panel_AT_Buttons.ResumeLayout(false);
            this.groupBox_AT_Filter.ResumeLayout(false);
            this.groupBox_AT_Filter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_AT_MIN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_AT_MAX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGW_AT_FilterAcc)).EndInit();
            this.panel_MoneyTransfer.ResumeLayout(false);
            this.groupBox_MT_Details.ResumeLayout(false);
            this.groupBox_MT_Details.PerformLayout();
            this.groupBox_MT_Receiver.ResumeLayout(false);
            this.groupBox_MT_Receiver.PerformLayout();
            this.groupBox_MT_Sender.ResumeLayout(false);
            this.groupBox_MT_Sender.PerformLayout();
            this.panel_CustomerTransactions.ResumeLayout(false);
            this.panel_CT_Buttons.ResumeLayout(false);
            this.groupBox_CT_SearchAcc.ResumeLayout(false);
            this.groupBox_CT_SearchAcc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CT)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox img_Halkbank;
        private System.Windows.Forms.Panel panel_Left;
        private System.Windows.Forms.Label lbl_OMS;
        private System.Windows.Forms.Label lbl_Welcome;
        private System.Windows.Forms.Label lbl_PBranchName;
        private System.Windows.Forms.Label lbl_PersonalName;
        private System.Windows.Forms.Panel panel_MM_Buttons;
        private System.Windows.Forms.Button button_MainMenu;
        private System.Windows.Forms.Panel panel_PersonalInfo;
        private System.Windows.Forms.Button button_MoneyTransfer;
        private System.Windows.Forms.Button button_AccountT;
        private System.Windows.Forms.Button button_CustomerT;
        private System.Windows.Forms.Panel panelMainMenu;
        private System.Windows.Forms.Label label_MM_LatestTransfers;
        private System.Windows.Forms.DataGridView DGW_MM_LastActions;
        private System.Windows.Forms.GroupBox groupBox_MM_QuickStats;
        private System.Windows.Forms.Label label_MM_DailyMoneyVolume;
        private System.Windows.Forms.Label label_MM_DailyTransactions;
        private System.Windows.Forms.Label label_MM_TotalCustomers;
        private System.Windows.Forms.Label MM_DailyMoneyVolume;
        private System.Windows.Forms.Label MM_DailyTransactions;
        private System.Windows.Forms.Label MM_TotalCustomersV;
        private System.Windows.Forms.GroupBox groupBox_MM_ExchangeRates;
        private System.Windows.Forms.Label MM_GPBV;
        private System.Windows.Forms.Label MM_USDV;
        private System.Windows.Forms.Label MM_EURV;
        private System.Windows.Forms.Label label_MM_GPB;
        private System.Windows.Forms.Label label_MM_USD;
        private System.Windows.Forms.Label label_MM_EUR;
        private System.Windows.Forms.GroupBox groupBox_MM_QuickAccess;
        private System.Windows.Forms.Button button_MM_Deposit;
        private System.Windows.Forms.Button button_MM_SearchCustomer;
        private System.Windows.Forms.Button button_MM_OpenAcc;
        private System.Windows.Forms.Button button_MM_NewCustomer;
        private System.Windows.Forms.Panel panel_AccTransActions;
        private System.Windows.Forms.Panel panel_AT_Buttons;
        private System.Windows.Forms.Button button_AT_ViewStatement;
        private System.Windows.Forms.Button button_AT_ACTStatus;
        private System.Windows.Forms.Button button_AT_OpenAcc;
        private System.Windows.Forms.GroupBox groupBox_AT_Filter;
        private System.Windows.Forms.Button button_AT_CLEAR;
        private System.Windows.Forms.RadioButton radioButton_AT_Both;
        private System.Windows.Forms.RadioButton radioButton_AT_NonActive;
        private System.Windows.Forms.RadioButton radioButton_AT_Active;
        private System.Windows.Forms.Label label_AT_ActivityStatus;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown numericUpDown_AT_MIN;
        private System.Windows.Forms.NumericUpDown numericUpDown_AT_MAX;
        private System.Windows.Forms.Label label_AT_CreatedDate;
        private System.Windows.Forms.TextBox textBox_AT_CustomersName;
        private System.Windows.Forms.Label label_AT_CustomersName;
        private System.Windows.Forms.TextBox textBox_AT_AccNo;
        private System.Windows.Forms.Label label_AT_AccountNumber;
        private System.Windows.Forms.TextBox textBox_AT_TCID;
        private System.Windows.Forms.Label label_AT_TCID;
        private System.Windows.Forms.DataGridView DGW_AT_FilterAcc;
        private System.Windows.Forms.DateTimePicker dateTimePicker_AT_CreatedDateAcc;
        private System.Windows.Forms.Panel panel_MoneyTransfer;
        private System.Windows.Forms.Button button_MT_MoneyTransfer;
        private System.Windows.Forms.GroupBox groupBox_MT_Details;
        private System.Windows.Forms.GroupBox groupBox_MT_Receiver;
        private System.Windows.Forms.GroupBox groupBox_MT_Sender;
        private System.Windows.Forms.Label label_MT_TCID;
        private System.Windows.Forms.Button button_MT_Deposit;
        private System.Windows.Forms.Button button_MT_Withdraw;
        private System.Windows.Forms.Label label_MT_AccountNumberSender;
        private System.Windows.Forms.ComboBox comboBox_MT_AccNumberSender;
        private System.Windows.Forms.TextBox textBox_MT_FullNameSender;
        private System.Windows.Forms.Label label_MT_FullNameSender;
        private System.Windows.Forms.TextBox textBox_MT_TCID;
        private System.Windows.Forms.Label label_MT_AvaBalance;
        private System.Windows.Forms.TextBox textBox_MT_AvaBalance;
        private System.Windows.Forms.TextBox textBox_MT_AccNoReceiver;
        private System.Windows.Forms.Label label_MT_AccNoReceiver;
        private System.Windows.Forms.Label label_MT_TransferType;
        private System.Windows.Forms.RadioButton radioButton_MT_EFT;
        private System.Windows.Forms.RadioButton radioButton_MT_HalkbankAcc;
        private System.Windows.Forms.TextBox textBox_MT_BankName;
        private System.Windows.Forms.Label label_MT_BankName;
        private System.Windows.Forms.TextBox textBox_MT_FullNameReceiver;
        private System.Windows.Forms.Label label_MT_FullNameReceiver;
        private System.Windows.Forms.Button button_MT_InquiryReceiver;
        private System.Windows.Forms.Label label_MT_AccTypeReceiver;
        private System.Windows.Forms.ComboBox comboBox_MT_AccTypeReceiver;
        private System.Windows.Forms.Button button_MT_InquirySender;
        private System.Windows.Forms.RichTextBox richTextBox_MT_Desc;
        private System.Windows.Forms.Label label_MT_Amount;
        private System.Windows.Forms.Label label_MT_Fee;
        private System.Windows.Forms.TextBox textBox_MT_Amount;
        private System.Windows.Forms.Label label_MT_Desc;
        private System.Windows.Forms.Button button_MT_Confirm;
        private System.Windows.Forms.Label label_MT_FeeVal;
        private System.Windows.Forms.Panel panel_CustomerTransactions;
        private System.Windows.Forms.Panel panel_CT_Buttons;
        private System.Windows.Forms.Button button_CT_ViewAcc;
        private System.Windows.Forms.Button button_CT_UpdateCustomer;
        private System.Windows.Forms.Button button_CT_AddCustomer;
        private System.Windows.Forms.GroupBox groupBox_CT_SearchAcc;
        private System.Windows.Forms.Button button_CT_Clear;
        private System.Windows.Forms.RadioButton radioButton_CT_Both;
        private System.Windows.Forms.RadioButton radioButton_CT_NonActive;
        private System.Windows.Forms.RadioButton radioButton_CT_Active;
        private System.Windows.Forms.Label label_CT_ActStatus;
        private System.Windows.Forms.Label label_CT_Email;
        private System.Windows.Forms.TextBox textBox_CT_Surname;
        private System.Windows.Forms.Label label_CT_Surname;
        private System.Windows.Forms.TextBox textBox_CT_Name;
        private System.Windows.Forms.Label label_CT_Name;
        private System.Windows.Forms.TextBox textBox_CT_TCID;
        private System.Windows.Forms.Label label_CT_TCID;
        private System.Windows.Forms.DataGridView dataGridView_CT;
        private System.Windows.Forms.Label label_CT_CustPhone;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox_CT_Email;
        private System.Windows.Forms.TextBox textBox_CT_Phone;
        private System.Windows.Forms.Label label_MT_InfoSender;
    }
}