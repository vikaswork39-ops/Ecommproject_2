using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommproject_2.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        public ICategoryRepository category { get; }
        public ICoverTypeRepository coverType { get; }
        public IProductRepository Product { get; }

        void Save();
    }
}
