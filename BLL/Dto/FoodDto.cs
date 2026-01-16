using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Dto
{
    public class FoodDto
    {
        
    }

    public class CreateFoodDto
    {
        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }

        public decimal Price { get; set; }

        public string? Image { get; set; }
    }
}
