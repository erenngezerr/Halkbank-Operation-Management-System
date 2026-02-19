using Halkbank.OperationManagement.Business.Concrete.Managers;
using Halkbank.OperationManagement.DataAccess.Concrete;
using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Halkbank.OperationManagement.UI.Forms
{
    public partial class OpenAccount : Form
    {

        AccountManager _accountManager = new AccountManager(new EfAccountDal());
        CustomerManager _customerManager = new CustomerManager(new EfCustomerDal());

        private int _branchId;


        public OpenAccount(int branchId)
        {
            InitializeComponent();
            _branchId = branchId;
        }

        private void OpenAccount_Load(object sender, EventArgs e)
        {
            textBox_BranchID.Text = _branchId.ToString();
            textBox_BranchID.ReadOnly = true;

            comboBox_AccType.Items.Clear();
            comboBox_AccType.Items.Add("TRY");
            comboBox_AccType.Items.Add("USD");
            comboBox_AccType.Items.Add("EUR");
            comboBox_AccType.Items.Add("GBP");
            comboBox_AccType.SelectedIndex = 0; // Varsayılan TRY seçili gelsin
            comboBox_AccType.DropDownStyle = ComboBoxStyle.DropDownList; // Elle yazılmasın

            GenerateNewAccountNumber();

        }

        private void GenerateNewAccountNumber()
        {
            Random rnd = new Random();
            string randomPart = rnd.Next(100000, 999999).ToString();

            string accNo = $"{_branchId}{randomPart}";

            textBox_AccNo.Text = accNo;
            textBox_AccNo.ReadOnly = true;

        }

        private void button_OpenAcc_Click(object sender, EventArgs e)
        {
            string tcid = textBox_TCID.Text.Trim();

            if(string.IsNullOrEmpty(tcid) || tcid.Length != 11)
            {
                MessageBox.Show("Please enter a valid 11-digit TC ID Number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Customer customer = _customerManager.GetAll().FirstOrDefault(c => c.TCKN == tcid);

            if(customer == null)
            {
                MessageBox.Show("No customer found with this TC ID. Please add the customer first.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                Account newAcc = new Account
                {
                    CustomerId = customer.Id,
                    BranchId = _branchId,
                    AccountNumber = textBox_AccNo.Text,
                    AccountType = comboBox_AccType.SelectedItem.ToString(),
                    Balance = 0,
                    CreatedDate = DateTime.Now,
                    IsActive = true

                };

                _accountManager.Add(newAcc);

                MessageBox.Show($"Account created successfully!\nAccount Number: {newAcc.AccountNumber}\nOwner: {customer.FirstName} {customer.LastName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close(); // Formu kapat


            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
    }
}
