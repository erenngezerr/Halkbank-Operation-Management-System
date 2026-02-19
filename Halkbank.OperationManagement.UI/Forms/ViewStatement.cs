using Halkbank.OperationManagement.Business.Concrete.Managers;
using Halkbank.OperationManagement.DataAccess.Concrete;
using Halkbank.OperationManagement.Entities.Concrete;
using Halkbank.OperationManagement.UI.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Halkbank.OperationManagement.UI.Forms
{
    public partial class View_Statement : Form
    {

        TransactionManager _transactionManager = new TransactionManager(new EfTransactionDal(), new EfAccountDal());
        AccountManager _accountManager = new AccountManager(new EfAccountDal());
        CustomerManager _customerManager = new CustomerManager(new EfCustomerDal());

        private int _viewingAccountId;
        private Account _currentAccount;

        public View_Statement(int accountId)
        {
            InitializeComponent();
            _viewingAccountId = accountId;
        }

        private void View_Statement_Load(object sender, EventArgs e)
        {
            _currentAccount = _accountManager.getByIdAcc(_viewingAccountId);


            if(_currentAccount != null)
            {
                var owner = _customerManager.GetByIdCust(_currentAccount.CustomerId);
                if(owner != null)
                {
                    // Formun üstündeki Label'a hesap sahibini yazdıralım
                    // (Label ismini tasarımına göre güncelle: label_AccountName vb.)
                    label_AccountName.Text = $"{owner.FirstName} {owner.LastName}";
                }
            }

            // ComboBox Doldur
            comboBox_AccType.Items.Clear();
            comboBox_AccType.Items.Add("All");
            comboBox_AccType.Items.Add("Deposit");
            comboBox_AccType.Items.Add("Withdraw");
            comboBox_AccType.Items.Add("Havale");
            comboBox_AccType.Items.Add("EFT");
            comboBox_AccType.SelectedIndex = 0;
            comboBox_AccType.DropDownStyle = ComboBoxStyle.DropDownList;

            // --- DÜZELTME: Tarihi 10 yıl geriye al ki tüm veriler gelsin ---
            dateTimePicker_StatementDate.Value = DateTime.Now.AddYears(-10);

            LoadTransactions();
        }

        private void LoadTransactions()
        {
            // 1. Tüm işlemleri çek
            List<Transaction> allTransactions = _transactionManager.GetAllTransactions()
                .Where(t => t.FromAccountId == _viewingAccountId || t.ToAccountId == _viewingAccountId)
                .OrderByDescending(t => t.TransactionDate).ToList();

            // 2. Tarih Filtresi
            DateTime filterDate = dateTimePicker_StatementDate.Value.Date;
            allTransactions = allTransactions.Where(t => t.TransactionDate >= filterDate).ToList();

            // 3. Tip Filtresi
            if(comboBox_AccType.SelectedItem != null) // Null kontrolü
            {
                string selectedType = comboBox_AccType.SelectedItem.ToString();
                if(selectedType != "All")
                {
                    allTransactions = allTransactions.Where(t => t.TransactionType == selectedType).ToList();
                }
            }

            List<StatementViewDTO> displayList = new List<StatementViewDTO>();

            foreach(Transaction item in allTransactions)
            {
                string fromWho = "ATM / Kasa";
                string toWho = "ATM / Dış Banka";

                // --- GÜVENLİ GÖNDEREN KONTROLÜ ---
                if(item.FromAccountId.HasValue)
                {
                    if(item.FromAccountId == _viewingAccountId)
                        fromWho = "Me (Bu Hesap)";
                    else
                    {
                        var acc = _accountManager.getByIdAcc(item.FromAccountId.Value);
                        // Null Check Ekledik
                        if(acc != null)
                        {
                            var cust = _customerManager.GetByIdCust(acc.CustomerId);
                            fromWho = (cust != null) ? $"{cust.FirstName} {cust.LastName}" : "Unknown Customer";
                        }
                    }
                }

                // --- GÜVENLİ ALICI KONTROLÜ ---
                if(item.ToAccountId.HasValue)
                {
                    if(item.ToAccountId == _viewingAccountId)
                        toWho = "Me (Bu Hesap)";
                    else
                    {
                        var acc = _accountManager.getByIdAcc(item.ToAccountId.Value);
                        // Null Check Ekledik
                        if(acc != null)
                        {
                            var cust = _customerManager.GetByIdCust(acc.CustomerId);
                            toWho = (cust != null) ? $"{cust.FirstName} {cust.LastName}" : "Unknown Customer";
                        }
                    }
                }
                else if(item.TransactionType == "EFT")
                {
                    toWho = "EFT / Dış Banka";
                }

                displayList.Add(new StatementViewDTO
                {
                    Id = item.Id,
                    Date = item.TransactionDate,
                    TransactionType = item.TransactionType,
                    FromAccount = fromWho,
                    ToAccount = toWho,
                    Amount = item.Amount,
                    // Account null ise hata vermesin diye kontrol
                    Currency = _currentAccount != null ? _currentAccount.AccountType : "???",
                    Description = item.Description
                });
            }

            dataGridView_Accounts.DataSource = null;
            dataGridView_Accounts.DataSource = displayList;
            CustomizeGrid();
        }

        private void CustomizeGrid()
        {
            // Veri yoksa kolon ayarı yapmaya çalışma, hata verir
            if(dataGridView_Accounts.DataSource == null || dataGridView_Accounts.Rows.Count == 0)
                return;

            if(dataGridView_Accounts.Columns["Id"] != null)
            {
                dataGridView_Accounts.Columns["Id"].Visible = false;
            }

            // Formatlama
            if(dataGridView_Accounts.Columns["Date"] != null)
                dataGridView_Accounts.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            if(dataGridView_Accounts.Columns["Amount"] != null)
                dataGridView_Accounts.Columns["Amount"].DefaultCellStyle.Format = "N2";

            dataGridView_Accounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_Accounts.RowHeadersVisible = false;
        }

        private void comboBox_AccType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void dateTimePicker_StatementDate_ValueChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
