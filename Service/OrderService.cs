using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class OrderService : IOrderService
    {
        private IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }
        public async Task<Order> AddOrder(Order order)
        {
            return await _repository.AddOrder(order);
        }
        public async Task<Order> GetOrderById(int id)
        {
            return await _repository.GetOrderById(id);
        }

    }
}
