using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommproject_2.DataAccess.Data;
using Ecommproject_2.DataAccess.Repository.IRepository;

namespace Ecommproject_2.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            category=new CategoryRepository(context);
            coverType=new CoverTypeRepository(context);
            Product=new ProductRepository(context);
        }
        public ICategoryRepository category { private set; get; }

        public ICoverTypeRepository coverType { private set; get; }

        public IProductRepository Product { private set; get; }

        public void Save()
        {
           _context.SaveChanges();
        }
    }
}
