using Entities;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        shopContext _context;

        public OrderRepository(shopContext context)
        {
            _context = context;
        }
        public async Task<Order> AddOrder(Order order)
        {
            await _context.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order> GetOrderById(int id)
        {
             var order= await _context.Orders.FindAsync(id);
            return order;
        }

    }
}
