using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ProductService : IProductService
    {
        private IProductRepository repository;

        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }
        public async Task<(List<Product> items, int totalcount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice)
        {
            return await repository.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
        }
    }
}
