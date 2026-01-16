using DAL.Entities;
using DAL.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CoffeeStoreDbContext _context;
        private AccountRepository? _accountRepository;
        private MaterialRepository? _materialRepository;
        private BillInfoRepository? _billInfoRepository;
        private RecipeRepository? _recipeRepository;
        private BillRepository? _billRepository;
        private FoodRepository? _foodRepository;
        private FoodCategoryRepository? _foodCategoryRepository;
        private CoffeeTableRepository? _coffeeTableRepository;

        public UnitOfWork(CoffeeStoreDbContext context)
        {
            _context = context;
        }

        public AccountRepository AccountRepository { get => _accountRepository ??= new AccountRepository(_context); }
        public MaterialRepository MaterialRepository  {get => _materialRepository ??= new MaterialRepository(_context);}
        public RecipeRepository RecipeRepository { get => _recipeRepository ??= new RecipeRepository(_context); }
        public BillRepository BillRepository { get => _billRepository ??= new BillRepository(_context); }
        public BillInfoRepository BillInfoRepository { get => _billInfoRepository ??= new BillInfoRepository(_context); }
        public FoodRepository FoodRepository { get => _foodRepository ??= new FoodRepository(_context); }
        public FoodCategoryRepository FoodCategoryRepository { get => _foodCategoryRepository ??= new FoodCategoryRepository(_context); }
        public CoffeeTableRepository CoffeeTableRepository { get => _coffeeTableRepository ??= new CoffeeTableRepository(_context); }

        public int SaveChangesWithTransaction()
        {
            int result = -1;

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = _context.SaveChanges();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }

        public async Task<int> SaveChangesWithTransactionAsync()
        {
            int result = -1;

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = await _context.SaveChangesAsync();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }



    }
}
