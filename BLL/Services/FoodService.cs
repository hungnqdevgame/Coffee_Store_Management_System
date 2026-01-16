using BLL.Dto;
using BLL.IServices;
using DAL.Entities;
using DAL.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class FoodService : IFoodService
    {
        private readonly IUnitOfWork _unitOfWork;
        public FoodService(IUnitOfWork unitOfWork) 
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Food> CreateFoodAsync(CreateFoodDto dto )
        {
            var food = new Food
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                Price = dto.Price,
                Image = dto.Image,
                IsDeleted = false
            };
            await _unitOfWork.FoodRepository.CreateAsync(food);
            return food;
        }

        public async Task<IEnumerable<Food>> GetAllFoodsAsync()
        {
            return await _unitOfWork.FoodRepository.GetAllAsync();
        }

        public async Task<Food?> GetFoodByIdAsync(int id)
        {
            return await _unitOfWork.FoodRepository.GetByIdAsync(id);
        }

       

    }
}
