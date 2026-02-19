using Halkbank.OperationManagement.Business.Concrete.Managers;
using Halkbank.OperationManagement.DataAccess.Concrete;
using Halkbank.OperationManagement.Entities.Concrete;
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
    public partial class AddCustomer : Form
    {

        CustomerManager _customerManager = new CustomerManager(new EfCustomerDal());

        public AddCustomer()
        {
            InitializeComponent();
        }

        private void button_AddCustomer_Click(object sender, EventArgs e)
        {

            string name = textBox_Name.Text;
            string surname = textBox_Surname.Text;
            string tcid = textBox_TCID.Text;
            string phone = textBox_PhoneNo.Text;
            string email = textBox_Email.Text;

            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname))
            {
                MessageBox.Show("Please fill in all required fields (Name, Surname, TC ID, Phone).", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tcid.Length != 11 || !tcid.All(char.IsDigit))
            {
                MessageBox.Show("TC ID must be exactly 11 digits.", "Invalid TC ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Customer existingCustomer = _customerManager.GetAll().FirstOrDefault(c => c.TCKN == tcid);

            if(existingCustomer != null)
            {
                MessageBox.Show("A customer with this TC ID already exists in the system!", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                Customer newCustomer = new Customer
                {
                    FirstName = name,
                    LastName = surname,
                    TCKN = tcid,
                    PhoneNumber = phone,
                    Email = email,
                    IsActive = true,
                };

                _customerManager.Add(newCustomer);

                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
