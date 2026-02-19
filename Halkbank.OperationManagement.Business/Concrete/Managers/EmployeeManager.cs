using Halkbank.OperationManagement.Business.Abstract;
using Halkbank.OperationManagement.DataAccess.Abstract;
using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Concrete.Managers
{
    public class EmployeeManager : IEmployeeService
    {
        //DataAccess katmanına erişim için bir referans tanımlıyoruz.
        private IEmployeeDal _employeeDal;

        public EmployeeManager(IEmployeeDal employeeDal)
        {
            _employeeDal = employeeDal;
        }

        //Interface'den gelen CheckLogin metodunun içini dolduruyoruz
        public Employee CheckLogIn(string username, string password)
        {
            //Veritabanına gidip kullanıcı adı ve şifre ile eşleşen personeli alıyoruz
            //Repository'deki 'Get' metodu devreye girer

            return _employeeDal.Get(e => e.Username == username && e.Password == password);
        }
    }

}
