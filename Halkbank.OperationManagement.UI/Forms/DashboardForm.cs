using Halkbank.OperationManagement.Business.Concrete.Managers;
using Halkbank.OperationManagement.Business.Concrete.Services;
using Halkbank.OperationManagement.DataAccess.Concrete;
using Halkbank.OperationManagement.Entities.Concrete;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Halkbank.OperationManagement.UI.DTOs;                 // for Screen Data 
using Halkbank.OperationManagement.Entities.ComplexTypes;   // for API


namespace Halkbank.OperationManagement.UI.Forms
{


    public partial class DashboardForm : Form
    {

        BranchManager _branchManager            = new BranchManager(new EfBranchDal()); 
        CustomerManager _customerManager        = new CustomerManager(new EfCustomerDal());
        TransactionManager _transactionManager  = new TransactionManager(new EfTransactionDal(), new EfAccountDal());
        AccountManager _accountManager          = new AccountManager(new EfAccountDal());
        FeeService _feeService                  = new FeeService(); 
        ExchangeService _exchangeService        = new ExchangeService();

        public Employee currentEmployee { get; set; } //Giriş yapan Employee
        public Branch currentBranch { get; set; } //Giriş yapan Employee'nin Branch bilgileri


        private Button currentLeftPanelButton; //Aktif olan left paneldeki button


        private decimal usdToTRY, eurToTRY, gbpToTRY;
        List<Customer> _allCustomersCache = new List<Customer>();
        List<Account> _allAccountsCache = new List<Account>();
        private string _currentOperation = "Transfer";


        //----------------------------------------
        private void ActivateButton(object btnSender)
        {
            if(btnSender != null)
            {
                if(currentLeftPanelButton != (Button)btnSender)
                {
                    // 1. ÖNCEKİ BUTONLARI ESKİ RENGİNE DÖNDÜR 
                    DisableButton();

                    // 2. YENİ TIKLANAN BUTONU SEÇ VE RENGİNİ DEĞİŞTİR
                    currentLeftPanelButton = (Button)btnSender;

                    // Seçili olduğunda olmasını istediğin renk 
                    currentLeftPanelButton.BackColor = lbl_Welcome.ForeColor;
                    currentLeftPanelButton.ForeColor = Color.White;
                }
            }
        }

        private void DisableButton()
        {
            // Form üzerindeki tüm butonları veya sadece paneldekileri gezebilirsin

            // Panelindeki tüm butonların isimlerini buraya yazmalısın:
            foreach(Control previousBtn in panel_MM_Buttons.Controls)
            {

                if(previousBtn.GetType() == typeof(Button))
                {
                    // Varsayılan (Pasif) renklerin 
                    previousBtn.BackColor = Color.FromArgb(224, 224, 224);
                    previousBtn.ForeColor = Color.FromArgb(0, 86, 150);
                }
            }
        }

        private async Task UpdateExchange()
        {
            MM_USDV.Text = $"...";
            MM_EURV.Text = $"...";
            MM_GPBV.Text = $"...";

            var rates = await _exchangeService.GetRatesAsync();

            usdToTRY = rates.Usd;
            eurToTRY= rates.Eur;
            gbpToTRY = rates.Gbp;

            MM_USDV.Text = $"{usdToTRY.ToString("N2")} TL";
            MM_EURV.Text = $"{eurToTRY.ToString("N2")} TL";
            MM_GPBV.Text = $"{gbpToTRY.ToString("N2")} TL";
        }

        private void UpdateMM()
        {
            UpdateQuickStats();
            UpdateLatestTransfer();
        }

        private void UpdateQuickStats()
        {
            int countActiveCust = _customerManager.GetAllActiveStatNumber(true);
            MM_TotalCustomersV.Text = countActiveCust.ToString();

            int countTransaction = _transactionManager.GetAllTransactions()
                                        .Count(x => x.TransactionDate.Date == DateTime.Today);
            MM_DailyTransactions.Text = countTransaction.ToString();

            DateTime today = DateTime.Today;

            //Sadece bugünün işlemleri
            List<Transaction> todaysTransactions = _transactionManager.GetAllTransactions().Where(x => x.TransactionDate.Date == today.Date).ToList();

            decimal totalVolumeTL = 0;

            foreach(Transaction item in todaysTransactions)
            {
                Account account = null;

                // 1. DURUM: Para bir hesaptan çıkıyorsa (Havale, EFT, Withdraw)
                // FromAccountId DOLU ise ona bakarız.
                if(item.FromAccountId.HasValue)
                {
                    // '.Value' diyerek içindeki int değerini güvenle alıyoruz
                    account = _accountManager.getByIdAcc(item.FromAccountId.Value);
                }
                // 2. DURUM: Para dışarıdan geliyorsa (Deposit)
                // FromAccountId BOŞ ise, paranın girdiği hesaba (ToAccount) bakarız.
                else if(item.ToAccountId.HasValue)
                {
                    account = _accountManager.getByIdAcc(item.ToAccountId.Value);
                }

                // Hesap bulunduysa hesaplamayı yap
                if(account != null)
                {
                    if(account.AccountType == "USD")
                    {
                        totalVolumeTL += item.Amount * usdToTRY;
                    }
                    else if(account.AccountType == "EUR")
                    {
                        totalVolumeTL += item.Amount * eurToTRY;
                    }
                    else if(account.AccountType == "GBP")
                    {
                        totalVolumeTL += item.Amount * gbpToTRY;
                    }
                    else
                    {
                        // Zaten TL ise direkt ekle
                        totalVolumeTL += item.Amount;
                    }
                }
            }

            MM_DailyMoneyVolume.Text = $"{totalVolumeTL.ToString("N2")} TL";
        }


        private void UpdateLatestTransfer()
        {
            // Veritabanından son 20 işlemi çekelim (Hepsini çekmek yavaşlatır)
            List<Transaction> lastTransactions = _transactionManager.GetAllTransactions()
                                                 .OrderByDescending(x => x.TransactionDate)
                                                 .Take(50) // Sadece son 50 tanesi yeterli
                                                 .ToList();

            List<MMTransactionDTO> displayList = new List<MMTransactionDTO>();

            foreach(Transaction item in lastTransactions)
            {
                string senderName = "ATM / Kasa"; // Varsayılan (Deposit için)
                string receiverName = "ATM / Dış Banka"; // Varsayılan (Withdraw/EFT için)
                string currencySymbol = "TL"; // Varsayılan

                Account senderAcc = null;
                Account receiverAcc = null;

                // ---------------- SENDER (GÖNDEREN) ANALİZİ ----------------
                // Hata buradaydı: ToAccountId kontrol ediyordun, From olmalı.
                if(item.FromAccountId.HasValue)
                {
                    // .Value ile int değerini alıyoruz
                    senderAcc = _accountManager.getByIdAcc(item.FromAccountId.Value);

                    if(senderAcc != null)
                    {
                        Customer senderCustomer = _customerManager.GetByIdCust(senderAcc.CustomerId);
                        if(senderCustomer != null)
                        {
                            senderName = senderCustomer.FirstName + " " + senderCustomer.LastName;
                        }
                        currencySymbol = senderAcc.AccountType;
                    }
                }

                // ---------------- RECEIVER (ALICI) ANALİZİ ----------------
                if(item.ToAccountId.HasValue)
                {
                    // .Value ile int değerini alıyoruz
                    receiverAcc = _accountManager.getByIdAcc(item.ToAccountId.Value);

                    if(receiverAcc != null)
                    {
                        Customer receiverCustomer = _customerManager.GetByIdCust(receiverAcc.CustomerId);
                        if(receiverCustomer != null)
                        {
                            receiverName = receiverCustomer.FirstName + " " + receiverCustomer.LastName;
                        }
                        // Eğer gönderen yoksa (Deposit), para birimini alıcıdan öğren
                        if(senderAcc == null)
                        {
                            currencySymbol = receiverAcc.AccountType;
                        }
                    }
                }

                // Listeye Ekle
                displayList.Add(new MMTransactionDTO
                {
                    Id = item.Id,
                    SenderReceiver = $"{senderName} -> {receiverName}",
                    AmountStr = $"{item.Amount.ToString("N0")} {currencySymbol}",
                    Time = item.TransactionDate.ToString("dd.MM HH:mm"), // Tarih de ekledim, daha net olur
                    Type = item.TransactionType,

                    // Eğer Sender yoksa (Deposit), 0 veriyoruz
                    SenderCustomerId = senderAcc != null ? senderAcc.CustomerId : 0
                });
            }

            // DÖNGÜ BİTTİKTEN SONRA GRİDİ GÜNCELLE (Performans için)
            CustomizeLastTransfersGrid(displayList);
        }

        private void CustomizeLastTransfersGrid(List<MMTransactionDTO> displayList)
        {
            DGW_MM_LastActions.DataSource = null;
            DGW_MM_LastActions.DataSource = displayList;

            DGW_MM_LastActions.Columns["Id"].Visible = false;
            DGW_MM_LastActions.Columns["SenderCustomerId"].Visible = false;

            DGW_MM_LastActions.Columns["SenderReceiver"].HeaderText = "Transfer";//başlıkları değiştir
            DGW_MM_LastActions.Columns["AmountStr"].HeaderText = "Amount";

            DGW_MM_LastActions.Columns["SenderReceiver"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_MM_LastActions.Columns["AmountStr"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_MM_LastActions.Columns["Time"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_MM_LastActions.Columns["Type"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            DGW_MM_LastActions.RowHeadersVisible = false;
        }

        public void AutoFillSearchCustomerInfo(int id)
        {

            Customer customer = _customerManager.GetByIdCust(id);

            if(customer != null)
            {
                textBox_CT_TCID.Text = customer.TCKN;
                textBox_CT_Name.Text = customer.FirstName;
                textBox_CT_Surname.Text = customer.LastName;
                textBox_CT_Phone.Text = customer.PhoneNumber;
                textBox_CT_Email.Text = customer.Email;

                if(customer.IsActive == true)
                {
                    radioButton_CT_Active.Checked = true;
                    radioButton_CT_Both.Checked = false;
                    radioButton_CT_NonActive.Checked = false;
                }
                else
                {
                    radioButton_CT_NonActive.Checked = true;
                    radioButton_CT_Active.Checked = false;
                    radioButton_CT_Both.Checked = false;
                }
            }
        }

        public void TransferMM()
        {
            panelMainMenu.Visible = true;
            panel_CustomerTransactions.Visible = false;
            panel_AccTransActions.Visible = false;
            panel_MoneyTransfer.Visible = false;
        }

        public void TransferCT()
        {
            panelMainMenu.Visible = false;
            panel_CustomerTransactions.Visible = true;
            panel_AccTransActions.Visible = false;
            panel_MoneyTransfer.Visible = false;

            LoadCustomersToCache();
        }

        public void TransferAT()
        {
            panelMainMenu.Visible = false;
            panel_CustomerTransactions.Visible = false;
            panel_AccTransActions.Visible = true;
            panel_MoneyTransfer.Visible = false;

            LoadAccountToCache();
            LoadCustomersToCache();
            SearchAccounts();

        }

        public void TransferMT()
        {
            panelMainMenu.Visible = false;
            panel_CustomerTransactions.Visible = false;
            panel_AccTransActions.Visible = false;
            panel_MoneyTransfer.Visible = true;
        }

        public void SetMoneyTransferMode(string mode)
        {

            Color passiveBack = Color.White;
            Color passiveFore = lbl_Welcome.ForeColor;

            Color activeBack = lbl_Welcome.ForeColor;
            Color activeFore = Color.White;

            button_MT_MoneyTransfer.BackColor = passiveBack;
            button_MT_MoneyTransfer.ForeColor = passiveFore;

            button_MT_Deposit.BackColor = passiveBack;
            button_MT_Deposit.ForeColor = passiveFore;

            button_MT_Withdraw.BackColor = passiveBack;
            button_MT_Withdraw.ForeColor = passiveFore;

            groupBox_MT_Receiver.Enabled = true;

            label_MT_TransferType.Text = "Transfer Type";
            label_MT_TransferType.ForeColor = Color.White;

            foreach(Control item in groupBox_MT_Receiver.Controls)
            {
                if(item is TextBox txt)
                {
                    txt.ReadOnly = false;
                    txt.BackColor = Color.WhiteSmoke;
                }
                else if(item is ComboBox cmb)
                {
                    cmb.Enabled = true;
                    cmb.BackColor = Color.WhiteSmoke;
                }
                else if(item is RadioButton RB)
                {
                    RB.Visible = true;
                }
                else if(item is Button btn)
                {
                    btn.Enabled = true;
                }
            }

            if(mode == "deposit")
            {
                DisableReceiverPanel();
                button_MT_Deposit.BackColor = activeBack;
                button_MT_Deposit.ForeColor = activeFore;

            }
            else if(mode == "withdraw")
            {
                DisableReceiverPanel();
                button_MT_Withdraw.BackColor = activeBack;
                button_MT_Withdraw.ForeColor = activeFore;
            }
            else
            {
                button_MT_MoneyTransfer.BackColor = activeBack;
                button_MT_MoneyTransfer.ForeColor = activeFore;
            }
        }

        private void DisableReceiverPanel()
        {
            label_MT_TransferType.Text = "No Receiver\n" +
                "Required";
            label_MT_TransferType.ForeColor = Color.Red;

            foreach(Control item in groupBox_MT_Receiver.Controls)
            {
                if(item is TextBox txt)
                {
                    txt.ReadOnly = true;
                    txt.BackColor = Color.WhiteSmoke;
                }
                else if(item is ComboBox cmb)
                {
                    cmb.Enabled = false;
                    cmb.BackColor = Color.WhiteSmoke;
                }
                else if(item is RadioButton RB)
                {
                    RB.Visible = false;
                }
                else if(item is Button btn)
                {
                    btn.Enabled = false;
                }
            }
        }


        private void LoadCustomersToCache() //DGW EKRANI İÇİN BUNU ÇAĞIRICAZ
        {
            _allCustomersCache = _customerManager.GetAll();
            SearchCustomers();
        }

        private void SearchCustomers() //YARDIMCI
        {

            //boşsa işlem yapma
            if(_allCustomersCache == null || _allCustomersCache.Count == 0)
            {
                return;
            }

            var query = _allCustomersCache.AsEnumerable();

            if(!string.IsNullOrEmpty(textBox_CT_TCID.Text))
            {
                query = query.Where(c => c.TCKN.Contains(textBox_CT_TCID.Text));
            }

            if(!string.IsNullOrEmpty(textBox_CT_Name.Text))
            {
                query = query.Where(c => c.FirstName.ToLower().Contains(textBox_CT_Name.Text.ToLower()));
            }

            if(!string.IsNullOrEmpty(textBox_CT_Surname.Text))
            {
                query = query.Where(c => c.LastName.ToLower().Contains(textBox_CT_Surname.Text.ToLower()));
            }

            if(!string.IsNullOrEmpty(textBox_CT_Phone.Text))
            {
                query = query.Where(c => c.PhoneNumber.Contains(textBox_CT_Phone.Text));
            }

            if(!string.IsNullOrEmpty(textBox_CT_Email.Text))
            {
                query = query.Where(c => c.Email.ToLower().Contains(textBox_CT_Email.Text.ToLower()));
            }

            if(radioButton_CT_Active.Checked)
            {
                query = query.Where(c => c.IsActive == true);
            }
            else if(radioButton_CT_NonActive.Checked)
            {
                query = query.Where(c => c.IsActive == false);
            }

            List<CTCustomerViewDTO> displayList = query.Select(c => new CTCustomerViewDTO
            {
                CustomerId = c.Id,
                TCKN = c.TCKN,
                FullName = $"{c.FirstName} {c.LastName}", // İsim Soyisim Birleşti
                Phone = c.PhoneNumber,
                Email = c.Email,
                Status = c.IsActive ? "Active" : "Inactive"    // True/False yerine yazı
            }).ToList();

            dataGridView_CT.DataSource = null;
            dataGridView_CT.DataSource = displayList;

            CustomizeCustomerGrid();

        }

        private void CustomizeCustomerGrid()// YARDIMCI
        {
            dataGridView_CT.Columns["CustomerId"].HeaderText = "ID";
            dataGridView_CT.Columns["FullName"].HeaderText = "Name";

            dataGridView_CT.Columns["CustomerId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridView_CT.Columns["TCKN"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridView_CT.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridView_CT.Columns["Phone"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridView_CT.Columns["Email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridView_CT.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridView_CT.RowHeadersVisible = false;
        }

        public void AutoFillSearchAccountInfo(string tcid, string fullName)
        {
            textBox_AT_TCID.Clear();
            textBox_AT_CustomersName.Clear();

            textBox_AT_TCID.Text = tcid;
            textBox_AT_CustomersName.Text = fullName;
            radioButton_AT_Both.Enabled = true;

        }

        public void LoadAccountToCache()
        {
            _allAccountsCache = _accountManager.GetAllAccounts();
            SearchAccounts();
        }

        public void SearchAccounts()
        {
            if(_allAccountsCache == null || _allAccountsCache.Count() == 0 || _allCustomersCache == null || _allCustomersCache.Count() == 0)
            {
                return;
            }

            var query = _allAccountsCache.AsEnumerable();

            if(!string.IsNullOrEmpty(textBox_AT_TCID.Text))
            {
                var matchingCustomersIds = _allCustomersCache
                    .Where(c => c.TCKN.Contains(textBox_AT_TCID.Text))
                    .Select(c => c.Id).ToList();

                query = query.Where(acc => matchingCustomersIds.Contains(acc.CustomerId));
            }

            if(!string.IsNullOrEmpty(textBox_AT_AccNo.Text))
            {
                query = query.Where(acc => acc.AccountNumber.ToLower().Contains(textBox_AT_AccNo.Text.ToLower()));
            }

            if(!string.IsNullOrEmpty(textBox_AT_CustomersName.Text))
            {
                var matchingCustomerIds = _allCustomersCache
                    .Where(c => (c.FirstName + " " + c.LastName).ToLower().Contains(textBox_AT_CustomersName.Text.ToLower())).Select(c => c.Id).ToList();

                query = query.Where(acc => matchingCustomerIds.Contains(acc.CustomerId));
            }

            if(dateTimePicker_AT_CreatedDateAcc.Checked)
            {
                DateTime selectedDate = dateTimePicker_AT_CreatedDateAcc.Value;

                query = query.Where(acc => acc.CreatedDate >= selectedDate);
            }

            decimal minVal = numericUpDown_AT_MIN.Value;
            decimal maxVal = numericUpDown_AT_MAX.Value;

            query = query.Where(acc => acc.Balance >= minVal);

            if(maxVal > 0)
            {
                query = query.Where(acc => acc.Balance <= maxVal);
            }

            if(radioButton_AT_Active.Checked)
            {
                query = query.Where(c => c.IsActive == true);
            }
            else if(radioButton_AT_NonActive.Checked)
            {
                query = query.Where(c => c.IsActive == false);
            }

            List<ATAccountViewDTO> displayList = query.Select(a =>
            {
                var owner = _allCustomersCache.FirstOrDefault(c => c.Id == a.CustomerId);

                return new ATAccountViewDTO
                {
                    AccountId = a.Id,

                    // Eğer müşteri bulunduysa adını soyadını yaz, bulunamadıysa "Bilinmiyor" yaz
                    CustomerName = owner != null ? $"{owner.FirstName} {owner.LastName}" : "Unknown",

                    AccountNumber = a.AccountNumber,
                    AccountType = a.AccountType,
                    Balance = a.Balance,
                    CreatedDate = a.CreatedDate, // Tarih alanı
                    Status = a.IsActive ? "Active" : "Inactive"
                };
            }).ToList();

            DGW_AT_FilterAcc.DataSource = null;
            DGW_AT_FilterAcc.DataSource = displayList;

            CustomizeAccountGrid();
        }

        private void CustomizeAccountGrid()// YARDIMCI
        {
            DGW_AT_FilterAcc.Columns["AccountId"].HeaderText = "ID";
            DGW_AT_FilterAcc.Columns["CustomerName"].HeaderText = "Name";
            DGW_AT_FilterAcc.Columns["AccountNumber"].HeaderText = "Acc No";
            DGW_AT_FilterAcc.Columns["AccountType"].HeaderText = "Type";

            DGW_AT_FilterAcc.Columns["AccountId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_AT_FilterAcc.Columns["CustomerName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_AT_FilterAcc.Columns["AccountNumber"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_AT_FilterAcc.Columns["AccountType"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_AT_FilterAcc.Columns["Balance"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_AT_FilterAcc.Columns["CreatedDate"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DGW_AT_FilterAcc.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            DGW_AT_FilterAcc.RowHeadersVisible = false;
        }

        private void RefreshEntireDashboard()
        {
            // A. Form üzerindeki giriş kutularını temizle
            textBox_MT_Amount.Clear();
            richTextBox_MT_Desc.Clear();
            textBox_MT_AccNoReceiver.Clear();
            textBox_MT_FullNameReceiver.Clear();

            // B. Dashboard verilerini tekrar hesapla ve yaz (İstatistikler ve Grafikler)
            UpdateQuickStats();
            UpdateLatestTransfer();

            // C. Mevcut seçili olan Sender'ın bakiyesini ComboBox'ta tazele
            // Bunun en kolay yolu Sender Inquiry butonuna bir "tık" göndermektir
            button_MT_InquirySender.PerformClick();
        }

 // Sadece EFT seçiliyse hesapla, yoksa 0 kalır
        private void CalculateTransactionFee()
        {
            decimal fee = 0;
            if(radioButton_MT_EFT.Checked)
            {
                if(decimal.TryParse(textBox_MT_Amount.Text, out decimal amount))
                {
                    fee = _feeService.Calculate(amount);
                }
            }
            label_MT_FeeVal.Text = fee.ToString("N2") + " TL";
        }



        //------------------------------------------------------------

        public DashboardForm(Employee employee)
        {
            InitializeComponent();

            currentEmployee = employee; //şu anki eleman
            currentBranch = _branchManager.GetById(currentEmployee.BranchId); //elemanın şubesi

        }


        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            lbl_PersonalName.Text = $"{currentEmployee.FirstName} {currentEmployee.LastName}";

            // Anlamı: Eğer branch null gelirse (??), tırnak içindeki "Şube Yok" yazısını yaz.
            lbl_PBranchName.Text = currentBranch?.BranchName ?? "Şube Bilgisi Yok";

            ActivateButton(button_MainMenu);

            await UpdateExchange();

            UpdateMM();

            comboBox_MT_AccTypeReceiver.Items.Clear();
            comboBox_MT_AccTypeReceiver.Items.Add("TRY");
            comboBox_MT_AccTypeReceiver.Items.Add("USD");
            comboBox_MT_AccTypeReceiver.Items.Add("EUR");
            comboBox_MT_AccTypeReceiver.Items.Add("GBP"); // İstersen ekle

            // Listeyi kilitliyoruz ki kullanıcı elle yazı yazamasın
            comboBox_MT_AccTypeReceiver.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void button_MainMenu_Click(object sender, EventArgs e)
        {
            UpdateMM();
            ActivateButton(sender);
            TransferMM();
        }

        private void button_CustomerT_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            TransferCT();
        }

        private void button_AccountT_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            TransferAT();
        }

        private void button_MoneyTransfer_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            TransferMT();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _ = UpdateExchange();

        }

        private void button_MM_NewCustomer_Click(object sender, EventArgs e)
        {
            AddCustomer addCustomer = new AddCustomer();
            addCustomer.ShowDialog();
            if(panel_CustomerTransactions.Visible)
            {
                button_CT_Clear.PerformClick(); // Arama kutularını temizle ve listeyi tazele
            }

            // Hızlı istatistikleri de güncelle (Total Customer sayısı artmalı)
            UpdateQuickStats();
        }
        

        private void button_MM_OpenAcc_Click(object sender, EventArgs e)
        {
            OpenAccount openAccount = new OpenAccount(currentBranch.Id);
            openAccount.ShowDialog();

            if(panel_AccTransActions.Visible)
            {
                // Temizle butonuna basarak listeyi tazeleyebiliriz
                button_AT_CLEAR.PerformClick();

                // Veya cache'i yeniden yükle
                LoadAccountToCache();
            }

            // İstatistikleri güncelle (Yeni hesap açıldı sonuçta, belki ilerde toplam hesap sayısını gösterirsin)
            UpdateQuickStats();

        }

        private void button_MM_SearchCustomer_Click(object sender, EventArgs e)
        {

            ActivateButton(button_CustomerT);

            TransferCT();

            if(DGW_MM_LastActions.CurrentRow != null)
            {
                //seçili satırdaki gizli id'yi al
                //databounditem bize o satırın arkasındaki transactiondto nesenesini verir
                var selectedItem = (MMTransactionDTO)DGW_MM_LastActions.CurrentRow.DataBoundItem;
                int targetCustomerId = selectedItem.SenderCustomerId;

                if(targetCustomerId > 0)
                {
                    TransferCT();

                    AutoFillSearchCustomerInfo(targetCustomerId);
                }

                LoadCustomersToCache();
            }
        }

        private void button_MM_Deposit_Click(object sender, EventArgs e)
        {
            ActivateButton(button_MoneyTransfer);
            TransferMT();
            SetMoneyTransferMode("deposit");
            _currentOperation = "Deposit";
        }

        private void button_MT_MoneyTransfer_Click(object sender, EventArgs e)
        {
            SetMoneyTransferMode("MoneyTransfer");
            _currentOperation = "Transfer";
        }

        private void button_MT_Deposit_Click(object sender, EventArgs e)
        {
            SetMoneyTransferMode("deposit");
            _currentOperation = "Deposit";
        }

        private void button_MT_Withdraw_Click(object sender, EventArgs e)
        {
            SetMoneyTransferMode("withdraw");
            _currentOperation = "Withdraw";
        }

        private void SearchBox_TextChanged_CustomersT(object sender, EventArgs e)
        {
            SearchCustomers(); // Her harf girişinde listeyi yenile
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            SearchCustomers(); // Durum değişince listeyi yenile
        }

        private void button_CT_Clear_Click(object sender, EventArgs e)
        {
            textBox_CT_TCID.Clear();
            textBox_CT_Name.Clear();
            textBox_CT_Surname.Clear();
            textBox_CT_Phone.Clear();
            textBox_CT_Email.Clear();

            // Varsayılan olarak "Both" (Hepsi) seçilsin
            radioButton_CT_Both.Checked = true;

            SearchCustomers(); // Listeyi ilk haline döndür
        }

        private void button_CT_AddCustomer_Click(object sender, EventArgs e)
        {
            AddCustomer addCustomer = new AddCustomer();
            addCustomer.ShowDialog();

            if(panel_CustomerTransactions.Visible)
            {
                button_CT_Clear.PerformClick(); // Arama kutularını temizle ve listeyi tazele
            }

            // Hızlı istatistikleri de güncelle (Total Customer sayısı artmalı)
            LoadCustomersToCache();
            UpdateQuickStats();
        }


    
    

        private void button_CT_UpdateCustomer_Click(object sender, EventArgs e)
        {
            if(dataGridView_CT.CurrentRow != null)
            {
                var selectedDTO = (CTCustomerViewDTO)dataGridView_CT.CurrentRow.DataBoundItem;

                if (selectedDTO != null)
                {
                    UpdateCustomer updateCustomer = new UpdateCustomer(selectedDTO.CustomerId);
                    updateCustomer.ShowDialog();
                }

            }
            else
            {
                MessageBox.Show("Please select a customer from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LoadCustomersToCache();

        }

        private void button_CT_ViewAcc_Click(object sender, EventArgs e)
        {
            if(dataGridView_CT.CurrentRow != null)
            {
                // 1. Veriyi Al (Hata çıkmaması için önce veriyi alıyoruz)
                var selectedItem = (CTCustomerViewDTO)dataGridView_CT.CurrentRow.DataBoundItem;

                if(selectedItem != null)
                {
                    // 2. Şimdi Sayfayı Değiştir (Veriyi aldıktan sonra geçiş yapmak daha güvenli)
                    ActivateButton(button_AccountT);
                    TransferAT();

                    // 3. Kutucukları Doldur
                    AutoFillSearchAccountInfo(selectedItem.TCKN, selectedItem.FullName);
                }
            }
            else
            {
                MessageBox.Show("Lütfen hesaplarını görmek istediğiniz müşteriyi listeden seçiniz.");
            }
        }

        private void dateTimePicker_AT_CreatedDateAcc_ValueChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void textBox_AT_TCID_TextChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void textBox_AT_AccNo_TextChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void textBox_AT_CustomersName_TextChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void numericUpDown_AT_MIN_ValueChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void numericUpDown_AT_MAX_ValueChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void radioButton_AT_Active_CheckedChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void radioButton_AT_NonActive_CheckedChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void radioButton_AT_Both_CheckedChanged(object sender, EventArgs e)
        {
            SearchAccounts();
        }

        private void button_AT_CLEAR_Click(object sender, EventArgs e)
        {
            // 1. Yazı Kutularını Temizle
            textBox_AT_TCID.Clear();
            textBox_AT_AccNo.Clear();
            textBox_AT_CustomersName.Clear();

            dateTimePicker_AT_CreatedDateAcc.Value = DateTime.Now;
            dateTimePicker_AT_CreatedDateAcc.Checked = false;


            numericUpDown_AT_MIN.Value = 0;
            numericUpDown_AT_MAX.Value = 0;


            radioButton_AT_Both.Checked = true;

            SearchAccounts();
        }

        private void button_AT_OpenAcc_Click(object sender, EventArgs e)
        {
            OpenAccount openAccount = new OpenAccount(currentBranch.Id);
            openAccount.ShowDialog();

            UpdateQuickStats();

            button_AT_CLEAR.PerformClick();

            LoadAccountToCache();

        }

        private void button_AT_ViewStatement_Click(object sender, EventArgs e)
        {

            if(DGW_AT_FilterAcc.CurrentRow == null)
            {
                MessageBox.Show("Please choose an account which you want to change");
                return;
            }

            var selectedDto = (ATAccountViewDTO)DGW_AT_FilterAcc.CurrentRow.DataBoundItem;

            if(selectedDto != null)
            {
                View_Statement statementForm = new View_Statement(selectedDto.AccountId);
                statementForm.ShowDialog();
            }
        }

        private void button_AT_ACTStatus_Click(object sender, EventArgs e)
        {
            if(DGW_AT_FilterAcc.CurrentRow == null)
            {
                MessageBox.Show("Please choose an account which you want to change");
                return;
            }

            var selectedDto = (ATAccountViewDTO)DGW_AT_FilterAcc.CurrentRow.DataBoundItem;

            string action = selectedDto.Status == "Active" ? "Inactive" : "NonActive";
            DialogResult answer = MessageBox.Show(
                $"Are you sure to make {action} this account?",
                "Change Status",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(answer == DialogResult.Yes)
            {
                try
                {
                    Account account = _accountManager.getByIdAcc(selectedDto.AccountId);

                    if(account != null)
                    {
                        account.IsActive = !account.IsActive;
                        _accountManager.Update(account);
                        MessageBox.Show($"The account make {action} successfully ", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 8. ÖNEMLİ: Listeyi ve Cache'i Yenile
                        LoadAccountToCache(); // Veriyi veritabanından tekrar çek
                                              // SearchAccounts(); // LoadAccountToCache içinde zaten çağrılıyor, gerek yok.
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("The error was expected during the proccess: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }

        private void button_MT_InquirySender_Click(object sender, EventArgs e)
        {

            textBox_MT_FullNameSender.Clear();
            textBox_MT_AvaBalance.Clear();
            comboBox_MT_AccNumberSender.DataSource = null;

            string tcid = textBox_MT_TCID.Text.Trim();

            if (string.IsNullOrEmpty(tcid))
            {
                MessageBox.Show("Please give TC ID number.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                return;
            }

            if(tcid.Length != 11)
            {
                MessageBox.Show("TC ID Number must be 11 character", "Incorrect Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Customer customer = _customerManager.GetAll().FirstOrDefault(c => c.TCKN == tcid);

            if(customer == null) 
            {
                MessageBox.Show("No customer was found with this TC ID Number.","No Customer was Found" , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBox_MT_FullNameSender.Text = $"{customer.FirstName} {customer.LastName}";

            List<Account> account = _accountManager.GetAllByCustomerId(customer.Id);

            List<Account> activeAccounts = account.Where(x => customer.IsActive == true).ToList();

            if(activeAccounts.Count == 0)
            {
                MessageBox.Show("No active customer account was found for processing transactions.");
                return;
            }



            label_MT_InfoSender.Text = "Please choose an account.";

            var displayList = activeAccounts.Select(a => new MTSenderAccountDisplayDTO
            {
                AccountId = a.Id,
                AccountNumber = a.AccountNumber,
                Balance = a.Balance,
                Currency = a.AccountType
            }).ToList();

            comboBox_MT_AccNumberSender.DataSource = displayList;
            comboBox_MT_AccNumberSender.DisplayMember = "DisplayText";
            comboBox_MT_AccNumberSender.ValueMember = "AccountId";

            if(comboBox_MT_AccNumberSender.Items.Count > 0)
            {
                // Olayı (Event) manuel olarak çağırıyoruz
                comboBox_MT_AccNumberSender_SelectedIndexChanged(null, null);

            }
        }

        private void comboBox_MT_AccNumberSender_SelectedIndexChanged(object sender, EventArgs e)
        {

            if(comboBox_MT_AccNumberSender.SelectedItem != null)
            {

                MTSenderAccountDisplayDTO selectedAcc = (MTSenderAccountDisplayDTO)comboBox_MT_AccNumberSender.SelectedItem;

                textBox_MT_AvaBalance.Text = $"{selectedAcc.Balance:N2} {selectedAcc.Currency}";

                comboBox_MT_AccTypeReceiver.SelectedItem = selectedAcc.Currency;
                comboBox_MT_AccTypeReceiver.Enabled = false;

            }
            else
            {
                textBox_MT_AvaBalance.Clear();
            }



        }

        private void button_MT_InquiryReceiver_Click(object sender, EventArgs e)
        {
            if(comboBox_MT_AccNumberSender.SelectedItem == null)
            {
                MessageBox.Show("Please select a Sender account first.", "Selection Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string receiverAccNo = textBox_MT_AccNoReceiver.Text.Trim();
            if(string.IsNullOrEmpty(receiverAccNo))
            {
                MessageBox.Show("Please Enter an Account Number", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var senderInfo = (MTSenderAccountDisplayDTO)comboBox_MT_AccNumberSender.SelectedItem;
            string senderCurrency = senderInfo.Currency;
            string senderAccNo = senderInfo.AccountNumber;

            Account targetAcc = _accountManager.GetAllAccounts().FirstOrDefault(a => a.AccountNumber == receiverAccNo);

            if(targetAcc == null)
            {
                MessageBox.Show("No Halkbank Account found with this number", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_MT_FullNameReceiver.Clear();
                return;
            }

            if(senderAccNo == targetAcc.AccountNumber)
            {
                MessageBox.Show("Sender and Receiver cannot be the same account.", "Invalid Transfer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // İşlemi durdur
            }

            string targetCurrency = targetAcc.AccountType; 

            bool isCurrencyMatch = targetCurrency == senderCurrency;

            if(!isCurrencyMatch)
            {
                MessageBox.Show($"ERROR: The selected sender account is of type {senderCurrency}.\n" +
                                $"However, the entered recipient account is of type {targetCurrency}.\n\n" +
                                "Please enter an account with the same currency.",
                                "Currency Discrepancy", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                textBox_MT_FullNameReceiver.Clear();
                textBox_MT_AccNoReceiver.SelectAll();
                return;
            }

            Customer targetCustomer = _customerManager.GetByIdCust(targetAcc.CustomerId);

            if(targetCustomer != null)
            {
                textBox_MT_FullNameReceiver.Text = $"{targetCustomer.FirstName} {targetCustomer.LastName}";
            }
        }

        private void radioButton_MT_HalkbankAcc_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_MT_HalkbankAcc.Checked)
            {
                textBox_MT_AccNoReceiver.Clear();
                textBox_MT_FullNameReceiver.Clear();

                textBox_MT_BankName.Text = "Halkbank";

                textBox_MT_FullNameReceiver.ReadOnly = true;

                button_MT_InquiryReceiver.Enabled = true;

                CalculateTransactionFee();
            }
        }

        private void radioButton_MT_EFT_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton_MT_EFT.Checked)
            {

                textBox_MT_FullNameReceiver.Clear();
                textBox_MT_AccNoReceiver.Clear() ;
                textBox_MT_BankName.Clear() ;

                textBox_MT_BankName.ReadOnly = false;
                textBox_MT_FullNameReceiver.ReadOnly = false;

                button_MT_InquiryReceiver.Enabled=false;

                CalculateTransactionFee();

            }



        }

        private void button_MT_Confirm_Click(object sender, EventArgs e)
        {

            int? senderId = null;
            int? receiverId = null;
            string transactionType = "";
            decimal fee = 0;
            string description = richTextBox_MT_Desc.Text;

            if(!decimal.TryParse(textBox_MT_Amount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a correct amount value", "Incorrect Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sadece Transfer ve EFT ise Label'dan oku
            if(_currentOperation == "Transfer" && !radioButton_MT_HalkbankAcc.Checked)
            {
                fee = _feeService.Calculate(amount);
            }



            if(_currentOperation == "Transfer")
            {

                if(comboBox_MT_AccNumberSender.SelectedItem == null)
                {
                    MessageBox.Show("Please choose a sender account");
                    return;
                }

                senderId = (int)comboBox_MT_AccNumberSender.SelectedValue;


                if(string.IsNullOrEmpty(textBox_MT_FullNameReceiver.Text))
                {
                    MessageBox.Show("Please verify the receiver account first.", "Incomplete Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               

                if(radioButton_MT_HalkbankAcc.Checked)
                {
                    Account receiverAcc = _accountManager.GetAllAccounts().FirstOrDefault(x => x.AccountNumber == textBox_MT_AccNoReceiver.Text.Trim());
                    
                    if(receiverAcc != null)
                    {
                        receiverId = receiverAcc.Id;

                        Account senderInfo = _accountManager.getByIdAcc(senderId.Value);

                        if(senderInfo.AccountType != receiverAcc.AccountType)
                        {
                            MessageBox.Show($"The currencies don't match.!\n Sender: {senderInfo.AccountType}\nReceiver: {receiverAcc.AccountType}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }

                    }

                    transactionType = "Havale";

                }
                else // EFT 
                {

                    if(string.IsNullOrEmpty(textBox_MT_BankName.Text) || string.IsNullOrEmpty(textBox_MT_AccNoReceiver.Text))
                    {
                        MessageBox.Show("Please enter Bank Name and Account Number/IBAN for EFT.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    receiverId = null; 
                    transactionType = "EFT";
                    description += $"[EFT -> Bank: {textBox_MT_BankName.Text} - Receiver: {textBox_MT_FullNameReceiver.Text}]";
                }
            }
            else if(_currentOperation == "Deposit")
            {

                if(comboBox_MT_AccNumberSender.SelectedItem == null)
                {
                    MessageBox.Show("Please choose an account to deposit.");
                    return;
                }

                senderId = null;
                receiverId = (int)comboBox_MT_AccNumberSender.SelectedValue;
                transactionType = "Deposit";
            }
            else if(_currentOperation == "Withdraw")
            {

                if(comboBox_MT_AccNumberSender.SelectedItem == null)
                {
                    MessageBox.Show("Please choose an account to withdraw.");
                    return;
                }

                senderId = (int)comboBox_MT_AccNumberSender.SelectedValue;
                receiverId = null;
                transactionType = "Withdraw";
            }

            try
            {

                _transactionManager.ExecuteTransfer(senderId, receiverId, amount, fee, transactionType, description);

                MessageBox.Show("The process completed successfully", "Successfuly", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox_MT_Amount.Clear();
                richTextBox_MT_Desc.Clear();
                textBox_MT_AccNoReceiver.Clear();
                textBox_MT_FullNameReceiver.Clear();

                if(comboBox_MT_AccNumberSender.Items.Count > 0)
                {
                    comboBox_MT_AccNumberSender_SelectedIndexChanged(null, null);
                }

                RefreshEntireDashboard();
            }
            catch(Exception ex)
            {
                MessageBox.Show("The proccess was not complated" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void textBox_MT_Amount_TextChanged(object sender, EventArgs e)
        {
            CalculateTransactionFee();
        }
    }
}