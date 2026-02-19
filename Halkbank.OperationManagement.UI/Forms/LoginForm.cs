using Halkbank.OperationManagement.Business.Concrete.Managers;
using Halkbank.OperationManagement.DataAccess.Abstract;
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
    public partial class LoginForm : Form
    {

        EmployeeManager employeeManager = new EmployeeManager(new EfEmployeeDal());
        

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btn_LogIn_Click(object sender, EventArgs e)
        {
            string username = txtB_Username.Text;
            string password = txtB_Password.Text;

            //Manager'e sorgu: Böyle birisi var mı?
            Employee employee = employeeManager.CheckLogIn(username, password);

            if (employee != null )
            {
                //GİRİŞ BAŞARILI
                //Giriş yapan personeli Dashboard'a gönderiyoruz

                DashboardForm dashboardForm = new DashboardForm(employee);
                dashboardForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username or Password are incorrect.","Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
