using Halkbank.OperationManagement.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Abstract
{
    // T nin bir IEntity olması ve newlenebilir bir sınıf olması gerektiğini söylüyor.
    public interface IEntityRepository<T> where T: class, IEntity, new()
    {

        List<T> GetAll(Expression<Func<T, bool>> filter = null);            //filtereleme şart değil
        T Get(Expression<Func<T, bool>> filter);                            //filtreleme şart
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        int GetCount(Expression<Func<T, bool>> filter = null);


    }
}
