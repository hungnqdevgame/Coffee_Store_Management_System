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
    public class AccountRepository : GenericRepository<Account>,IAccountRepository
    {
        public AccountRepository(CoffeeStoreDbContext context) : base(context)
        {
        }

        public Task<Account> LoginAsync(string username, string password)
        {
            throw new NotImplementedException();
        }
    }
}
