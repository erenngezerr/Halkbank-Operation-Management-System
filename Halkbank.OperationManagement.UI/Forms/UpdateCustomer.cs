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
    public partial class UpdateCustomer : Form
    {

        CustomerManager _customerManager = new CustomerManager(new EfCustomerDal());

        private int _customerId;

        public UpdateCustomer(int id)
        {
            InitializeComponent();
            _customerId = id;
        }

        private void UpdateCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            Customer customer = _customerManager.GetByIdCust(_customerId);

            if(customer != null)
            {
                textBox_Name.Text = customer.FirstName;
                textBox_Surname.Text = customer.LastName;
                textBox_TCIC.Text = customer.TCKN;
                textBox_TCIC.ReadOnly = true;
                textBox_PhoneNo.Text = customer.PhoneNumber;
                textBox_Email.Text = customer.Email;
            }
            else
            {
                MessageBox.Show("Customer not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

        }

        private void button_AddCustomer_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox_Name.Text) ||
                string.IsNullOrEmpty(textBox_Surname.Text) ||
                string.IsNullOrEmpty(textBox_TCIC.Text) ||
                string.IsNullOrEmpty(textBox_PhoneNo.Text) ||
                string.IsNullOrEmpty(textBox_Email.Text))
            {
                MessageBox.Show("Please fill in Name, Surname and Phone fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Customer updatedCustomer = _customerManager.GetByIdCust(_customerId);
                if(updatedCustomer != null)
                {
                    updatedCustomer.FirstName = textBox_Name.Text.Trim();
                    updatedCustomer.LastName = textBox_Surname.Text.Trim();
                    updatedCustomer.Email = textBox_Email.Text.Trim();
                    updatedCustomer.PhoneNumber = textBox_PhoneNo.Text.Trim();
                }

                _customerManager.Update(updatedCustomer);

                MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

