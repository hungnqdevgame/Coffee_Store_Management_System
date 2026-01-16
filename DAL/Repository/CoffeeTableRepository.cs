using DAL.Entities;
using DAL.Implement;
using DAL.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class CoffeeTableRepository : GenericRepository<CoffeeTable> , ICoffeeTableRepository
    {
        public CoffeeTableRepository(CoffeeStoreDbContext context) : base(context)
        {
        }
    }
}
