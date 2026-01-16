using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IRepository
{
    public interface IUnitOfWork
    {
        AccountRepository AccountRepository { get; }
        MaterialRepository MaterialRepository { get; }
        RecipeRepository RecipeRepository { get; }
        BillRepository BillRepository { get; }
        BillInfoRepository BillInfoRepository { get; }
        FoodRepository FoodRepository { get; }
        FoodCategoryRepository FoodCategoryRepository { get; }
        CoffeeTableRepository CoffeeTableRepository { get; }
        int SaveChangesWithTransaction();
        Task<int> SaveChangesWithTransactionAsync();
    }
}
