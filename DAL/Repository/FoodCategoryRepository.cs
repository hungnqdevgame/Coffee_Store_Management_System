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
    public class FoodCategoryRepository : GenericRepository<FoodCategory> , IFoodCategoryRepository
    {
        public FoodCategoryRepository(CoffeeStoreDbContext context): base(context)
        {
        }
    }
}
