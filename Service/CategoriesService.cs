using Entities;
using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class CategoriesService : ICategoriesService
    {
        private ICategoriesRepository categoriesRepository;
       

        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await categoriesRepository.GetCategories();
        }
    }
}
