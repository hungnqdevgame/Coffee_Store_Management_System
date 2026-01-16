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
    public class FoodRepository : GenericRepository<Food> , IFoodRepository
    {
        public FoodRepository(CoffeeStoreDbContext context) : base(context)
        {
        }
    }
}
