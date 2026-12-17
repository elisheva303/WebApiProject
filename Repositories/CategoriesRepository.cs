using Microsoft.EntityFrameworkCore;
using Entities;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class CategoriesRepository : ICategoriesRepository
    {
        shopContext _context;

        public CategoriesRepository(shopContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _context.Categories.ToListAsync();

        }
    }
}